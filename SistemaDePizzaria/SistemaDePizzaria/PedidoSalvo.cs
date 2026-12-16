using Microsoft.EntityFrameworkCore;

namespace SistemaDePizzaria;

public class PedidoSalvo
{
    public int Id { get; set; }
    public string Cliente { get; set; } = string.Empty;
    public string Bairro { get; set; } = string.Empty;
    public decimal Total { get; set; }
}

public class PizzariaDbContext : DbContext
{
    public DbSet<PedidoSalvo> Pedidos { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite("Data Source=pizzaria.db");
    }
}