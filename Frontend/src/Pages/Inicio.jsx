import { useEffect } from "react";
import { useState } from "react";
import { ObtenerLectores } from "../Services/LectorService";
import FormNuevoLector from "../Components/Lector/FormNuevoLector";
import ListarLectores from "../Components/Lector/ListarLectores";

const Inicio = () => {
    const [lectores, setLectores] = useState([])

    useEffect(() => {
        ObtenerLectores()
            .then(response => {
                console.log(response.data)
                setLectores(response.data)
            })
            .catch(error => {
                console.log(error)
            })
    },[])

    const ActualizarLectores = () => {
        ObtenerLectores()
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
            <h2>Agregar un usuario</h2>
            <FormNuevoLector ActualizarLectores={ActualizarLectores} />
            <h2>Seleccione un usuario</h2>
            <ListarLectores Lectores={lectores}/>
        </div>
    )
}

export default Inicio