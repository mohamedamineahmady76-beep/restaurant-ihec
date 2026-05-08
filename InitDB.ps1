$server = "localhost\SQLEXPRESS"
$connStringMaster = "Server=$server;Database=master;Trusted_Connection=True;"
$connStringDb = "Server=$server;Database=DB_RestaurantIHEC;Trusted_Connection=True;"

$files = @(
    "Database\01_CreateDatabase.sql",
    "Database\02_StoredProcedures.sql",
    "Database\03_Triggers.sql",
    "Database\04_InsertData.sql"
)

foreach ($file in $files) {
    Write-Host "`nExecuting $file..."
    $script = [System.IO.File]::ReadAllText("$pwd\$file")
    $batches = [System.Text.RegularExpressions.Regex]::Split($script, '^\s*GO\s*$', [System.Text.RegularExpressions.RegexOptions]::Multiline -bor [System.Text.RegularExpressions.RegexOptions]::IgnoreCase)

    $connString = if ($file -match "01_CreateDatabase") { $connStringMaster } else { $connStringDb }
    
    $conn = New-Object System.Data.SqlClient.SqlConnection($connString)
    $conn.Open()
    
    foreach ($batch in $batches) {
        if ([string]::IsNullOrWhiteSpace($batch)) { continue }
        
        try {
            $cmd = $conn.CreateCommand()
            $cmd.CommandText = $batch
            $cmd.ExecuteNonQuery() | Out-Null
        } catch {
            Write-Host "Error executing batch: $($_.Exception.Message)" -ForegroundColor Red
        }
    }
    
    $conn.Close()
    Write-Host "Finished $file" -ForegroundColor Green
}
