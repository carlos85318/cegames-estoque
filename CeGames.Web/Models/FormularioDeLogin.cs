using System.ComponentModel.DataAnnotations;

namespace CeGames.Web.Models;

public class FormularioDeLogin
{
    [Display(Name = "E-mail")]
    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Informe a senha.")]
    [DataType(DataType.Password)]
    public string Senha { get; set; } = "";

    [Display(Name = "Continuar conectado")]
    public bool Lembrar { get; set; }
}
