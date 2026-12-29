namespace ResPro.Api.Models;

public partial class Residuo
{
    public int IdResiduo { get; set; }
    public int IdUsuario { get; set; }
    public int IdLocalArmazenamento { get; set; }
    public string Nome { get; set; } = null!;
    public string Descricao { get; set; } = null!;
    public string Classificacao { get; set; } = null!;
    public string UnidadeMedida { get; set; } = null!;
    public string? ImagemUrl { get; set; }
    public DateTime DataCadastro { get; set; }
    public bool? Ativo { get; set; }

    public virtual Usuario Usuario { get; set; } = null!;
    public virtual LocalArmazenamento LocalArmazenamento { get; set; } = null!;

    public virtual ICollection<LoteResiduo> LotesResiduos { get; set; } = new List<LoteResiduo>();
}