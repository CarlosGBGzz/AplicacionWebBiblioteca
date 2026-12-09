using BackendBiblioteca.Data;
using BackendBiblioteca.DTOs.LibroDTO;
using BackendBiblioteca.DTOs.PrestamoDTO;
using BackendBiblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendBiblioteca.Services
{
    public class LibroService
    {
        private readonly BibliotecaDbContext _BibliotecaDbContext;

        public LibroService(BibliotecaDbContext dbContext)
        {
            _BibliotecaDbContext = dbContext;
        }

        public async Task<List<Libro>> ObtenerTodosAsync()
        {
            return await _BibliotecaDbContext.Libros.ToListAsync();
        }

        public async Task<Libro?> ObtenerPorIdAsync(int id)
        {
            return await _BibliotecaDbContext.Libros.FindAsync(id);
        }

        public async Task<Libro?> ObtenerPorIdConPrestamosAsync(int id)
        {
            return await _BibliotecaDbContext.Libros
                .Include(l => l.Prestamos.Where(
                    p => p.FechaDevolucion == null))
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<Libro> AgregarAsync(Libro libro)
        {
            if (libro == null)
            {
                throw new ArgumentNullException(nameof(libro), "El libro no puede ser Null");
            }

            await _BibliotecaDbContext.Libros.AddAsync(libro);
            await _BibliotecaDbContext.SaveChangesAsync();
            return libro;
        }

        public async Task<List<Libro>> ObtenerHabilitadosAsync()
        {
            return await _BibliotecaDbContext.Libros.Where(l => l.Activo).ToListAsync();
        }
        public async Task<List<Libro>> ObtenerInhabilitadosAsync()
        {
            return await _BibliotecaDbContext.Libros.Where(l => !l.Activo).ToListAsync();
        }

        public async Task GuardarCambiosAsync()
        {
            await _BibliotecaDbContext.SaveChangesAsync();
        }

        public async Task<bool> InhabilitarAsync(int id)
        {
            Libro? libro = await ObtenerPorIdConPrestamosAsync(id);
            if (libro == null)
            {
                return false;
            }

            libro.Inhabilitar();
            await _BibliotecaDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Habilitar(int id)
        {
            Libro? libro = await ObtenerPorIdAsync(id);
            if(libro == null)
            {
                return false;
            }

            libro.Habilitar();
            await _BibliotecaDbContext.SaveChangesAsync();
            return true;
        }

        public LibroRespuestaDTO ConvertirARespuestaLibro(Libro libro)
        {
            return new LibroRespuestaDTO(
                libro.Id,
                libro.Titulo,
                libro.Autor,
                libro.Anio,
                libro.ObtenerCantidadEjemplaresDisponibles(),
                libro.Activo
                );
        }

        public LibroConDetalleRespuestaDTO ConvertirARespuestaLibroDetalle(Libro libroDetalle)
        {
            return new LibroConDetalleRespuestaDTO(
                libroDetalle.Id,
                libroDetalle.Titulo,
                libroDetalle.Autor,
                libroDetalle.Anio,
                libroDetalle.Ejemplares,
                libroDetalle.ObtenerCantidadEjemplaresDisponibles(),
                libroDetalle.Activo,
                libroDetalle.Prestamos
                    .Select(p => new MostrarPrestamoDTO(
                        p.LibroId,
                        p.LectorId,
                        p.FechaPrestamo,
                        p.FechaLimiteDevolucion,
                        p.FechaDevolucion,
                        p.EstaVencido(),
                        p.DevolucionEcha()
                        ))
                    .ToList()
                );
        }
    }
}
