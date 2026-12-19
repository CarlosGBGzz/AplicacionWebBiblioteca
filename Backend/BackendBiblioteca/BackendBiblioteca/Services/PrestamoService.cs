using BackendBiblioteca.Data;
using BackendBiblioteca.DTOs.PrestamoDTO;
using BackendBiblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendBiblioteca.Services
{
    public class PrestamoService
    {
        private readonly BibliotecaDbContext _BibliotecaDbContext;

        public PrestamoService(BibliotecaDbContext dbContext)
        {
            _BibliotecaDbContext = dbContext;
        }

        public async Task<IReadOnlyList<Prestamo>> ObtenerTodosAsync()
        {
            return await _BibliotecaDbContext.Prestamos.ToListAsync();
        }

        public async Task<Prestamo?> ObtenerPrestamoPorIdAsync(int id)
        {
            return await _BibliotecaDbContext.Prestamos
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Prestamo?> ObtenerPrestamoPorIdConDetallesAsync(int id)
        {
            return await _BibliotecaDbContext.Prestamos
                .Include(p => p.Lector)
                .Include(p => p.Libro)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IReadOnlyList<Prestamo>> ObtenerPendientesAsync()
        {
            return await _BibliotecaDbContext.Prestamos
                .Where(p => p.FechaDevolucion == null)
                .ToListAsync();
        }

        public async Task<Prestamo> AgregarAsync(Prestamo prestamo)
        {
            if (prestamo == null)
            {
                throw new ArgumentNullException(nameof(prestamo), "El prestamo no puede ser nulo");
            }

            //Obtiene el lector y valida que pueda pedir otro prestamo y que no tenga un prestamo pendiente con ese mismo libro
            Lector? lector = await _BibliotecaDbContext.Lectores
                .Include(l => l.Prestamos)
                .FirstOrDefaultAsync(l => l.Id == prestamo.LectorId);
            if (lector == null)
            {
                throw new KeyNotFoundException("El lector no existe");
            }
            if (!lector.Activo)
            {
                throw new InvalidOperationException("El Lector esta Inhabilitado");
            }
            if (!lector.PuedeSolicitarPrestamo())
            {
                throw new InvalidOperationException("Limite de prestamos alcanzados, El lector no puede solicitar mas prestamos");
            }
            if (lector.Prestamos.Any(p => p.LibroId == prestamo.LibroId && p.FechaDevolucion == null))
            {
                throw new InvalidOperationException("El lector ya tiene un prestamo pendiente con este libro");
            }

            //Obtener el Libro y validar que tenga suficientes existencias
            Libro? libro = await _BibliotecaDbContext.Libros
                .Include(l => l.Prestamos)
                .FirstOrDefaultAsync(l => l.Id == prestamo.LibroId);

            if (libro == null)
            {
                throw new KeyNotFoundException("El libro no existe");
            }
            if (!libro.Activo)
            {
                throw new InvalidOperationException("El Libro esta Inhabilitado");
            }
            if (!libro.SePuedePrestar())
            {
                throw new InvalidOperationException("No existen suficientes ejemplares para solicitar el prestamo");
            }


            await _BibliotecaDbContext.Prestamos.AddAsync(prestamo);
            await _BibliotecaDbContext.SaveChangesAsync();
            return prestamo;
        }

        public async Task<Prestamo> DevolverPrestamo(int id)
        {
            Prestamo? prestamo = await ObtenerPrestamoPorIdAsync(id);
            if (prestamo == null)
            {
                throw new KeyNotFoundException("El prestamo no Existe");
            }

            prestamo.CompletarDevolucion();
            await _BibliotecaDbContext.SaveChangesAsync();
            return prestamo;
        }

        public async Task<IReadOnlyList<Prestamo>> ObtenerPrestamosDeLector(int idLector)
        {
            return await _BibliotecaDbContext.Prestamos
                .Include(p => p.Lector)
                .Include(p => p.Libro)
                .Where(p => p.LectorId == idLector)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Prestamo>> ObtenerPrestamosDeLibro(int idLibro)
        {
            return await _BibliotecaDbContext.Prestamos
                .Include(p => p.Lector)
                .Include(p => p.Libro)
                .Where(p => p.LibroId == idLibro)
                .ToListAsync();
        }

        public MostrarPrestamoDTO MostrarPrestamoDTO(Prestamo prestamo)
        {
            return new MostrarPrestamoDTO(
                prestamo.Id,
                prestamo.LibroId,
                prestamo.LectorId,
                prestamo.FechaPrestamo,
                prestamo.FechaLimiteDevolucion,
                prestamo.FechaDevolucion,
                prestamo.EstaVencido(),
                prestamo.DevolucionEcha()
                );
        }

        public MostrarPrestamoDetalleDTO MostrarPrestamoDetalleDTO(Prestamo prestamo)
        {
            if (prestamo.Libro == null || prestamo.Lector == null)
            {
                throw new InvalidOperationException(
                    "El préstamo no tiene cargada la información del libro o lector"
                );
            }
            return new MostrarPrestamoDetalleDTO(
                prestamo.Id,
                prestamo.LibroId,
                prestamo.LectorId,
                prestamo.FechaPrestamo,
                prestamo.FechaLimiteDevolucion,
                prestamo.FechaDevolucion,
                prestamo.EstaVencido(),
                prestamo.DevolucionEcha(),

                prestamo.Libro.Titulo,
                prestamo.Libro.Autor,
                prestamo.Libro.Anio,
                prestamo.Libro.Activo,

                prestamo.Lector.Nombre,
                prestamo.Lector.Correo ?? "",
                prestamo.Lector.Activo
                );
        }
    }
}
