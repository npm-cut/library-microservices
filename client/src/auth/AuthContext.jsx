import { createContext, useCallback, useContext, useEffect, useState } from 'react'
import { borrarSesion, guardarSesion, identidad, leerSesion, registrarAlExpirar } from '../api/http.js'

const AuthContext = createContext(null)

const CLAIM_ID = 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'
const CLAIM_ROL = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'

// Lee los datos del usuario desde el token (por si el login no los devuelve)
function cuerpoDelToken(token) {
  try {
    const cuerpo = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')
    return JSON.parse(atob(cuerpo))
  } catch {
    return {}
  }
}

// Lee la expiración real del token (claim exp), que no depende de la zona horaria del servidor
function expiracionDelToken(token) {
  try {
    const cuerpo = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')
    const exp = JSON.parse(atob(cuerpo)).exp
    return exp ? exp * 1000 : null
  } catch {
    return null
  }
}

function sesionVigente() {
  const sesion = leerSesion()
  if (!sesion?.token) return null
  const exp = expiracionDelToken(sesion.token)
  if (exp && exp <= Date.now()) {
    borrarSesion()
    return null
  }
  return sesion
}

export function AuthProvider({ children }) {
  const [sesion, setSesion] = useState(sesionVigente)
  const [aviso, setAviso] = useState('')

  const cerrarSesion = useCallback((mensaje = '') => {
    borrarSesion()
    setSesion(null)
    setAviso(mensaje)
  }, [])

  // Cuando cualquier API responde 401, se cierra la sesión y se avisa
  useEffect(() => {
    registrarAlExpirar(() => cerrarSesion('Tu sesión expiró. Inicia sesión nuevamente.'))
  }, [cerrarSesion])

  // Cierra la sesión sola cuando el token vence
  useEffect(() => {
    if (!sesion) return undefined
    const exp = expiracionDelToken(sesion.token)
    if (!exp) return undefined
    const temporizador = setTimeout(
      () => cerrarSesion('Tu sesión expiró. Inicia sesión nuevamente.'),
      Math.max(0, exp - Date.now()),
    )
    return () => clearTimeout(temporizador)
  }, [sesion, cerrarSesion])

  async function iniciarSesion(email, password) {
    const { data } = await identidad.post('/auth/login', { email, password })
    const claims = cuerpoDelToken(data.token)
    const nueva = {
      token: data.token,
      usuarioId: data.usuarioId ?? Number(claims[CLAIM_ID]),
      rol: data.rol ?? claims[CLAIM_ROL] ?? claims.role,
      email,
    }
    guardarSesion(nueva)
    setSesion(nueva)
    setAviso('')
  }

  async function registrar(nombre, email, password) {
    await identidad.post('/auth/register', { nombre, email, password })
    await iniciarSesion(email, password)
  }

  const valor = {
    sesion,
    aviso,
    esAdmin: sesion?.rol === 'Administrador',
    iniciarSesion,
    registrar,
    cerrarSesion,
  }
  return <AuthContext.Provider value={valor}>{children}</AuthContext.Provider>
}

export function useAuth() {
  return useContext(AuthContext)
}