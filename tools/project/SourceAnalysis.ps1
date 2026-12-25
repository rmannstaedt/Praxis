#requires -Version 7.4
using namespace System.Management.Automation.Language
using namespace System.Collections.Generic

# Each new source is selected without a developer-maintained list of file names.
function Get-QualityInventory([string]$Root,$PinFiles) {
    $top=git -C $Root rev-parse --show-toplevel
    if ($LASTEXITCODE -or [IO.Path]::GetFullPath($top) -ne [IO.Path]::GetFullPath($Root)) { throw 'Expected Praxis checkout root' }
    $paths = git -C $Root -c core.quotepath=false ls-files --cached --others --exclude-standard
    if ($LASTEXITCODE -or !$paths) { throw 'Cannot enumerate project inputs' }
    foreach ($path in ($paths | Sort-Object -CaseSensitive -Unique)) {
        if ($path -notmatch '\.(cs|ps1|psm1|psd1|csproj|props|targets|xaml|iss|install|manifest|slnx|json|editorconfig)$|CodeMetricsConfig\.txt$') { continue }
        $role = switch -Regex ($path) {
            '^kits/[^/]+/' { 'archive'; break }
            { $PinFiles.Contains($path) } { 'pin'; break }
            '^(experiments/Submission/(Base|Proposal|Correction)/|fixtures/)' { 'fixture'; break }
            default { 'maintained' }
        }
        $hash = (Get-FileHash -LiteralPath "$Root/$path" -ErrorAction Stop).Hash
        [pscustomobject]@{path=$path; role=$role; sha256=$hash}
    }
}

function Assert-QualitySet($Expected, $Actual, [string]$Label) {
    $missing = @($Expected | Where-Object { $_ -cnotin $Actual })
    $extra = @($Actual | Where-Object { $_ -cnotin $Expected })
    if ($missing.Count + $extra.Count) { throw "$Label missing [$missing], unexpected [$extra]" }
}

function Get-ScriptDecisions([ScriptBlockAst]$Tree, [string]$Path) {
    # Charge each decision to its nearest named function, including script blocks
    # passed to cmdlets. Cases count individually. The default arm adds no path.
    $counts = @{0=1}
    $names = @{0=$Path}
    $lines = @{0=1}
    foreach ($node in $Tree.FindAll({param($n)
        $n -is [FunctionDefinitionAst] -or $n -is [IfStatementAst] -or $n -is [SwitchStatementAst] -or
        $n -is [LoopStatementAst] -or $n -is [CatchClauseAst] -or $n -is [TernaryExpressionAst] -or
        $n -is [PipelineChainAst] -or ($n -is [BinaryExpressionAst] -and $n.Operator -in 'And','Or','QuestionQuestion')
    },$true)) {
        if ($node -is [FunctionDefinitionAst]) {
            $id = $node.Extent.StartOffset + 1
            $names[$id] = $node.Name
            $lines[$id] = $node.Extent.StartLineNumber
            $counts[$id] = 1
            continue
        }
        $owner = $node.Parent
        while ($owner -and $owner -isnot [FunctionDefinitionAst]) { $owner=$owner.Parent }
        $id = if ($owner) { $owner.Extent.StartOffset + 1 } else { 0 }
        $counts[$id] += if ($node -is [IfStatementAst] -or $node -is [SwitchStatementAst]) { $node.Clauses.Count } else { 1 }
    }
    foreach ($id in ($counts.Keys | Sort-Object)) {
        [pscustomobject]@{path=$Path; line=$lines[$id]; member=$names[$id]; score=$counts[$id]}
    }
}

function Read-ScriptSource($Path,$Text,$State) {
    $tokens=$errors=$null
    $tree=[Parser]::ParseInput($Text,$Path,[ref]$tokens,[ref]$errors)
    if ($errors) { throw "Parse failed at $Path $($errors[0])" }
    $State.scores.AddRange([object[]]@(Get-ScriptDecisions $tree $Path))
    foreach ($node in $tree.FindAll({param($n) $n -is [CommandAst] -or $n -is [FunctionDefinitionAst] -or
        $n -is [StatementBlockAst] -or $n -is [NamedBlockAst]},$true)) {
        if ($node -is [CommandAst]) {
            if ($node.GetCommandName()) { [void]$State.calls.Add($node.GetCommandName()) }
        } elseif ($node -is [FunctionDefinitionAst]) {
            $State.functions.Add([pscustomobject]@{path=$Path; line=$node.Extent.StartLineNumber; member=$node.Name})
        } else {
            $terminal=$false
            foreach ($statement in $node.Statements) {
                if ($terminal) {
                    $State.unreachable.Add([pscustomobject]@{path=$Path; line=$statement.Extent.StartLineNumber})
                    break
                }
                $terminal = $statement -is [ReturnStatementAst] -or $statement -is [ThrowStatementAst] -or
                    $statement -is [ExitStatementAst] -or $statement -is [BreakStatementAst] -or $statement -is [ContinueStatementAst]
            }
        }
    }
    foreach ($token in $tokens) {
        if ($token.Kind -in 'NewLine','Comment','EndOfInput','LineContinuation') { continue }
        $value = if ($token.Kind -eq 'Variable') { '$variable' } else { $token.Text }
        [pscustomobject]@{key="$($token.Kind)|$value"; line=$token.Extent.StartLineNumber}
    }
}

