import { useEffect ,  useState } from "react"
import { useNavigate, useParams } from "react-router-dom"
import { ObtenerLectoresPorId } from "../Services/LectorService"

const LectorMainCard = ({lector}) => {
    let correo = lector.correo === "" ? "No hay Correo Registrado" : lector.correo

    return (
        <>
            <h1>{lector.nombre}</h1>
            <h2>Correo: {correo}</h2>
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
        ObtenerLectoresPorId(id)
            .then( response => {
                setLector(response.data)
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
        </>
    )
}

export default LectorMainPage