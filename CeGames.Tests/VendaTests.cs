using CeGames.Web.Models;

namespace CeGames.Tests;

public class VendaTests
{
    // Cada InlineData é um caso: o mesmo teste roda uma vez para cada linha.
    [Theory]
    [InlineData(1, 200, 150, 50)]    // uma unidade
    [InlineData(3, 200, 150, 150)]   // várias unidades
    [InlineData(1, 190, 150, 40)]    // com desconto
    [InlineData(2, 140, 150, -20)]   // com prejuízo
    public void Lucro_considera_todas_as_unidades(int quantidade, int preco, int custo, int lucroEsperado)
    {
        var venda = new Venda { Quantidade = quantidade, PrecoUnitario = preco, CustoUnitario = custo };

        Assert.Equal(lucroEsperado, venda.Lucro);
    }

    [Fact]
    public void Total_multiplica_o_preco_pela_quantidade()
    {
        var venda = new Venda { Quantidade = 3, PrecoUnitario = 199.90m };

        Assert.Equal(599.70m, venda.Total);
    }

    [Fact]
    public void Lucro_nao_muda_quando_o_produto_muda_de_preco()
    {
        var produto = new Produto { Custo = 150m, Preco = 200m };
        var venda = new Venda
        {
            Produto = produto,
            Quantidade = 1,
            PrecoUnitario = produto.Preco,
            CustoUnitario = produto.Custo
        };

        produto.Preco = 500m;
        produto.Custo = 10m;

        Assert.Equal(50m, venda.Lucro);
    }
}
