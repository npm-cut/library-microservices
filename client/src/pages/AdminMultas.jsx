import { useCallback, useEffect, useState } from 'react'
import { multas, mensajeDeError } from '../api/http.js'
import { listaDe, fecha, dinero } from '../api/util.js'
import Alerta from '../components/Alerta.jsx'

export default function AdminMultas() {
  const [filas, setFilas] = useState([])
  const [cargando, setCargando] = useState(true)
  const [error, setError] = useState('')
  const [mensaje, setMensaje] = useState('')
  const [ocupado, setOcupado] = useState(null)
  const [anulando, setAnulando] = useState(null)
  const [motivo, setMotivo] = useState('')
  const [config, setConfig] = useState({ multaActiva: false, montoDiario: 0 })

  const cargar = useCallback(async () => {
    try {
      const [lista, conf] = await Promise.all([
        multas.get('/multas', { params: { pageSize: 100 } }),
        multas.get('/configuracion-multa'),
      ])
      setFilas(listaDe(lista.data))
      setConfig(conf.data)
    } catch (e) {
      setError(mensajeDeError(e))
    } finally {
      setCargando(false)
    }
  }, [])

  useEffect(() => {
    cargar()
  }, [cargar])

  async function ejecutar(id, accion, textoOk) {
    setError('')
    setMensaje('')
    setOcupado(id)
    try {
      await accion()
      setMensaje(textoOk)
      setAnulando(null)
      setMotivo('')
      await cargar()
    } catch (e) {
      setError(mensajeDeError(e))
    } finally {
      setOcupado(null)
    }
  }

  const guardarConfig = (e) => {
    e.preventDefault()
    ejecutar('config', () => multas.put('/configuracion-multa', { multaActiva: config.multaActiva, montoDiario: Number(config.montoDiario) }), 'Configuración guardada.')
  }

  return (
    <section>
      <h2>Multas (administración)</h2>
      <Alerta>{error}</Alerta>
      <Alerta tipo="ok">{mensaje}</Alerta>

      <form className="tarjeta configuracion" onSubmit={guardarConfig}>
        <strong>Multa en dinero</strong>
        <label className="fila-check">
          <input
            type="checkbox"
            checked={config.multaActiva}
            onChange={(e) => setConfig({ ...config, multaActiva: e.target.checked })}
          />
          Activada
        </label>
        <label>
          Monto por día de atraso
          <input
            type="number"
            min="0"
            value={config.montoDiario}
            onChange={(e) => setConfig({ ...config, montoDiario: e.target.value })}
          />
        </label>
        <button type="submit" disabled={ocupado === 'config'}>
          Guardar
        </button>
      </form>

      {cargando && <p className="suave">Cargando multas...</p>}
      {!cargando && filas.length === 0 && <p className="suave">No hay multas registradas.</p>}
      {filas.length > 0 && (
        <table className="tabla">
          <thead>
            <tr>
              <th>Fecha</th>
              <th>Usuario</th>
              <th>Préstamo</th>
              <th>Días</th>
              <th>Monto</th>
              <th>Estado</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {filas.map((m) => (
              <tr key={m.id} className={m.estado === 'Pendiente' ? 'fila-alerta' : ''}>
                <td>{fecha(m.fechaCreacion)}</td>
                <td>{m.usuarioId}</td>
                <td>#{m.prestamoId}</td>
                <td>{m.diasAtraso}</td>
                <td>{dinero(m.monto)}</td>
                <td>
                  {m.estado}
                  {m.motivoAnulacion ? ` (${m.motivoAnulacion})` : ''}
                </td>
                <td>
                  {m.estado === 'Pendiente' && anulando !== m.id && (
                    <div className="acciones">
                      <button disabled={ocupado === m.id} onClick={() => ejecutar(m.id, () => multas.post(`/multas/${m.id}/pago`), 'Pago registrado.')}>
                        Registrar pago
                      </button>
                      <button className="secundario" onClick={() => setAnulando(m.id)}>
                        Anular
                      </button>
                    </div>
                  )}
                  {anulando === m.id && (
                    <div className="acciones">
                      <input placeholder="Motivo (mín. 5 letras)" value={motivo} onChange={(e) => setMotivo(e.target.value)} />
                      <button disabled={ocupado === m.id} onClick={() => ejecutar(m.id, () => multas.post(`/multas/${m.id}/anulacion`, { motivo }), 'Multa anulada.')}>
                        Confirmar
                      </button>
                      <button className="secundario" onClick={() => setAnulando(null)}>
                        Cancelar
                      </button>
                    </div>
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