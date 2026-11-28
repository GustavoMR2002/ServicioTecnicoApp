$ErrorActionPreference = "Stop"
Set-Location (Join-Path $PSScriptRoot "..")
$proyecto = "ServicioTecnicoApp.Api"
function Guardar-Secreto($nombre, $valor) {
    dotnet user-secrets set $nombre $valor --project $proyecto
    if ($LASTEXITCODE -ne 0) { throw "No se pudo guardar la configuración." }
}
function Leer-Clave($texto) {
    $segura = Read-Host $texto -AsSecureString
    return [System.Net.NetworkCredential]::new("", $segura).Password
}
Write-Host "Primero crea la base servicio_tecnico en pgAdmin."
$hostDb = Read-Host "Servidor PostgreSQL (Enter = localhost)"
if (!$hostDb) { $hostDb = "localhost" }
$puertoDb = Read-Host "Puerto (Enter = 5432)"
if (!$puertoDb) { $puertoDb = "5432" }
$usuarioDb = Read-Host "Usuario PostgreSQL (Enter = postgres)"
if (!$usuarioDb) { $usuarioDb = "postgres" }
$claveDb = Leer-Clave "Contraseña de PostgreSQL"
$admin = Leer-Clave "Nueva contraseña para admin (10 a 72 caracteres)"
$tecnico = Leer-Clave "Nueva contraseña para tecnico1 y tecnico2 (10 a 72 caracteres)"
if ($admin.Length -lt 10 -or $admin.Length -gt 72 -or $tecnico.Length -lt 10 -or $tecnico.Length -gt 72) { throw "Las contraseñas deben tener de 10 a 72 caracteres." }
$cadena = [System.Data.Common.DbConnectionStringBuilder]::new()
$cadena["Host"] = $hostDb
$cadena["Port"] = $puertoDb
$cadena["Database"] = "servicio_tecnico"
$cadena["Username"] = $usuarioDb
$cadena["Password"] = $claveDb
$bytes = New-Object byte[] 48
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
Guardar-Secreto "ConnectionStrings:Taller" $cadena.ConnectionString
Guardar-Secreto "Jwt:Clave" ([Convert]::ToBase64String($bytes))
Guardar-Secreto "Seed:ClaveAdministrador" $admin
Guardar-Secreto "Seed:ClaveTecnico" $tecnico
Guardar-Secreto "InicializarBase" "true"
Write-Host "Configuración guardada fuera del repositorio. Inicia ServicioTecnicoApp.Api con el perfil http."
