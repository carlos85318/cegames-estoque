using CeGames.Web.Models;

namespace CeGames.Tests;

public class PainelDoMesTests
{
    [Fact]
    public void Totais_somam_todos_os_produtos()
    {
        var painel = new PainelDoMes
        {
            Produtos =
            [
                new ResumoDoProduto { Vendas = 3, TotalVendido = 590m, Lucro = 140m },
                new ResumoDoProduto { Vendas = 1, TotalVendido = 180m, Lucro = -20m }
            ]
        };

        Assert.Equal(4, painel.Vendas);
        Assert.Equal(770m, painel.TotalVendido);
        Assert.Equal(120m, painel.Lucro);
    }

    [Fact]
    public void Mes_sem_vendas_mostra_tudo_zerado()
    {
        var painel = new PainelDoMes();

        Assert.Equal(0, painel.Vendas);
        Assert.Equal(0m, painel.TotalVendido);
        Assert.Equal(0m, painel.Lucro);
    }
}
