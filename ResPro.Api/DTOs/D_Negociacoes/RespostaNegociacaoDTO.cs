
using System.ComponentModel.DataAnnotations;

namespace ResPro.Api.DTOs.D_Negociacoes;

public class RespostaNegociacaoDto
{
    public int IdEmpresaResponsavel { get; set; }
}

public class AtualizarPagamentoNegociacaoDto
{
    [Range(1, int.MaxValue)]
    public int IdEmpresaResponsavel { get; set; }

    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal? ValorNegociado { get; set; }

    public string? FormaPagamento { get; set; }
}
