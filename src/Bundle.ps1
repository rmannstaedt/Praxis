#requires -Version 7.4
. "$PSScriptRoot/Modules.ps1"

function Get-PraxisHash([byte[]] $Bytes) {
    [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($Bytes))
}

function Assert-PraxisKeys($Object, [string[]] $Names, $Label) {
    if ($Object -isnot [Collections.IDictionary] -or $Object.Keys.Count -ne $Names.Count -or
        @($Object.Keys | Where-Object { $_ -cnotin $Names }).Count) { throw "Invalid fields in $Label" }
}

# Derive source and destination from a narrow list of permitted file kinds. No
# catalogue entry can supply an arbitrary path or claim a project companion.
function Get-PraxisLayout($Catalog) {
    Assert-PraxisKeys $Catalog @('frameworkVersion','minimumPowerShell','schemaVersion','contracts','modules') 'catalogue'
    Assert-PraxisKeys $Catalog.contracts @('manifest','project','policy','review','installer') 'versions'
    if ($Catalog.frameworkVersion -isnot [string] -or
        $Catalog.frameworkVersion -cnotmatch '\A\d+\.\d+\.\d+(-[a-z0-9.-]+)?\z' -or
        $Catalog.minimumPowerShell -cne '7.4' -or $Catalog.schemaVersion -isnot [long] -or
        $Catalog.schemaVersion -ne 1 -or $Catalog.modules -isnot [Collections.IDictionary]) {
        throw 'Unsupported catalogue'
    }
    foreach ($key in $Catalog.contracts.Keys) {
        $supported = if ($key -ceq 'review') { 2 } else { 1 }
        if ($Catalog.contracts[$key] -isnot [long] -or $Catalog.contracts[$key] -ne $supported) {
            throw "Unsupported $key contract"
        }
    }

    $layout = [Collections.Generic.SortedDictionary[string,object]]::new([StringComparer]::Ordinal)
    $owners = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    function Register-PraxisFile($Source, $Module, $Destination) {
        if ($Destination -and !$owners.Add($Destination)) { throw "Duplicate ownership of $Destination" }
        $layout.Add($Source,[ordered]@{source=$Source;module=$Module;path=$Destination})
    }
    foreach ($file in 'Build-Candidate.ps1','src/Bundle.ps1','framework/Migrations.md',
        'framework/installer.json','tests/Compatibility.ps1') {
        Register-PraxisFile $file $null $null
    }
    Register-PraxisFile 'LICENSE' 'core' '.agents/framework/LICENSE'
    foreach ($name in 'Decisions','Modules','ReviewContract') {
        Register-PraxisFile "src/$name.ps1" 'core' "tools/engineering/$name.ps1"
    }
    foreach ($file in 'catalog.json','start.md','standards.md','policy.md','project.schema.json','review.schema.json') {
        Register-PraxisFile "framework/payload/framework/$file" 'core' ".agents/framework/$file"
    }
    $skills = @{}
    foreach ($name in $Catalog.modules.Keys) {
        $definition = $Catalog.modules[$name]
        Assert-PraxisKeys $definition @('requires','skills') "module $name"
        if ($name -cnotmatch '\A[a-z][a-z-]*\z' -or $definition.requires -isnot [array] -or
            $definition.skills -isnot [array] -or ($name -ceq 'core') -ne ($definition.requires.Count -eq 0)) {
            throw "Invalid module $name"
        }
        foreach ($dep in $definition.requires) {
            if ($dep -isnot [string] -or @($definition.requires -ceq $dep).Count -ne 1) { throw 'Invalid dependency' }
        }
        if ($name -cne 'core') {
            $file = "framework/modules/$name.md"
            Register-PraxisFile "framework/payload/$file" $name ".agents/$file"
        }
        foreach ($skill in $definition.skills) {
            if ($skill -isnot [string] -or $skill -cnotmatch '\A[a-z]+(-[a-z]+)*\z') { throw 'Invalid skill name' }
            $file = "skills/$skill/SKILL.md"
            Register-PraxisFile "framework/payload/$file" $name ".agents/$file"
            $skills[$skill] = $name
        }
    }
    $null = Resolve-PraxisModules $Catalog @($Catalog.modules.Keys)
    $core = @('architecture-review','code-review','documentation-refresh','handoff-generation',
        'implementation-plan','plan-runner','refactor-planning','domain-analysis')
    if ([semver]$Catalog.frameworkVersion -lt [semver]'1.6.1') { throw 'Unsupported framework version' }
    if ($skills.Count -ne ($core.Count + 1) -or $skills['ui-review'] -cne 'ui' -or
        ($Catalog.modules.core.skills -join ',') -cne ($core -join ',')) {
        throw 'Incomplete skill set'
    }
    $checklist = 'skills/code-review/references/code-review-checks.md'
    Register-PraxisFile "framework/payload/$checklist" 'core' ".agents/$checklist"
    $layout
}

