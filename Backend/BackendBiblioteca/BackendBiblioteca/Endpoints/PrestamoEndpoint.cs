using BackendBiblioteca.DTOs.PrestamoDTO;
using BackendBiblioteca.Models;
using BackendBiblioteca.Services;

namespace BackendBiblioteca.Endpoints
{
    public static class PrestamoEndpoint
    {
        public static void MapPrestamoEnpoint(this WebApplication app)
        {
            var group = app.MapGroup("/api/prestamos");

            // Metodos Get
            group.MapGet("/", ObtenerTodos);
            group.MapGet("/pendientes", ObtenerPendientes);
            group.MapGet("/{id:int}", ObtenerPorId);
            group.MapGet("/libro/{idLibro:int}", ObtenerPrestamosLibro);
            group.MapGet("/lector/{idLector:int}", ObtenerPrestamosLector);

            // Metodos Post
            group.MapPost("/", Agregar);

            // Metodos Put
            group.MapPut("/{id:int}/devolver", Devolver);
        }

        public static async Task<IResult> ObtenerTodos(PrestamoService servicio)
        {
            var prestamos = await servicio.ObtenerTodosAsync();
            return Results.Ok(prestamos.Select(p => servicio.MostrarPrestamoDTO(p)).ToList());
        }

        public static async Task<IResult> ObtenerPendientes(PrestamoService servicio)
        {
            var prestamos = await servicio.ObtenerPendientesAsync();
            return Results.Ok(prestamos.Select(p => servicio.MostrarPrestamoDTO(p)).ToList());
        }

        public static async Task<IResult> ObtenerPorId(PrestamoService servicio, int id)
        {
            Prestamo? prestamo = await servicio.ObtenerPrestamoPorIdConDetallesAsync(id);
            if (prestamo == null)
            {
                return Results.NotFound(new {error = "Prestamo no existe"});
            }

            return Results.Ok(servicio.MostrarPrestamoDetalleDTO(prestamo));
        }

        public static async Task<IResult> ObtenerPrestamosLibro(PrestamoService servicio, int idLibro)
        {
            var prestamos = await servicio.ObtenerPrestamosDeLibro(idLibro);
            return Results.Ok(prestamos.Select(p => servicio.MostrarPrestamoDetalleDTO(p)).ToList());
        }

        public static async Task<IResult> ObtenerPrestamosLector (PrestamoService servicio, int idLector)
        {
            var prestamos = await servicio.ObtenerPrestamosDeLector(idLector);
            return Results.Ok(prestamos.Select(p => servicio.MostrarPrestamoDetalleDTO(p)).ToList());
        }

        public static async Task<IResult> Agregar(PrestamoService servicio, CrearPrestamoDTO dto)
        {
            try
            {
                Prestamo prestamo = new(
                    dto.LibroId,
                    dto.LectorId,
                    dto.FechaLimiteDevolucion
                    );

                await servicio.AgregarAsync(prestamo);
                return Results.Created($"/api/prestamos/{prestamo.Id}", servicio.MostrarPrestamoDTO(prestamo));
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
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

        public static async Task<IResult> Devolver (PrestamoService servicio, int id)
        {
            try
            {
                Prestamo prestamo = await servicio.DevolverPrestamo(id);
                return Results.Ok(prestamo);
            }
            catch(KeyNotFoundException ex)
            {
                return Results.NotFound(new {  error = ex.Message });
            }
            catch(InvalidOperationException ex)
            {
                return Results.Conflict(new { error = ex.Message });
            }
        }
    }
}
