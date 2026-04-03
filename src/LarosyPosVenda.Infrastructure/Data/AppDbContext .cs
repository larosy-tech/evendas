using System.Collections.Generic;
using System.Reflection.Emit;
using LarosyPosVenda.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LarosyPosVenda.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Atendimento> Atendimentos => Set<Atendimento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Atendimento>(entity =>
        {
            entity.HasKey(a => a.Id);

            // Como as propriedades são private set, precisamos mapear explicitamente
            entity.Property(a => a.ClienteNome).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Descricao).IsRequired().HasMaxLength(500);
            entity.Property(a => a.Status).IsRequired();
        });

      
         // Agora com Id explícito, o EF Core não reclama mais
        modelBuilder.Entity<Atendimento>().HasData(
            Atendimento.CriarSeed(1, "João Silva", "Produto com defeito na embalagem", "Aberto"),
            Atendimento.CriarSeed(2, "Maria Souza", "Solicitação de troca", "Em Andamento")
        );
    }
}