import { useCallback, useEffect, useState } from 'react'
import { reservas, mensajeDeError } from '../api/http.js'
import { listaDe, fecha, titulosDeLibros } from '../api/util.js'
import Alerta from '../components/Alerta.jsx'

export default function AdminReservas() {
  const [filas, setFilas] = useState([])
  const [titulos, setTitulos] = useState({})
  const [cargando, setCargando] = useState(true)
  const [error, setError] = useState('')
  const [mensaje, setMensaje] = useState('')
  const [ocupado, setOcupado] = useState(null)

  const cargar = useCallback(async () => {
    try {
      const [{ data }, t] = await Promise.all([
        reservas.get('/reservas', { params: { pageSize: 100 } }),
        titulosDeLibros(),
      ])
      setFilas(listaDe(data))
      setTitulos(t)
    } catch (e) {
      setError(mensajeDeError(e))
    } finally {
      setCargando(false)
    }
  }, [])

  useEffect(() => {
    cargar()
  }, [cargar])

  async function retirar(r) {
    setError('')
    setMensaje('')
    setOcupado(r.id)
    try {
      await reservas.post(`/reservas/${r.id}/retiro`)
      setMensaje('Retiro registrado.')
      await cargar()
    } catch (e) {
      setError(mensajeDeError(e))
    } finally {
      setOcupado(null)
    }
  }

  return (
    <section>
      <h2>Reservas (administración)</h2>
      <Alerta>{error}</Alerta>
      <Alerta tipo="ok">{mensaje}</Alerta>
      {cargando && <p className="suave">Cargando reservas...</p>}
      {!cargando && filas.length === 0 && <p className="suave">No hay reservas registradas.</p>}
      {filas.length > 0 && (
        <table className="tabla">
          <thead>
            <tr>
              <th>#</th>
              <th>Usuario</th>
              <th>Libro</th>
              <th>Reservada</th>
              <th>Retirar hasta</th>
              <th>Estado</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {filas.map((r) => (
              <tr key={r.id} className={r.estado === 'Disponible' ? 'fila-alerta' : ''}>
                <td>{r.id}</td>
                <td>{r.usuarioId}</td>
                <td>{titulos[r.libroId] ?? `Libro ${r.libroId}`}</td>
                <td>{fecha(r.fechaReserva)}</td>
                <td>{fecha(r.fechaExpiracion)}</td>
                <td>{r.estado}</td>
                <td>
                  {r.estado === 'Disponible' && (
                    <button disabled={ocupado === r.id} onClick={() => retirar(r)}>
                      Registrar retiro
                    </button>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </section>
  )
}