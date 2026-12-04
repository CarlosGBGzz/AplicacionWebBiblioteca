namespace BackendBiblioteca.Models
{
    public class Prestamo
    {
        public int Id { get; private set; }
        public int LibroId { get; private set; }
        public int LectorId { get; private set; }
        public DateTime FechaPrestamo { get; private set; }
        public DateTime FechaLimiteDevolucion { get; private set; }
        public DateTime? FechaDevolucion { get; private set; }
        public Libro? Libro { get; private set; }
        public Lector? Lector { get; private set; }
    }
}
