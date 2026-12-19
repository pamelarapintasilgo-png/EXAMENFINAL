using Microsoft.EntityFrameworkCore;
using ReclamosApi.Models;
namespace ReclamosApi.Data
{
    public class ReclamosContext : DbContext
    {
        public ReclamosContext(DbContextOptions<ReclamosContext> options) : base(options)
        {
        }
        public DbSet<Reclamo> Reclamos { get; set; }
        public DbSet<CategoriasReclamos> CategoriasReclamos { get; set; }
        public DbSet<EstadoReclamo> EstadoReclamo { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CategoriasReclamos>().ToTable("CategoriasReclamos");
            modelBuilder.Entity<EstadoReclamo>().ToTable("EstadoReclamo");
            modelBuilder.Entity<Reclamo>().ToTable("Reclamos");

            modelBuilder.Entity<Reclamo>()
                .HasIndex(r => r.NumeroReclamo)
                .IsUnique();
            modelBuilder.Entity<Reclamo>()
                .HasOne(r => r.Categoria)
                .WithMany()
                .HasForeignKey(r => r.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Reclamo>()
                .HasOne(r => r.Estado)
                .WithMany()
                .HasForeignKey(r => r.EstadoID)
                .OnDelete(DeleteBehavior.Restrict); 

        }
    }
   
    }
