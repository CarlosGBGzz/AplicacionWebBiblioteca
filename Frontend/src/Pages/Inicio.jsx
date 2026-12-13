import { useEffect } from "react";
import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { agregarLector, obtenerLectores } from "../Services/LectorService";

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

const CrearLectorForm = (props) => {
    const [cargando, setCargando] = useState(false);

    const EnviarNuevoLector = (event) => {
        event.preventDefault()

        if (!props.NombreLector.trim()){
            alert("El nombre es obligatorio")
            return
        }
        if (!props.CorreoLector.trim() && !confirm('El lector no tiene correo. ¿Deseas continuar?')){
            return
        }

        const limite = props.LimitePrestamosLector;

        if (limite !== '' && (
            !Number.isInteger(Number(limite)) ||
            Number(limite) < 0 ||
            Number(limite) > 20
        )) {
            alert("El límite debe ser un número entero entre 0 y 20");
            return;
        }

        const nuevoLector = {
            nombre: props.NombreLector,
            correo: props.CorreoLector,
            limitePrestamos: props.LimitePrestamosLector === '' ? null : Number(props.LimitePrestamosLector)
        }

        setCargando(true);

        agregarLector(nuevoLector)
            .then(response => {
                props.onEnviarLector();

                props.setNombreLector('');
                props.setCorreoLector('');
                props.setLimitePrestamosLector('');
            })
            .catch(error => {
                console.log(error.response?.data);
                alert("No se pudo registrar el lector");
            })
            .finally(() => {
                setCargando(false);
            });
    } 

    const HandleNombreLector = (event) => {
        props.setNombreLector(event.target.value)
    }
    const HandleCorreoLector = (event) => {
        props.setCorreoLector(event.target.value)
    }

    const HandleLimitePrestamosLector = (event) => {
        props.setLimitePrestamosLector(event.target.value)
    }

    return(
        <form onSubmit={EnviarNuevoLector}>
            <p>Nombre <input type="text" onChange={HandleNombreLector} value={props.NombreLector} /></p>
            <p>Correo <input type="text" onChange={HandleCorreoLector} value={props.CorreoLector} /></p>
            <p>Limite de prestamos <input type="number" onChange={HandleLimitePrestamosLector} value={props.LimitePrestamosLector}/> (Si no especifica se le asignaran como limite 5)</p>
            
            <button type="submit" disabled={cargando}>Enviar</button>
        </form>
    )
}

const Inicio = () => {
    const [lectores, setLectores] = useState([])
    const [NombreLector, setNombreLector] = useState('')
    const [CorreoLector, setCorreoLector] = useState('')
    const [LimitePrestamosLector, setLimitePrestamosLector] = useState('')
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
            <CrearLectorForm 
            NombreLector={NombreLector} setNombreLector={setNombreLector} 
            CorreoLector={CorreoLector} setCorreoLector={setCorreoLector}
            LimitePrestamosLector={LimitePrestamosLector} setLimitePrestamosLector={setLimitePrestamosLector}
            onEnviarLector={ActualizarLectores}
            />
        </div>
    )
}

export default Inicio