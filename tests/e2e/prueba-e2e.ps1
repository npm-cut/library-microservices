# Prueba de punta a punta de las 6 APIs.
# Requisitos: las 6 APIs corriendo en los puertos 5001 a 5006 y las bases de datos creadas (ver README de esta carpeta).
param([string]$Servidor = ".\SQLEXPRESS")

$s = Get-Date -Format "HHmmss"
$idn = "http://localhost:5001/api/v1"; $cat = "http://localhost:5002/api/v1"
$pre = "http://localhost:5003/api/v1"; $res = "http://localhost:5004/api/v1"
$mul = "http://localhost:5005/api/v1"; $not = "http://localhost:5006/api/v1"
$clave = "Prueba123"
$script:fallas = 0

function Llamar($metodo, $url, $cuerpo = $null, $token = $null) {
    $h = @{}
    if ($token) { $h["Authorization"] = "Bearer $token" }
    $p = @{ Uri = $url; Method = $metodo; Headers = $h; UseBasicParsing = $true }
    if ($cuerpo) {
        $p.Body = [Text.Encoding]::UTF8.GetBytes(($cuerpo | ConvertTo-Json))
        $p.ContentType = "application/json; charset=utf-8"
    }
    try { $r = Invoke-WebRequest @p; $codigo = [int]$r.StatusCode; $texto = $r.Content }
    catch {
        $codigo = 0; $texto = $_.Exception.Message
        if ($_.Exception.Response) {
            $codigo = [int]$_.Exception.Response.StatusCode
            if ($_.ErrorDetails) { $texto = $_.ErrorDetails.Message }
        }
    }
    $datos = $null
    try { if ($texto) { $datos = $texto | ConvertFrom-Json } } catch {}
    [pscustomobject]@{ Codigo = $codigo; Datos = $datos; Texto = $texto }
}

function Paso($titulo, [int[]]$esperado, $r) {
    if ($esperado -contains $r.Codigo) { Write-Host "[OK   ] $titulo -> $($r.Codigo)" -ForegroundColor Green }
    else {
        $script:fallas++
        Write-Host "[FALLA] $titulo -> $($r.Codigo) (esperado $($esperado -join ' o '))" -ForegroundColor Red
        Write-Host "        $($r.Texto)" -ForegroundColor Yellow
    }
}

function Verificar($titulo, [bool]$condicion, $detalle = "") {
    if ($condicion) { Write-Host "[OK   ] $titulo" -ForegroundColor Green }
    else { $script:fallas++; Write-Host "[FALLA] $titulo $detalle" -ForegroundColor Red }
}

Write-Host "`n--- 1. Usuarios y sesión ---" -ForegroundColor Cyan
$emailAdmin = "admin$s@demo.cl"; $email1 = "lector1$s@demo.cl"; $email2 = "lector2$s@demo.cl"
Paso "Registrar administrador" @(200,201) (Llamar POST "$idn/auth/register" @{ nombre = "Admin Demo"; email = $emailAdmin; password = $clave })
Paso "Registrar lector 1" @(200,201) (Llamar POST "$idn/auth/register" @{ nombre = "Lector Uno"; email = $email1; password = $clave })
Paso "Registrar lector 2" @(200,201) (Llamar POST "$idn/auth/register" @{ nombre = "Lector Dos"; email = $email2; password = $clave })
# El rol de Administrador se asigna a mano en la base, como indica el README de Identidad.
sqlcmd -S $Servidor -E -C -d IdentidadDB -Q "UPDATE Usuarios SET RolId = 1 WHERE Email = '$emailAdmin'" | Out-Null

$la = Llamar POST "$idn/auth/login" @{ email = $emailAdmin; password = $clave }
$l1 = Llamar POST "$idn/auth/login" @{ email = $email1; password = $clave }
$l2 = Llamar POST "$idn/auth/login" @{ email = $email2; password = $clave }
Paso "Login administrador" @(200) $la
Paso "Login lector 1" @(200) $l1
Paso "Login lector 2" @(200) $l2
Verificar "El login del administrador devuelve rol Administrador" ($la.Datos.rol -eq "Administrador") "(rol: $($la.Datos.rol))"
Verificar "El login del lector devuelve rol Lector" ($l1.Datos.rol -eq "Lector") "(rol: $($l1.Datos.rol))"
Paso "Sin token se rechaza el acceso" @(401) (Llamar GET "$pre/prestamos/mis")
$ta = $la.Datos.token; $t1 = $l1.Datos.token; $t2 = $l2.Datos.token
if (-not ($ta -and $t1 -and $t2)) { Write-Host "No se pudo iniciar sesión, se detiene la prueba." -ForegroundColor Red; return }

Write-Host "`n--- 2. Catálogo (administrador) ---" -ForegroundColor Cyan
$ra = Llamar POST "$cat/autores" @{ nombre = "Autor $s" } $ta
$rc = Llamar POST "$cat/categorias" @{ nombre = "Categoria $s" } $ta
Paso "Crear autor" @(201) $ra
Paso "Crear categoría" @(201) $rc
$rl = Llamar POST "$cat/libros" @{ titulo = "Libro de prueba $s"; isbn = "9780000$s"; anioPublicacion = 2020; stock = 1; autorId = $ra.Datos.id; categoriaId = $rc.Datos.id } $ta
Paso "Crear libro con 1 ejemplar" @(201) $rl
Paso "Un lector no puede crear libros" @(403) (Llamar POST "$cat/libros" @{ titulo = "X"; isbn = "9781111$s"; stock = 1; autorId = $ra.Datos.id; categoriaId = $rc.Datos.id } $t1)
$libroId = $rl.Datos.id
if (-not $libroId) { Write-Host "No se creó el libro, se detiene la prueba." -ForegroundColor Red; return }

