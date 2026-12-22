using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace CeGames.Web.Models;

public class Produto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do produto.")]
    [StringLength(120, ErrorMessage = "O nome pode ter no máximo {1} caracteres.")]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Informe a plataforma.")]
    [StringLength(40, ErrorMessage = "A plataforma pode ter no máximo {1} caracteres.")]
    public string Plataforma { get; set; } = "";

    [Precision(10, 2)]
    [Range(0, 99999.99, ErrorMessage = "O custo deve ficar entre {1} e {2}.")]
    public decimal Custo { get; set; }

    [Display(Name = "Preço de venda")]
    [Precision(10, 2)]
    [Range(0.01, 99999.99, ErrorMessage = "O preço deve ficar entre {1} e {2}.")]
    public decimal Preco { get; set; }

    [Range(0, 99999, ErrorMessage = "A quantidade deve ficar entre {1} e {2}.")]
    public int Quantidade { get; set; }

    // Produto fora de linha é desativado, e não excluído, para manter o histórico de vendas.
    public bool Ativo { get; set; } = true;

    // Calculado na hora. Sem "set", o Entity Framework não cria coluna para ele.
    public decimal LucroUnitario => Preco - Custo;
}