function Read-CSharpSource($Text,[string[]]$Defines=@(),[string]$Path='fixture') {
    $options=[Microsoft.CodeAnalysis.CSharp.CSharpParseOptions]::Default.WithPreprocessorSymbols($Defines)
    $syntax=[Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText($Text,$options)
    foreach ($issue in $syntax.GetDiagnostics()) {
        if ($issue.Severity -eq 'Error') { throw "Parse failed at $Path $issue" }
    }
    $tokens=$syntax.GetRoot().DescendantTokens()
    $locals=[HashSet[string]]::new([StringComparer]::Ordinal)
    foreach ($token in $tokens) {
        if ($token.RawKind -eq [int][Microsoft.CodeAnalysis.CSharp.SyntaxKind]::IdentifierToken -and
            $token.Parent.GetType().Name -in 'ParameterSyntax','VariableDeclaratorSyntax','ForEachStatementSyntax') {
            [void]$locals.Add($token.Text)
        }
    }
    foreach ($token in $tokens) {
        if (!$token.Text) { continue }
        $value = if ($locals.Contains($token.Text)) { '$local' } else { $token.Text }
        [pscustomobject]@{key="$($token.RawKind)|$value"; line=1+$token.GetLocation().GetLineSpan().StartLinePosition.Line}
    }
}

# Intern token keys per language. Ordinal comparison of each complete window
# avoids hash collisions. Extend only the first matching window of a run.
function Find-QualityCopies($Streams,[int]$Minimum) {
    if ($Minimum -lt 2) { throw 'Invalid clone window' }
    $symbols=[Dictionary[string,char]]::new([StringComparer]::Ordinal)
    $seen=[Dictionary[string,List[object]]]::new([StringComparer]::Ordinal)
    foreach ($stream in $Streams) {
        $tokens=$stream.tokens
        $ids=[char[]]::new($tokens.Count)
        for ($i=0; $i -lt $ids.Length; $i++) {
            $key=$tokens[$i].key
            if (!$symbols.ContainsKey($key)) { $symbols.Add($key,[char]$symbols.Count) }
            $ids[$i]=$symbols[$key]
        }
        for ($i=0; $i -le $ids.Length-$Minimum; $i++) {
            $window=[string]::new($ids,$i,$Minimum)
            if (!$seen.ContainsKey($window)) { $seen.Add($window,[List[object]]::new()) }
            foreach ($prior in $seen[$window]) {
                $j=$prior.offset
                if ($i -and $j -and $ids[$i-1] -ceq $prior.ids[$j-1]) { continue }
                $length=$Minimum
                while ($i+$length -lt $ids.Length -and $j+$length -lt $prior.ids.Length -and
                    $ids[$i+$length] -ceq $prior.ids[$j+$length]) { $length++ }
                [pscustomobject]@{first=$prior.path; line=$prior.line; second=$stream.path; otherLine=$tokens[$i].line; tokens=$length}
            }
            $seen[$window].Add(@{path=$stream.path;line=$tokens[$i].line;ids=$ids;offset=$i})
        }
    }
}

function Get-SourceSignals($Root,$Sources,$Settings,$Symbols=@{}) {
    $state=@{calls=[HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
        functions=[List[object]]::new(); scores=[List[object]]::new(); unreachable=[List[object]]::new()}
    $copies=foreach ($language in 'cs','ps') {
        $streams=foreach ($path in $Sources) {
            if ($language -eq 'cs' -and $path -like '*.cs') {
                $defines=if ($Symbols.Count) { $Symbols[$path.Split('/')[1]] } else { @() }
                $tokens=@(Read-CSharpSource ([IO.File]::ReadAllText("$Root/$path")) @($defines) $path)
            } elseif ($language -eq 'ps' -and $path -match '\.ps(1|m1|d1)$') {
                $tokens=@(Read-ScriptSource $path ([IO.File]::ReadAllText("$Root/$path")) $state)
            } else { continue }
            [pscustomobject]@{path=$path;tokens=$tokens}
        }
        if (!$streams) { throw "Empty $language inventory" }
        Find-QualityCopies $streams $Settings.CloneTokens
    }
    [ordered]@{
        copies=@($copies)
        scripts=@($state.scores | Where-Object score -GT $Settings.PowerShellComplexity)
        unreferenced=@($state.functions | Where-Object { !$state.calls.Contains($_.member) })
        unreachable=$state.unreachable
    }
}

function Assert-HistoricalInputs($Root,$Inventory) {
    $paths = ($Inventory | Where-Object role -eq fixture).path | Sort-Object
    $contents = foreach ($path in $paths) {
        $path+[char]0+[IO.File]::ReadAllText("$Root/$path").ReplaceLineEndings([string][char]10)
    }
    $bytes=[Text.Encoding]::UTF8.GetBytes(($contents -join [char]0))
    if ([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes)) -cne
        '5C7F613019146889F7C3BBFFC017A59F2719DBAD68E8C6B177EC75165A046BB3') {
        throw 'Review changed historical fixtures before classifying them'
    }
}

function Assert-QualityDependencies($Root,$Name,$Rule,$Assets) {
    Assert-QualitySet @('net10.0-windows') $Assets.targets.Keys "$Name target frameworks"
    $target=$Assets.targets['net10.0-windows']
    $packages=@($target.Keys | Where-Object { $target[$_].type -eq 'package' })
    $projects=@($target.Keys | Where-Object { $target[$_].type -eq 'project' } | ForEach-Object { $_.Split('/')[0] })
    $references=$Assets.project.restore.frameworks['net10.0-windows'].projectReferences.Keys
    $expected=@($Rule.References | ForEach-Object { [IO.Path]::GetFullPath("$Root/installer/$_/$_.csproj") })
    Assert-QualitySet $expected $references "$Name project references"
    Assert-QualitySet $Rule.Assemblies $projects "$Name resolved projects"
    $framework=$Assets.project.frameworks['net10.0-windows']
    $direct=@(if ($framework.Contains('dependencies')) { $framework.dependencies.Keys })
    Assert-QualitySet @($Rule.Direct | ForEach-Object { $_.Split('/')[0] }) $direct "$Name direct packages"
    Assert-QualitySet ($Rule.Direct+$Rule.Transitive) $packages "$Name resolved packages"
}

# SARIF aggregates the effective severities of all files, including generated
# files. Use the compiler's configuration set to check each maintained C# input.
function Assert-SourceRules([string[]]$Configurations,[string[]]$Sources) {
    if (!$Sources.Count -or !$Configurations.Count) { throw 'Missing analyser inputs' }
    $configs=[Microsoft.CodeAnalysis.AnalyzerConfig[]]@(foreach ($path in $Configurations) {
        [Microsoft.CodeAnalysis.AnalyzerConfig]::Parse([IO.File]::ReadAllText($path),$path)
    })
    $resolver=[Microsoft.CodeAnalysis.AnalyzerConfigSet]::Create($configs)
    foreach ($path in $Sources) {
        $options=$resolver.GetOptionsForSourcePath($path)
        if ($options.Diagnostics.Length -or ($options.AnalyzerOptions.ContainsKey('generated_code') -and
            $options.AnalyzerOptions['generated_code'] -eq 'true')) { throw "Unverified analyser input $path" }
        foreach ($id in 'CA1502','IDE0051') {
            if (!$options.TreeOptions.ContainsKey($id) -or $options.TreeOptions[$id] -ne 'Warn') {
                throw "Unexpected effective $id severity in $path"
            }
        }
    }
}

function Assert-QualityAnalyzers($Root,$Name,$Inputs,$Run) {
    $expected=[IO.Path]::GetFullPath("$Root/installer/CodeMetricsConfig.txt")
    Assert-QualitySet @($expected) @($Inputs -like '*CodeMetricsConfig.txt') "$Name threshold inputs"
    $rules=[IO.Path]::GetFullPath("$Root/installer/.editorconfig")
    $generated=[IO.Path]::GetFullPath("$Root/installer/$Name/obj/Release/net10.0-windows/$Name.GeneratedMSBuildEditorConfig.editorconfig")
    Assert-QualitySet @($rules,$generated) @($Inputs -like '*.editorconfig') "$Name editor configuration"
    $invocation=$Run.invocations[0]
    if ($invocation.executionSuccessful -ne $true) { throw "$Name failed analyser invocation" }
    foreach ($id in 'IDE0051','CA1502') {
        $active=@($invocation.ruleConfigurationOverrides | Where-Object {
            $_.descriptor.id -ceq $id -and $_.configuration['level'] -in 'warning','error' -and
            $_.configuration['enabled'] -ne $false
        })
        if (!$active.Count -or $id -cnotin $Run.tool.driver.rules.id) { throw "$Name unavailable analyser $id" }
    }
}

function Assert-QualityReferences($Root,$Name,$Rule,$Assets,$References,[string]$Packs) {
    if (!$References -or !$Packs) { throw "$Name missing compiler references" }
    $allowed=[HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    $target=$Assets.targets['net10.0-windows']
    foreach ($key in $Rule.Direct+$Rule.Transitive) {
        if (!$target[$key].Contains('compile')) { continue }
        foreach ($asset in $target[$key].compile.Keys) {
            foreach ($folder in $Assets.packageFolders.Keys) {
                $path=[IO.Path]::GetFullPath("$folder/$($Assets.libraries[$key].path)/$asset")
                [void]$allowed.Add($path)
            }
        }
    }
    foreach ($assembly in $Rule.Assemblies) {
        $folder=if ($assembly -eq 'Praxis.Manager') { 'Praxis.Installer' } else { $assembly }
        $file=[IO.Path]::GetFullPath("$Root/installer/$folder/obj/Release/net10.0-windows/ref/$assembly.dll")
        if ($file -notin $References) { throw "$Name missing project reference $file" }
        [void]$allowed.Add($file)
    }
    $packsAllowed=if ($Name -eq 'Praxis.Engine') { 'Microsoft.NETCore.App.Ref' }
                  else { 'Microsoft.NETCore.App.Ref','Microsoft.WindowsDesktop.App.Ref' }
    foreach ($path in $References) {
        if ($allowed.Contains($path)) { continue }
        $parts=[IO.Path]::GetRelativePath($Packs,$path).Replace('\','/').Split('/')
        if ($parts.Length -ne 5 -or $parts[0] -notin $packsAllowed -or $parts[1] -notmatch '^10\.0\.\d+$' -or
            $parts[2] -ne 'ref' -or $parts[3] -ne 'net10.0' -or $parts[4] -notlike '*.dll') {
            throw "$Name unapproved assembly $path"
        }
    }
}

function Assert-QualityCompilation($Root,$Name,$Sources,$Inputs) {
    $expected=@($Sources | Where-Object { $_ -like "installer/$Name/*" -and $_ -match '\.(cs|xaml)$' })
    $compiled=@($Inputs | Where-Object { $_ -match '\.(cs|xaml)$' } | ForEach-Object {
        [IO.Path]::GetRelativePath($Root,$_).Replace('\','/')
    } | Where-Object { !$_.StartsWith("installer/$Name/obj/") })
    Assert-QualitySet $expected $compiled "$Name compiler inputs"
}

function Read-QualityBuild($Root,$Output,$Sources,$Settings) {
    $projects=@($Settings.Projects.Keys | Sort-Object)
    Assert-QualitySet @($projects | ForEach-Object { "installer/$_/$_.csproj" }) @($Sources -like '*.csproj') 'Project inventory'
    foreach ($path in $Sources -match '\.(cs|xaml)$') {
        if ($path.Split('/')[0] -cne 'installer' -or $path.Split('/')[1] -cnotin $projects) {
            throw "Source outside the build $path"
        }
    }
    foreach ($name in $projects) {
        $run=(Get-Content -Raw -LiteralPath "$Output/$name.sarif" | ConvertFrom-Json -AsHashtable).runs[0]
        $inputs=Get-Content -LiteralPath "$Output/$name.inputs"
        $assets=Get-Content -Raw -LiteralPath "$Root/installer/$name/obj/project.assets.json" | ConvertFrom-Json -AsHashtable
        $rule=$Settings.Projects[$name]
        Assert-QualityDependencies $Root $name $rule $assets
        # Test SDK supplies the generated process entry point outside the checkout.
        if ($name -eq 'Praxis.Tests') {
            $sdk=$assets.libraries[($rule.Direct -like 'Microsoft.NET.Test.Sdk/*')[0]].path
            $generated=@($assets.packageFolders.Keys | ForEach-Object {
                [IO.Path]::GetFullPath("$_/$sdk/build/net8.0/Microsoft.NET.Test.Sdk.Program.cs")
            })
            $inputs=@($inputs | Where-Object { $_ -notin $generated })
        }
        $references=Get-Content -LiteralPath "$Output/$name.references"
        $packs=Get-Content -LiteralPath "$Output/$name.packs"
        Assert-QualityCompilation $Root $name $Sources $inputs
        Assert-QualityAnalyzers $Root $name $inputs $run
        $configs=@($inputs -match '\.(editorconfig|globalconfig)$')
        $maintained=@($Sources -like "installer/$name/*.cs" | ForEach-Object { [IO.Path]::GetFullPath("$Root/$_") })
        Assert-SourceRules $configs $maintained
        Assert-QualityReferences $Root $name $rule $assets $references $packs
        foreach ($item in $run.results) {
            if ($item.ruleId -ne 'CA1502') { continue }
            $location=$item.locations[0].physicalLocation
            $path=[IO.Path]::GetRelativePath($Root,([uri]$location.artifactLocation.uri).LocalPath).Replace('\','/')
            [pscustomobject]@{path=$path;line=$location.region.startLine;message=$item.message.text}
        }
    }
}
