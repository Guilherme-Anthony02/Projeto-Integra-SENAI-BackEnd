using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using ResPro.Api.Data;
using ResPro.Api.Models;
using ResPro.Api.DTOs.A_SistemaUsuarios;

namespace ResPro.Api.Services.A_SistemaUsuarios;

public class UsuarioService
{
    private readonly ResiControlContext _context;
    private readonly PasswordHasher<Usuario> _passwordHasher;

    public UsuarioService(ResiControlContext context)
    {
        _context = context;
        _passwordHasher = new PasswordHasher<Usuario>();
    }

    // ==========================================
    // VALIDAR GESTOR AUTENTICADO
    // ==========================================

    private async Task<Usuario> ValidarGestorAsync(int idGestor)
    {
        var gestor = await _context.Usuarios
            .Include(u => u.Empresa)
            .FirstOrDefaultAsync(u => u.IdUsuario == idGestor);

        if (gestor == null)
            throw new UnauthorizedAccessException(
                "Usuário não encontrado.");

        if (gestor.Cargo != "GESTOR")
            throw new UnauthorizedAccessException(
                "Apenas gestores podem gerenciar funcionários.");

        if (gestor.Ativo != true)
            throw new UnauthorizedAccessException(
                "Seu usuário está desativado.");

        if (!gestor.IdEmpresa.HasValue ||
            gestor.Empresa == null ||
            gestor.Empresa.Situacao != "APROVADA" ||
            gestor.Empresa.Ativo != true)
        {
            throw new UnauthorizedAccessException(
                "Sua empresa não possui autorização de acesso.");
        }

        return gestor;
    }

    // ==========================================
    // CONVERTER USUÁRIO PARA DTO
    // ==========================================

    private static UsuarioRespostaDTO ConverterDTO(Usuario usuario)
    {
        return new UsuarioRespostaDTO
        {
            IdUsuario = usuario.IdUsuario,
            IdEmpresa = usuario.IdEmpresa
                ?? throw new InvalidOperationException(
                    "Funcionário sem empresa vinculada."),
            Nome = usuario.Nome,
            Cpf = usuario.Cpf,
            Email = usuario.Email,
            Telefone = usuario.Telefone,
            Cargo = usuario.Cargo,
            DataCadastro = usuario.DataCadastro,
            Ativo = usuario.Ativo == true,
            PodeAnunciar = usuario.PodeAnunciar
        };
    }

    private static int ObterIdEmpresa(Usuario usuario) =>
        usuario.IdEmpresa
        ?? throw new InvalidOperationException(
            "Usuário autenticado sem empresa vinculada.");

    // ==========================================
    // BUSCAR FUNCIONÁRIO DA EMPRESA
    // ==========================================

    private async Task<Usuario> BuscarFuncionarioAsync(
        int idEmpresa,
        int idUsuario)
    {
        var funcionario = await _context.Usuarios
            .FirstOrDefaultAsync(u =>
                u.IdUsuario == idUsuario &&
                u.IdEmpresa == idEmpresa &&
                u.Cargo == "OPERADOR");

        if (funcionario == null)
            throw new KeyNotFoundException(
                "Funcionário não encontrado.");

        return funcionario;
    }

    // ==========================================
    // LISTAR FUNCIONÁRIOS
    // ==========================================

    public async Task<List<UsuarioRespostaDTO>> ListarAsync(
        int idGestor)
    {
        var gestor = await ValidarGestorAsync(idGestor);
        var idEmpresa = ObterIdEmpresa(gestor);

        var funcionarios = await _context.Usuarios
            .AsNoTracking()
            .Where(u =>
                u.IdEmpresa == idEmpresa &&
                u.Cargo == "OPERADOR")
            .OrderBy(u => u.Nome)
            .Select(u => new UsuarioRespostaDTO
            {
                IdUsuario = u.IdUsuario,
                IdEmpresa = u.IdEmpresa!.Value,
                Nome = u.Nome,
                Cpf = u.Cpf,
                Email = u.Email,
                Telefone = u.Telefone,
                Cargo = u.Cargo,
                DataCadastro = u.DataCadastro,
                Ativo = u.Ativo == true,
                PodeAnunciar = u.PodeAnunciar
            })
            .ToListAsync();

        return funcionarios;
    }

    // ==========================================
    // BUSCAR FUNCIONÁRIO POR ID
    // ==========================================

    public async Task<UsuarioRespostaDTO> BuscarPorIdAsync(
        int idGestor,
        int idUsuario)
    {
        var gestor = await ValidarGestorAsync(idGestor);

        var funcionario = await BuscarFuncionarioAsync(
            ObterIdEmpresa(gestor),
            idUsuario);

        return ConverterDTO(funcionario);
    }

    // ==========================================
    // CADASTRAR FUNCIONÁRIO
    // ==========================================

