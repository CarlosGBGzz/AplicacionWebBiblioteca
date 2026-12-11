import { useState , useEffect} from 'react'
import {obtenerLibros} from './Services/LibroService'
import {obtenerLectores} from './Services/LectorService'
import { obtenerPrestamos } from './Services/PrestamoService'

function App() {
  const [Libros, setLibros] = useState([])
  const [Lectores, setLectores] = useState([])
  const [Prestamos, setPrestamos] = useState([])

  useEffect(() => {
    obtenerLibros()
      .then( response => {
        setLibros(response.data)
        console.log(response.data)
      })
      .catch(error => {
        console.error(error)
      })

    obtenerLectores()
      .then( response => {
        setLectores(response.data)
        console.log(response.data)
      })
      .catch(error => {
        console.log(error)
      })

    obtenerPrestamos()
      .then(response => {
        setPrestamos(response.data)
        console.log(response.data)
      })
  },[])

  return (
    <div>
      <h1>Biblioteca</h1>

      <h2>Libros</h2>
      {Libros.map( libro => {
        return <p key={libro.id}>{libro.titulo}, {libro.autor}, {libro.anio}, Disponibles = {libro.disponibles}</p>
      })}

      <h2>Lectores</h2>
      {Lectores.map(lector => {
        return <p key={lector.id}>{lector.nombre}, {lector.correo}, {lector.limitePrestamos}, {lector.prestamosActivos}</p>
      })}

      <h2>Prestamos</h2>
      {Prestamos.map(prestamo => {
        return <p key={prestamo.id}>{prestamo.id}, {prestamo.fechaPrestamo} , {prestamo.fechaLimiteDevolucion}</p>
      })}
    </div>
  )
}

export default App
