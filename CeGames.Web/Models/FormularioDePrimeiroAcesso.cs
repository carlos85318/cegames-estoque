using System.ComponentModel.DataAnnotations;

namespace CeGames.Web.Models;

public class FormularioDePrimeiroAcesso
{
    public const int TamanhoMinimoDaSenha = 8;

    [Display(Name = "E-mail")]
    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Crie uma senha.")]
    [StringLength(100, MinimumLength = TamanhoMinimoDaSenha, ErrorMessage = "A senha deve ter entre {2} e {1} caracteres.")]
    [DataType(DataType.Password)]
    public string Senha { get; set; } = "";

    [Display(Name = "Repita a senha")]
    [Required(ErrorMessage = "Repita a senha.")]
    [Compare(nameof(Senha), ErrorMessage = "As senhas não são iguais.")]
    [DataType(DataType.Password)]
    public string ConfirmacaoDaSenha { get; set; } = "";
}
