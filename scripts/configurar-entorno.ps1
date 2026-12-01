# Guarda las dos claves secretas como variables de entorno de tu usuario de Windows (una sola vez).
# Las usan las APIs cuando se inician desde Visual Studio. No se guardan en ningun archivo del repo.
# Uso: powershell -ExecutionPolicy Bypass -File scripts\configurar-entorno.ps1
foreach ($nombre in @('Jwt__Key', 'Services__Key')) {
    if (-not [Environment]::GetEnvironmentVariable($nombre, 'User')) {
        $valor = [guid]::NewGuid().ToString('N') + [guid]::NewGuid().ToString('N')
        [Environment]::SetEnvironmentVariable($nombre, $valor, 'User')
        Write-Host "Creada la variable $nombre"
    } else {
        Write-Host "Ya existe la variable $nombre (no se cambia)"
    }
}
Write-Host "Listo. Cierra y vuelve a abrir Visual Studio para que tome las variables."