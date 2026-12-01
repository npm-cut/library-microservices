# ADR-003: Cliente React con proxy de desarrollo y sesión en sessionStorage

Estado: aceptada. Fecha: noviembre de 2026.

## Contexto

El cliente web debe hablar con seis APIs que corren en seis puertos distintos, mostrar estados de carga y errores, y manejar la sesión expirada. Si el navegador llamara directamente a cada puerto, cada API tendría que habilitar CORS.

## Decisión

- El cliente llama siempre a su propio origen (`/svc/<api>/api/v1/...`) y el servidor de desarrollo de Vite redirige cada prefijo al puerto de la API correspondiente. Así no hay que tocar CORS en las APIs.
- Un cliente Axios por API, con un interceptor que agrega `Authorization: Bearer <token>` y otro que, ante un 401 fuera del login, cierra la sesión y muestra "Tu sesión expiró".
- La sesión (token, rol y usuario) se guarda en `sessionStorage`. La expiración se calcula con el claim `exp` del token, no con la hora del servidor, y un temporizador cierra la sesión al vencer.
- El rol se lee de la respuesta del login o, si no viene, del propio token. Las rutas se protegen por rol en el cliente (Lector y Administrador); la autorización real sigue siendo la de las APIs.
- Los errores de las APIs (400, 403, 409, 503, timeouts y falta de conexión) se convierten en un mensaje legible en una sola función.

## Alternativas consideradas

- **Habilitar CORS en las seis APIs**: funciona, pero obliga a modificar las seis APIs y a mantener la lista de orígenes permitidos.
- **Guardar el token en localStorage**: la sesión sobrevive al cerrar el navegador, pero el token queda disponible más tiempo ante un posible XSS.
- **Cookies HttpOnly**: más seguras frente a XSS, pero requieren que Identidad gestione cookies y CSRF.

## Consecuencias

- Para producción se necesita un servidor web o proxy inverso que reproduzca el mismo mapa `/svc/<api>`.
- Cerrar la pestaña cierra la sesión, lo que es aceptable para este sistema.
- La protección de rutas en el cliente es solo de experiencia de uso: un usuario sin permiso que llame a la API igual recibe 403.