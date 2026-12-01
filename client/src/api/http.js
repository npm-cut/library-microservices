import axios from 'axios'

const CLAVE_SESION = 'biblioteca.sesion'

export function leerSesion() {
  try {
    return JSON.parse(sessionStorage.getItem(CLAVE_SESION))
  } catch {
    return null
  }
}

export function guardarSesion(sesion) {
  try {
    sessionStorage.setItem(CLAVE_SESION, JSON.stringify(sesion))
  } catch {
    /* sin almacenamiento disponible */
  }
}

export function borrarSesion() {
  try {
    sessionStorage.removeItem(CLAVE_SESION)
  } catch {
    /* sin almacenamiento disponible */
  }
}

// AuthContext registra aquí qué hacer cuando una API responde 401 con una sesión iniciada.
let alExpirarSesion = () => {}
export function registrarAlExpirar(funcion) {
  alExpirarSesion = funcion
}

function crearCliente(nombre) {
  const cliente = axios.create({ baseURL: `/svc/${nombre}/api/v1`, timeout: 10000 })

  // Agrega el token a cada petición
  cliente.interceptors.request.use((config) => {
    const sesion = leerSesion()
    if (sesion?.token) config.headers.Authorization = `Bearer ${sesion.token}`
    return config
  })

  // Si una API responde 401 (token vencido o inválido), se cierra la sesión
  cliente.interceptors.response.use(
    (respuesta) => respuesta,
    (error) => {
      const esAuth = error.config?.url?.startsWith('/auth/')
      if (error.response?.status === 401 && !esAuth) alExpirarSesion()
      return Promise.reject(error)
    },
  )
  return cliente
}

export const identidad = crearCliente('identidad')
export const catalogo = crearCliente('catalogo')
export const prestamos = crearCliente('prestamos')
export const reservas = crearCliente('reservas')
export const multas = crearCliente('multas')
export const notificaciones = crearCliente('notificaciones')

// Convierte cualquier error de las APIs en un texto para mostrar al usuario
export function mensajeDeError(error) {
  if (error.code === 'ECONNABORTED') return 'El servidor tardó demasiado en responder. Intenta nuevamente.'
  if (!error.response) return 'No se pudo conectar con el servidor. Intenta nuevamente.'
  const datos = error.response.data
  const errores = datos?.errors ? Object.values(datos.errors).flat().join(' ') : ''
  const texto = errores || datos?.detail || datos?.title || datos?.mensaje
  if (texto) return texto
  if (error.response.status === 403) return 'No tienes permiso para hacer esto.'
  return `Error ${error.response.status}`
}