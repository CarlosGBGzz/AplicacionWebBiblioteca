import api from "./api";

export const obtenerPrestamos = () => {
    return api.get("/prestamos")
}