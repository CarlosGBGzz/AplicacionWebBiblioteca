using BackendBiblioteca.Data;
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
            Libro? libro = await ObtenerPorIdAsync(id);
            if (libro == null)
            {
                return false;
            }

            int prestamosPendientes = await _BibliotecaDbContext.Prestamos.CountAsync(p => p.LibroId == id && p.FechaDevolucion == null);
            if (prestamosPendientes != 0)
            {
                throw new InvalidOperationException("El libro que desea inhabilitar tiene prestamos pendientes");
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
    }
}
