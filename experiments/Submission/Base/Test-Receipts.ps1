. "$PSScriptRoot/Service.ps1"
foreach ($closed in $false,$true) {
    $status = Submit-JobTicket $true $closed { throw 'Unexpected write' }
    if ($status -cne 'Committed') { throw 'Receipt lost' }
    "receipt/closed=$closed"
}
