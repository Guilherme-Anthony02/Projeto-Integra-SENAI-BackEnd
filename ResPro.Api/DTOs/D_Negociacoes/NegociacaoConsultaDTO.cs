namespace ResPro.Api.DTOs.D_Negociacoes;

// Dados de uma negociação para consulta.
public class NegociacaoConsultaDto
{
    public int IdNegociacao { get; set; }
    public int IdAnuncio { get; set; }
    public string TituloAnuncio { get; set; } = null!;

    public int IdEmpresaSolicitante { get; set; }
    public string NomeEmpresaSolicitante { get; set; } = null!;
    public int IdEmpresaAnunciante { get; set; }
    public string NomeEmpresaAnunciante { get; set; } = null!;
    public string UnidadeMedida { get; set; } = null!;

    public decimal QuantidadeSolicitada { get; set; }
    public decimal? ValorNegociado { get; set; }

    public string? FormaPagamento { get; set; }
    public string Status { get; set; } = null!;

    public DateTime DataSolicitacao { get; set; }
    public DateTime? DataConclusao { get; set; }
    public bool ConfirmacaoAnunciante { get; set; }
    public bool ConfirmacaoSolicitante { get; set; }
}