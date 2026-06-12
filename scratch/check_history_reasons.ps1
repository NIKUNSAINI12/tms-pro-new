$connString = "Data Source=localhost;Initial Catalog=MKFoods23;User Id=sa;Password=123456;TrustServerCertificate=True"
$connection = New-Object System.Data.SqlClient.SqlConnection($connString)
$connection.Open()

# Check CL_Docket_History columns
$q1 = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Docket_History' ORDER BY ORDINAL_POSITION"
Write-Output "=== CL_Docket_History columns ==="
$cmd1 = New-Object System.Data.SqlClient.SqlCommand($q1, $connection)
$r1 = $cmd1.ExecuteReader()
while ($r1.Read()) {
    Write-Output $r1['COLUMN_NAME']
}
$r1.Close()

# Get sample dockets from CL_Docket_History (correct column names)
$q2 = @"
SELECT TOP 3 *
FROM CL_Docket_History
ORDER BY DocketId DESC
"@
Write-Output "`n=== Sample CL_Docket_History ==="
$cmd2 = New-Object System.Data.SqlClient.SqlCommand($q2, $connection)
$r2 = $cmd2.ExecuteReader()
while ($r2.Read()) {
    Write-Output "DocketId=$($r2['DocketId']) DocketNo=$($r2['DocketNo']) EntryDate=$($r2['EntryDate'])"
}
$r2.Close()

# Check sample undelivered dockets in DRS
$q3 = @"
SELECT TOP 5 
    dd.DocketId, dd.IsDelivered, dd.UndeliveredReasonId, dd.Remark,
    dd.DeliveryDate, dd.DeliveryDateTime
FROM CL_Drs_Detail dd
WHERE dd.UndeliveredReasonId > 0
ORDER BY dd.DocketId DESC
"@
Write-Output "`n=== Sample Undelivered DRS Details ==="
$cmd3 = New-Object System.Data.SqlClient.SqlCommand($q3, $connection)
$r3 = $cmd3.ExecuteReader()
while ($r3.Read()) {
    Write-Output "DocketId=$($r3['DocketId']) UndeliveredReasonId=$($r3['UndeliveredReasonId']) Remark=$($r3['Remark'])"
}
$r3.Close()

# Check CL_Master_General for UndeliveredReasons (CodeTypeId check)
$q4 = @"
SELECT DISTINCT CodeTypeId, CodeDescription 
FROM CL_Master_General
WHERE CodeDescription LIKE '%deliver%' OR CodeDescription LIKE '%Reason%' OR CodeDescription LIKE '%SLA%'
ORDER BY CodeTypeId
"@
Write-Output "`n=== CL_Master_General Relevant CodeTypes ==="
$cmd4 = New-Object System.Data.SqlClient.SqlCommand($q4, $connection)
$r4 = $cmd4.ExecuteReader()
while ($r4.Read()) {
    Write-Output "CodeTypeId=$($r4['CodeTypeId']) CodeDescription=$($r4['CodeDescription'])"
}
$r4.Close()

$connection.Close()
