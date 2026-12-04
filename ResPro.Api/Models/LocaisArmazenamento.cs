namespace ResPro.Api.Models;

public partial class LocaisArmazenamento
{
    public int IdLocal { get; set; }
    public int IdEmpresa { get; set; }
    public string Nome { get; set; } = null!;
    public string Descricao { get; set; } = null!;
    public bool? Ativo { get; set; }

    public virtual Empresa IdEmpresaNavigation { get; set; } = null!;

    public virtual ICollection<Residuo> Residuos { get; set; } = new List<Residuo>();
}
