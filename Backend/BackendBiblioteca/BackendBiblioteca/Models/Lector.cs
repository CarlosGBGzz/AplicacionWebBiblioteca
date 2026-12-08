namespace BackendBiblioteca.Models
{
    public class Lector
    {
        public int Id { get; private set; }
        public string Nombre { get; private set; } = string.Empty;
        public string? Correo { get; private set; }
        public int LimitePrestamos { get; private set; }
        public bool Activo { get; private set; } = true;
        public List<Prestamo> Prestamos { get; private set; } = new();

        public Lector() { }

        public Lector (string nombre, int? limitePrestamos, string? correo)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre no puede ser null", nameof(nombre));
            }
            if (nombre.Length > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(nombre), "El nombre es muy largo");
            }
            if (!(limitePrestamos is null) && limitePrestamos <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(limitePrestamos), "El limite de prestamos no es valido");
            }
            

            if (!string.IsNullOrWhiteSpace(correo) && correo.Length > 200)
            {
                throw new ArgumentOutOfRangeException(nameof(correo), "El correo es muy largo");
            }
            
            Nombre = nombre;
            Correo = correo;
            LimitePrestamos = limitePrestamos ?? 5;
        }

        public void Habilitar()
        {
            if (Activo)
            {
                throw new InvalidOperationException("El Lector ya esta activo");
            }

            Activo = true;
        }

        public void InHabilitar()
        {
            if (!Activo)
            {
                throw new InvalidOperationException("El Lector ya esta Inactivo");
            }
            if (TienePrestamosPendientes())
            {
                throw new InvalidOperationException("El Lector tiene prestamos, No puede ser Inhabilitado");
            }

            Activo = false;
        }

        public void CambiarNombre(string nombre)
        {
            if (!Activo)
            {
                throw new InvalidOperationException("El lector esta Inhabilitado");
            }
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre no puede ser null", nameof(nombre));
            }
            if (nombre.Length > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(nombre), "El nombre es muy largo");
            }

            Nombre = nombre;
        }

        public void CambiarCorreo(string? correo)
        {
            if (!Activo)
            {
                throw new InvalidOperationException("El lector esta Inhabilitado");
            }
            if (!string.IsNullOrWhiteSpace(correo) && correo.Length > 200)
            {
                throw new ArgumentOutOfRangeException(nameof(correo), "El correo es muy largo");
            }

            Correo = correo;
        }

        public void CambiarLimitePrestamos(int limitePrestamos)
        {
            if (!Activo)
            {
                throw new InvalidOperationException("El lector esta Inhabilitado");
            }
            if (limitePrestamos <= 0)
            {
                throw new ArgumentOutOfRangeException("Limite no valido");
            }
            if (ObtenerCantidadPrestamosPendientes() > limitePrestamos)
            {
                throw new InvalidOperationException("El lector cuenta con una cantidad mayor de prestamos pendientes");
            }

            LimitePrestamos = limitePrestamos;
        }
        public int ObtenerCantidadPrestamosPendientes()
        {
            int pendientes = Prestamos.Count(p => p.FechaDevolucion == null);
            return pendientes;
        }
        public bool TienePrestamosPendientes()
        {
            return ObtenerCantidadPrestamosPendientes() > 0;
        }

        public bool PuedeSolicitarPrestamo()
        {
            if (!Activo)
            {
                return false;
            }
            if (ObtenerCantidadPrestamosPendientes() >= LimitePrestamos )
            {
                return false;
            }

            return true;
        }

    }
}
