import { useState } from 'react'
import { Navigate, useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext.jsx'
import { mensajeDeError } from '../api/http.js'
import Alerta from '../components/Alerta.jsx'

export default function Login() {
  const { sesion, aviso, iniciarSesion, registrar } = useAuth()
  const navigate = useNavigate()
  const [modo, setModo] = useState('ingresar')
  const [nombre, setNombre] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [cargando, setCargando] = useState(false)

  if (sesion) return <Navigate to="/" replace />

  async function enviar(e) {
    e.preventDefault()
    setError('')
    setCargando(true)
    try {
      if (modo === 'ingresar') await iniciarSesion(email, password)
      else await registrar(nombre, email, password)
      navigate('/')
    } catch (err) {
      setError(mensajeDeError(err))
    } finally {
      setCargando(false)
    }
  }

  return (
    <div className="login">
      <form className="tarjeta" onSubmit={enviar}>
        <h1>Biblioteca</h1>
        <h2>{modo === 'ingresar' ? 'Iniciar sesión' : 'Crear cuenta'}</h2>
        <Alerta tipo="aviso">{aviso}</Alerta>
        <Alerta>{error}</Alerta>

        {modo === 'registrar' && (
          <label>
            Nombre
            <input value={nombre} onChange={(e) => setNombre(e.target.value)} required />
          </label>
        )}
        <label>
          Correo
          <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} required />
        </label>
        <label>
          Contraseña
          <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} required />
        </label>

        <button type="submit" disabled={cargando}>
          {cargando ? 'Enviando...' : modo === 'ingresar' ? 'Ingresar' : 'Registrarme'}
        </button>
        <button
          type="button"
          className="secundario"
          onClick={() => {
            setError('')
            setModo(modo === 'ingresar' ? 'registrar' : 'ingresar')
          }}
        >
          {modo === 'ingresar' ? 'No tengo cuenta' : 'Ya tengo cuenta'}
        </button>
      </form>
    </div>
  )
}