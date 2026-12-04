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
    public DateTime DataCadastro { get; set; }
    public bool? Ativo { get; set; }

    public virtual LocaisArmazenamento IdLocalArmazenamentoNavigation { get; set; } = null!;
    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<Imagen> Imagens { get; set; } = new List<Imagen>();
    public virtual ICollection<LotesResiduo> LotesResiduos { get; set; } = new List<LotesResiduo>();
}
