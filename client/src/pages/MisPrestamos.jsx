import { useEffect, useState } from 'react'
import { prestamos, mensajeDeError } from '../api/http.js'
import { listaDe, fecha, titulosDeLibros } from '../api/util.js'
import Alerta from '../components/Alerta.jsx'

export default function MisPrestamos() {
  const [filas, setFilas] = useState([])
  const [titulos, setTitulos] = useState({})
  const [cargando, setCargando] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    Promise.all([prestamos.get('/prestamos/mis'), titulosDeLibros()])
      .then(([{ data }, t]) => {
        setFilas(listaDe(data))
        setTitulos(t)
      })
      .catch((e) => setError(mensajeDeError(e)))
      .finally(() => setCargando(false))
  }, [])

  return (
    <section>
      <h2>Mis préstamos</h2>
      <Alerta>{error}</Alerta>
      {cargando && <p className="suave">Cargando préstamos...</p>}
      {!cargando && !error && filas.length === 0 && <p className="suave">Aún no tienes préstamos.</p>}
      {filas.length > 0 && (
        <table className="tabla">
          <thead>
            <tr>
              <th>Libro</th>
              <th>Prestado</th>
              <th>Vence</th>
              <th>Devuelto</th>
              <th>Estado</th>
            </tr>
          </thead>
          <tbody>
            {filas.map((p) => (
              <tr key={p.id} className={p.vencido ? 'fila-alerta' : ''}>
                <td>{titulos[p.libroId] ?? `Libro ${p.libroId}`}</td>
                <td>{fecha(p.fechaPrestamo)}</td>
                <td>{fecha(p.fechaVencimiento)}</td>
                <td>{fecha(p.fechaDevolucion)}</td>
                <td>{p.vencido ? `Vencido (${p.diasDeAtraso} días de atraso)` : p.estado}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </section>
  )
}