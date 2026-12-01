# Levanta las 6 APIs, cada una en su propia ventana de PowerShell.
# Las claves se generan al azar en cada ejecucion y solo existen en esas ventanas (no se guardan en ningun archivo).
# Uso: powershell -ExecutionPolicy Bypass -File scripts\iniciar-apis.ps1 -Servidor ".\SQLEXPRESS"
param([string]$Servidor = ".\SQLEXPRESS")

$raiz = Split-Path -Parent $PSScriptRoot
$claveJwt = [guid]::NewGuid().ToString('N') + [guid]::NewGuid().ToString('N')
$claveInterna = [guid]::NewGuid().ToString('N')

$apis = @(
    @{ Nombre = "identidad"; Proyecto = "Biblioteca.Identidad";      Puerto = 5001; Base = "IdentidadDB" },
    @{ Nombre = "catalogo"; Proyecto = "Biblioteca.Catalogo";       Puerto = 5002; Base = "CatalogoDB" },
    @{ Nombre = "prestamos"; Proyecto = "Biblioteca.Prestamos";      Puerto = 5003; Base = "PrestamosDB" },
    @{ Nombre = "reservas"; Proyecto = "Biblioteca.Reservas";       Puerto = 5004; Base = "ReservasDB" },
    @{ Nombre = "multas"; Proyecto = "Biblioteca.Multas";         Puerto = 5005; Base = "MultasDB" },
    @{ Nombre = "notificaciones"; Proyecto = "Biblioteca.Notificaciones"; Puerto = 5006; Base = "NotificacionesDB" }
)

foreach ($a in $apis) {
    $proyecto = Join-Path $raiz "services\$($a.Nombre)\$($a.Proyecto)\$($a.Proyecto).csproj"
    $comandos = @(
        "`$Host.UI.RawUI.WindowTitle = '$($a.Nombre) - puerto $($a.Puerto)'",
        "`$env:ConnectionStrings__MiConexion = 'Server=$Servidor;Database=$($a.Base);Trusted_Connection=True;TrustServerCertificate=True'",
        "`$env:Jwt__Key = '$claveJwt'",
        "`$env:Jwt__Issuer = 'BibliotecaIdentidad'",
        "`$env:Jwt__Audience = 'BibliotecaApis'",
        "`$env:Services__Key = '$claveInterna'",
        "dotnet run --project '$proyecto' --urls http://localhost:$($a.Puerto)"
    ) -join "; "
    $codificado = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($comandos))
    Start-Process powershell -ArgumentList "-NoExit", "-EncodedCommand", $codificado
}

Write-Host "Se abrieron 6 ventanas. Espera unos 30 segundos hasta ver 'Now listening on' en cada una."
Write-Host "APIs: http://localhost:5001 ... http://localhost:5006"