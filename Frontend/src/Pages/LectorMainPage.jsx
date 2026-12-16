import { useEffect ,  useState } from "react"
import { useNavigate, useParams } from "react-router-dom"
import { obtenerLectorPorIdConPrestamos } from "../Services/LectorService"

const LectorMainCard = ({lector}) => {
    return (
        <>
            <h1>{lector.nombre}</h1>
            <h2>Correo: {lector.correo}</h2>
            <p>Limite de prestamos: {lector.limitePrestamos}</p>
            <p>PrestamosActivos: {lector.prestamosActivos}</p>
        </>
    )
}

const LectorMainPage = () => {
    const [lector , setLector] = useState(null)
    const { id } = useParams()
    const navigate = useNavigate()
    
    useEffect(() => {
        if (!id) return

        obtenerLectorPorIdConPrestamos(id)
            .then(response => {
                setLector(response.data)
                console.log(response.data)
            })
            .catch(error => {
                console.error(error)
                alert("Lector no encontrado")
                navigate('/')
            })
    },[id , navigate])

    if (lector === null) {
        return <p>Cargando Lector . . .</p>
    }
    return (
        <>
            <div className={`LectorMainPage ${lector.activo ? "LectorActivo" : "LectorInactivo"}`} >
                <LectorMainCard lector={lector}/>
            </div>
            <div className={`PrestamosLectorMainPage`}>
                <h3><Prestamos></Prestamos></h3>
                {lector.prestamos.map(prestamo => (
                    <div key={prestamo.id}>
                        <p>{prestamo.id}</p>
                    </div>
                ))}
            </div>
        </>
    )
}

export default LectorMainPage