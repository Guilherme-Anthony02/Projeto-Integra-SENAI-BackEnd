
namespace ResPro.Api.DTOs.D_Negociacoes;

// Dados de um item vinculado à negociação.
public class ItemNegociacaoConsultaDto
{
    public int IdItem { get; set; }
    public int IdNegociacao { get; set; }
    public int IdLote { get; set; }
    public string NomeResiduo { get; set; } = null!;
    public string UnidadeMedida { get; set; } = null!;
    public decimal Quantidade { get; set; }
}