function Assert-PraxisPlainPath([string] $Path) {
    if ([IO.File]::GetAttributes($Path) -band [IO.FileAttributes]::ReparsePoint) { throw "Link refused at $Path" }
}

function Get-PraxisTreeFiles([string] $Root, [string] $Directory) {
    Assert-PraxisPlainPath $Directory
    foreach ($entry in [IO.Directory]::EnumerateFileSystemEntries($Directory)) {
        Assert-PraxisPlainPath $entry
        if ([IO.Directory]::Exists($entry)) { Get-PraxisTreeFiles $Root $entry }
        else { [IO.Path]::GetRelativePath($Root,$entry).Replace('\','/') }
    }
}

# One snapshot in memory. Hash and write precisely the same normalised bytes.
function Get-PraxisSnapshot([string] $Root, [switch] $Built) {
    $encoding = [Text.UTF8Encoding]::new($false,$true)
    Assert-PraxisPlainPath $Root
    if ($Built) { $inputs = @(Get-PraxisTreeFiles $Root $Root) }
    else {
        $inputs = @(Get-PraxisTreeFiles $Root "$Root/framework")
        foreach ($folder in 'src','tests') { Assert-PraxisPlainPath "$Root/$folder" }
    }
    $catalogueFile = 'framework/payload/framework/catalog.json'
    if ($catalogueFile -cnotin $inputs) { throw 'Missing catalogue' }
    $catalogueText = [IO.File]::ReadAllText("$Root/$catalogueFile",$encoding)
    $catalog = Read-PraxisJson $catalogueText
    $layout = Get-PraxisLayout $catalog
    foreach ($inputPath in $inputs) {
        if ($Built -and $inputPath -ceq 'manifest.json') { continue }
        if (!$layout.ContainsKey($inputPath)) { throw "Unowned file $inputPath" }
    }
    $bytes = [ordered]@{}
    $files = foreach ($source in $layout.Keys) {
        if (($Built -or $source.StartsWith('framework/')) -and $source -cnotin $inputs) { throw "Missing $source" }
        $path = "$Root/$source"
        Assert-PraxisPlainPath $path
        $raw = [IO.File]::ReadAllBytes($path)
        $text = $encoding.GetString($raw).TrimStart([char]0xFEFF).Replace("`r`n","`n")
        if ([string]::IsNullOrWhiteSpace($text) -or $text.Contains("`r") -or $text.Contains([char]0)) {
            throw "Invalid text in $source"
        }
        if ($source -ceq $catalogueFile -and $text -cne $catalogueText.Replace("`r`n","`n")) { throw 'Catalogue changed' }
        if ($source -cmatch '/skills/([^/]+)/SKILL.md$') {
            $skill = $Matches[1]
            if ($text -cnotmatch "\A---\nname: $skill\ndescription: [^\n]+\n---\n" -or
                !$text.Contains('../../framework/start.md') -or !$text.Contains('references/project-guidance.md')) {
                throw "Invalid skill entry $source"
            }
        }
        if ($source -clike '*.json') { $null = Read-PraxisJson $text }
        if ($source -ceq 'framework/installer.json') {
            $interface = Read-PraxisJson $text
            if ($interface.schemaVersion -ne $catalog.contracts.installer -or $interface.defaultMode -cne 'Preview') {
                throw 'Incompatible installer interface'
            }
        }
        $bytes[$source] = $encoding.GetBytes($text)
        if ($Built -and ![Linq.Enumerable]::SequenceEqual[byte]($raw,$bytes[$source])) { throw "Noncanonical $source" }
        $entry = $layout[$source]
        $entry.sha256 = Get-PraxisHash $bytes[$source]
        $entry
    }
    $manifest = [ordered]@{
        schemaVersion=$catalog.contracts.manifest; frameworkVersion=$catalog.frameworkVersion
        contracts=$catalog.contracts; minimumPowerShell=$catalog.minimumPowerShell
        modules=$catalog.modules; files=@($files); retired=@()
    }
    $bytes['manifest.json'] = $encoding.GetBytes((ConvertTo-Json $manifest -Compress -Depth 12) + "`n")
    $id = Get-PraxisHash $bytes['manifest.json']
    if ($Built -and ($id -cne (Get-PraxisHash ([IO.File]::ReadAllBytes("$Root/manifest.json"))))) {
        throw 'Manifest does not match bundle'
    }
    [pscustomobject]@{ manifest=$manifest; manifestId=$id; bytes=$bytes }
}

function Test-PraxisBundle([string] $Directory, [string] $ExpectedId) {
    $snapshot = Get-PraxisSnapshot $Directory -Built
    if ($ExpectedId -and $snapshot.manifestId -cne $ExpectedId) { throw 'Unexpected manifest identity' }
    [pscustomobject]@{
        directory=$Directory; frameworkVersion=$snapshot.manifest.frameworkVersion
        manifestId=$snapshot.manifestId; files=$snapshot.bytes.Count
    }
}
