#requires -Version 7.4
# Local archive operations. The caller supplies a trusted digest and release decision.
. "$PSScriptRoot/../../src/Bundle.ps1"

function Resolve-KitLocation([string]$Path) {
    if ([string]::IsNullOrWhiteSpace($Path)) { throw 'Missing kit location' }
    $provider=$drive=$null
    $full=$ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Path,[ref]$provider,[ref]$drive)
    if ($provider.Name -ne 'FileSystem') { throw 'A local filesystem path is required' }
    $full
}

# Preserve string metadata verbatim, including ISO timestamps on PowerShell 7.4.
function ConvertFrom-KitIndex([string]$Text) {
    $document=[System.Text.Json.JsonDocument]::Parse($Text)
    try {
        $root=$document.RootElement
        Assert-PraxisJsonNames $root
        if (@($root.EnumerateObject()).Count -ne 2 -or $root.GetProperty('schemaVersion').GetInt64() -ne 1) {
            throw 'Unsupported kit index'
        }
        $records=foreach ($item in $root.GetProperty('kits').EnumerateArray()) {
            $record=[Collections.Specialized.OrderedDictionary]::new([StringComparer]::Ordinal)
            foreach ($field in $item.EnumerateObject()) { $record.Add($field.Name,$field.Value.GetString()) }
            $record
        }
        [ordered]@{schemaVersion=1; kits=@($records)}
    } finally { $document.Dispose() }
}

function Read-KitIndex([string]$Store) {
    $ErrorActionPreference='Stop'
    $Store=Resolve-KitLocation $Store
    Assert-PraxisPlainPath $Store
    $file=Join-Path $Store 'index.json'
    if (![IO.File]::Exists($file)) { return [ordered]@{schemaVersion=1; kits=@()} }
    Assert-PraxisPlainPath $file
    $index=ConvertFrom-KitIndex ([IO.File]::ReadAllText($file))
    $versions=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach ($entry in $index.kits) {
        Assert-PraxisKeys $entry @('version','manifestId','revision','manager','changes','evidence') 'kit record'
        foreach ($key in $entry.Keys) {
            if ($entry[$key] -isnot [string] -or [string]::IsNullOrWhiteSpace($entry[$key])) { throw "Invalid kit field $key" }
        }
        if ($entry.version -cnotmatch '\A[0-9]+\.[0-9]+\.[0-9]+(?:-[a-z]+\.[0-9]+)?\z' -or
            !$versions.Add($entry.version) -or $entry.manifestId -cnotmatch '\A[A-F0-9]{64}\z') {
            throw 'Invalid or duplicate kit identity'
        }
        $kit=Test-PraxisBundle (Join-Path $Store $entry.version) $entry.manifestId
        if ($kit.frameworkVersion -cne $entry.version) { throw 'Wrong kit version' }
    }
    $index
}

function Add-VerifiedKit {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)][string]$Store,
        [Parameter(Mandatory)][string]$Directory,
        [Parameter(Mandatory)][ValidatePattern('^[0-9A-F]{64}$')][string]$ExpectedId,
        [Parameter(Mandatory)][string]$Revision,
        [Parameter(Mandatory)][string]$Manager,
        [Parameter(Mandatory)][string]$Changes,
        [Parameter(Mandatory)][string]$Evidence
    )
    $ErrorActionPreference='Stop'
    $Store=Resolve-KitLocation $Store
    $source=Get-PraxisSnapshot (Resolve-KitLocation $Directory) -Built
    $version=$source.manifest.frameworkVersion
    if ($source.manifestId -cne $ExpectedId -or $version -cnotmatch '\A[0-9]+\.[0-9]+\.[0-9]+(?:-[a-z]+\.[0-9]+)?\z') {
        throw 'Unexpected release identity'
    }
    $record=[ordered]@{version=$version; manifestId=$ExpectedId; revision=$Revision; manager=$Manager; changes=$Changes; evidence=$Evidence}
    foreach ($value in $record.Values) {
        if ([string]::IsNullOrWhiteSpace($value)) { throw 'Missing release metadata' }
    }
    $Store=[IO.Directory]::CreateDirectory($Store).FullName
    Assert-PraxisPlainPath $Store
    $guard=[IO.FileStream]::new((Join-Path $Store '.writing'),[IO.FileMode]::CreateNew,
        [IO.FileAccess]::Write,[IO.FileShare]::None,4096,[IO.FileOptions]::DeleteOnClose)
    try {
        $index=Read-KitIndex $Store
        foreach ($item in $index.kits) {
            if ($item.version -cne $version) { continue }
            if ($item.manifestId -cne $ExpectedId) { throw 'Different identity for existing release' }
            return $item
        }
        $destination=Join-Path $Store $version
        $id=[guid]::NewGuid().ToString('N')
        if (![IO.Directory]::Exists($destination)) {
            $staging=Join-Path $Store ".stage-$id"
            $null=New-Item -ItemType Directory -Path $staging
            foreach ($path in $source.bytes.Keys) {
                $file=Join-Path $staging $path
                $null=[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($file))
                [IO.File]::WriteAllBytes($file,$source.bytes[$path])
            }
            $null=Test-PraxisBundle $staging $ExpectedId
            [IO.Directory]::Move($staging,$destination)
        }
        # A previous interruption may have exposed a complete folder before its index.
        $null=Test-PraxisBundle $destination $ExpectedId
        $index.kits+=@($record)
        $temporary=Join-Path $Store ".index-$id"
        $json=($index | ConvertTo-Json -Depth 6)+[char]10
        $null=ConvertFrom-KitIndex $json
        [IO.File]::WriteAllText($temporary,$json)
        [IO.File]::Move($temporary,(Join-Path $Store 'index.json'),$true)
        $record
    } finally { $guard.Dispose() }
}

function Get-PraxisSkillHistory {
    param([Parameter(Mandatory)][ValidatePattern('^[a-z-]+$')][string]$Skill,
          [string]$Store="$PSScriptRoot/../../kits")
    $ErrorActionPreference='Stop'
    $Store=Resolve-KitLocation $Store
    foreach ($entry in (Read-KitIndex $Store).kits) {
        $path=Join-Path $Store "$($entry.version)/manifest.json"
        $bytes=[IO.File]::ReadAllBytes($path)
        if ((Get-PraxisHash $bytes) -cne $entry.manifestId) { throw 'Manifest changed during lookup' }
        $data=Read-PraxisJson ([Text.Encoding]::UTF8.GetString($bytes))
        $prefix="framework/payload/skills/$Skill/"
        $sources=@($data.files | Where-Object { $_.source.StartsWith($prefix,[StringComparison]::Ordinal) })
        if (!$sources.Count) { continue }
        $inventory=($sources | Sort-Object source | ForEach-Object { "$($_.source)=$($_.sha256)" }) -join [char]10
        [pscustomobject]@{
            skill=$Skill; revision=Get-PraxisHash ([Text.Encoding]::UTF8.GetBytes($inventory))
            version=$entry.version; manifest=$path; manifestId=$entry.manifestId; files=$sources.Count
        }
    }
}
