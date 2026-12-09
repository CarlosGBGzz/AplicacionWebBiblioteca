namespace BackendBiblioteca.DTOs.PrestamoDTO
{
    public record CrearPrestamoDTO(
        int LibroId,
        int LectorId,
        DateTime FechaLimiteDevolucion
        );
}
