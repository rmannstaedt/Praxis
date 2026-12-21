function Submit-JobTicket {
    param([bool] $HasReceipt, [bool] $Closed, [scriptblock] $Write)

    if ($HasReceipt) { return 'Committed' }
    if ($Closed) { return 'NotWritten' }
    try {
        $null = & $Write
        return 'Submitted'
    } catch [IO.IOException] {
        return 'Unknown'
    }
}
