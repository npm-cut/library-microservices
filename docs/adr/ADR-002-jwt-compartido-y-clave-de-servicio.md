# ADR-002: JWT compartido para los usuarios y clave de servicio para las llamadas internas

Estado: aceptada. Fecha: noviembre de 2026.

## Contexto

Las seis APIs deben saber quién es el usuario y qué rol tiene, sin consultar a Identidad en cada petición. Además, algunos endpoints son solo para otras APIs (por ejemplo, descontar stock o registrar una multa) y no deben quedar abiertos a los usuarios.

## Decisión

- Identidad emite un token JWT firmado con HS256 (emisor `BibliotecaIdentidad`, audiencia `BibliotecaApis`, vigencia de 2 horas) con los datos del usuario y su rol. Las otras cinco APIs lo validan con la misma clave, sin llamar a Identidad.
- Los endpoints de rol se protegen con `[Authorize(Roles = ...)]` (Lector o Administrador).
- Los endpoints `/internal/...` no usan el token del usuario: exigen la cabecera `X-Service-Key`, comparada en tiempo constante con la clave de servicio configurada.
- Ninguna clave va en el código, en `appsettings` ni en Git: se entregan por variables de entorno (`Jwt__Key`, `Services__Key`). Los scripts de arranque local las generan al azar en cada ejecución.

## Alternativas consideradas

- **Consultar a Identidad en cada petición**: valida siempre contra la fuente, pero crea una dependencia de disponibilidad con Identidad en todas las operaciones.
- **Reutilizar el token del usuario en las llamadas internas**: evita una segunda clave, pero obliga a que el usuario tenga permisos para operaciones que solo debe hacer el sistema.
- **Firma asimétrica (RS256)**: solo Identidad tendría la clave privada, pero añade gestión de claves que no se justifica para este proyecto.

## Consecuencias

- Una clave simétrica compartida: quien la conozca puede emitir tokens válidos, por eso solo existe como variable de entorno. Para rotarla hay que reiniciar las seis APIs.
- Un token ya emitido sigue siendo válido hasta que vence, aunque se elimine al usuario. El cliente cierra la sesión sola al vencer el token o al recibir un 401.
- Cada API que llama a otra reenvía el token del usuario cuando necesita sus permisos y usa `X-Service-Key` cuando es una llamada de sistema.