using BackendBiblioteca.Data;
using BackendBiblioteca.DTOs.LectorDTO;
using BackendBiblioteca.DTOs.PrestamoDTO;
using BackendBiblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendBiblioteca.Services
{
    public class LectorService
    {
        private readonly BibliotecaDbContext _BibliotecaDbContext;

        public LectorService(BibliotecaDbContext dbContext)
        {
            _BibliotecaDbContext = dbContext;
        }

        public async Task<IReadOnlyList<Lector>> ObtenerTodosAsync()
        {
            return await _BibliotecaDbContext.Lectores
                .Include(l => l.Prestamos)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Lector>> ObtenerHabilitadosAsync()
        {
            return await _BibliotecaDbContext.Lectores
                .Include(l => l.Prestamos)
                .Where(l => l.Activo)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Lector>> ObtenerInhabilitadosAsync()
        {
            return await _BibliotecaDbContext.Lectores
                .Include(l => l.Prestamos)
                .Where(l => !l.Activo)
                .ToListAsync();
        }

        public async Task<Lector?> ObtenerPorIdAsync(int id)
        {
            return await _BibliotecaDbContext.Lectores
                .Include(l => l.Prestamos)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<Lector?> ObtenerPorIdConPrestamosAsync(int id)
        {
            return await _BibliotecaDbContext.Lectores
                .Include(l => l.Prestamos)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<Lector> AgregarLectorAsync(Lector lector)
        {
            if (lector == null)
            {
                throw new ArgumentNullException(nameof(lector), "El lector no puede ser nulo");
            }

            await _BibliotecaDbContext.Lectores.AddAsync(lector);
            await _BibliotecaDbContext.SaveChangesAsync();
            return lector;
        }

        public async Task<bool> HabilitarAsync(int id)
        {
            Lector? lector = await ObtenerPorIdAsync(id);
            if (lector == null)
            {
                throw new KeyNotFoundException("Lector no encontrado");
            }

            lector.Habilitar();
            await _BibliotecaDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> InhabilitarAsyc(int id)
        {
            Lector? lector = await ObtenerPorIdConPrestamosAsync(id);
            if (lector == null)
            {
                throw new KeyNotFoundException("Lector no encontrado");
            }

            lector.InHabilitar();
            await _BibliotecaDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<Lector> CambiarLimitePrestamosAsync(int id,int limitePrestamos)
        {
            Lector? lector = await ObtenerPorIdConPrestamosAsync(id);
            if (lector == null)
            {
                throw new KeyNotFoundException("Lector no encontrado");
            }

            lector.CambiarLimitePrestamos(limitePrestamos);
            await GuardarCambiosAsync();
            return lector;
        }

        public async Task<Lector> CambiarNombreAsync(int id, string nombre)
        {
            Lector? lector = await ObtenerPorIdAsync(id);
            if(lector == null)
            {
                throw new KeyNotFoundException("Lector no encontrado");
            }

            lector.CambiarNombre(nombre);
            await GuardarCambiosAsync();
            return lector;
        }

        public async Task<Lector> CambiarCorreoAsync(int id, string correo)
        {
            Lector? lector = await ObtenerPorIdAsync(id);
            if (lector == null)
            {
                throw new KeyNotFoundException("Lector no encontrado");
            }
            lector.CambiarCorreo(correo);
            await GuardarCambiosAsync();
            return lector;
        }

        public async Task GuardarCambiosAsync()
        {
            await _BibliotecaDbContext.SaveChangesAsync();
        }

        public MostrarLectorDTO MostrarLectorDTO(Lector lector)
        {
            return new MostrarLectorDTO(
                lector.Id,
                lector.Nombre,
                lector.Correo ?? "",
                lector.LimitePrestamos,
                lector.ObtenerCantidadPrestamosPendientes(),
                lector.Activo
                );
        }

        public MostrarLectorPrestamosDTO MostrarLectorPrestamosDTO(Lector lector)
        {
            return new MostrarLectorPrestamosDTO(
                lector.Id,
                lector.Nombre,
                lector.Correo ?? "",
                lector.LimitePrestamos,
                lector.ObtenerCantidadPrestamosPendientes(),
                lector.Activo,
                lector.Prestamos
                    .Select(p => new MostrarPrestamoDTO(
                        p.Id,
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
