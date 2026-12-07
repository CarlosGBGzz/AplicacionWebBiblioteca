namespace BackendBiblioteca.DTOs.LectorDTO
{
    public record MostrarLectorDTO(
        int Id,
        string Nombre,
        string Correo,
        int LimitePrestamos,
        int PrestamosActivos,
        bool Activo
        );
}
