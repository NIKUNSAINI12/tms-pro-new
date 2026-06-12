$connString = "Data Source=localhost;Initial Catalog=MKFoods23;User Id=sa;Password=123456;TrustServerCertificate=True"

$sqlFiles = @(
    "C:\Users\USER\Desktop\TMS_APP\SKL_Code_ForReport_12May\Usp_Report_TatSlaReport.sql",
    "C:\Users\USER\Desktop\TMS_APP\SKL_Code_ForReport_12May\Usp_Report_ExceptionReport.sql",
    "C:\Users\USER\Desktop\TMS_APP\SKL_Code_ForReport_12May\Usp_Report_DailyMisDashboard.sql"
)

foreach ($file in $sqlFiles) {
    Write-Output ""
    Write-Output "=========================================="
    Write-Output "Executing: $(Split-Path $file -Leaf)"
    Write-Output "=========================================="

    $sqlContent = Get-Content -Path $file -Raw

    # Split on GO batch separator, filter empty batches
    $batches = $sqlContent -split '(?im)^\s*GO\s*$' | Where-Object { $_.Trim() -ne '' }

    $connection = New-Object System.Data.SqlClient.SqlConnection($connString)
    $connection.Open()
    
    $batchNum = 0
    foreach ($batch in $batches) {
        $batchNum++
        $trimmed = $batch.Trim()
        if ($trimmed -eq '') { continue }
        
        $cmd = New-Object System.Data.SqlClient.SqlCommand($trimmed, $connection)
        $cmd.CommandTimeout = 60
        try {
            $cmd.ExecuteNonQuery() | Out-Null
            Write-Output "  Batch $batchNum -- OK"
        } catch {
            Write-Output "  Batch $batchNum -- ERROR: $($_.Exception.Message)"
        }
    }
    
    $connection.Close()
    Write-Output "DONE: $(Split-Path $file -Leaf)"
}

Write-Output ""
Write-Output "=========================================="
Write-Output "Verifying SPs exist in DB..."
Write-Output "=========================================="

$conn2 = New-Object System.Data.SqlClient.SqlConnection($connString)
$conn2.Open()

$check = "SELECT name, create_date, modify_date FROM sys.procedures WHERE name IN ('Usp_Report_TatSlaReport','Usp_Report_ExceptionReport','Usp_Report_DailyMisDashboard') ORDER BY name"
$cmd2  = New-Object System.Data.SqlClient.SqlCommand($check, $conn2)
$r     = $cmd2.ExecuteReader()
while ($r.Read()) {
    Write-Output "  SP: $($r['name'])  | Created: $($r['create_date'])  | Modified: $($r['modify_date'])"
}
$r.Close()
$conn2.Close()

Write-Output ""
Write-Output "All done!"
