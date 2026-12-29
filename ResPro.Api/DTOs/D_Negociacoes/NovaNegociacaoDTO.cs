namespace ResPro.Api.DTOs.D_Negociacoes;

// Dados enviados para solicitar uma negociação.
public class NovaNegociacaoDto
{
    public int IdAnuncio { get; set; }
    public int IdEmpresaSolicitante { get; set; }
    public decimal QuantidadeSolicitada { get; set; }
    public decimal? ValorNegociado { get; set; }
    public string? FormaPagamento { get; set; }
}