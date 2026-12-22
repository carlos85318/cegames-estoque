using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CeGames.Web.Models;

// Representa o formulário de venda. Não vira tabela no banco.
public class NovaVenda
{
    public int ProdutoId { get; set; }

    [Range(1, 99999, ErrorMessage = "A quantidade deve ficar entre {1} e {2}.")]
    public int Quantidade { get; set; } = 1;

    [Display(Name = "Preço por unidade")]
    [Range(0.01, 99999.99, ErrorMessage = "O preço deve ficar entre {1} e {2}.")]
    public decimal PrecoUnitario { get; set; }

    // Usado só para mostrar os dados na tela. O formulário não consegue preencher.
    [BindNever]
    public Produto? Produto { get; set; }
}
