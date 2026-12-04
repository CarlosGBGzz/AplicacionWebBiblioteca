namespace BackendBiblioteca.Models
{
    public class Libro
    {
        public int Id { get; private set; }
        public string Titulo { get; private set; } = String.Empty;
        public string Autor { get; private set; } = String.Empty;
        public int anio { get; private set; }
        public int Ejemplares { get; private set; }
        public List<Prestamo>? Prestamos { get; private set; } = new();

    }
}
