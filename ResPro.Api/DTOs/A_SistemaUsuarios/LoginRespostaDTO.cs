namespace ResPro.Api.DTOs.A_SistemaUsuarios;

public class LoginRespostaDTO
{
    public string Mensagem { get; set; } = null!;

    public string Token { get; set; } = null!;

    public int IdUsuario { get; set; }

    public int? IdEmpresa { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Cargo { get; set; } = null!;

    public bool PodeAnunciar { get; set; }

    public DateTime Expiracao { get; set; }
}