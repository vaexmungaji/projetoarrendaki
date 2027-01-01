using Arrendaki.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace Arrendaki.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Plano> Planos => Set<Plano>();
    public DbSet<Subscricao> Subscricoes => Set<Subscricao>();
    public DbSet<Imovel> Imoveis => Set<Imovel>();
    public DbSet<Fotografia> Fotografias => Set<Fotografia>();
    public DbSet<PedidoVisita> PedidosVisita => Set<PedidoVisita>();
    public DbSet<Pagamento> Pagamentos => Set<Pagamento>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<Plano>().Property(p => p.PrecoMensal).HasPrecision(12, 2);
        b.Entity<Subscricao>().HasIndex(s => s.UtilizadorId);
        b.Entity<Imovel>().HasIndex(i => i.ProprietarioId);
        b.Entity<PedidoVisita>().HasIndex(p => p.UtilizadorId);
        b.Entity<PedidoVisita>().Property(p => p.Estado)
            .HasDefaultValue(PedidoVisita.EstadoPendente)
            .IsConcurrencyToken();
        b.Entity<PedidoVisita>().Property(p => p.RespostaVisualizada).HasDefaultValue(false);
        b.Entity<Plano>().HasData(
            new Plano { Id = 1, Nome = "Grátis" },
            new Plano { Id = 2, Nome = "Profissional", PodePublicar = true, LimiteImoveis = 10 },
            new Plano { Id = 3, Nome = "Agência", PodePublicar = true });
    }
}
