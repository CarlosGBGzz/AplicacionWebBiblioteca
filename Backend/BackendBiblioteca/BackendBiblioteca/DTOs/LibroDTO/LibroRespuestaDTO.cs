namespace BackendBiblioteca.DTOs.LibroDTO
{
    public record LibroRespuestaDTO(
        int Id,
        string Titulo,
        string Autor,
        int Anio,
        int Disponibles,
        bool Activos
        );
}
