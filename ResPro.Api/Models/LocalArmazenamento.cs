namespace ResPro.Api.Models;

public partial class LocalArmazenamento
{
    public int IdLocal { get; set; }
    public int IdEmpresa { get; set; }
    public string Nome { get; set; } = null!;
    public string Descricao { get; set; } = null!;
    public bool? Ativo { get; set; }

    public virtual Empresa Empresa { get; set; } = null!;

    public virtual ICollection<LoteResiduo> LotesResiduos { get; set; } = new List<LoteResiduo>();
}
