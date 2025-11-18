using Microsoft.EntityFrameworkCore;
using OdontoAnamnese_API.Models;

namespace OdontoAnamnese_API.Data
{
    public class AnamneseContext : DbContext
    {
        public AnamneseContext(DbContextOptions<AnamneseContext> options) : base(options)
        {
        }

        public DbSet<Anamnese> Anamneses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração da tabela Anamnese
            modelBuilder.Entity<Anamnese>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.NomeCompleto)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.Email)
                    .HasMaxLength(100);

                entity.Property(e => e.Telefone)
                    .HasMaxLength(20);

                entity.Property(e => e.Endereco)
                    .HasMaxLength(300);

                entity.Property(e => e.Genero)
                    .HasMaxLength(50);

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValue("Pendente");

                entity.Property(e => e.DataPreenchimento)
                    .IsRequired()
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(e => e.DataCriacao)
                    .IsRequired()
                    .HasDefaultValueSql("GETUTCDATE()");

                // Índices para melhor performance
                entity.HasIndex(e => e.PacienteId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.DataPreenchimento);
            });
        }
    }
}
