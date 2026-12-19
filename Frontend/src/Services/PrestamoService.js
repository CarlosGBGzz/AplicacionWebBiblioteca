import api from "./api";

// Metodos Get
export const ObtenerPrestamos = () => {
    return api.get("/prestamos")
}

export const ObtenerPrestamosPendientes = () => {
    return api.get("/prestamos/pendientes")
}

export const ObtenerPrestamoPorId = (id) => {
    return api.get(`/prestamos/${id}`)
}

export const ObtenerPrestamosPorLibro = (idLibro) => {
    return api.get(`/prestamos/libro/${idLibro}`)
}

export const ObtenerPrestamosPorLector = (idLector) => {
    return api.get(`/prestamos/lector/${idLector}`)
}


//Metodos Post
export const AgregarPrestamo = (prestamo) => {
    return api.post("/prestamos", prestamo)
}

//Metodos Put
export const DevolverPrestamo = (id) => {
    return api.put(`/prestamos/${id}/devolver`)
}