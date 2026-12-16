import { useEffect } from "react";
import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { agregarLector, obtenerLectores } from "../Services/LectorService";
import FormNuevoLector from "../Components/FormNuevoLector";

const Button = ({lector, navigate}) => {

    const NavegarALector= (id) => {
        console.log(id)
        navigate(`/lectores/${lector.id}`)
    }


    return (
        <div className="BotonSeleccionLector">
            <p>{lector.nombre} <button onClick={() => NavegarALector(lector.id)}>Seleccionar</button></p>
        </div>
    )
}

const Inicio = () => {
    const [lectores, setLectores] = useState([])
    const navigate = useNavigate()

    useEffect(() => {
        obtenerLectores()
            .then(response => {
                console.log(response.data)
                setLectores(response.data)
            })
            .catch(error => {
                console.log(error)
            })
    },[])

    const ActualizarLectores = () => {
        obtenerLectores()
            .then(response => {
                setLectores(response.data);
            })
            .catch(error => {
                console.log(error);
            });
    };

    return(
        <div>
            <h1>Bienvenido a la biblioteca</h1>
            <h2>Seleccione un usuario</h2>
            {lectores.map(lector => {
                return <Button key={lector.id} lector={lector} navigate={navigate}/>
            })}
            <h2>Agregar un usuario</h2>
            <FormNuevoLector ActualizarLectores={ActualizarLectores} />
        </div>
    )
}

export default Inicio