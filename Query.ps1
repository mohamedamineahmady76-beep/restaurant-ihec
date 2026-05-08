$sql = "SELECT Id, DateMenu, NombrePlacesDisponibles, EstActif FROM Menu; SELECT Id, Nom, Role, EstActif FROM Utilisateur WHERE Role = 'Etudiant';"
$connStr = "Server=localhost\SQLEXPRESS;Database=DB_RestaurantIHEC;Trusted_Connection=True;"
$conn = New-Object System.Data.SqlClient.SqlConnection($connStr)
$cmd = New-Object System.Data.SqlClient.SqlCommand($sql, $conn)
$conn.Open()
$rdr = $cmd.ExecuteReader()
Write-Host "--- MENUS ---"
while ($rdr.Read()) {
    Write-Host ("ID: " + $rdr[0] + " | Date: " + $rdr[1] + " | Places: " + $rdr[2] + " | Actif: " + $rdr[3])
}
Write-Host "--- UTILISATEURS ---"
$rdr.NextResult() | Out-Null
while ($rdr.Read()) {
    Write-Host ("ID: " + $rdr[0] + " | Nom: " + $rdr[1] + " | Role: " + $rdr[2] + " | Actif: " + $rdr[3])
}
$conn.Close()
