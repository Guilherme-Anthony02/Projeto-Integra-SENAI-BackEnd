namespace ResPro.Api.DTOs.D_Negociacoes;
 

public class DestinacaoConsultaDto
{
    public int IdDestinacao { get; set; }

    public int IdEmpresaRemetente { get; set; }
    public string NomeEmpresaRemetente { get; set; } = null!;

    public int IdEmpresaDestinataria { get; set; }
    public string NomeEmpresaDestinataria { get; set; } = null!;

    public string TipoDestinacao { get; set; } = null!;
    public DateTime DataDestinacao { get; set; }

    public List<int> IdsNegociacoes { get; set; } = new();
}