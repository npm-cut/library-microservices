import { catalogo } from './http.js'

// Las listas pueden venir como arreglo o paginadas ({ items: [...] })
export const listaDe = (d) => (Array.isArray(d) ? d : d?.items ?? d?.datos ?? d?.data ?? [])

export const fecha = (v) => (v ? String(v).slice(0, 10) : '—')

export const dinero = (n) =>
  new Intl.NumberFormat('es-CL', { style: 'currency', currency: 'CLP', maximumFractionDigits: 0 }).format(n ?? 0)

// Devuelve { [libroId]: titulo } para mostrar nombres en vez de números
export async function titulosDeLibros() {
  try {
    const { data } = await catalogo.get('/libros', { params: { pageSize: 100 } })
    return Object.fromEntries(listaDe(data).map((l) => [l.id, l.titulo]))
  } catch {
    return {}
  }
}