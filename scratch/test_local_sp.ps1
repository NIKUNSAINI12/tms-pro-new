$connString = "Data Source=localhost;Initial Catalog=MKFoods23;User Id=sa;Password=123456;TrustServerCertificate=True"
$connection = New-Object System.Data.SqlClient.SqlConnection($connString)
$connection.Open()

# 1. Get first few DrsIds
$query1 = "SELECT TOP 5 DrsId, DrsNo FROM CL_Drs_Header"
$command1 = New-Object System.Data.SqlClient.SqlCommand($query1, $connection)
$reader1 = $command1.ExecuteReader()
$drsIds = @()
while ($reader1.Read()) {
    $drsIds += $reader1['DrsId']
    Write-Output "Found DrsId: $($reader1['DrsId']) - $($reader1['DrsNo'])"
}
$reader1.Close()

# 2. Run SP for each DrsId
foreach ($drsId in $drsIds) {
    Write-Output "`nExecuting SP for DrsId: $drsId"
    $command2 = New-Object System.Data.SqlClient.SqlCommand("Usp_DrsUpdate_GetDrsDocketListById", $connection)
    $command2.CommandType = [System.Data.CommandType]::StoredProcedure
    $command2.Parameters.AddWithValue("@DrsId", $drsId) | Out-Null
    
    $adapter = New-Object System.Data.SqlClient.SqlDataAdapter($command2)
    $ds = New-Object System.Data.DataSet
    $adapter.Fill($ds) | Out-Null
    
    # Check Table[1] (dockets)
    if ($ds.Tables.Count -gt 1) {
        $dt = $ds.Tables[1]
        Write-Output "Columns: $(($dt.Columns | Select-Object -ExpandProperty ColumnName) -join ', ')"
        foreach ($row in $dt.Rows) {
            Write-Output "Docket: $($row['DocketNo']), ConsigneeAddress: '$($row['ConsigneeAddress'])', ConsigneeCity: '$($row['ConsigneeCity'])', ConsigneePincode: '$($row['ConsigneePincode'])'"
        }
    } else {
        Write-Output "Only returned $($ds.Tables.Count) tables."
    }
}

$connection.Close()
