function Get-NextAction([string] $Status) {
    switch -CaseSensitive ($Status) {
        'Committed'  { return 'Continue' }
        'Submitted'  { return 'Continue' }
        'NotWritten' { return 'Retry' }
        'Unknown'    { return 'Reconcile' }
        default      { throw "Unrecognised status $Status" }
    }
}
