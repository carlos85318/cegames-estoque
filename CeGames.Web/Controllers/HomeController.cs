using System.Diagnostics;
using CeGames.Web.Data;
using CeGames.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CeGames.Web.Controllers;

public class HomeController(AppDbContext db) : Controller
{
    private const int LimiteDeEstoqueBaixo = 2;

    public async Task<IActionResult> Index(int? ano, int? mes)
    {
        var hoje = HorarioDeBrasilia.Agora;
        var mesAtual = new DateTime(hoje.Year, hoje.Month, 1);

        // Sem mês no endereço, ou com um mês inválido, mostra o atual.
        var mesEscolhido = ano is >= 2000 and <= 2100 && mes is >= 1 and <= 12
            ? new DateTime(ano.Value, mes.Value, 1)
            : mesAtual;

        var inicio = HorarioDeBrasilia.ParaUtc(mesEscolhido);
        var fim = HorarioDeBrasilia.ParaUtc(mesEscolhido.AddMonths(1));

        // O agrupamento e as somas são feitos pelo SQL Server, e não na memória do site.
        var produtos = await db.Vendas
            .AsNoTracking()
            .Where(v => v.DataUtc >= inicio && v.DataUtc < fim)
            .GroupBy(v => new { v.ProdutoId, v.Produto.Nome })
            .Select(g => new ResumoDoProduto
            {
                Nome = g.Key.Nome,
                Vendas = g.Count(),
                Unidades = g.Sum(v => v.Quantidade),
                TotalVendido = g.Sum(v => v.PrecoUnitario * v.Quantidade),
                Lucro = g.Sum(v => (v.PrecoUnitario - v.CustoUnitario) * v.Quantidade)
            })
            .OrderByDescending(r => r.Lucro)
            .ToListAsync();

        var estoqueBaixo = await db.Produtos
            .AsNoTracking()
            .Where(p => p.Ativo && p.Quantidade <= LimiteDeEstoqueBaixo)
            .OrderBy(p => p.Quantidade)
            .ThenBy(p => p.Nome)
            .ToListAsync();

        return View(new PainelDoMes
        {
            Mes = mesEscolhido,
            EhMesAtual = mesEscolhido == mesAtual,
            Produtos = produtos,
            EstoqueBaixo = estoqueBaixo
        });
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
