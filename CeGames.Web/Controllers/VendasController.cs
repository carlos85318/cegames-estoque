using CeGames.Web.Data;
using CeGames.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CeGames.Web.Controllers;

public class VendasController(AppDbContext db) : Controller
{
    private const int LimiteDaLista = 100;

    public async Task<IActionResult> Index()
    {
        var vendas = await db.Vendas
            .AsNoTracking()
            .Include(v => v.Produto)
            .OrderByDescending(v => v.DataUtc)
            .Take(LimiteDaLista)
            .ToListAsync();

        return View(vendas);
    }

    public async Task<IActionResult> Nova(int produtoId)
    {
        var produto = await BuscarProdutoAtivo(produtoId);
        if (produto is null)
        {
            return NotFound();
        }

        return View(new NovaVenda
        {
            ProdutoId = produto.Id,
            PrecoUnitario = produto.Preco,
            Produto = produto
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Nova(NovaVenda formulario)
    {
        var produto = await BuscarProdutoAtivo(formulario.ProdutoId);
        if (produto is null)
        {
            return NotFound();
        }

        formulario.Produto = produto;
        if (!ModelState.IsValid)
        {
            return View(formulario);
        }

        // Transação: ou baixa o estoque e grava a venda, ou não faz nenhum dos dois.
        await using var transacao = await db.Database.BeginTransactionAsync();

        // O banco só baixa o estoque se ainda houver quantidade suficiente neste instante.
        var produtosAtualizados = await db.Produtos
            .Where(p => p.Id == produto.Id && p.Ativo && p.Quantidade >= formulario.Quantidade)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.Quantidade, p => p.Quantidade - formulario.Quantidade));

        if (produtosAtualizados == 0)
        {
            ModelState.AddModelError(nameof(formulario.Quantidade), "Não há estoque suficiente para esta venda.");
            return View(formulario);
        }

        db.Vendas.Add(new Venda
        {
            DataUtc = DateTime.UtcNow,
            ProdutoId = produto.Id,
            Quantidade = formulario.Quantidade,
            PrecoUnitario = formulario.PrecoUnitario,
            CustoUnitario = produto.Custo
        });
        await db.SaveChangesAsync();
        await transacao.CommitAsync();

        TempData["Mensagem"] = $"Venda de {produto.Nome} registrada.";
        return RedirectToAction(nameof(Index));
    }

    private Task<Produto?> BuscarProdutoAtivo(int id)
    {
        return db.Produtos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id && p.Ativo);
    }
}
