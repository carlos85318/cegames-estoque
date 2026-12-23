using CeGames.Web.Models;

namespace CeGames.Tests;

public class ProdutoTests
{
    [Fact]
    public void LucroUnitario_e_o_preco_menos_o_custo()
    {
        var produto = new Produto { Custo = 150.50m, Preco = 200m };

        Assert.Equal(49.50m, produto.LucroUnitario);
    }

    [Fact]
    public void LucroUnitario_fica_negativo_quando_o_preco_e_menor_que_o_custo()
    {
        var produto = new Produto { Custo = 200m, Preco = 180m };

        Assert.Equal(-20m, produto.LucroUnitario);
    }
}
