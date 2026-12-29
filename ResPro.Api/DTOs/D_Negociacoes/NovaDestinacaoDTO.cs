namespace ResPro.Api.DTOs.D_Negociacoes;


public class NovaDestinacaoDto
{
    public int IdEmpresaRemetente { get; set; }

    public int IdEmpresaDestinataria { get; set; }

    public string TipoDestinacao { get; set; } = null!;

    public DateTime? DataDestinacao { get; set; }

    public List<int> IdsNegociacoes { get; set; } = new();
}