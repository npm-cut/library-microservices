import { useCallback, useEffect, useState } from 'react'
import { identidad, mensajeDeError } from '../api/http.js'
import { listaDe } from '../api/util.js'
import { useAuth } from '../auth/AuthContext.jsx'
import Alerta from '../components/Alerta.jsx'

const vacio = { nombre: '', email: '', password: '', rol: 'Lector' }

export default function AdminUsuarios() {
  const { sesion } = useAuth()
  const [usuarios, setUsuarios] = useState([])
  const [form, setForm] = useState(vacio)
  const [cargando, setCargando] = useState(true)
  const [error, setError] = useState('')
  const [mensaje, setMensaje] = useState('')
  const [ocupado, setOcupado] = useState(null)

  const cargar = useCallback(async () => {
    try {
      const { data } = await identidad.get('/usuarios', { params: { pageSize: 100 } })
      setUsuarios(listaDe(data))
    } catch (e) {
      setError(mensajeDeError(e))
    } finally {
      setCargando(false)
    }
  }, [])

  useEffect(() => {
    cargar()
  }, [cargar])

  async function ejecutar(clave, accion, textoOk) {
    setError('')
    setMensaje('')
    setOcupado(clave)
    try {
      await accion()
      setMensaje(textoOk)
      await cargar()
      return true
    } catch (e) {
      setError(mensajeDeError(e))
      return false
    } finally {
      setOcupado(null)
    }
  }

  async function crear(e) {
    e.preventDefault()
    const ok = await ejecutar('crear', () => identidad.post('/usuarios', form), 'Usuario creado.')
    if (ok) setForm(vacio)
  }

  function eliminar(u) {
    if (!window.confirm(`¿Eliminar a ${u.email}?`)) return
    ejecutar(`del-${u.id}`, () => identidad.delete(`/usuarios/${u.id}`), 'Usuario eliminado.')
  }

  const cambiar = (campo) => (e) => setForm({ ...form, [campo]: e.target.value })

  return (
    <section>
      <h2>Usuarios (administración)</h2>
      <Alerta>{error}</Alerta>
      <Alerta tipo="ok">{mensaje}</Alerta>

      <form className="tarjeta formulario" onSubmit={crear}>
        <strong className="ancho-total">Nuevo usuario</strong>
        <label>
          Nombre
          <input value={form.nombre} onChange={cambiar('nombre')} required maxLength={100} />
        </label>
        <label>
          Correo
          <input type="email" value={form.email} onChange={cambiar('email')} required />
        </label>
        <label>
          Contraseña (mín. 6)
          <input type="password" value={form.password} onChange={cambiar('password')} required minLength={6} />
        </label>
        <label>
          Rol
          <select value={form.rol} onChange={cambiar('rol')}>
            <option value="Lector">Lector</option>
            <option value="Administrador">Administrador</option>
          </select>
        </label>
        <button type="submit" disabled={ocupado === 'crear'}>Crear usuario</button>
      </form>

      {cargando && <p className="suave">Cargando usuarios...</p>}
      {!cargando && usuarios.length === 0 && <p className="suave">No hay usuarios.</p>}
      {usuarios.length > 0 && (
        <table className="tabla">
          <thead>
            <tr>
              <th>#</th>
              <th>Nombre</th>
              <th>Correo</th>
              <th>Rol</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {usuarios.map((u) => (
              <tr key={u.id}>
                <td>{u.id}</td>
                <td>{u.nombre}</td>
                <td>{u.email}</td>
                <td>{u.rol}</td>
                <td>
                  {u.id !== sesion.usuarioId && (
                    <button className="secundario" disabled={ocupado === `del-${u.id}`} onClick={() => eliminar(u)}>
                      Eliminar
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