    public async Task<UsuarioRespostaDTO> CadastrarAsync(
        int idGestor,
        UsuarioCadastroDTO dados)
    {
        var gestor = await ValidarGestorAsync(idGestor);

        string cpf = dados.Cpf.Trim();
        string email = dados.Email.Trim().ToLowerInvariant();

        if (!ValidarCpf(cpf))
            throw new ArgumentException("CPF inválido.");

        if (await _context.Usuarios.AnyAsync(u => u.Cpf == cpf))
            throw new InvalidOperationException(
                "Este CPF já está cadastrado.");

        if (await _context.Usuarios.AnyAsync(u => u.Email == email))
            throw new InvalidOperationException(
                "Este e-mail já está cadastrado.");

        var funcionario = new Usuario
        {
            IdEmpresa = gestor.IdEmpresa,
            Nome = dados.Nome.Trim(),
            Cpf = cpf,
            Email = email,
            Telefone = dados.Telefone.Trim(),

            // Definidos pelo backend
            Cargo = "OPERADOR",
            Ativo = true,
            DataCadastro = DateTime.Now,

            // Definido pelo gestor
            PodeAnunciar = dados.PodeAnunciar
        };

        // Gerar hash seguro da senha
        funcionario.Senha = _passwordHasher.HashPassword(
            funcionario,
            dados.Senha);

        _context.Usuarios.Add(funcionario);

        await _context.SaveChangesAsync();

        return ConverterDTO(funcionario);
    }

    // ==========================================
    // ATUALIZAR FUNCIONÁRIO
    // ==========================================

    public async Task<UsuarioRespostaDTO> AtualizarAsync(
        int idGestor,
        int idUsuario,
        UsuarioAtualizacaoDTO dados)
    {
        var gestor = await ValidarGestorAsync(idGestor);

        var funcionario = await BuscarFuncionarioAsync(
            ObterIdEmpresa(gestor),
            idUsuario);

        string cpf = dados.Cpf.Trim();
        string email = dados.Email.Trim().ToLowerInvariant();

        if (!ValidarCpf(cpf))
            throw new ArgumentException("CPF inválido.");

        bool cpfDuplicado = await _context.Usuarios
            .AnyAsync(u =>
                u.Cpf == cpf &&
                u.IdUsuario != idUsuario);

        if (cpfDuplicado)
            throw new InvalidOperationException(
                "Este CPF já está cadastrado.");

        bool emailDuplicado = await _context.Usuarios
            .AnyAsync(u =>
                u.Email == email &&
                u.IdUsuario != idUsuario);

        if (emailDuplicado)
            throw new InvalidOperationException(
                "Este e-mail já está cadastrado.");

        funcionario.Nome = dados.Nome.Trim();
        funcionario.Cpf = cpf;
        funcionario.Email = email;
        funcionario.Telefone = dados.Telefone.Trim();

        await _context.SaveChangesAsync();

        return ConverterDTO(funcionario);
    }

    // ==========================================
    // ALTERAR PERMISSÃO DE ANÚNCIOS
    // ==========================================

    public async Task<UsuarioRespostaDTO> AlterarPermissaoAsync(
        int idGestor,
        int idUsuario,
        UsuarioPermissaoDTO dados)
    {
        var gestor = await ValidarGestorAsync(idGestor);

        var funcionario = await BuscarFuncionarioAsync(
            ObterIdEmpresa(gestor),
            idUsuario);

        if (!dados.PodeAnunciar.HasValue)
            throw new ArgumentException(
                "Informe a permissão do funcionário.");

        funcionario.PodeAnunciar = dados.PodeAnunciar.Value;

        await _context.SaveChangesAsync();

        return ConverterDTO(funcionario);
    }

    // ==========================================
    // ATIVAR OU DESATIVAR FUNCIONÁRIO
    // ==========================================

    public async Task<UsuarioRespostaDTO> AlterarStatusAsync(
        int idGestor,
        int idUsuario,
        UsuarioStatusDTO dados)
    {
        var gestor = await ValidarGestorAsync(idGestor);

        var funcionario = await BuscarFuncionarioAsync(
            ObterIdEmpresa(gestor),
            idUsuario);

        if (!dados.Ativo.HasValue)
            throw new ArgumentException(
                "Informe o status do funcionário.");

        funcionario.Ativo = dados.Ativo.Value;

        await _context.SaveChangesAsync();

        return ConverterDTO(funcionario);
    }

    // ==========================================
    // VALIDAR CPF
    // ==========================================

    private static bool ValidarCpf(string cpf)
    {
        if (cpf.Length != 11 ||
            cpf.Any(c => c < '0' || c > '9'))
        {
            return false;
        }

        if (cpf.All(c => c == cpf[0]))
            return false;

        int soma = 0;

        for (int i = 0; i < 9; i++)
        {
            soma += (cpf[i] - '0') * (10 - i);
        }

        int resto = soma % 11;
        int primeiroDigito = resto < 2 ? 0 : 11 - resto;

        if (cpf[9] - '0' != primeiroDigito)
            return false;

        soma = 0;

        for (int i = 0; i < 10; i++)
        {
            soma += (cpf[i] - '0') * (11 - i);
        }

        resto = soma % 11;
        int segundoDigito = resto < 2 ? 0 : 11 - resto;

        return cpf[10] - '0' == segundoDigito;
    }
}