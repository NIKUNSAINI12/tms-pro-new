$connString = "Data Source=localhost;Initial Catalog=MKFoods23;User Id=sa;Password=123456;TrustServerCertificate=True"
$connection = New-Object System.Data.SqlClient.SqlConnection($connString)
$connection.Open()

# Check CL_Status_Mst columns
$q1 = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Status_Mst' ORDER BY ORDINAL_POSITION"
Write-Output "=== CL_Status_Mst columns ==="
$cmd1 = New-Object System.Data.SqlClient.SqlCommand($q1, $connection)
$r1 = $cmd1.ExecuteReader()
while ($r1.Read()) {
    Write-Output $r1['COLUMN_NAME']
}
$r1.Close()

# Get sample dockets with drs info - main tables
$q2 = @"
SELECT TOP 5 
    h.DocketId, h.DocketNo, h.EntryDate, h.FromLocationId, h.ToLocationId,
    h.ConsignorName, h.ConsigneeName,
    dd.DeliveryDateTime, dd.IsDelivered, dd.UndeliveredReasonId, dd.Remark,
    dr.DrsDate, dr.DrsId
FROM CL_Docket_History h
JOIN CL_Drs_Detail dd ON dd.DocketId = h.DocketId
JOIN CL_Drs_Header dr ON dr.DrsId = dd.DrsId
WHERE dd.IsDelivered = 1
ORDER BY h.DocketId DESC
"@
Write-Output "`n=== Sample Docket + DRS ==="
$cmd2 = New-Object System.Data.SqlClient.SqlCommand($q2, $connection)
$r2 = $cmd2.ExecuteReader()
while ($r2.Read()) {
    Write-Output "DocketNo=$($r2['DocketNo']) EntryDate=$($r2['EntryDate']) DrsDate=$($r2['DrsDate']) DeliveryDate=$($r2['DeliveryDateTime']) Consignor=$($r2['ConsignorName'])"
}
$r2.Close()

# Check undelivered reason columns
$q3 = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Master_Issue' ORDER BY ORDINAL_POSITION"
Write-Output "`n=== CL_Master_Issue columns ==="
$cmd3 = New-Object System.Data.SqlClient.SqlCommand($q3, $connection)
$r3 = $cmd3.ExecuteReader()
while ($r3.Read()) {
    Write-Output $r3['COLUMN_NAME']
}
$r3.Close()

# Check undelivered/delivery reason table
$q4 = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME LIKE '%Undeliv%' OR TABLE_NAME LIKE '%Reason%' OR TABLE_NAME LIKE '%DelayReason%'"
Write-Output "`n=== Reason Tables ==="
$cmd4 = New-Object System.Data.SqlClient.SqlCommand($q4, $connection)
$r4 = $cmd4.ExecuteReader()
while ($r4.Read()) {
    Write-Output $r4['TABLE_NAME']
}
$r4.Close()

# Check CL_Master_General (often stores reasons/codes)
$q5 = "SELECT TOP 5 COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Master_General'"
Write-Output "`n=== CL_Master_General columns ==="
$cmd5 = New-Object System.Data.SqlClient.SqlCommand($q5, $connection)
$r5 = $cmd5.ExecuteReader()
while ($r5.Read()) {
    Write-Output $r5['COLUMN_NAME']
}
$r5.Close()

$connection.Close()
