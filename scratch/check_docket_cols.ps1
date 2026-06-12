$connString = "Data Source=localhost;Initial Catalog=MKFoods23;User Id=sa;Password=123456;TrustServerCertificate=True"
$connection = New-Object System.Data.SqlClient.SqlConnection($connString)
$connection.Open()

# Check CL_Docket_Detail key columns
$q1 = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Docket_Detail' ORDER BY ORDINAL_POSITION"
Write-Output "=== CL_Docket_Detail columns ==="
$cmd1 = New-Object System.Data.SqlClient.SqlCommand($q1, $connection)
$r1 = $cmd1.ExecuteReader()
while ($r1.Read()) {
    Write-Output $r1['COLUMN_NAME']
}
$r1.Close()

# Check CL_Drs_Detail columns
$q2 = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Drs_Detail' ORDER BY ORDINAL_POSITION"
Write-Output "`n=== CL_Drs_Detail columns ==="
$cmd2 = New-Object System.Data.SqlClient.SqlCommand($q2, $connection)
$r2 = $cmd2.ExecuteReader()
while ($r2.Read()) {
    Write-Output $r2['COLUMN_NAME']
}
$r2.Close()

# Check CL_Status_Mst
$q3 = "SELECT TOP 20 * FROM CL_Status_Mst ORDER BY StatusId"
Write-Output "`n=== CL_Status_Mst ==="
$cmd3 = New-Object System.Data.SqlClient.SqlCommand($q3, $connection)
$r3 = $cmd3.ExecuteReader()
while ($r3.Read()) {
    for ($i = 0; $i -lt $r3.FieldCount; $i++) {
        Write-Host -NoNewline "$($r3.GetName($i))=$($r3.GetValue($i))  "
    }
    Write-Output ""
}
$r3.Close()

# Check CL_Drs_Header columns
$q4 = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Drs_Header' ORDER BY ORDINAL_POSITION"
Write-Output "`n=== CL_Drs_Header columns ==="
$cmd4 = New-Object System.Data.SqlClient.SqlCommand($q4, $connection)
$r4 = $cmd4.ExecuteReader()
while ($r4.Read()) {
    Write-Output $r4['COLUMN_NAME']
}
$r4.Close()

$connection.Close()
