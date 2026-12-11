namespace BackendBiblioteca.DTOs.PrestamoDTO
{
    public record MostrarPrestamoDTO(
        //Informacion del Prestamo
        int Id,
        int LibroId,
        int LectorId,
        DateTime FechaPrestamo,
        DateTime FechaLimiteDevolucion,
        DateTime? FechaDevolucion,
        bool EstaVencido,
        bool DevolucionEcha
        );
}
