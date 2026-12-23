using CeGames.Web.Models;

namespace CeGames.Tests;

public class HorarioDeBrasiliaTests
{
    [Fact]
    public void Venda_na_noite_do_dia_31_continua_em_dezembro()
    {
        // 22h do dia 31 em Brasília já é 1h do dia 1º em UTC.
        var venda = new Venda { DataUtc = new DateTime(2027, 1, 1, 1, 0, 0, DateTimeKind.Utc) };

        Assert.Equal(new DateTime(2026, 12, 31, 22, 0, 0), venda.DataLocal);
    }

    [Fact]
    public void Inicio_do_mes_em_Brasilia_e_3h_em_UTC()
    {
        var inicioDoMes = new DateTime(2026, 12, 1);

        Assert.Equal(new DateTime(2026, 12, 1, 3, 0, 0), HorarioDeBrasilia.ParaUtc(inicioDoMes));
    }
}
