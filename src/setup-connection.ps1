param(
    [string]$DbHost = 'localhost',
    [int]$DbPort = 5432,
    [string]$Database = 'mountain_club',
    [string]$Username = 'MountainAdmin',
    [string]$Password = '\,–TTD4_6r49mfd'
)

$dir = Join-Path $env:APPDATA 'MountainClub'
New-Item -ItemType Directory -Force -Path $dir | Out-Null
$path = Join-Path $dir 'connection.json'

$config = [ordered]@{
    ConnectionStrings = [ordered]@{
        Postgres = "Host=$DbHost;Port=$DbPort;Database=$Database;Username=$Username;Password=$Password"
    }
}

$config | ConvertTo-Json -Depth 5 | Set-Content -Path $path -Encoding UTF8
Write-Host "written: $path"
Get-Content $path