
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using ResPro.Api.Data;
using ResPro.Api.Models;
using ResPro.Api.DTOs.A_SistemaUsuarios;

namespace ResPro.Api.Services.A_SistemaUsuarios;

public class SolicitacaoCadastroService
{
    private readonly ResiControlContext _context;
    private readonly PasswordHasher<Usuario> _passwordHasher;

    public SolicitacaoCadastroService(ResiControlContext context)
    {
        _context = context;
        _passwordHasher = new PasswordHasher<Usuario>();
    }

    public async Task<int> CadastrarAsync(
        SolicitacaoCadastroDTO dados)
    {
        // Validar CNPJ
        if (!ValidarCnpj(dados.Empresa.Cnpj))
        {
            throw new ArgumentException("CNPJ inválido.");
        }

        // Validar CPF
        if (!ValidarCpf(dados.Gestor.Cpf))
        {
            throw new ArgumentException("CPF inválido.");
        }

        // Verificar se o CNPJ já está cadastrado
        bool cnpjExiste = await _context.Empresas
            .AnyAsync(e => e.Cnpj == dados.Empresa.Cnpj);

        if (cnpjExiste)
        {
            throw new InvalidOperationException(
                "Este CNPJ já está cadastrado.");
        }

        // Verificar se o CPF já está cadastrado
        bool cpfExiste = await _context.Usuarios
            .AnyAsync(u => u.Cpf == dados.Gestor.Cpf);

        if (cpfExiste)
        {
            throw new InvalidOperationException(
                "Este CPF já está cadastrado.");
        }

        // Verificar se o e-mail do gestor já está cadastrado
        bool emailExiste = await _context.Usuarios
            .AnyAsync(u => u.Email == dados.Gestor.Email);

        if (emailExiste)
        {
            throw new InvalidOperationException(
                "Este e-mail já está cadastrado.");
        }

        // Iniciar transação
        await using var transacao =
            await _context.Database.BeginTransactionAsync();

        try
        {
            // Criar empresa
            var empresa = new Empresa
            {
                RazaoSocial = dados.Empresa.RazaoSocial.Trim(),
                NomeFantasia = dados.Empresa.NomeFantasia?.Trim(),
                Cnpj = dados.Empresa.Cnpj,
                Email = dados.Empresa.Email.Trim(),
                Telefone = dados.Empresa.Telefone,
                Cep = dados.Empresa.Cep,
                Logradouro = dados.Empresa.Logradouro.Trim(),
                Numero = dados.Empresa.Numero.Trim(),
                Bairro = dados.Empresa.Bairro.Trim(),
                Cidade = dados.Empresa.Cidade.Trim(),
                Estado = dados.Empresa.Estado.ToUpperInvariant(),
                DataCadastro = DateTime.Now,
                Situacao = "PENDENTE",
                Ativo = false
            };

            _context.Empresas.Add(empresa);

            await _context.SaveChangesAsync();

            // Criar gestor vinculado à empresa
            var gestor = new Usuario
            {
                IdEmpresa = empresa.IdEmpresa,
                Nome = dados.Gestor.Nome.Trim(),
                Cpf = dados.Gestor.Cpf,
                Email = dados.Gestor.Email.Trim(),
                Telefone = dados.Gestor.Telefone,
                Cargo = "GESTOR",
                DataCadastro = DateTime.Now,
                Ativo = false,
                PodeAnunciar = false
            };

            // Gerar hash seguro da senha
            gestor.Senha = _passwordHasher.HashPassword(
                gestor,
                dados.Gestor.Senha
            );

            _context.Usuarios.Add(gestor);

            await _context.SaveChangesAsync();

            // Confirmar os dois cadastros
            await transacao.CommitAsync();

            return empresa.IdEmpresa;
        }
        catch
        {
            // Desfazer alterações em caso de erro
            await transacao.RollbackAsync();
            throw;
        }
    }

    // ==========================================
    // CONSULTAR SOLICITAÇÕES
    // ==========================================

