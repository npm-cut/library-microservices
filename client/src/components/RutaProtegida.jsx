import { Navigate, Outlet } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext.jsx'

// Sin sesión lleva al login; con un rol distinto al exigido vuelve al inicio.
export default function RutaProtegida({ rol }) {
  const { sesion } = useAuth()
  if (!sesion) return <Navigate to="/login" replace />
  if (rol && sesion.rol !== rol) return <Navigate to="/" replace />
  return <Outlet />
}