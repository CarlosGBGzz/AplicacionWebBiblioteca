namespace BackendBiblioteca.Models
{
    public class Libro
    {
        public int Id { get; private set; }
        public string Titulo { get; private set; } = String.Empty;
        public string Autor { get; private set; } = String.Empty;
        public int Anio { get; private set; }
        public int Ejemplares { get; private set; }
        public bool Activo { get; private set; } = true;
        public List<Prestamo> Prestamos { get; private set; } = new();

        public Libro() { }

        public Libro(string titulo,string autor, int anio, int ejemplares)
        {
            if(string.IsNullOrWhiteSpace(titulo))
            {
                throw new ArgumentException("El Titulo no puede ser nulo",nameof(titulo));
            }
            if (titulo.Length > 100)
            {
                throw new ArgumentException("El Titulo es muy grande", nameof(titulo));
            }
            if (string.IsNullOrWhiteSpace(autor))
            {
                throw new ArgumentException("El Autor no puede ser nulo", nameof(autor));
            }
            if (autor.Length > 100)
            {
                throw new ArgumentException("El Autor es muy grande", nameof(autor));
            }
            if(anio > DateTime.Today.Year)
            {
                throw new ArgumentOutOfRangeException(nameof(anio), "El anio no puede ser mayor a la fecha actual");
            }
            if (anio <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(anio), "El anio no puede ser negativo");
            }
            if (ejemplares < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(ejemplares), "Numero de Ejemplares no posible");
            }

            Titulo = titulo;
            Autor = autor;
            Anio = anio;
            Ejemplares = ejemplares;
        }

        public void CambiarEjemplares(int nuevaCantidad)
        {
            if (!Activo)
            {
                throw new InvalidOperationException("El Libro esta Inhabilitado");
            }
            if (nuevaCantidad < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(nuevaCantidad), "Numero de Ejemplares no posible");
            }
            if (ObtenerCantidadPrestamosPendientes() > nuevaCantidad)
            {
                throw new InvalidOperationException("El libro tiene mas prestamos que Ejemplares Disponibles");
            }
            Ejemplares = nuevaCantidad;
        }

        public void Habilitar()
        {
            if (Activo)
            {
                throw new InvalidOperationException("El Libro ya esta Habilitado");
            }

            Activo = true;
        }

        public void Inhabilitar()
        {
            if (!Activo)
            {
                throw new InvalidOperationException("El Libro ya esta Inhabilitado");
            }
            if (ObtenerCantidadPrestamosPendientes() != 0)
            {
                throw new InvalidOperationException("El libro tiene prestamos pendientes");
            }

            Activo = false;
        }

        public int ObtenerCantidadPrestamosPendientes()
        {
            int pendientes = Prestamos.Count(prestamo => prestamo.FechaDevolucion == null);
            return pendientes;
        }

        public int ObtenerCantidadEjemplaresDisponibles()
        {
            return Ejemplares - ObtenerCantidadPrestamosPendientes();
        }

        public bool SePuedePrestar()
        {
            if (!Activo)
            {
                return false;
            }
            if (ObtenerCantidadEjemplaresDisponibles() <= 0)
            {
                return false;
            }

            return true;
        }
    }
}
