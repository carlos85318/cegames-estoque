using CeGames.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace CeGames.Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Venda> Vendas => Set<Venda>();
}
