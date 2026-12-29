
namespace ResPro.Api.DTOs.D_Negociacoes;

// Dados de uma mensagem para consulta.
public class MensagemConsultaDto
{
    public int IdMensagem { get; set; }
    public int IdNegociacao { get; set; }
    public int IdUsuario { get; set; }
    public string NomeUsuario { get; set; } = null!;
    public string Conteudo { get; set; } = null!;
    public DateTime DataEnvio { get; set; }
}
