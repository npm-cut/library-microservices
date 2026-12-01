import { NavLink, Outlet } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext.jsx'

const enlacesLector = [
  { a: '/', texto: 'Catálogo', fin: true },
  { a: '/mis-prestamos', texto: 'Mis préstamos' },
  { a: '/mis-reservas', texto: 'Mis reservas' },
  { a: '/mis-multas', texto: 'Mis multas' },
  { a: '/avisos', texto: 'Avisos' },
]

const enlacesAdmin = [
  { a: '/', texto: 'Catálogo', fin: true },
  { a: '/admin/libros', texto: 'Libros' },
  { a: '/admin/prestamos', texto: 'Préstamos' },
  { a: '/admin/reservas', texto: 'Reservas' },
  { a: '/admin/multas', texto: 'Multas' },
  { a: '/admin/usuarios', texto: 'Usuarios' },
  { a: '/avisos', texto: 'Avisos' },
]

export default function Layout() {
  const { sesion, esAdmin, cerrarSesion } = useAuth()
  const enlaces = esAdmin ? enlacesAdmin : enlacesLector

  return (
    <div className="app">
      <header className="cabecera">
        <strong className="marca">Biblioteca</strong>
        <nav className="menu">
          {enlaces.map((e) => (
            <NavLink key={e.a} to={e.a} end={e.fin}>
              {e.texto}
            </NavLink>
          ))}
        </nav>
        <div className="usuario">
          <span>
            {sesion.email} · {sesion.rol}
          </span>
          <button className="secundario" onClick={() => cerrarSesion()}>
            Cerrar sesión
          </button>
        </div>
      </header>
      <main className="contenido">
        <Outlet />
      </main>
    </div>
  )
}