using CeGames.Web.Data;
using CeGames.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CeGames.Web.Controllers;

public class ProdutosController(AppDbContext db) : Controller
{
    // Só estes campos são aceitos do formulário. Id e Ativo não podem ser alterados por ele.
    private const string CamposDoFormulario = "Nome,Plataforma,Custo,Preco,Quantidade";

    public async Task<IActionResult> Index(bool inativos = false)
    {
        var produtos = await db.Produtos
            .AsNoTracking()
            .Where(p => p.Ativo == !inativos)
            .OrderBy(p => p.Nome)
            .ToListAsync();

        ViewData["Inativos"] = inativos;
        return View(produtos);
    }

    public IActionResult Novo()
    {
        return View(new Produto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Novo([Bind(CamposDoFormulario)] Produto produto)
    {
        if (!ModelState.IsValid)
        {
            return View(produto);
        }

        db.Produtos.Add(produto);
        await db.SaveChangesAsync();

        TempData["Mensagem"] = $"{produto.Nome} foi cadastrado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var produto = await db.Produtos.FindAsync(id);
        return produto is null ? NotFound() : View(produto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, [Bind(CamposDoFormulario)] Produto dados)
    {
        var produto = await db.Produtos.FindAsync(id);
        if (produto is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(dados);
        }

        produto.Nome = dados.Nome;
        produto.Plataforma = dados.Plataforma;
        produto.Custo = dados.Custo;
        produto.Preco = dados.Preco;
        produto.Quantidade = dados.Quantidade;
        await db.SaveChangesAsync();

        TempData["Mensagem"] = $"{produto.Nome} foi atualizado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AlternarStatus(int id)
    {
        var produto = await db.Produtos.FindAsync(id);
        if (produto is null)
        {
            return NotFound();
        }

        produto.Ativo = !produto.Ativo;
        await db.SaveChangesAsync();

        TempData["Mensagem"] = $"{produto.Nome} foi {(produto.Ativo ? "reativado" : "desativado")}.";
        return RedirectToAction(nameof(Index));
    }
}