Write-Host "`n--- 3. Préstamo, sin stock y reserva ---" -ForegroundColor Cyan
Paso "Lector 1 pide el libro (Préstamos -> Catálogo)" @(201) (Llamar POST "$pre/prestamos" @{ libroId = $libroId } $t1)
Paso "Lector 2 pide el mismo libro: sin stock" @(409) (Llamar POST "$pre/prestamos" @{ libroId = $libroId } $t2)
Paso "Lector 2 reserva el libro (Reservas -> Catálogo)" @(201) (Llamar POST "$res/reservas" @{ libroId = $libroId } $t2)
Paso "Lector 2 reserva de nuevo: ya tiene una activa" @(409) (Llamar POST "$res/reservas" @{ libroId = $libroId } $t2)

Write-Host "`n--- 4. Devolución, activación de la reserva y aviso ---" -ForegroundColor Cyan
$mis = Llamar GET "$pre/prestamos/mis" $null $t1
$prestamo = @($mis.Datos) | Where-Object { $_.libroId -eq $libroId -and $_.estado -eq "Activo" } | Select-Object -First 1
Verificar "Lector 1 ve su préstamo activo" ($null -ne $prestamo)
Paso "Administrador registra la devolución" @(200) (Llamar POST "$pre/prestamos/$($prestamo.id)/devolucion" $null $ta)
Start-Sleep -Seconds 1

$misRes = Llamar GET "$res/reservas/mis" $null $t2
$reserva = @($misRes.Datos) | Where-Object { $_.libroId -eq $libroId } | Select-Object -First 1
Verificar "La reserva del lector 2 pasó a Disponible (Préstamos -> Reservas)" ($reserva.estado -eq "Disponible") "(estado: $($reserva.estado))"
Verificar "La reserva tiene fecha de expiración" ($null -ne $reserva.fechaExpiracion)

$avisos = Llamar GET "$not/avisos/mios" $null $t2
$aviso = @($avisos.Datos) | Where-Object { $_.tipo -eq "ReservaDisponible" } | Select-Object -First 1
Verificar "El lector 2 recibió el aviso ReservaDisponible (Reservas -> Notificaciones)" ($null -ne $aviso)
if ($aviso) { Paso "Lector 2 marca el aviso como leído" @(200) (Llamar PATCH "$not/avisos/$($aviso.id)/leido" $null $t2) }

Write-Host "`n--- 5. Retiro de la reserva ---" -ForegroundColor Cyan
Paso "Lector 2 no puede registrar el retiro (solo Administrador)" @(403) (Llamar POST "$res/reservas/$($reserva.id)/retiro" $null $t2)
Paso "Administrador registra el retiro" @(200) (Llamar POST "$res/reservas/$($reserva.id)/retiro" $null $ta)

Write-Host "`n--- 6. Atraso, suspensión, multa y regularización ---" -ForegroundColor Cyan
Paso "Administrador activa la multa en dinero (500 por día)" @(200) (Llamar PUT "$mul/configuracion-multa" @{ multaActiva = $true; montoDiario = 500 } $ta)
Paso "Lector 1 pide el libro otra vez" @(201) (Llamar POST "$pre/prestamos" @{ libroId = $libroId } $t1)
# Se simula que el préstamo venció hace 3 días.
sqlcmd -S $Servidor -E -C -d PrestamosDB -Q "UPDATE Prestamos SET FechaVencimiento = DATEADD(day, -3, CAST(GETDATE() AS date)) WHERE UsuarioId = $($l1.Datos.usuarioId) AND Estado = 'Activo'" | Out-Null
Paso "Con un préstamo vencido no puede pedir otro (suspendido)" @(409) (Llamar POST "$pre/prestamos" @{ libroId = $libroId } $t1)

$mis2 = Llamar GET "$pre/prestamos/mis" $null $t1
$prestamo2 = @($mis2.Datos) | Where-Object { $_.estado -eq "Activo" } | Select-Object -First 1
Verificar "El préstamo figura vencido con 3 días de atraso" (($prestamo2.vencido -eq $true) -and ($prestamo2.diasDeAtraso -eq 3)) "(vencido: $($prestamo2.vencido), días: $($prestamo2.diasDeAtraso))"
Paso "Administrador registra la devolución con atraso" @(200) (Llamar POST "$pre/prestamos/$($prestamo2.id)/devolucion" $null $ta)
Start-Sleep -Seconds 1

$multa = @((Llamar GET "$mul/multas/mis" $null $t1).Datos) | Select-Object -First 1
Verificar "Se registró una multa pendiente de 1500 (3 días x 500)" (($multa.estado -eq "Pendiente") -and ([decimal]$multa.monto -eq 1500)) "(multa: $($multa.estado) $($multa.monto))"
$avisos1 = Llamar GET "$not/avisos/mios" $null $t1
Verificar "El lector 1 recibió el aviso MultaRegistrada (Multas -> Notificaciones)" ($null -ne (@($avisos1.Datos) | Where-Object { $_.tipo -eq "MultaRegistrada" } | Select-Object -First 1))
Paso "Con la multa pendiente no puede pedir préstamos" @(409) (Llamar POST "$pre/prestamos" @{ libroId = $libroId } $t1)
Paso "Administrador registra el pago de la multa" @(200) (Llamar POST "$mul/multas/$($multa.id)/pago" $null $ta)
Paso "Con la multa pagada vuelve a poder pedir préstamos" @(201) (Llamar POST "$pre/prestamos" @{ libroId = $libroId } $t1)

Write-Host ""
if ($script:fallas -eq 0) { Write-Host "Resultado: todos los pasos pasaron." -ForegroundColor Green }
else { Write-Host "Resultado: $($script:fallas) paso(s) con falla." -ForegroundColor Red }
