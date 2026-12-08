namespace BackendBiblioteca.DTOs.LectorDTO
{
    public record CrearLectorDTO(
        string Nombre,
        string? Correo,
        int? LimitePrestamos
        );
}
