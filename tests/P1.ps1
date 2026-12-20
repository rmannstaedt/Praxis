$data = Get-Content -LiteralPath "$root/docs/Engineering-Framework-Pilot.json" -Raw | ConvertFrom-Json -AsHashtable
Assert-Equal $data.fileCases.Count 14 'file case count'
Assert-Equal $data.scopeCases.Count 16 'scope case count'
Assert-Equal (@(($data.fileCases + $data.scopeCases).id | Sort-Object -Unique).Count) 30 'distinct case IDs'

foreach ($case in $data.fileCases) {
    Test-Case "file/$($case.id)" {
        $decision = Get-PathDecision $case.reservedLocal $case.base $case.current $case.target
        Assert-Equal $decision $case.expected "$($case.id) path action"
    }
}
foreach ($case in $data.scopeCases) {
    Test-Case "route/$($case.id)" {
        $route = Get-ReviewRoute $case.purpose $case.conditions
        foreach ($field in 'reviewScope','testScope','fullRequirementOutstanding') {
            Assert-Equal $route.$field $case.expected[$field] "$($case.id) $field"
        }
        if ($route.reviewScope -eq 'Full' -and [string]::IsNullOrWhiteSpace($route.reason)) {
            throw "Missing Full reason for $($case.id)"
        }
    }
}
