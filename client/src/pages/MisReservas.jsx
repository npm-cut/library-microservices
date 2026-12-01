import { useCallback, useEffect, useState } from 'react'
import { reservas, mensajeDeError } from '../api/http.js'
import { listaDe, fecha, titulosDeLibros } from '../api/util.js'
import Alerta from '../components/Alerta.jsx'

const descripcion = {
  Pendiente: 'En espera de un ejemplar',
  Disponible: 'Lista para retirar',
  Retirada: 'Retirada',
  Cancelada: 'Cancelada',
  Expirada: 'Expirada',
}

export default function MisReservas() {
  const [filas, setFilas] = useState([])
  const [titulos, setTitulos] = useState({})
  const [cargando, setCargando] = useState(true)
  const [error, setError] = useState('')
  const [mensaje, setMensaje] = useState('')
  const [ocupado, setOcupado] = useState(null)

  const cargar = useCallback(async () => {
    try {
      const [{ data }, t] = await Promise.all([reservas.get('/reservas/mis'), titulosDeLibros()])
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

  async function cancelar(r) {
    setError('')
    setMensaje('')
    setOcupado(r.id)
    try {
      await reservas.delete(`/reservas/${r.id}`)
      setMensaje('Reserva cancelada.')
      await cargar()
    } catch (e) {
      setError(mensajeDeError(e))
    } finally {
      setOcupado(null)
    }
  }

  return (
    <section>
      <h2>Mis reservas</h2>
      <Alerta>{error}</Alerta>
      <Alerta tipo="ok">{mensaje}</Alerta>
      {cargando && <p className="suave">Cargando reservas...</p>}
      {!cargando && !error && filas.length === 0 && <p className="suave">No tienes reservas.</p>}
      {filas.length > 0 && (
        <table className="tabla">
          <thead>
            <tr>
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
                <td>{titulos[r.libroId] ?? `Libro ${r.libroId}`}</td>
                <td>{fecha(r.fechaReserva)}</td>
                <td>{fecha(r.fechaExpiracion)}</td>
                <td>{descripcion[r.estado] ?? r.estado}</td>
                <td>
                  {(r.estado === 'Pendiente' || r.estado === 'Disponible') && (
                    <button className="secundario" disabled={ocupado === r.id} onClick={() => cancelar(r)}>
                      Cancelar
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