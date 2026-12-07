namespace BackendBiblioteca.DTOs.LectorDTO
{
    public record CrearLector(
        string Nombre,
        string? Correo,
        int? LimitePrestamos
        );
}
