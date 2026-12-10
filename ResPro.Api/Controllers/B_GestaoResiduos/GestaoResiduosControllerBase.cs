using Microsoft.AspNetCore.Mvc;
using ResPro.Api.Services.B_GestaoResiduos;

namespace ResPro.Api.Controllers.B_GestaoResiduos;

// Base dos Controllers do módulo B: converte o erro de um Service no código HTTP certo.
public abstract class GestaoResiduosControllerBase : ControllerBase
{
    protected ActionResult Falha(ResultadoServico resultado)
    {
        return resultado.Tipo switch
        {
            TipoErro.NaoEncontrado => Problem(
                detail: resultado.Erro, statusCode: StatusCodes.Status404NotFound, title: "Não encontrado"),
            TipoErro.Conflito => Problem(
                detail: resultado.Erro, statusCode: StatusCodes.Status409Conflict, title: "Operação não permitida"),
            _ => Problem(
                detail: resultado.Erro, statusCode: StatusCodes.Status400BadRequest, title: "Dados inválidos")
        };
    }
}
