function Submit-JobTicket {
    param([bool] $HasReceipt, [bool] $Closed, [scriptblock] $Write, [bool] $Busy = $false)

    if ($HasReceipt) { return 'Committed' }
    if ($Closed) { return 'NotWritten' }
    if ($Busy) { return 'NotWritten' }
    try {
        $null = & $Write
        return 'Submitted'
    } catch [IO.IOException] {
        return 'Unknown'
    }
}
