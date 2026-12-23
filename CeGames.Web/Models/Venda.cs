using Microsoft.EntityFrameworkCore;

namespace CeGames.Web.Models;

public class Venda
{
    private static readonly TimeZoneInfo Brasilia = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    public int Id { get; set; }

    // O banco guarda em UTC, para a hora ficar certa mesmo se o servidor estiver em outro país.
    public DateTime DataUtc { get; set; }

    public int ProdutoId { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Produto Produto { get; set; } = null!;

    public int Quantidade { get; set; }

    // Cópias do dia da venda. Mudar o produto depois não altera o lucro das vendas antigas.
    [Precision(10, 2)]
    public decimal PrecoUnitario { get; set; }

    [Precision(10, 2)]
    public decimal CustoUnitario { get; set; }

    public DateTime DataLocal => TimeZoneInfo.ConvertTimeFromUtc(DataUtc, Brasilia);

    public decimal Total => PrecoUnitario * Quantidade;

    public decimal Lucro => (PrecoUnitario - CustoUnitario) * Quantidade;
}
