import { Navigate, Route, Routes } from 'react-router-dom'
import Layout from './components/Layout.jsx'
import RutaProtegida from './components/RutaProtegida.jsx'
import Login from './pages/Login.jsx'
import Catalogo from './pages/Catalogo.jsx'
import Avisos from './pages/Avisos.jsx'
import MisPrestamos from './pages/MisPrestamos.jsx'
import MisReservas from './pages/MisReservas.jsx'
import MisMultas from './pages/MisMultas.jsx'
import AdminLibros from './pages/AdminLibros.jsx'
import AdminPrestamos from './pages/AdminPrestamos.jsx'
import AdminReservas from './pages/AdminReservas.jsx'
import AdminMultas from './pages/AdminMultas.jsx'
import AdminUsuarios from './pages/AdminUsuarios.jsx'

export default function App() {
  return (
    <Routes>
      <Route path="/login" element={<Login />} />

      <Route element={<RutaProtegida />}>
        <Route element={<Layout />}>
          <Route index element={<Catalogo />} />
          <Route path="avisos" element={<Avisos />} />

          <Route element={<RutaProtegida rol="Lector" />}>
            <Route path="mis-prestamos" element={<MisPrestamos />} />
            <Route path="mis-reservas" element={<MisReservas />} />
            <Route path="mis-multas" element={<MisMultas />} />
          </Route>

          <Route element={<RutaProtegida rol="Administrador" />}>
            <Route path="admin/libros" element={<AdminLibros />} />
            <Route path="admin/prestamos" element={<AdminPrestamos />} />
            <Route path="admin/reservas" element={<AdminReservas />} />
            <Route path="admin/multas" element={<AdminMultas />} />
            <Route path="admin/usuarios" element={<AdminUsuarios />} />
          </Route>
        </Route>
      </Route>

      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  )
}