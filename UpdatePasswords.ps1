param()

function Get-Hash($text) {
    $bytes = [System.Text.Encoding]::UTF8.GetBytes($text)
    $sha256 = [System.Security.Cryptography.SHA256]::Create()
    $hashBytes = $sha256.ComputeHash($bytes)
    $hashStr = ""
    foreach ($b in $hashBytes) { $hashStr += $b.ToString("x2") }
    return $hashStr
}

$adminHash = Get-Hash "Admin@123!"
$personnelHash = Get-Hash "Personnel@123!"
$etudiantHash = Get-Hash "Etudiant@123!"

$connString = "Server=localhost\SQLEXPRESS;Database=DB_RestaurantIHEC;Trusted_Connection=True;"
$conn = New-Object System.Data.SqlClient.SqlConnection($connString)
$conn.Open()

$cmd = $conn.CreateCommand()

$cmd.CommandText = "UPDATE Utilisateur SET MotDePasse = @AdminHash WHERE Role = 'Admin'"
$null = $cmd.Parameters.AddWithValue("@AdminHash", $adminHash)
$cmd.ExecuteNonQuery()

$cmd.CommandText = "UPDATE Utilisateur SET MotDePasse = @PersonnelHash WHERE Role = 'Personnel'"
$cmd.Parameters.Clear()
$null = $cmd.Parameters.AddWithValue("@PersonnelHash", $personnelHash)
$cmd.ExecuteNonQuery()

$cmd.CommandText = "UPDATE Utilisateur SET MotDePasse = @EtudiantHash WHERE Role = 'Etudiant'"
$cmd.Parameters.Clear()
$null = $cmd.Parameters.AddWithValue("@EtudiantHash", $etudiantHash)
$cmd.ExecuteNonQuery()

$conn.Close()
Write-Host "Passwords updated perfectly!"
