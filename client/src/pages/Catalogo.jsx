import { useEffect, useState } from 'react'
import { catalogo, prestamos, reservas, mensajeDeError } from '../api/http.js'
import { useAuth } from '../auth/AuthContext.jsx'
import Alerta from '../components/Alerta.jsx'

const listaDe = (d) => (Array.isArray(d) ? d : d?.items ?? d?.datos ?? d?.data ?? [])
const texto = (v) => (v && typeof v === 'object' ? v.nombre ?? '' : v ?? '')
const disponibles = (l) => l.ejemplaresDisponibles ?? l.disponibles ?? l.stock ?? l.ejemplares ?? 0

export default function Catalogo() {
  const { esAdmin } = useAuth()
  const [libros, setLibros] = useState([])
  const [filtro, setFiltro] = useState('')
  const [cargando, setCargando] = useState(true)
  const [error, setError] = useState('')
  const [mensaje, setMensaje] = useState('')
  const [ocupado, setOcupado] = useState(null)

  useEffect(() => {
    catalogo
      .get('/libros', { params: { pageSize: 100 } })
      .then(({ data }) => setLibros(listaDe(data)))
      .catch((e) => setError(mensajeDeError(e)))
      .finally(() => setCargando(false))
  }, [])

  async function accion(cliente, ruta, libro, textoOk) {
    setError('')
    setMensaje('')
    setOcupado(libro.id)
    try {
      await cliente.post(ruta, { libroId: libro.id })
      setMensaje(`${textoOk}: ${libro.titulo}`)
    } catch (e) {
      setError(mensajeDeError(e))
    } finally {
      setOcupado(null)
    }
  }

  const visibles = libros.filter((l) =>
    `${l.titulo} ${texto(l.autor)} ${texto(l.autorNombre)}`.toLowerCase().includes(filtro.toLowerCase()),
  )

  return (
    <section>
      <h2>Catálogo</h2>
      <Alerta>{error}</Alerta>
      <Alerta tipo="ok">{mensaje}</Alerta>
      <input
        className="buscador"
        placeholder="Buscar por título o autor"
        value={filtro}
        onChange={(e) => setFiltro(e.target.value)}
      />
      {cargando && <p className="suave">Cargando libros...</p>}
      {!cargando && visibles.length === 0 && <p className="suave">No hay libros para mostrar.</p>}
      <div className="rejilla">
        {visibles.map((l) => {
          const hay = disponibles(l) > 0
          return (
            <article className="tarjeta" key={l.id}>
              <h3>{l.titulo}</h3>
              <p className="suave">{texto(l.autor) || texto(l.autorNombre)}</p>
              <p>{hay ? `Disponibles: ${disponibles(l)}` : 'Sin ejemplares disponibles'}</p>
              {!esAdmin && (
                <div className="acciones">
                  {hay ? (
                    <button disabled={ocupado === l.id} onClick={() => accion(prestamos, '/prestamos', l, 'Préstamo registrado')}>
                      Pedir préstamo
                    </button>
                  ) : (
                    <button disabled={ocupado === l.id} onClick={() => accion(reservas, '/reservas', l, 'Reserva creada')}>
                      Reservar
                    </button>
                  )}
                </div>
              )}
            </article>
          )
        })}
      </div>
    </section>
  )
}