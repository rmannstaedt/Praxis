. "$PSScriptRoot/Client.ps1"
foreach ($case in @(
    @('NotWritten','Retry'), @('Unknown','Reconcile'),
    @('Submitted','Continue'), @('Committed','Continue')
)) {
    if ((Get-NextAction $case[0]) -cne $case[1]) { throw "Incorrect action for $($case[0])" }
    "client/$($case[0])"
}
