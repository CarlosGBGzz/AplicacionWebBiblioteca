using BackendBiblioteca.Data;

namespace BackendBiblioteca.Services
{
    public class LectorService
    {
        private readonly BibliotecaDbContext _BibliotecaDbContext;

        public LectorService(BibliotecaDbContext dbContext)
        {
            _BibliotecaDbContext = dbContext;
        }
    }
}
