import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// Cada API se alcanza como /svc/<nombre>/... y Vite la redirige a su puerto,
// así el navegador solo habla con el puerto 5173 y no hace falta CORS en las APIs.
const apis = {
  identidad: 5001,
  catalogo: 5002,
  prestamos: 5003,
  reservas: 5004,
  multas: 5005,
  notificaciones: 5006,
}

const proxy = Object.fromEntries(
  Object.entries(apis).map(([nombre, puerto]) => [
    `/svc/${nombre}`,
    {
      target: `http://localhost:${puerto}`,
      changeOrigin: true,
      rewrite: (ruta) => ruta.replace(`/svc/${nombre}`, ''),
    },
  ]),
)

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: { proxy },
})