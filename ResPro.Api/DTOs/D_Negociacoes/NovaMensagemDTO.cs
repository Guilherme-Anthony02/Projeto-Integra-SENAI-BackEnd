
namespace ResPro.Api.DTOs.D_Negociacoes;

// Dados enviados para cadastrar uma mensagem.
public class NovaMensagemDto
{
    public int IdNegociacao { get; set; }
    public int IdUsuario { get; set; }
    public string Conteudo { get; set; } = string.Empty;
}
