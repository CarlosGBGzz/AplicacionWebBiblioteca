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

        public Prestamo() { }

        public Prestamo(int libroId,int lectorId, DateTime fechaLimiteDevolucion) {

            if (libroId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(libroId), "Id del libro no valido");
            }


            if (lectorId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(lectorId), "Id del Lector no valido");
            }

            if (fechaLimiteDevolucion < DateTime.UtcNow)
            {
                throw new ArgumentOutOfRangeException(nameof(fechaLimiteDevolucion), "La fecha de limite de devolucion no puede ser anterior a el dia actual");
            }
            if (fechaLimiteDevolucion.Kind != DateTimeKind.Utc)
            {
                throw new ArgumentException("Se requiere una fecha UTC");
            }

            LibroId = libroId;
            LectorId = lectorId;
            FechaPrestamo = DateTime.UtcNow;
            FechaLimiteDevolucion = fechaLimiteDevolucion;
        }

        public void CompletarDevolucion()
        {
            if (FechaDevolucion is not null)
            {
                throw new InvalidOperationException("El prestamo ya se devolvio");
            }
            FechaDevolucion = DateTime.UtcNow;
        }

        public bool DevolucionEcha()
        {
            if (FechaDevolucion is null)
            {
                return false;
            }

            return true;
        }

        public bool EstaVencido()
        {
            if (FechaLimiteDevolucion < DateTime.UtcNow)
            {
                return true;
            }

            return false;
        }
    }
}
