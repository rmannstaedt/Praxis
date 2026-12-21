# Add Praxis identities and dispositions to a project's structured decision contract.
function New-ResultSchema($BaseSchema,$SchemaPath) {
    $schema = Get-Content -Raw -LiteralPath $BaseSchema | ConvertFrom-Json -AsHashtable
    foreach ($field in 'runId','policyId','reviewScope','testScope','evidenceId','purpose','coverage','limitations') {
        $schema.properties[$field] = @{type='string'}
    }
    $schema.properties.dispositions = @{
        type='array'
        items=@{type='object';additionalProperties=$false;required=@('id','status','evidence','replacement')
            properties=@{id=@{type='string'};evidence=@{type='string'};replacement=@{type='integer'}
                status=@{type='string';enum=@('resolved','partially resolved','unresolved','invalidated','superseded')}}}
    }
    $schema.properties.retained = @{
        type='array'
        items=@{type='object';additionalProperties=$false;required=@('runId','evidence')
            properties=@{runId=@{type='string'};evidence=@{type='string'}}}
    }
    $schema.required = @($schema.properties.Keys)
    $schema | ConvertTo-Json -Depth 12 | Set-Content -LiteralPath $SchemaPath
}

function Invoke-ReadOnlyReviewer($Directory,$Schema,$ProjectPrompt) {
    if (!$IsWindows) { throw 'This pilot requires native Windows MXC isolation' }
    $session = (New-Item -ItemType Directory -Path "$Directory/reviewer").FullName
    $destination = "$session/review.json"
    $prompt = $ProjectPrompt + @'

Read ../request.json and ../verified.json. Return runId, policyId, reviewScope, testScope,
purpose and evidenceId exactly from the request. Use Git to verify scope independently.
The focus governs breadth. Report actual coverage and limitations, using "None" if inapplicable.
The hook test and live desktop tests are excluded. Report a disposition with specific evidence
for each ID in prior. For superseded give the 1-based replacement index into new blockers,
otherwise use 0. For Focused include one retained entry per priorCoverage runId with evidence.
Use empty arrays where inapplicable. Keep the final report concise and cite source locations.
'@
    $cli = Get-Command codex.exe -CommandType Application | Select-Object -First 1
    $arguments = @('exec','-c','approval_policy="never"','--ephemeral','--ignore-user-config',
        '--skip-git-repo-check','--sandbox','read-only','--color','never','--cd',$session,
        '--output-schema',$Schema,'--output-last-message',$destination,'-c','windows.sandbox=mxc','-')
    $timer = [Diagnostics.Stopwatch]::StartNew()
    Push-Location -LiteralPath $session
    try {
        # The pinned project adapter provides process isolation, timeout and process-tree cleanup.
        Invoke-ReviewerProcess $cli.Source $arguments $prompt "$Directory/review.log"
    } finally { Pop-Location }
    return [math]::Round($timer.Elapsed.TotalSeconds,1)
}

function Read-IndependentDecision($File,$Schema) {
    $json = [IO.File]::ReadAllText($File)
    if (!(Test-Json -Json $json -SchemaFile $Schema -ErrorAction Stop)) { throw 'Invalid review schema' }
    $decision = $json | ConvertFrom-Json -AsHashtable
    foreach ($key in $decision.Keys) {
        if ($decision[$key] -is [string] -and [string]::IsNullOrWhiteSpace($decision[$key])) {
            throw "Reviewer omitted $key"
        }
    }
    # Add-ReviewDecision checks identity and consistency with both new and carried blockers.
    return $decision
}
