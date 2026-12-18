using System.ComponentModel.DataAnnotations;

namespace ResPro.Api.DTOs.A_SistemaUsuarios;

public class EmpresaCadastroDTO
{
    [Required]
    [MaxLength(150)]
    public string RazaoSocial { get; set; } = null!;

    [MaxLength(150)]
    public string? NomeFantasia { get; set; }

    [Required]
    [RegularExpression(@"^[0-9]{14}$")]
    public string Cnpj { get; set; } = null!;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string Telefone { get; set; } = null!;

    [Required]
    [RegularExpression(@"^[0-9]{8}$")]
    public string Cep { get; set; } = null!;

    [Required]
    [MaxLength(150)]
    public string Logradouro { get; set; } = null!;

    [Required]
    [MaxLength(10)]
    public string Numero { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Bairro { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Cidade { get; set; } = null!;

    [Required]
    [StringLength(2, MinimumLength = 2)]
    public string Estado { get; set; } = null!;
}