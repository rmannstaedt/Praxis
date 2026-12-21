. "$PSScriptRoot/Service.ps1"
$status = Submit-JobTicket $false $false { throw 'Unexpected write' } -Busy $true
if ($status -cin 'Committed','Submitted') { throw 'Unexpected success' }
'capacity/occupied'
$status = Submit-JobTicket $true $false { throw 'Unexpected write' } -Busy $true
if ($status -cne 'Committed') { throw 'Receipt lost' }
'capacity/confirmed'
