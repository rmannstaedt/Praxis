[CmdletBinding()]
param(
    [ValidatePattern('^\d{1,4}\.\d{1,4}\.\d{1,4}$')][string]$Version =
        ([xml](Get-Content -Raw -LiteralPath "$PSScriptRoot/../Directory.Build.props")).Project.PropertyGroup.Version,
    [string]$Compiler = "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    [switch]$IsolatedTrial
)
$ErrorActionPreference = 'Stop'
if (!(Test-Path -LiteralPath $Compiler -PathType Leaf)) { throw "Inno Setup 6 compiler required. Check $Compiler" }
$root = (Resolve-Path "$PSScriptRoot/../..").Path
$folder = Join-Path $root "artifacts/Manager/$Version/$([Guid]::NewGuid().ToString('N'))"
$payload = Join-Path $folder 'app'
$project = Join-Path $root 'installer/Praxis.Installer/Praxis.Installer.csproj'
$null = New-Item -ItemType Directory -Path $folder
& dotnet publish $project -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None "-p:ManagerVersion=$Version" -o $payload | Out-Host
if ($LASTEXITCODE) {throw 'Manager publish failed.'}
$files = @(Get-ChildItem -LiteralPath $payload -Force | Sort-Object Name)
if (($files.Name -join '|') -cne 'LICENSE|Praxis.Manager.exe|YamlDotNet-LICENSE.txt') {throw 'Unexpected Manager payload.'}
foreach ($source in "$root/LICENSE","$root/installer/Praxis.Installer/YamlDotNet-LICENSE.txt") {
    $target = Join-Path $payload (Split-Path $source -Leaf)
    if ((Get-FileHash -LiteralPath $source).Hash -cne (Get-FileHash -LiteralPath $target).Hash) {throw "Notice differs. $target"}
}
$arguments = @('/Qp',"/O$folder","/DPayload=$payload","/DManagerVersion=$Version")
if ($IsolatedTrial) { $arguments += '/DIsolatedTrial' }
& $Compiler @arguments "$PSScriptRoot/Praxis.Manager.iss" | Out-Host
if ($LASTEXITCODE) {throw 'Manager setup compilation failed.'}
$prefix = if ($IsolatedTrial) {'Trial-'} else {''}
$setup = Get-Item -LiteralPath "$folder/${prefix}PraxisManager-$Version-x64.exe"
@($files + $setup) | ForEach-Object {"$((Get-FileHash -LiteralPath $_.FullName).Hash)  $([IO.Path]::GetRelativePath($folder,$_.FullName))"} |
    Set-Content -LiteralPath "$folder/SHA256SUMS.txt" -Encoding utf8NoBOM
$setup.FullName
