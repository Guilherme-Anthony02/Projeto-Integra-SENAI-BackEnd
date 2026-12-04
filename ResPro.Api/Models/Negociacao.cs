namespace ResPro.Api.Models;

public partial class Negociaco
{
    public int IdNegociacao { get; set; }
    public int IdAnuncio { get; set; }
    public int IdEmpresaSolicitante { get; set; }
    public decimal QuantidadeSolicitada { get; set; }
    public decimal? ValorNegociado { get; set; }
    public DateTime DataSolicitacao { get; set; }
    public DateTime DataConclusao { get; set; }
    public string? FormaPagamento { get; set; }
    public string Status { get; set; } = null!;

    public virtual Anuncio IdAnuncioNavigation { get; set; } = null!;
    public virtual Empresa IdEmpresaSolicitanteNavigation { get; set; } = null!;

    public virtual ICollection<ItensNegociacao> ItensNegociacaos { get; set; } = new List<ItensNegociacao>();
    public virtual ICollection<Mensagen> Mensagens { get; set; } = new List<Mensagen>();
    public virtual ICollection<Destinaco> IdDestinacaos { get; set; } = new List<Destinaco>();
}
