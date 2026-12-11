namespace BackendBiblioteca.DTOs.PrestamoDTO
{
    public record MostrarPrestamoDetalleDTO(
        //Informacion del Prestamo
        int Id,
        int LibroId,
        int LectorId,
        DateTime FechaPrestamo,
        DateTime FechaLimiteDevolucion,
        DateTime? FechaDevolucion,
        bool EstaVencido,
        bool DevolucionEcha,

        //Informacion del Libro
        string LibroTitulo,
        string LibroAutor,
        int LibroAnio,
        bool LibroActivo,

        //Informacion del Lector
        string LectorNombre,
        string LectorCorreo,
        bool LectorActivo
        );
}
