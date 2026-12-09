using BackendBiblioteca.DTOs.PrestamoDTO;
using BackendBiblioteca.Models;

namespace BackendBiblioteca.DTOs.LectorDTO
{
    public record MostrarLectorPrestamosDTO(
        int Id,
        string Nombre,
        string Correo,
        int LimitePrestamos,
        int PrestamosActivos,
        bool Activo,
        List<MostrarPrestamoDTO> Prestamos
        );
}
