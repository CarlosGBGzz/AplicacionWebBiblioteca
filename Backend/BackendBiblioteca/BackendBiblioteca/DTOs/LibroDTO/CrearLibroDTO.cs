namespace BackendBiblioteca.DTOs.LibroDTO
{
    public record CrearLibroDTO(
        string Titulo,
        string Autor,
        int Anio,
        int Ejemplares
        );
}
 