    private IQueryable<SolicitacaoCadastroRespostaDTO>
        ConsultarSolicitacoes()
    {
        return _context.Empresas
            .AsNoTracking()
            .Select(e => new SolicitacaoCadastroRespostaDTO
            {
                IdEmpresa = e.IdEmpresa,
                RazaoSocial = e.RazaoSocial,
                NomeFantasia = e.NomeFantasia,
                Cnpj = e.Cnpj,
                Email = e.Email,
                Telefone = e.Telefone,
                Cep = e.Cep,
                Logradouro = e.Logradouro,
                Numero = e.Numero,
                Bairro = e.Bairro,
                Cidade = e.Cidade,
                Estado = e.Estado,
                DataCadastro = e.DataCadastro,
                Situacao = e.Situacao,
                Ativo = e.Ativo == true,

                Gestor = e.Usuarios
                    .Where(u => u.Cargo == "GESTOR")
                    .OrderBy(u => u.IdUsuario)
                    .Select(u => new GestorSolicitacaoDTO
                    {
                        IdUsuario = u.IdUsuario,
                        Nome = u.Nome,
                        Cpf = u.Cpf,
                        Email = u.Email,
                        Telefone = u.Telefone,
                        Cargo = u.Cargo,
                        Ativo = u.Ativo == true
                    })
                    .FirstOrDefault()
            });
    }

    // ==========================================
    // LISTAR SOLICITAÇÕES
    // ==========================================

    public async Task<List<SolicitacaoCadastroRespostaDTO>>
        ListarAsync()
    {
        return await ConsultarSolicitacoes()
            .OrderByDescending(e => e.DataCadastro)
            .ToListAsync();
    }

    // ==========================================
    // BUSCAR SOLICITAÇÃO POR ID
    // ==========================================

    public async Task<SolicitacaoCadastroRespostaDTO?>
        BuscarPorIdAsync(int idEmpresa)
    {
        return await ConsultarSolicitacoes()
            .FirstOrDefaultAsync(e => e.IdEmpresa == idEmpresa);
    }

    // ==========================================
    // APROVAR SOLICITAÇÃO
    // ==========================================

    public async Task AprovarAsync(int idEmpresa)
    {
        await AlterarSituacaoAsync(idEmpresa, true);
    }

    // ==========================================
    // REPROVAR SOLICITAÇÃO
    // ==========================================

    public async Task ReprovarAsync(int idEmpresa)
    {
        await AlterarSituacaoAsync(idEmpresa, false);
    }

    // ==========================================
    // ALTERAR SITUAÇÃO DA EMPRESA
    // ==========================================

