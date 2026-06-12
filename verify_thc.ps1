$connString = "Data Source=localhost;Initial Catalog=MKFoods;Integrated Security=True;"
$conn = New-Object System.Data.SqlClient.SqlConnection($connString);
$conn.Open();

$cmd = $conn.CreateCommand();

function Print-Columns($tableName) {
    $cmd.CommandText = "SELECT COLUMN_NAME, DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '$tableName'";
    $adapter = New-Object System.Data.SqlClient.SqlDataAdapter($cmd);
    $dataset = New-Object System.Data.DataSet;
    $adapter.Fill($dataset);
    Write-Output "--- Columns of $tableName ---"
    foreach ($row in $dataset.Tables[0].Rows) {
        Write-Output ($row["COLUMN_NAME"] + " (" + $row["DATA_TYPE"] + ")")
    }
}

Print-Columns "CL_Thc_Header"
Print-Columns "CL_Docket"
Print-Columns "CL_Docket_Detail"

$conn.Close();
