# Prueba de punta a punta

Recorre el sistema completo con las 6 APIs reales y sus bases de datos: registro e inicio de sesión (Administrador y Lector), carga de un libro, préstamo, falta de stock, reserva, devolución, activación de la reserva, avisos, retiro, atraso, suspensión, multa y pago. Cada paso muestra `OK` o `FALLA`.

## Antes de correrla
1. Crear las 6 bases de datos con `scripts\crear-bases.ps1` (aplica las migraciones; la de Identidad crea los roles `Administrador` y `Lector`).
2. Levantar las 6 APIs en los puertos 5001 a 5006, con las mismas variables `Jwt__Key`, `Jwt__Issuer`, `Jwt__Audience` y `Services__Key` en todas.

## Cómo correrla
```powershell
powershell -ExecutionPolicy Bypass -File tests\e2e\prueba-e2e.ps1 -Servidor "TU_SERVIDOR\SQLEXPRESS"
```

`-Servidor` es la instancia de SQL Server donde están las bases (por defecto `.\SQLEXPRESS`). El script usa sqlcmd con la autenticación de Windows para asignar el rol de administrador al usuario de prueba y para simular un préstamo vencido.

Cada ejecución crea usuarios y un libro nuevos, así que se puede repetir sin limpiar nada.
