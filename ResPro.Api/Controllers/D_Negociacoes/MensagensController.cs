
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using ResPro.Api.Constantes;
using ResPro.Api.Data;
using ResPro.Api.DTOs.D_Negociacoes;
using ResPro.Api.Models;

namespace ResPro.Api.Controllers.D_Negociacoes;

[ApiController]
[Route(RotasApi.Mensagens)]
public class MensagensController : ControllerBase
{
    private readonly ResiControlContext _context;

    public MensagensController(ResiControlContext context)
    {
        _context = context;
    }

    // GET: api/mensagens/negociacao/1?idUsuario=2
    [HttpGet("negociacao/{idNegociacao:int}")]
    public async Task<ActionResult<IEnumerable<MensagemConsultaDto>>>
        ListarPorNegociacao(int idNegociacao, int idUsuario)
    {
        var negociacao = await BuscarNegociacao(idNegociacao);

        if (negociacao == null)
            return NotFound("Negociação não encontrada.");

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

        if (usuario == null)
            return NotFound("Usuário não encontrado.");

        if (!UsuarioParticipaDaNegociacao(usuario, negociacao))
            return Forbid();

        var mensagens = await _context.Mensagens
            .AsNoTracking()
            .Where(m => m.IdNegociacao == idNegociacao)
            .OrderBy(m => m.DataEnvio)
            .Select(m => new MensagemConsultaDto
            {
                IdMensagem = m.IdMensagem,
                IdNegociacao = m.IdNegociacao,
                IdUsuario = m.IdUsuario,
                NomeUsuario = m.Usuario.Nome,
                Conteudo = m.Conteudo,
                DataEnvio = m.DataEnvio
            })
            .ToListAsync();

        return Ok(mensagens);
    }

    // POST: api/mensagens
    [HttpPost]
    public async Task<IActionResult> Enviar(NovaMensagemDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Conteudo))
            return BadRequest("A mensagem não pode estar vazia.");

        var negociacao = await BuscarNegociacao(dto.IdNegociacao);

        if (negociacao == null)
            return NotFound("Negociação não encontrada.");

        if (negociacao.Status != StatusNegociacao.Pendente &&
            negociacao.Status != StatusNegociacao.Aceita)
            return BadRequest("Não é possível enviar mensagens nesta negociação.");

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.IdUsuario == dto.IdUsuario);

        if (usuario == null)
            return NotFound("Usuário não encontrado.");

        if (!UsuarioParticipaDaNegociacao(usuario, negociacao))
            return Forbid();

        var mensagem = new Mensagem
        {
            IdNegociacao = dto.IdNegociacao,
            IdUsuario = dto.IdUsuario,
            Conteudo = dto.Conteudo.Trim(),
            DataEnvio = DateTime.Now
        };

        _context.Mensagens.Add(mensagem);
        await _context.SaveChangesAsync();

        var resposta = new MensagemConsultaDto
        {
            IdMensagem = mensagem.IdMensagem,
            IdNegociacao = mensagem.IdNegociacao,
            IdUsuario = mensagem.IdUsuario,
            NomeUsuario = usuario.Nome,
            Conteudo = mensagem.Conteudo,
            DataEnvio = mensagem.DataEnvio
        };

        return Ok(resposta);
    }

    // Busca a negociação e a empresa responsável pelo anúncio.
    private async Task<Negociacao?> BuscarNegociacao(int idNegociacao)
    {
        return await _context.Negociacoes
            .Include(n => n.Anuncio)
                .ThenInclude(a => a.Lote)
                    .ThenInclude(l => l.Residuo)
                        .ThenInclude(r => r.LocalArmazenamento)
                            .ThenInclude(l => l.Empresa)
            .FirstOrDefaultAsync(n => n.IdNegociacao == idNegociacao);
    }

    // Verifica se o usuário pertence a uma das empresas envolvidas.
    private static bool UsuarioParticipaDaNegociacao(
        Usuario usuario,
        Negociacao negociacao)
    {
        var idEmpresaAnunciante =
            negociacao.Anuncio.Lote.Residuo
                .LocalArmazenamento.Empresa.IdEmpresa;

        return usuario.IdEmpresa == negociacao.IdEmpresaSolicitante ||
               usuario.IdEmpresa == idEmpresaAnunciante;
    }
}
