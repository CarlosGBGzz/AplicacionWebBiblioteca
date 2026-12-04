namespace BackendBiblioteca.Models
{
    public class Lector
    {
        public int Id { get; private set; }
        public string Nombre { get; private set; } = string.Empty;
        public string? Correo { get; private set; }
        public int LimitePrestamos { get; private set; } = 5;
        public List<Prestamo> Prestamos { get; private set; } = new();

    }
}
