using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Obligatorio2.Models;
using System.Text.Json;

namespace Obligatorio2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Pregunta> Preguntas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

          
            var intArrayConverter = new ValueConverter<int[], string>(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                v => JsonSerializer.Deserialize<int[]>(v, (JsonSerializerOptions)null)
            );

         
            modelBuilder.Entity<Pregunta>()
                .Property(p => p.Numeros)
                .HasConversion(intArrayConverter)
                .HasColumnType("nvarchar(max)");

            modelBuilder.Entity<Pregunta>()
                .Property(p => p.Secuencia)
                .HasConversion(intArrayConverter)
                .HasColumnType("nvarchar(max)");

            modelBuilder.Entity<Pregunta>()
                .Property(p => p.PreguntaTexto)
                .HasMaxLength(500);

            modelBuilder.Entity<Pregunta>()
                .Property(p => p.CodigoPregunta)
                .HasMaxLength(100);

            modelBuilder.Entity<Pregunta>()
                .Property(p => p.Proposicion)
                .HasMaxLength(500);

            modelBuilder.Entity<Pregunta>()
                .Property(p => p.CodigoProposicion)
                .HasMaxLength(100);
        }
    }
}
