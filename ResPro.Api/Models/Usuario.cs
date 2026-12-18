namespace ResPro.Api.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }
    public int IdEmpresa { get; set; }
    public string Nome { get; set; } = null!;
    public string Cpf { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Senha { get; set; } = null!;
    public string Telefone { get; set; } = null!;
    public string Cargo { get; set; } = null!;
    public DateTime DataCadastro { get; set; }
    public bool? Ativo { get; set; }
    public bool PodeAnunciar { get; set; } = false;

    // Permissão individual para publicar anúncios
    public bool PodeAnunciar { get; set; } = false;

    public virtual Empresa Empresa { get; set; } = null!;

    public virtual ICollection<Mensagem> Mensagens { get; set; } = new List<Mensagem>();
    public virtual ICollection<Residuo> Residuos { get; set; } = new List<Residuo>();
}