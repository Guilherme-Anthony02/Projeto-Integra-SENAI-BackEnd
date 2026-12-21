namespace ResPro.Api.Models;

// Entidade responsável pelas negociações entre empresas.
public partial class Negociacao
{
    public int IdNegociacao { get; set; }
    public int IdAnuncio { get; set; }
    public int IdEmpresaSolicitante { get; set; }
    public decimal QuantidadeSolicitada { get; set; }
    public decimal? ValorNegociado { get; set; }
    public DateTime DataSolicitacao { get; set; }
    public DateTime? DataConclusao { get; set; }
    public string? FormaPagamento { get; set; }
    public string Status { get; set; } = null!;
    public bool ConfirmacaoAnunciante { get; set; }
    public bool ConfirmacaoSolicitante { get; set; }

    public virtual Anuncio Anuncio { get; set; } = null!;
    public virtual Empresa EmpresaSolicitante { get; set; } = null!;

    public virtual ICollection<ItemNegociacao> ItensNegociacao { get; set; } = new List<ItemNegociacao>();
    public virtual ICollection<Mensagem> Mensagens { get; set; } = new List<Mensagem>();
    public virtual ICollection<Destinacao> Destinacoes { get; set; } = new List<Destinacao>();
}