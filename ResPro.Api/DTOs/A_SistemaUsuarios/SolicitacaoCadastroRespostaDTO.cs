namespace ResPro.Api.DTOs.A_SistemaUsuarios;

public class SolicitacaoCadastroRespostaDTO
{
    public int IdEmpresa { get; set; }

    public string RazaoSocial { get; set; } = null!;

    public string? NomeFantasia { get; set; }

    public string Cnpj { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Telefone { get; set; } = null!;

    public string Cep { get; set; } = null!;

    public string Logradouro { get; set; } = null!;

    public string Numero { get; set; } = null!;

    public string Bairro { get; set; } = null!;

    public string Cidade { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public DateTime DataCadastro { get; set; }

    public string Situacao { get; set; } = null!;

    public bool Ativo { get; set; }

    public GestorSolicitacaoDTO? Gestor { get; set; }
}

public class GestorSolicitacaoDTO
{
    public int IdUsuario { get; set; }

    public string Nome { get; set; } = null!;

    public string Cpf { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Telefone { get; set; } = null!;

    public string Cargo { get; set; } = null!;

    public bool Ativo { get; set; }
}