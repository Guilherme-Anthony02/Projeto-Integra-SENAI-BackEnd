using System.ComponentModel.DataAnnotations;

namespace ResPro.Api.DTOs.A_SistemaUsuarios;

public class SolicitacaoCadastroDTO
{
    [Required]
    public EmpresaCadastroDTO Empresa { get; set; } = null!;

    [Required]
    public GestorCadastroDTO Gestor { get; set; } = null!;
}