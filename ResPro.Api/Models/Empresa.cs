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

    public virtual ICollection<Destinaco> DestinacoIdEmpresaDestinatariaNavigations { get; set; } = new List<Destinaco>();
    public virtual ICollection<Destinaco> DestinacoIdEmpresaRemetenteNavigations { get; set; } = new List<Destinaco>();
    public virtual ICollection<LocaisArmazenamento> LocaisArmazenamentos { get; set; } = new List<LocaisArmazenamento>();
    public virtual ICollection<Negociaco> Negociacos { get; set; } = new List<Negociaco>();
    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
