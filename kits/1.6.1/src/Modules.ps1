#requires -Version 7.4
# Shared by the release builder and the selected project tools.
function Assert-PraxisJsonNames([System.Text.Json.JsonElement] $Element) {
    if ($Element.ValueKind -eq 'Object') {
        $names = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
        foreach ($property in $Element.EnumerateObject()) {
            if (!$names.Add($property.Name)) { throw "Duplicate JSON field '$($property.Name)'" }
            Assert-PraxisJsonNames $property.Value
        }
    } elseif ($Element.ValueKind -eq 'Array') {
        foreach ($item in $Element.EnumerateArray()) { Assert-PraxisJsonNames $item }
    }
}

function Read-PraxisJson([string] $Text, [string] $SchemaFile) {
    $document = [System.Text.Json.JsonDocument]::Parse($Text)
    try { Assert-PraxisJsonNames $document.RootElement }
    finally { $document.Dispose() }
    if ($SchemaFile -and !(Test-Json -Json $Text -SchemaFile $SchemaFile -ErrorAction SilentlyContinue)) {
        throw "Incompatible JSON for $([IO.Path]::GetFileName($SchemaFile))"
    }
    ConvertFrom-Json -InputObject $Text -AsHashtable -NoEnumerate -Depth 64 -ErrorAction Stop
}

function Resolve-PraxisModules($Catalog, [string[]] $Modules) {
    $visiting = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
    $resolved = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
    function Visit-PraxisModule([string] $Name) {
        if ($Name -cnotin $Catalog.modules.Keys) { throw "Unknown module '$Name'" }
        if ($resolved.Contains($Name)) { return }
        if (!$visiting.Add($Name)) { throw "Module cycle at '$Name'" }
        foreach ($dependency in $Catalog.modules[$Name].requires) { Visit-PraxisModule $dependency }
        $null = $visiting.Remove($Name)
        $null = $resolved.Add($Name)
    }
    Visit-PraxisModule 'core'
    foreach ($name in $Modules) { Visit-PraxisModule $name }
    [string[]] $names = @($resolved)
    [array]::Sort($names,[StringComparer]::Ordinal)
    $names
}

function Read-PraxisProject([string] $Framework, [string] $Text) {
    $catalog = Read-PraxisJson ([IO.File]::ReadAllText("$Framework/catalog.json"))
    $profile = Read-PraxisJson $Text "$Framework/project.schema.json"
    if ($profile.schemaVersion -ne $catalog.contracts.project -or
        $profile.verificationAdapter -cnotmatch '\Atools/project/[A-Za-z0-9_-]+\.ps1\z') {
        throw 'Unsupported project contract or adapter'
    }
    [pscustomobject]@{
        profile = $profile
        modules = @(Resolve-PraxisModules $catalog $profile.modules)
        frameworkVersion = $catalog.frameworkVersion
    }
}
