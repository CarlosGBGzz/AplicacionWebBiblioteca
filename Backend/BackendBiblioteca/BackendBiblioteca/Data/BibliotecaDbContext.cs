using BackendBiblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendBiblioteca.Data
{
    public class BibliotecaDbContext : DbContext
    {
        public BibliotecaDbContext(DbContextOptions<BibliotecaDbContext> options) : base(options) { }

        public DbSet<Libro> Libros { get; set; }
        public DbSet<Lector> Lectores { get; set; }
        public DbSet<Prestamo> Prestamos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Libro>()
                .HasKey(l => l.Id);

            modelBuilder.Entity<Lector>()
                .HasKey(l => l.Id);

            modelBuilder.Entity<Prestamo>()
                .HasKey(p => p.Id);

            modelBuilder.Entity<Libro>()
                .HasMany(l => l.Prestamos)
                .WithOne(p => p.Libro)
                .HasForeignKey(p => p.LibroId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Lector>()
                .HasMany(l => l.Prestamos)
                .WithOne(p => p.Lector)
                .HasForeignKey(p => p.LectorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
