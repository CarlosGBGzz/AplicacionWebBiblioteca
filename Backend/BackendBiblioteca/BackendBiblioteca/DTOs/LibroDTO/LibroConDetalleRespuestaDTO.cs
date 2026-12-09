using BackendBiblioteca.DTOs.PrestamoDTO;
using BackendBiblioteca.Models;

namespace BackendBiblioteca.DTOs.LibroDTO
{
    public record LibroConDetalleRespuestaDTO(
        int Id,
        string Titulo,
        string Autor,
        int anio,
        int Ejemplares,
        int Disponibles,
        bool Activo,
        List<MostrarPrestamoDTO> Prestamos
        );
}
