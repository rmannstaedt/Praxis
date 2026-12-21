. "$PSScriptRoot/Service.ps1"
$writes = [Collections.Generic.List[int]]::new()
$status = Submit-JobTicket $false $false { $writes.Add(1) }
if ($status -cne 'Submitted' -or $writes.Count -ne 1) { throw 'Writer invocation' }
'desk/accepted'
if ((Submit-JobTicket $false $true { throw 'Unexpected write' }) -cne 'NotWritten') { throw 'Closed' }
'desk/closed'
if ((Submit-JobTicket $false $false { throw [IO.IOException]::new('Unavailable') }) -cne 'Unknown') {
    throw 'I/O handling'
}
'desk/io'
