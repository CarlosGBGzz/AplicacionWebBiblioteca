import api from "./api";

// Metodos Get
export const ObtenerLectores = () => {
    return api.get("/lectores")
}

export const ObtenerLectoresHabilitados = () => {
    return api.get("/lectores/habilitados")
}

export const ObtenerLectoresInhabilitados = () => {
    return api.get("/lectores/inhabilitados")
}

export const ObtenerLectoresPorId = (id) => {
    return api.get(`/lectores/${id}`)
}


//Metodos Post

export const AgregarLector = (nuevoLector) => {
    return api.post("/lectores", nuevoLector)
}

//Metodos Put

export const HabilitarLector = (id) => {
    return api.put(`/lectores/${id}/habilitar`)
}

export const InhabilitarLector = (id) => {
    return api.put(`/lectores/${id}/inhabilitar`)
}

export const CambiarNombreLector = (id , nombre) => {
    return api.put(`/lectores/${id}/nombre`, {
        nombre : nombre
    })
}

export const CambiarCorreoLector = (id , correo) => {
    return api.put(`/lectores/${id}/correo`, {
        correo : correo
    })
}

export const CambiarLimiteLector = (id , limitePrestamos) =>{
    return api.put(`/lectores/${id}/limite`, {
        limitePrestamos : limitePrestamos
    })
}