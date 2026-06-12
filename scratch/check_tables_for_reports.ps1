$connString = "Data Source=localhost;Initial Catalog=MKFoods23;User Id=sa;Password=123456;TrustServerCertificate=True"
$connection = New-Object System.Data.SqlClient.SqlConnection($connString)
$connection.Open()

# Check CL_Docket_Detail key columns for TAT/SLA
$q1 = @"
SELECT TOP 3 DocketNo, DocketDate, EntryDate, 
    (SELECT MAX(UpdateDate) FROM CL_Docket_History h WHERE h.DocketId = d.DocketId AND h.StatusId IN (SELECT StatusId FROM CL_Mas_Status WHERE StatusName LIKE '%DISPATCH%')) AS DispatchDate,
    (SELECT MAX(UpdateDate) FROM CL_Docket_History h WHERE h.DocketId = d.DocketId AND h.StatusId IN (SELECT StatusId FROM CL_Mas_Status WHERE StatusName LIKE '%DELIVER%')) AS DeliveryDate,
    ConsignorName, ConsigneeName
FROM CL_Docket_Detail d
ORDER BY DocketId DESC
"@
Write-Output "=== Sample Docket TAT data ==="
$cmd1 = New-Object System.Data.SqlClient.SqlCommand($q1, $connection)
$r1 = $cmd1.ExecuteReader()
while ($r1.Read()) {
    Write-Output "DocketNo=$($r1['DocketNo']), DocketDate=$($r1['DocketDate']), Entry=$($r1['EntryDate']), Dispatch=$($r1['DispatchDate']), Delivery=$($r1['DeliveryDate'])"
}
$r1.Close()

# Check CL_Mas_Status
$q2 = "SELECT StatusId, StatusName FROM CL_Mas_Status ORDER BY StatusId"
Write-Output "`n=== Status List ==="
$cmd2 = New-Object System.Data.SqlClient.SqlCommand($q2, $connection)
$r2 = $cmd2.ExecuteReader()
while ($r2.Read()) {
    Write-Output "StatusId=$($r2['StatusId']), StatusName=$($r2['StatusName'])"
}
$r2.Close()

# Check if exception table exists
$q3 = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME LIKE '%Exception%' OR TABLE_NAME LIKE '%exception%'"
Write-Output "`n=== Exception-related tables ==="
$cmd3 = New-Object System.Data.SqlClient.SqlCommand($q3, $connection)
$r3 = $cmd3.ExecuteReader()
while ($r3.Read()) {
    Write-Output $r3['TABLE_NAME']
}
$r3.Close()

# Check DRS table and undelivered reasons
$q4 = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME LIKE '%Reason%' OR TABLE_NAME LIKE '%Undeliver%' OR TABLE_NAME LIKE '%Exception%'"
Write-Output "`n=== Reason/Exception tables ==="
$cmd4 = New-Object System.Data.SqlClient.SqlCommand($q4, $connection)
$r4 = $cmd4.ExecuteReader()
while ($r4.Read()) {
    Write-Output $r4['TABLE_NAME']
}
$r4.Close()

# Check CL_Docket_History columns
$q5 = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Docket_History'"
Write-Output "`n=== CL_Docket_History columns ==="
$cmd5 = New-Object System.Data.SqlClient.SqlCommand($q5, $connection)
$r5 = $cmd5.ExecuteReader()
while ($r5.Read()) {
    Write-Output $r5['COLUMN_NAME']
}
$r5.Close()

$connection.Close()
