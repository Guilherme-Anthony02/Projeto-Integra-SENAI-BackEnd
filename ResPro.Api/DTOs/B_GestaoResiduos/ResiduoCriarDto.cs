using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ResPro.Api.DTOs.B_GestaoResiduos;

// Dados enviados pelo front-end para cadastrar um resíduo.
public class ResiduoCriarDto
{
    public IFormFile? Foto { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Informe o usuário responsável pelo cadastro.")]
    public int IdUsuario { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Informe o local de armazenamento.")]
    public int IdLocalArmazenamento { get; set; }

    [Required(ErrorMessage = "Informe o nome do resíduo.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 150 caracteres.")]
    public string Nome { get; set; } = null!;

    [Required(ErrorMessage = "Informe a descrição do resíduo.")]
    [StringLength(255, MinimumLength = 1, ErrorMessage = "A descrição deve ter entre 1 e 255 caracteres.")]
    public string Descricao { get; set; } = null!;

    // PERIGOSO, NAO_PERIGOSO ou NAO_CLASSIFICADO (ver ClassificacoesResiduo).
    [Required(ErrorMessage = "Informe a classificação do resíduo.")]
    public string Classificacao { get; set; } = null!;

    // kg, t, L, m3 ou unidade (ver UnidadesMedida).
    [Required(ErrorMessage = "Informe a unidade de medida.")]
    public string UnidadeMedida { get; set; } = null!;
}

// Dados enviados para atualizar um resíduo.
public class ResiduoAtualizarDto
{
    public IFormFile? Foto { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Informe o local de armazenamento.")]
    public int IdLocalArmazenamento { get; set; }

    [Required(ErrorMessage = "Informe o nome do resíduo.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 150 caracteres.")]
    public string Nome { get; set; } = null!;

    [Required(ErrorMessage = "Informe a descrição do resíduo.")]
    [StringLength(255, MinimumLength = 1, ErrorMessage = "A descrição deve ter entre 1 e 255 caracteres.")]
    public string Descricao { get; set; } = null!;

    [Required(ErrorMessage = "Informe a classificação do resíduo.")]
    public string Classificacao { get; set; } = null!;

    [Required(ErrorMessage = "Informe a unidade de medida.")]
    public string UnidadeMedida { get; set; } = null!;
}

// Filtros opcionais da listagem (enviados na query string).
public class ResiduoFiltroDto
{
    public int? IdEmpresa { get; set; }
    public int? IdLocalArmazenamento { get; set; }
    public string? Classificacao { get; set; }

    // Procura no nome e na descrição.
    public string? Busca { get; set; }

    // Por padrão só aparecem os resíduos ativos.
    public bool IncluirInativos { get; set; }
}

// Dados devolvidos para o front-end.
public class ResiduoRespostaDto
{
    public int IdResiduo { get; set; }
    public int IdUsuario { get; set; }
    public string NomeUsuario { get; set; } = null!;
    public int IdEmpresa { get; set; }
    public int IdLocalArmazenamento { get; set; }
    public string NomeLocalArmazenamento { get; set; } = null!;
    public string Nome { get; set; } = null!;
    public string Descricao { get; set; } = null!;
    public string Classificacao { get; set; } = null!;
    public string UnidadeMedida { get; set; } = null!;
    public DateTime DataCadastro { get; set; }
    public bool Ativo { get; set; }
    public string? ImagemUrl { get; set; }

    // Quantos lotes o resíduo tem e a soma das quantidades iniciais deles.
    public int QuantidadeLotes { get; set; }
    public decimal QuantidadeTotalLotes { get; set; }
}

// Corpo do PATCH que ativa ou inativa (resíduos e locais de armazenamento).
public class AlterarAtivoDto
{
    [Required(ErrorMessage = "Informe se o registro deve ficar ativo.")]
    public bool? Ativo { get; set; }
}
