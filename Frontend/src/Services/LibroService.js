import api from "./api";

//Metodos Get
export const ObtenerLibros = () => {
    return api.get("/libros")
}

export const ObtenerLibrosHabilitados = () => {
    return api.get("/libros/habilitados")
}

export const ObtenerLibrosInhabilitados = () => {
    return api.get("/libros/inhabilitados")
}

export const ObtenerLibroPorId = (id) => {
    return api.get(`/libros/${id}`)
}

//Metodo Post
export const AgregarLibro = (libro) => {
    return api.post("/libros", libro)
}

//Metodos Put
export const HabilitarLibro = (id) => {
    return api.put(`/libros/${id}/habilitar`)
}

export const InhabilitarLibro = (id) => {
    return api.put(`/libros/${id}/inhabilitar`)
}

export const CambiarEjemplaresDeLibro = (id, nuevaCantidad) => {
    return api.put(`/libros/${id}/ejemplares`, { ejemplares : nuevaCantidad })
}