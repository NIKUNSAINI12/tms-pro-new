$connString = "Data Source=localhost;Initial Catalog=MKFoods;Integrated Security=True;"
$conn = New-Object System.Data.SqlClient.SqlConnection($connString);
$conn.Open();

function Get-SPDefinition($spName) {
    $cmd = $conn.CreateCommand();
    $cmd.CommandText = "SELECT definition FROM sys.sql_modules WHERE object_id = OBJECT_ID('$spName')";
    $adapter = New-Object System.Data.SqlClient.SqlDataAdapter($cmd);
    $dataset = New-Object System.Data.DataSet;
    $adapter.Fill($dataset);
    if ($dataset.Tables[0].Rows.Count -gt 0) {
        return $dataset.Tables[0].Rows[0][0]
    }
    return "Not Found"
}

Write-Output "--- USP_ViewPrint_Thc_Manifest_Details ---"
Write-Output (Get-SPDefinition "USP_ViewPrint_Thc_Manifest_Details")

Write-Output "--- Usp_Report_GetThcDetail ---"
Write-Output (Get-SPDefinition "Usp_Report_GetThcDetail")

$conn.Close();