    private async Task AlterarSituacaoAsync(
        int idEmpresa,
        bool aprovar)
    {
        await using var transacao =
            await _context.Database.BeginTransactionAsync();

        try
        {
            // Buscar empresa
            var empresa = await _context.Empresas
                .FirstOrDefaultAsync(
                    e => e.IdEmpresa == idEmpresa);

            if (empresa == null)
            {
                throw new KeyNotFoundException(
                    "Empresa não encontrada.");
            }

            // Somente solicitações pendentes podem ser analisadas
            if (empresa.Situacao != "PENDENTE")
            {
                throw new InvalidOperationException(
                    "Esta solicitação já foi analisada.");
            }

            // Buscar gestor responsável
            var gestor = await _context.Usuarios
                .Where(u =>
                    u.IdEmpresa == idEmpresa &&
                    u.Cargo == "GESTOR")
                .OrderBy(u => u.IdUsuario)
                .FirstOrDefaultAsync();

            if (gestor == null)
            {
                throw new InvalidOperationException(
                    "A empresa não possui um gestor responsável.");
            }

            string novaSituacao = aprovar
                ? "APROVADA"
                : "REPROVADA";

            // Alterar somente se ainda estiver pendente
            int registrosAlterados = await _context.Empresas
                .Where(e =>
                    e.IdEmpresa == idEmpresa &&
                    e.Situacao == "PENDENTE")
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(e => e.Situacao, novaSituacao)
                    .SetProperty(e => e.Ativo, (bool?)aprovar));

            if (registrosAlterados == 0)
            {
                throw new InvalidOperationException(
                    "Esta solicitação já foi analisada.");
            }

            // Ativar ou manter inativo o gestor
            gestor.Ativo = aprovar;

            // Gestores aprovados podem publicar anúncios
            gestor.PodeAnunciar = aprovar;

            await _context.SaveChangesAsync();

            await transacao.CommitAsync();
        }
        catch
        {
            await transacao.RollbackAsync();
            throw;
        }
    }

    // ==========================================
    // SUSPENDER EMPRESA
    // ==========================================

    public async Task SuspenderAsync(int idEmpresa)
    {
        var empresa = await _context.Empresas
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.IdEmpresa == idEmpresa);

        if (empresa == null)
        {
            throw new KeyNotFoundException(
                "Empresa não encontrada.");
        }

        if (empresa.Situacao != "APROVADA")
        {
            throw new InvalidOperationException(
                "Somente empresas aprovadas podem ser suspensas.");
        }

        if (empresa.Ativo != true)
        {
            throw new InvalidOperationException(
                "Esta empresa já está suspensa.");
        }

        int alterados = await _context.Empresas
            .Where(e =>
                e.IdEmpresa == idEmpresa &&
                e.Situacao == "APROVADA" &&
                e.Ativo == true)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(e => e.Ativo, (bool?)false));

        if (alterados == 0)
        {
            throw new InvalidOperationException(
                "A situação da empresa foi alterada.");
        }
    }

    // ==========================================
    // REATIVAR EMPRESA
    // ==========================================

    public async Task ReativarAsync(int idEmpresa)
    {
        var empresa = await _context.Empresas
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.IdEmpresa == idEmpresa);

        if (empresa == null)
        {
            throw new KeyNotFoundException(
                "Empresa não encontrada.");
        }

        if (empresa.Situacao != "APROVADA")
        {
            throw new InvalidOperationException(
                "Somente empresas aprovadas podem ser reativadas.");
        }

        if (empresa.Ativo == true)
        {
            throw new InvalidOperationException(
                "Esta empresa já está ativa.");
        }

        int alterados = await _context.Empresas
            .Where(e =>
                e.IdEmpresa == idEmpresa &&
                e.Situacao == "APROVADA" &&
                e.Ativo != true)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(e => e.Ativo, (bool?)true));

        if (alterados == 0)
        {
            throw new InvalidOperationException(
                "A situação da empresa foi alterada.");
        }
    }

    // ==========================================
    // REABRIR SOLICITAÇÃO
    // ==========================================

    public async Task ReabrirAsync(int idEmpresa)
    {
        var empresa = await _context.Empresas
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.IdEmpresa == idEmpresa);

        if (empresa == null)
        {
            throw new KeyNotFoundException(
                "Empresa não encontrada.");
        }

        if (empresa.Situacao != "REPROVADA")
        {
            throw new InvalidOperationException(
                "Somente solicitações reprovadas podem ser reabertas.");
        }

        int alterados = await _context.Empresas
            .Where(e =>
                e.IdEmpresa == idEmpresa &&
                e.Situacao == "REPROVADA")
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(e => e.Situacao, "PENDENTE")
                .SetProperty(e => e.Ativo, (bool?)false));

        if (alterados == 0)
        {
            throw new InvalidOperationException(
                "A situação da empresa foi alterada.");
        }
    }

    // ==========================================
    // VALIDAÇÃO DO CPF
    // ==========================================

    private static bool ValidarCpf(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf) ||
            cpf.Length != 11 ||
            cpf.Any(c => c < '0' || c > '9'))
        {
            return false;
        }

        if (cpf.All(c => c == cpf[0]))
        {
            return false;
        }

        int soma = 0;

        for (int i = 0; i < 9; i++)
        {
            soma += (cpf[i] - '0') * (10 - i);
        }

        int primeiroDigito = (soma * 10) % 11;

        if (primeiroDigito == 10)
        {
            primeiroDigito = 0;
        }

        soma = 0;

        for (int i = 0; i < 10; i++)
        {
            soma += (cpf[i] - '0') * (11 - i);
        }

        int segundoDigito = (soma * 10) % 11;

        if (segundoDigito == 10)
        {
            segundoDigito = 0;
        }

        return primeiroDigito == cpf[9] - '0' &&
               segundoDigito == cpf[10] - '0';
    }

    // ==========================================
    // VALIDAÇÃO DO CNPJ
    // ==========================================

    private static bool ValidarCnpj(string cnpj)
    {
        if (string.IsNullOrWhiteSpace(cnpj) ||
            cnpj.Length != 14 ||
            cnpj.Any(c => c < '0' || c > '9'))
        {
            return false;
        }

        if (cnpj.All(c => c == cnpj[0]))
        {
            return false;
        }

        int[] pesos1 =
        {
            5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2
        };

        int[] pesos2 =
        {
            6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2
        };

        int soma = 0;

        for (int i = 0; i < 12; i++)
        {
            soma += (cnpj[i] - '0') * pesos1[i];
        }

        int resto = soma % 11;

        int primeiroDigito = resto < 2 ? 0 : 11 - resto;

        soma = 0;

        for (int i = 0; i < 13; i++)
        {
            soma += (cnpj[i] - '0') * pesos2[i];
        }

        resto = soma % 11;

        int segundoDigito = resto < 2 ? 0 : 11 - resto;

        return primeiroDigito == cnpj[12] - '0' &&
               segundoDigito == cnpj[13] - '0';
    }
}
