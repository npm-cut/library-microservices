import { useCallback, useEffect, useState } from 'react'
import { notificaciones, mensajeDeError } from '../api/http.js'
import { listaDe } from '../api/util.js'
import Alerta from '../components/Alerta.jsx'

const nombres = {
  PorVencer: 'Préstamo por vencer',
  MultaRegistrada: 'Multa registrada',
  ReservaDisponible: 'Reserva disponible',
}

const fechaHora = (v) => (v ? String(v).replace('T', ' ').slice(0, 16) : '')

export default function Avisos() {
  const [filas, setFilas] = useState([])
  const [cargando, setCargando] = useState(true)
  const [error, setError] = useState('')
  const [ocupado, setOcupado] = useState(null)

  const cargar = useCallback(async () => {
    try {
      const { data } = await notificaciones.get('/avisos/mios', { params: { pageSize: 50 } })
      setFilas(listaDe(data))
    } catch (e) {
      setError(mensajeDeError(e))
    } finally {
      setCargando(false)
    }
  }, [])

  useEffect(() => {
    cargar()
  }, [cargar])

  async function ejecutar(id, accion) {
    setError('')
    setOcupado(id)
    try {
      await accion()
      await cargar()
    } catch (e) {
      setError(mensajeDeError(e))
    } finally {
      setOcupado(null)
    }
  }

  const noLeidos = filas.filter((a) => !a.leido).length

  return (
    <section>
      <h2>Avisos {noLeidos > 0 && <span className="insignia">{noLeidos} sin leer</span>}</h2>
      <Alerta>{error}</Alerta>
      {cargando && <p className="suave">Cargando avisos...</p>}
      {!cargando && !error && filas.length === 0 && <p className="suave">No tienes avisos.</p>}
      <div className="lista">
        {filas.map((a) => (
          <article key={a.id} className={`tarjeta aviso ${a.leido ? '' : 'aviso-nuevo'}`}>
            <div>
              <strong>{nombres[a.tipo] ?? a.tipo}</strong>
              <p>{a.mensaje}</p>
              <p className="suave">{fechaHora(a.fechaCreacion)}</p>
            </div>
            <div className="acciones">
              {!a.leido && (
                <button disabled={ocupado === a.id} onClick={() => ejecutar(a.id, () => notificaciones.patch(`/avisos/${a.id}/leido`))}>
                  Marcar como leído
                </button>
              )}
              <button className="secundario" disabled={ocupado === a.id} onClick={() => ejecutar(a.id, () => notificaciones.delete(`/avisos/${a.id}`))}>
                Eliminar
              </button>
            </div>
          </article>
        ))}
      </div>
    </section>
  )
}