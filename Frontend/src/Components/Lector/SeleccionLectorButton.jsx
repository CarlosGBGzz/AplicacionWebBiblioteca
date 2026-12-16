import { useNavigate } from "react-router-dom"

const SeleccionLectorButton = ({Lector}) => {
    const navigate = useNavigate()
    const NavegarALector= (id) => {
        console.log(id)
        navigate(`/lectores/${Lector.id}`)
    }


    return (
        <div className="BotonSeleccionLector">
            <p>{Lector.nombre} <button onClick={() => NavegarALector(Lector.id)}>Seleccionar</button></p>
        </div>
    )
}

export default SeleccionLectorButton