$connString = "Data Source=localhost;Initial Catalog=MKFoods23;User Id=sa;Password=123456;TrustServerCertificate=True"
$conn = New-Object System.Data.SqlClient.SqlConnection($connString)
$conn.Open()

# Check CL_Docket_History exact columns for ConsignorName
$q1 = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Docket_History' AND COLUMN_NAME LIKE '%Consign%'"
Write-Output "=== CL_Docket_History - Consign columns ==="
$cmd1 = New-Object System.Data.SqlClient.SqlCommand($q1, $conn)
$r1 = $cmd1.ExecuteReader()
while ($r1.Read()) { Write-Output "  $($r1['COLUMN_NAME'])" }
$r1.Close()

# Check CL_Docket_History for BillLocationId
$q2 = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Docket_History' AND COLUMN_NAME LIKE '%Bill%'"
Write-Output "=== CL_Docket_History - Bill columns ==="
$cmd2 = New-Object System.Data.SqlClient.SqlCommand($q2, $conn)
$r2 = $cmd2.ExecuteReader()
while ($r2.Read()) { Write-Output "  $($r2['COLUMN_NAME'])" }
$r2.Close()

# Get ALL columns from CL_Docket_History
$q3 = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Docket_History' ORDER BY ORDINAL_POSITION"
Write-Output "=== ALL CL_Docket_History columns ==="
$cmd3 = New-Object System.Data.SqlClient.SqlCommand($q3, $conn)
$r3 = $cmd3.ExecuteReader()
while ($r3.Read()) { Write-Output "  $($r3['COLUMN_NAME'])" }
$r3.Close()

# Check CL_Drs_Charge_Detail columns
$q4 = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Drs_Charge_Detail' ORDER BY ORDINAL_POSITION"
Write-Output "=== CL_Drs_Charge_Detail columns ==="
$cmd4 = New-Object System.Data.SqlClient.SqlCommand($q4, $conn)
$r4 = $cmd4.ExecuteReader()
while ($r4.Read()) { Write-Output "  $($r4['COLUMN_NAME'])" }
$r4.Close()

# CL_Master_Customer columns
$q5 = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Master_Customer' ORDER BY ORDINAL_POSITION"
Write-Output "=== CL_Master_Customer columns ==="
$cmd5 = New-Object System.Data.SqlClient.SqlCommand($q5, $conn)
$r5 = $cmd5.ExecuteReader()
while ($r5.Read()) { Write-Output "  $($r5['COLUMN_NAME'])" }
$r5.Close()

$conn.Close()
