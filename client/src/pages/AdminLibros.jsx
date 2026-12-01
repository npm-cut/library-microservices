import { useCallback, useEffect, useState } from 'react'
import { catalogo, mensajeDeError } from '../api/http.js'
import { listaDe } from '../api/util.js'
import Alerta from '../components/Alerta.jsx'

const vacio = { id: null, titulo: '', isbn: '', anioPublicacion: '', stock: 1, autorId: '', categoriaId: '' }

export default function AdminLibros() {
  const [libros, setLibros] = useState([])
  const [autores, setAutores] = useState([])
  const [categorias, setCategorias] = useState([])
  const [form, setForm] = useState(vacio)
  const [nuevoAutor, setNuevoAutor] = useState('')
  const [nuevaCategoria, setNuevaCategoria] = useState('')
  const [cargando, setCargando] = useState(true)
  const [error, setError] = useState('')
  const [mensaje, setMensaje] = useState('')
  const [ocupado, setOcupado] = useState(null)

  const cargar = useCallback(async () => {
    try {
      const [l, a, c] = await Promise.all([
        catalogo.get('/libros', { params: { pageSize: 100 } }),
        catalogo.get('/autores', { params: { pageSize: 100 } }),
        catalogo.get('/categorias', { params: { pageSize: 100 } }),
      ])
      setLibros(listaDe(l.data))
      setAutores(listaDe(a.data))
      setCategorias(listaDe(c.data))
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

  async function guardar(e) {
    e.preventDefault()
    const cuerpo = {
      titulo: form.titulo,
      isbn: form.isbn,
      anioPublicacion: form.anioPublicacion === '' ? null : Number(form.anioPublicacion),
      stock: Number(form.stock),
      autorId: Number(form.autorId),
      categoriaId: Number(form.categoriaId),
    }
    const ok = await ejecutar(
      'guardar',
      () => (form.id ? catalogo.put(`/libros/${form.id}`, cuerpo) : catalogo.post('/libros', cuerpo)),
      form.id ? 'Libro actualizado.' : 'Libro creado.',
    )
    if (ok) setForm(vacio)
  }

  async function agregar(e, ruta, nombre, limpiar, textoOk) {
    e.preventDefault()
    const ok = await ejecutar(ruta, () => catalogo.post(ruta, { nombre }), textoOk)
    if (ok) limpiar('')
  }

  function eliminar(l) {
    if (!window.confirm(`¿Eliminar "${l.titulo}"?`)) return
    ejecutar(`del-${l.id}`, () => catalogo.delete(`/libros/${l.id}`), 'Libro eliminado.')
  }

  const nombreDe = (lista, id) => lista.find((x) => x.id === id)?.nombre ?? `#${id}`
  const cambiar = (campo) => (e) => setForm({ ...form, [campo]: e.target.value })

  return (
    <section>
      <h2>Libros (administración)</h2>
      <Alerta>{error}</Alerta>
      <Alerta tipo="ok">{mensaje}</Alerta>

      <div className="rejilla">
        <form className="tarjeta" onSubmit={(e) => agregar(e, '/autores', nuevoAutor, setNuevoAutor, 'Autor creado.')}>
          <label>
            Nuevo autor
            <input value={nuevoAutor} onChange={(e) => setNuevoAutor(e.target.value)} required />
          </label>
          <button type="submit" disabled={ocupado === '/autores'}>Agregar autor</button>
        </form>
        <form className="tarjeta" onSubmit={(e) => agregar(e, '/categorias', nuevaCategoria, setNuevaCategoria, 'Categoría creada.')}>
          <label>
            Nueva categoría
            <input value={nuevaCategoria} onChange={(e) => setNuevaCategoria(e.target.value)} required />
          </label>
          <button type="submit" disabled={ocupado === '/categorias'}>Agregar categoría</button>
        </form>
      </div>

      <form className="tarjeta formulario" onSubmit={guardar}>
        <strong className="ancho-total">{form.id ? `Editar libro #${form.id}` : 'Nuevo libro'}</strong>
        <label>
          Título
          <input value={form.titulo} onChange={cambiar('titulo')} required maxLength={200} />
        </label>
        <label>
          ISBN
          <input value={form.isbn} onChange={cambiar('isbn')} required maxLength={20} />
        </label>
        <label>
          Año de publicación
          <input type="number" min="1000" max="2100" value={form.anioPublicacion} onChange={cambiar('anioPublicacion')} />
        </label>
        <label>
          Stock
          <input type="number" min="0" value={form.stock} onChange={cambiar('stock')} required />
        </label>
        <label>
          Autor
          <select value={form.autorId} onChange={cambiar('autorId')} required>
            <option value="">Selecciona...</option>
            {autores.map((a) => (
              <option key={a.id} value={a.id}>{a.nombre}</option>
            ))}
          </select>
        </label>
        <label>
          Categoría
          <select value={form.categoriaId} onChange={cambiar('categoriaId')} required>
            <option value="">Selecciona...</option>
            {categorias.map((c) => (
              <option key={c.id} value={c.id}>{c.nombre}</option>
            ))}
          </select>
        </label>
        <div className="acciones">
          <button type="submit" disabled={ocupado === 'guardar'}>{form.id ? 'Guardar cambios' : 'Crear libro'}</button>
          {form.id && (
            <button type="button" className="secundario" onClick={() => setForm(vacio)}>Cancelar</button>
          )}
        </div>
      </form>

      {cargando && <p className="suave">Cargando libros...</p>}
      {!cargando && libros.length === 0 && <p className="suave">No hay libros registrados.</p>}
      {libros.length > 0 && (
        <table className="tabla">
          <thead>
            <tr>
              <th>Título</th>
              <th>ISBN</th>
              <th>Autor</th>
              <th>Categoría</th>
              <th>Stock</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {libros.map((l) => (
              <tr key={l.id}>
                <td>{l.titulo}</td>
                <td>{l.isbn}</td>
                <td>{nombreDe(autores, l.autorId)}</td>
                <td>{nombreDe(categorias, l.categoriaId)}</td>
                <td>{l.stock}</td>
                <td>
                  <div className="acciones">
                    <button
                      className="secundario"
                      onClick={() =>
                        setForm({
                          id: l.id,
                          titulo: l.titulo,
                          isbn: l.isbn,
                          anioPublicacion: l.anioPublicacion ?? '',
                          stock: l.stock,
                          autorId: l.autorId,
                          categoriaId: l.categoriaId,
                        })
                      }
                    >
                      Editar
                    </button>
                    <button className="secundario" disabled={ocupado === `del-${l.id}`} onClick={() => eliminar(l)}>
                      Eliminar
                    </button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </section>
  )
}