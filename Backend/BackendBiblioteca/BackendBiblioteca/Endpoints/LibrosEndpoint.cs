using BackendBiblioteca.DTOs.LibroDTO;
using BackendBiblioteca.Models;
using BackendBiblioteca.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BackendBiblioteca.Endpoints
{
    public static class LibrosEndpoint
    {
        public static void MapLibrosEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("/api/libros");
            // Metodos Get
            group.MapGet("/", ObtenerTodos);
            group.MapGet("/habilitados", ObtenerHabilitados);
            group.MapGet("/inhabilitados", ObtenerInhabilitados);
            group.MapGet("/{id:int}", ObtenerPorId);
            group.MapGet("/{id:int}/prestamos", ObtenerPorIdConPrestamosPendientes);

            // Metodos Post
            group.MapPost("/", Agregar);

            // Metodos Put
            group.MapPut("/{id:int}/inhabilitar", Inhabilitar);
            group.MapPut("/{id:int}/habilitar", Habilitar);
            group.MapPut("/{id:int}/ejemplares", CambiarEjemplares);
        }

        public static async Task<IResult> ObtenerTodos(LibroService service)
        {
            var libros = await service.ObtenerTodosAsync();

            return Results.Ok(libros.Select(l => service.ConvertirARespuestaLibro(l)).ToList());
        }

        public static async Task<IResult> ObtenerHabilitados(LibroService service)
        {
            var libros = await service.ObtenerHabilitadosAsync();
            return Results.Ok(libros.Select(l => service.ConvertirARespuestaLibro(l)).ToList());
        }

        public static async Task<IResult> ObtenerInhabilitados(LibroService service)
        {
            var libros = await service.ObtenerInhabilitadosAsync();
            return Results.Ok(libros.Select(l => service.ConvertirARespuestaLibro(l)).ToList());
        }

        public static async Task<IResult> ObtenerPorId(LibroService servicio, int id)
        {
            Libro? libro = await servicio.ObtenerPorIdAsync(id);
            if (libro == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(servicio.ConvertirARespuestaLibro(libro));
        }

        public static async Task<IResult> Inhabilitar(LibroService servicio, int id)
        {
            try
            {
                bool seInhabilito = await servicio.InhabilitarAsync(id);
                if (!seInhabilito)
                {
                    return Results.NotFound();
                }

                return Results.NoContent();

            }
            catch(InvalidOperationException ex)
            {
                return Results.Conflict(new { error = ex.Message });
            }
        }

        public static async Task<IResult> Habilitar(LibroService service, int id)
        {
            try
            {
                bool seHabilito = await service.Habilitar(id);
                if (!seHabilito)
                {
                    return Results.NotFound();
                }

                return Results.NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new {error = ex.Message});
            }
        }

        public static async Task<IResult> Agregar(LibroService servicio, CrearLibroDTO dto)
        {
            try
            {
                Libro libro = new(dto.Titulo, dto.Autor, dto.Anio, dto.Ejemplares);
                await servicio.AgregarAsync(libro);
                return Results.Created($"/api/libros/{libro.Id}", servicio.ConvertirARespuestaLibro(libro));
            }
            catch(ArgumentException ex)
            {
                return Results.BadRequest(new {error = ex.Message});
            }
        }

        public static async Task<IResult> ObtenerPorIdConPrestamosPendientes(LibroService servicio, int id)
        {
            Libro? libro = await servicio.ObtenerPorIdConPrestamosAsync(id);
            if (libro == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(servicio.ConvertirARespuestaLibroDetalle(libro));
        }

        public static async Task<IResult> CambiarEjemplares(LibroService servicio, int id, CambiarEjemplaresLibroDTO dto)
        {
            Libro? libro = await servicio.ObtenerPorIdConPrestamosAsync(id);
            if (libro == null)
            {
                return Results.NotFound();
            }

            try
            {
                libro.CambiarEjemplares(dto.Ejemplares);
                await servicio.GuardarCambiosAsync();
                return Results.Ok(servicio.ConvertirARespuestaLibro(libro));
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new { error = ex.Message });
            }
        }
    }
}
