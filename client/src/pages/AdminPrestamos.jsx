import { useCallback, useEffect, useState } from 'react'
import { prestamos, mensajeDeError } from '../api/http.js'
import { listaDe, fecha, titulosDeLibros } from '../api/util.js'
import Alerta from '../components/Alerta.jsx'

export default function AdminPrestamos() {
  const [filas, setFilas] = useState([])
  const [titulos, setTitulos] = useState({})
  const [cargando, setCargando] = useState(true)
  const [error, setError] = useState('')
  const [mensaje, setMensaje] = useState('')
  const [ocupado, setOcupado] = useState(null)

  const cargar = useCallback(async () => {
    try {
      const [{ data }, t] = await Promise.all([
        prestamos.get('/prestamos', { params: { pageSize: 100 } }),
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

  async function devolver(p) {
    setError('')
    setMensaje('')
    setOcupado(p.id)
    try {
      const { data } = await prestamos.post(`/prestamos/${p.id}/devolucion`)
      const partes = ['Devolución registrada.']
      if (data.diasDeAtraso > 0) partes.push(`Atraso: ${data.diasDeAtraso} días.`)
      if (data.multaGenerada) partes.push('Se generó una multa.')
      if (data.reservaActivada) partes.push('Se activó la reserva del siguiente lector.')
      if (data.advertencias?.length) partes.push(`Avisos: ${data.advertencias.join(' ')}`)
      setMensaje(partes.join(' '))
      await cargar()
    } catch (e) {
      setError(mensajeDeError(e))
    } finally {
      setOcupado(null)
    }
  }

  return (
    <section>
      <h2>Préstamos (administración)</h2>
      <Alerta>{error}</Alerta>
      <Alerta tipo="ok">{mensaje}</Alerta>
      {cargando && <p className="suave">Cargando préstamos...</p>}
      {!cargando && filas.length === 0 && <p className="suave">No hay préstamos registrados.</p>}
      {filas.length > 0 && (
        <table className="tabla">
          <thead>
            <tr>
              <th>#</th>
              <th>Usuario</th>
              <th>Libro</th>
              <th>Vence</th>
              <th>Estado</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {filas.map((p) => (
              <tr key={p.id} className={p.vencido ? 'fila-alerta' : ''}>
                <td>{p.id}</td>
                <td>{p.usuarioId}</td>
                <td>{titulos[p.libroId] ?? `Libro ${p.libroId}`}</td>
                <td>{fecha(p.fechaVencimiento)}</td>
                <td>{p.vencido ? `Vencido (${p.diasDeAtraso} días)` : p.estado}</td>
                <td>
                  {!p.fechaDevolucion && (
                    <button disabled={ocupado === p.id} onClick={() => devolver(p)}>
                      Registrar devolución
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