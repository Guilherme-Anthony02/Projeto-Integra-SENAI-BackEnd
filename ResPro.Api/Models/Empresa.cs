namespace ResPro.Api.Models;

public partial class Empresa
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
    public bool? Ativo { get; set; }
    public string Situacao { get; set; } = "PENDENTE";

    // Situação da solicitação da empresa
    public string Situacao { get; set; } = "PENDENTE";

    public virtual ICollection<Destinacao> DestinacoesRecebidas { get; set; } = new List<Destinacao>();
    public virtual ICollection<Destinacao> DestinacoesEnviadas { get; set; } = new List<Destinacao>();
    public virtual ICollection<LocalArmazenamento> LocaisArmazenamento { get; set; } = new List<LocalArmazenamento>();
    public virtual ICollection<Negociacao> Negociacoes { get; set; } = new List<Negociacao>();
    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}