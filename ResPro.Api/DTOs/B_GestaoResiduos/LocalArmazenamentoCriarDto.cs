using System.ComponentModel.DataAnnotations;

namespace ResPro.Api.DTOs.B_GestaoResiduos;

// Dados enviados para cadastrar um local de armazenamento.
public class LocalArmazenamentoCriarDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Informe a empresa.")]
    public int IdEmpresa { get; set; }

    [Required(ErrorMessage = "Informe o nome do local.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres.")]
    public string Nome { get; set; } = null!;

    [Required(ErrorMessage = "Informe a descrição do local.")]
    [StringLength(255, MinimumLength = 1, ErrorMessage = "A descrição deve ter entre 1 e 255 caracteres.")]
    public string Descricao { get; set; } = null!;
}

// Dados enviados para atualizar um local de armazenamento.
public class LocalArmazenamentoAtualizarDto
{
    [Required(ErrorMessage = "Informe o nome do local.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres.")]
    public string Nome { get; set; } = null!;

    [Required(ErrorMessage = "Informe a descrição do local.")]
    [StringLength(255, MinimumLength = 1, ErrorMessage = "A descrição deve ter entre 1 e 255 caracteres.")]
    public string Descricao { get; set; } = null!;
}

// Filtros opcionais da listagem (enviados na query string).
public class LocalArmazenamentoFiltroDto
{
    public int? IdEmpresa { get; set; }

    // Procura no nome e na descrição.
    public string? Busca { get; set; }

    // Por padrão só aparecem os locais ativos.
    public bool IncluirInativos { get; set; }
}

// Dados devolvidos para o front-end.
public class LocalArmazenamentoRespostaDto
{
    public int IdLocal { get; set; }
    public int IdEmpresa { get; set; }
    public string Nome { get; set; } = null!;
    public string Descricao { get; set; } = null!;
    public bool Ativo { get; set; }

    // Quantidade de resíduos ativos guardados neste local.
    public int QuantidadeResiduos { get; set; }
}
