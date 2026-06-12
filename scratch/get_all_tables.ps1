$connString = "Data Source=localhost;Initial Catalog=MKFoods23;User Id=sa;Password=123456;TrustServerCertificate=True"
$connection = New-Object System.Data.SqlClient.SqlConnection($connString)
$connection.Open()

# First check the actual table names in DB
$q0 = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' ORDER BY TABLE_NAME"
Write-Output "=== All Tables ==="
$cmd0 = New-Object System.Data.SqlClient.SqlCommand($q0, $connection)
$r0 = $cmd0.ExecuteReader()
while ($r0.Read()) {
    Write-Output $r0['TABLE_NAME']
}
$r0.Close()

$connection.Close()
