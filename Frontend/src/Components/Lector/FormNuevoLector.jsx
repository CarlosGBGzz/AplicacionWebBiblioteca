import { useState } from "react"
import { AgregarLector } from "../../Services/LectorService"

const FormNuevoLector = ({ActualizarLectores}) => {
    const [nombre, setNombre] = useState("")
    const [correo, setCorreo] = useState("")
    const [limitePrestamos, setLimitePrestamos] = useState("")
    const [cargando, setCargando] = useState(false);

    const EnviarNuevoLector = (event) => {
        event.preventDefault()

        if (!nombre.trim()){
            alert("El nombre es obligatorio")
            return
        }
        if (!correo.trim() && !confirm('El lector no tiene correo. ¿Deseas continuar?')){
            return
        }

        const limite = limitePrestamos;

        if (limite !== '' && (
            !Number.isInteger(Number(limite)) ||
            Number(limite) < 0 ||
            Number(limite) > 20
        )) {
            alert("El límite debe ser un número entero entre 0 y 20");
            return;
        }

        const nuevoLector = {
            nombre: nombre,
            correo: correo,
            limitePrestamos: limitePrestamos === '' ? null : Number(limitePrestamos)
        }

        setCargando(true);

        AgregarLector(nuevoLector)
            .then(response => {
                ActualizarLectores();

                setNombre('');
                setCorreo('');
                setLimitePrestamos('');
            })
            .catch(error => {
                console.log(error.response?.data);
                alert("No se pudo registrar el lector");
            })
            .finally(() => {
                setCargando(false);
            });
    } 

    const HandleNombre = (event) => {
        setNombre(event.target.value)
    }
    const HandleCorreo = (event) => {
        setCorreo(event.target.value)
    }

    const HandleLimitePrestamos = (event) => {
        setLimitePrestamos(event.target.value)
    }

    return(
        <form onSubmit={EnviarNuevoLector}>
            <p>Nombre <input type="text" onChange={HandleNombre} value={nombre} /></p>
            <p>Correo <input type="text" onChange={HandleCorreo} value={correo} /></p>
            <p>Limite de prestamos <input type="number" onChange={HandleLimitePrestamos} value={limitePrestamos}/> (Si no especifica se le asignaran como limite 5)</p>
            
            <button type="submit" disabled={cargando}>Enviar</button>
        </form>
    )
}

export default FormNuevoLector