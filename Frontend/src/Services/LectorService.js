import api from "./api";

export const obtenerLectores = () => {
    return api.get("/lectores")
}