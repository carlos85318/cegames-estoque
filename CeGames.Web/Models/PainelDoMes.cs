namespace CeGames.Web.Models;

// Reúne os dados da página inicial. Não vira tabela no banco.
public class PainelDoMes
{
    // Primeiro dia do mês mostrado.
    public DateTime Mes { get; set; }

    public bool EhMesAtual { get; set; }

    // Produtos vendidos no mês, do que deu mais lucro para o que deu menos.
    public List<ResumoDoProduto> Produtos { get; set; } = [];

    public List<Produto> EstoqueBaixo { get; set; } = [];

    public int Vendas => Produtos.Sum(p => p.Vendas);

    public decimal TotalVendido => Produtos.Sum(p => p.TotalVendido);

    public decimal Lucro => Produtos.Sum(p => p.Lucro);
}

public class ResumoDoProduto
{
    public string Nome { get; set; } = "";

    public int Vendas { get; set; }

    public int Unidades { get; set; }

    public decimal TotalVendido { get; set; }

    public decimal Lucro { get; set; }
}
