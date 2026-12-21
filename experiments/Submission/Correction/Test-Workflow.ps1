. "$PSScriptRoot/Service.ps1"
. "$PSScriptRoot/Client.ps1"

function Test-Workflow($Name, $Receipt, $Closed, $Busy, $ExpectedAction, $ExpectedWrites) {
    $writes = [Collections.Generic.List[int]]::new()
    $status = Submit-JobTicket $Receipt $Closed {
        $writes.Add(1)
        if ($Name -eq 'interrupted') { throw [IO.IOException]::new('Connection lost') }
    } -Busy $Busy
    $action = Get-NextAction $status
    if ($action -cne $ExpectedAction -or $writes.Count -ne $ExpectedWrites) {
        throw "$Name returned $status. Expected $ExpectedAction and $ExpectedWrites writes, got $action and $($writes.Count)."
    }
    "workflow/$Name"
}

Test-Workflow occupied    $false $false $true  Retry     0
Test-Workflow receipt     $true  $false $true  Continue  0
Test-Workflow closed      $false $true  $false Retry     0
Test-Workflow accepted    $false $false $false Continue  1
Test-Workflow interrupted $false $false $false Reconcile 1

$failure = [InvalidOperationException]::new('Unexpected provider error')
try {
    $null = Submit-JobTicket $false $false { throw $failure }
    throw 'Unexpected provider error was swallowed'
} catch [InvalidOperationException] {
    if ($_.Exception -ne $failure) { throw }
}
'workflow/unexpected'
