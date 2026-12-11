namespace BackendBiblioteca.DTOs.LibroDTO
{
    public record MostrarLibroDTO(
        int Id,
        string Titulo,
        string Autor,
        int Anio,
        int Disponibles,
        bool Activos
        );
}
