using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace EDC_CRUD1.Contexto
{
    public class ProyectoContext : DbContext
    {
        public DbSet<Models.Libros> Libros => Set<Models.Libros>();


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=DESKTOP-7AAG0E9\\MSSQLSERVER01;Database=BIBLIOTECA;Trusted_Connection=True;TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Models.Libros>().ToTable("LIBROS");
            modelBuilder.Entity<Models.Libros>().Property(l => l.id).HasColumnName("ID_LIBRO").IsRequired();
            modelBuilder.Entity<Models.Libros>().Property(l => l.nombre).HasColumnName("NOMBRE").IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Models.Libros>().Property(l => l.autor).HasColumnName("AUTOR").IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Models.Libros>().Property(l => l.fechaPublicacion).HasColumnName("FECHA_PUBLICACION").IsRequired();
            modelBuilder.Entity<Models.Libros>().Property(l => l.genero).HasColumnName("GENERO").IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Models.Libros>().Property(l => l.editorial).HasColumnName("EDITORIAL").IsRequired().HasMaxLength(100);
        }

    }
}
