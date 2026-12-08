using BackendBiblioteca.DTOs.LectorDTO;
using BackendBiblioteca.Models;
using BackendBiblioteca.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BackendBiblioteca.Endpoints
{
    public static class LectorEndpoint
    {
        public static void MapLectorEndpoint(this WebApplication app)
        {
            var group = app.MapGroup("/api/lectores");

            //Get
            group.MapGet("/", ObtenerTodos);
            group.MapGet("/habilitados", ObtenerHabilitados);
            group.MapGet("/inhabilitados", ObtenerInhabilitados);
            group.MapGet("/{id:int}", ObtenerPorId);
            group.MapGet("/{id:int}/prestamos", ObtenerPorIdConPrestamos);

            //Post
            group.MapPost("/", CrearLector);

            //Put
            group.MapPut("/{id:int}/habilitar", Habilitar);
            group.MapPut("/{id:int}/inhabilitar", Inhabilitar);
            group.MapPut("/{id:int}/limite", CambiarLimite);
            group.MapPut("/{id:int}/nombre", CambiarNombre);
            group.MapPut("/{id:int}/correo", CambiarCorreo);
        }

        public static async Task<IResult> ObtenerTodos(LectorService servicio)
        {
            var lectores = await servicio.ObtenerTodosAsync();
            return Results.Ok(lectores.Select(l => servicio.MostrarLectorDTO(l)).ToList());
        }

        public static async Task<IResult> ObtenerHabilitados(LectorService servicio)
        {
            var lectores = await servicio.ObtenerHabilitadosAsync();
            return Results.Ok(lectores.Select(l => servicio.MostrarLectorDTO(l)).ToList());
        }

        public static async Task<IResult> ObtenerInhabilitados(LectorService servicio)
        {
            var lectores = await servicio.ObtenerInhabilitadosAsync();
            return Results.Ok(lectores.Select(l => servicio.MostrarLectorDTO(l)).ToList());
        }

        public static async Task<IResult> ObtenerPorId(LectorService servicio, int id)
        {
            
            Lector? lector = await servicio.ObtenerPorIdAsync(id);
            if (lector == null)
            {
                return Results.NotFound(new {error = "Lector no encontrado"});
            }

            return Results.Ok(servicio.MostrarLectorDTO(lector));
        }

        public static async Task<IResult> ObtenerPorIdConPrestamos(LectorService servicio, int id)
        {
            Lector? lector = await servicio.ObtenerPorIdConPrestamosAsync(id);
            if (lector == null)
            {
                return Results.NotFound(new { error = "Lector no encontrado" });
            }

            return Results.Ok(servicio.MostrarLectorPrestamosDTO(lector));
        }

        public static async Task<IResult> CrearLector(LectorService servicio, CrearLectorDTO dto)
        {
            try
            {
                Lector lector = new(
                    dto.Nombre,
                    dto.LimitePrestamos,
                    dto.Correo
                    );
                await servicio.AgregarLectorAsync(lector);
                return Results.Created($"/api/lectores/{lector.Id}", servicio.MostrarLectorDTO(lector));
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message});
            }
        }

        public static async Task<IResult> Habilitar(LectorService servicio, int id)
        {
            try
            {
                await servicio.HabilitarAsync(id);
                return Results.NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new { error = ex.Message });
            }
        }

        public static async Task<IResult> Inhabilitar(LectorService servicio, int id)
        {
            try
            {
                await servicio.InhabilitarAsyc(id);
                return Results.NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new { error = ex.Message });
            }
        }

        public static async Task<IResult> CambiarLimite(LectorService servicio,CambiarLimitePrestamosDTO dto, int id)
        {
            try
            {
                Lector lector = await servicio.CambiarLimitePrestamosAsync(id, dto.LimitePrestamos);
                return Results.Ok(servicio.MostrarLectorDTO(lector));
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message});
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new { error = ex.Message});
            }
            catch (ArithmeticException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        }

        public static async Task<IResult> CambiarNombre(LectorService servicio, CambiarNombreDTO dto, int id)
        {
            try
            {
                Lector lector = await servicio.CambiarNombreAsync(id, dto.Nombre);
                return Results.Ok(servicio.MostrarLectorDTO(lector));
            }
            catch(KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message});
            }
            catch(InvalidOperationException ex)
            {
                return Results.Conflict(new { error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        }

        public static async Task<IResult> CambiarCorreo(LectorService servicio,CambiarCorreoDTO dto, int id)
        {
            try
            {
                Lector lector = await servicio.CambiarCorreoAsync(id, dto.Correo);
                return Results.Ok(servicio.MostrarLectorDTO(lector));
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message});
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new { error = ex.Message});
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message});
            }
        }
    }
}
