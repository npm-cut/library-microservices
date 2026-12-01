import { useEffect, useState } from 'react'
import { multas, mensajeDeError } from '../api/http.js'
import { listaDe, fecha, dinero } from '../api/util.js'
import Alerta from '../components/Alerta.jsx'

export default function MisMultas() {
  const [filas, setFilas] = useState([])
  const [cargando, setCargando] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    multas
      .get('/multas/mis')
      .then(({ data }) => setFilas(listaDe(data)))
      .catch((e) => setError(mensajeDeError(e)))
      .finally(() => setCargando(false))
  }, [])

  return (
    <section>
      <h2>Mis multas</h2>
      <Alerta>{error}</Alerta>
      {cargando && <p className="suave">Cargando multas...</p>}
      {!cargando && !error && filas.length === 0 && <p className="suave">No tienes multas.</p>}
      {filas.length > 0 && (
        <table className="tabla">
          <thead>
            <tr>
              <th>Fecha</th>
              <th>Préstamo</th>
              <th>Días de atraso</th>
              <th>Monto</th>
              <th>Estado</th>
            </tr>
          </thead>
          <tbody>
            {filas.map((m) => (
              <tr key={m.id} className={m.estado === 'Pendiente' ? 'fila-alerta' : ''}>
                <td>{fecha(m.fechaCreacion)}</td>
                <td>#{m.prestamoId}</td>
                <td>{m.diasAtraso}</td>
                <td>{dinero(m.monto)}</td>
                <td>
                  {m.estado}
                  {m.motivoAnulacion ? ` (${m.motivoAnulacion})` : ''}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </section>
  )
}