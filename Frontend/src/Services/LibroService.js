import api from "./api";

export const obtenerLibros = () => {
    return api.get("/libros")
}