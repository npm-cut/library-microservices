# Crea (o actualiza) las 6 bases de datos aplicando las migraciones de cada API.
# Requisitos: SQL Server local y la herramienta dotnet-ef (dotnet tool install --global dotnet-ef).
# Uso: powershell -ExecutionPolicy Bypass -File scripts\crear-bases.ps1 -Servidor ".\SQLEXPRESS"
param([string]$Servidor = ".\SQLEXPRESS")

$raiz = Split-Path -Parent $PSScriptRoot
$apis = @(
    @{ Nombre = "identidad"; Proyecto = "Biblioteca.Identidad";      Base = "IdentidadDB" },
    @{ Nombre = "catalogo"; Proyecto = "Biblioteca.Catalogo";       Base = "CatalogoDB" },
    @{ Nombre = "prestamos"; Proyecto = "Biblioteca.Prestamos";      Base = "PrestamosDB" },
    @{ Nombre = "reservas"; Proyecto = "Biblioteca.Reservas";       Base = "ReservasDB" },
    @{ Nombre = "multas"; Proyecto = "Biblioteca.Multas";         Base = "MultasDB" },
    @{ Nombre = "notificaciones"; Proyecto = "Biblioteca.Notificaciones"; Base = "NotificacionesDB" }
)

# Valores temporales solo para que la API pueda construirse al ejecutar dotnet ef
$env:Jwt__Key = [guid]::NewGuid().ToString('N') + [guid]::NewGuid().ToString('N')
$env:Jwt__Issuer = "BibliotecaIdentidad"
$env:Jwt__Audience = "BibliotecaApis"
$env:Services__Key = [guid]::NewGuid().ToString('N')

$fallas = 0
foreach ($a in $apis) {
    $proyecto = Join-Path $raiz "services\$($a.Nombre)\$($a.Proyecto)\$($a.Proyecto).csproj"
    $env:ConnectionStrings__MiConexion = "Server=$Servidor;Database=$($a.Base);Trusted_Connection=True;TrustServerCertificate=True"
    Write-Host "--- $($a.Nombre): $($a.Base) ---"
    dotnet restore $proyecto | Out-Null
    dotnet ef database update --project $proyecto
    if ($LASTEXITCODE -ne 0) {
        Write-Host "FALLO al crear $($a.Base)" -ForegroundColor Red
        $fallas++
    }
}

if ($fallas -eq 0) { Write-Host "Listo: las 6 bases estan al dia." -ForegroundColor Green }
else { Write-Host "$fallas base(s) con error." -ForegroundColor Red }