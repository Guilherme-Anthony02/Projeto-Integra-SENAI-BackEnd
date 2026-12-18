namespace ResPro.Api.DTOs.A_SistemaUsuarios;

public class UsuarioRespostaDTO
{
    public int IdUsuario { get; set; }

    public int IdEmpresa { get; set; }

    public string Nome { get; set; } = null!;

    public string Cpf { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Telefone { get; set; } = null!;

    public string Cargo { get; set; } = null!;

    public DateTime DataCadastro { get; set; }

    public bool Ativo { get; set; }

    public bool PodeAnunciar { get; set; }
}