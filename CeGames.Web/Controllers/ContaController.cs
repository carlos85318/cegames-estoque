using CeGames.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CeGames.Web.Controllers;

// AllowAnonymous: estas são as únicas telas que abrem sem login.
[AllowAnonymous]
public class ContaController(
    UserManager<IdentityUser> usuarios,
    SignInManager<IdentityUser> acesso,
    IWebHostEnvironment ambiente) : Controller
{
    public async Task<IActionResult> Entrar()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        if (await PodeCriarPrimeiroAcesso())
        {
            return RedirectToAction(nameof(PrimeiroAcesso));
        }

        return View(new FormularioDeLogin());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Entrar(FormularioDeLogin formulario, string? returnUrl)
    {
        if (!ModelState.IsValid)
        {
            return View(formulario);
        }

        // lockoutOnFailure: depois de várias senhas erradas, a conta fica bloqueada por alguns minutos.
        var resultado = await acesso.PasswordSignInAsync(
            formulario.Email, formulario.Senha, formulario.Lembrar, lockoutOnFailure: true);

        if (!resultado.Succeeded)
        {
            // A mensagem é a mesma em todos os casos, para não revelar quais e-mails existem.
            ModelState.AddModelError("", "Não foi possível entrar. Confira o e-mail e a senha. Depois de 5 erros, espere 5 minutos.");
            return View(formulario);
        }

        // Só volta para endereços deste site. Evita links que levem a páginas falsas.
        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sair()
    {
        await acesso.SignOutAsync();
        return RedirectToAction(nameof(Entrar));
    }

    public async Task<IActionResult> PrimeiroAcesso()
    {
        return await PodeCriarPrimeiroAcesso()
            ? View(new FormularioDePrimeiroAcesso())
            : RedirectToAction(nameof(Entrar));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PrimeiroAcesso(FormularioDePrimeiroAcesso formulario)
    {
        if (!await PodeCriarPrimeiroAcesso())
        {
            return RedirectToAction(nameof(Entrar));
        }

        if (!ModelState.IsValid)
        {
            return View(formulario);
        }

        var usuario = new IdentityUser { UserName = formulario.Email, Email = formulario.Email };
        var resultado = await usuarios.CreateAsync(usuario, formulario.Senha);
        if (!resultado.Succeeded)
        {
            foreach (var erro in resultado.Errors)
            {
                ModelState.AddModelError("", erro.Description);
            }

            return View(formulario);
        }

        await acesso.SignInAsync(usuario, isPersistent: false);
        return RedirectToAction("Index", "Home");
    }

    // Só no PC de desenvolvimento e enquanto não existe nenhum usuário.
    // No site publicado, ninguém consegue criar conta por esta tela.
    private async Task<bool> PodeCriarPrimeiroAcesso()
    {
        return ambiente.IsDevelopment() && !await usuarios.Users.AnyAsync();
    }
}
