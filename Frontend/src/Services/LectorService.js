import api from "./api";

export const obtenerLectores = () => {
    return api.get("/lectores")
}

export const agregarLector = (nuevoLector) => {
    return api.post("/lectores", nuevoLector)
}