using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ResPro.Api.Data;
using ResPro.Api.Models;
using ResPro.Api.DTOs.A_SistemaUsuarios;

namespace ResPro.Api.Services.A_SistemaUsuarios;

public class AuthService
{
    private readonly ResiControlContext _context;
    private readonly PasswordHasher<Usuario> _passwordHasher;
    private readonly IConfiguration _configuration;

    public AuthService(
        ResiControlContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
        _passwordHasher = new PasswordHasher<Usuario>();
    }

    // REALIZAR LOGIN

    public async Task<LoginRespostaDTO> LoginAsync(LoginDTO dados)
    {
        var usuario = await ValidarLoginAsync(dados);

        int minutos = _configuration.GetValue<int>(
            "Jwt:ExpiracaoMinutos", 60);

        DateTime expiracao = DateTime.UtcNow.AddMinutes(minutos);

        string token = GerarToken(usuario, expiracao);

        return new LoginRespostaDTO
        {
            Mensagem = "Login realizado com sucesso!",
            Token = token,
            IdUsuario = usuario.IdUsuario,
            IdEmpresa = usuario.IdEmpresa,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Cargo = usuario.Cargo,
            PodeAnunciar = usuario.Cargo == "GESTOR" ||
                (usuario.Cargo == "OPERADOR" &&
                 usuario.PodeAnunciar),
            Expiracao = expiracao
        };
    }

    // VALIDAR USUÁRIO E SENHA

    public async Task<Usuario> ValidarLoginAsync(LoginDTO dados)
    {
        string email = dados.Email.Trim();

        var usuario = await _context.Usuarios
            .Include(u => u.Empresa)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (usuario == null)
        {
            throw new UnauthorizedAccessException(
                "E-mail ou senha incorretos.");
        }

        PasswordVerificationResult resultado;

        try
        {
            resultado = _passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.Senha,
                dados.Senha
            );
        }
        catch (FormatException)
        {
            throw new UnauthorizedAccessException(
                "E-mail ou senha incorretos.");
        }

        if (resultado == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException(
                "E-mail ou senha incorretos.");
        }

        // VALIDAR CARGO

        if (usuario.Cargo != "ADMINISTRADOR" &&
            usuario.Cargo != "GESTOR" &&
            usuario.Cargo != "OPERADOR")
        {
            throw new InvalidOperationException(
                "Perfil de acesso inválido.");
        }

        // VALIDAR EMPRESA

        if (usuario.Cargo != "ADMINISTRADOR")
        {
            if (usuario.Empresa == null)
            {
                throw new InvalidOperationException(
                    "Empresa não encontrada.");
            }

            if (usuario.Empresa.Situacao == "PENDENTE")
            {
                throw new InvalidOperationException(
                    "Sua empresa está aguardando aprovação.");
            }

            if (usuario.Empresa.Situacao == "REPROVADA")
            {
                throw new InvalidOperationException(
                    "A solicitação da sua empresa foi reprovada.");
            }

            if (usuario.Empresa.Situacao != "APROVADA")
            {
                throw new InvalidOperationException(
                    "A empresa não possui autorização de acesso.");
            }

            if (usuario.Empresa.Ativo != true)
            {
                throw new InvalidOperationException(
                    "Sua empresa está suspensa.");
            }
        }

        // VALIDAR USUÁRIO ATIVO

        if (usuario.Ativo != true)
        {
            throw new InvalidOperationException(
                "Seu usuário está desativado.");
        }

        // ATUALIZAR HASH SE NECESSÁRIO

        if (resultado ==
            PasswordVerificationResult.SuccessRehashNeeded)
        {
            usuario.Senha = _passwordHasher.HashPassword(
                usuario,
                dados.Senha
            );

            await _context.SaveChangesAsync();
        }

        return usuario;
    }

    // GERAR TOKEN JWT

    private string GerarToken(
        Usuario usuario,
        DateTime expiracao)
    {
        string chave = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "Chave JWT não configurada.");

        bool podeAnunciar =
            usuario.Cargo == "GESTOR" ||
            (usuario.Cargo == "OPERADOR" &&
             usuario.PodeAnunciar);

        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                usuario.IdUsuario.ToString()),

            new Claim(
                ClaimTypes.Name,
                usuario.Nome),

            new Claim(
                ClaimTypes.Email,
                usuario.Email),

            new Claim(
                ClaimTypes.Role,
                usuario.Cargo),

            new Claim(
                "podeAnunciar",
                podeAnunciar.ToString().ToLowerInvariant()),

            new Claim(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString())
        };

        if (usuario.IdEmpresa.HasValue)
        {
            claims.Add(new Claim(
                "idEmpresa",
                usuario.IdEmpresa.Value.ToString()));
        }

        var chaveSeguranca = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(chave));

        var credenciais = new SigningCredentials(
            chaveSeguranca,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiracao,
            signingCredentials: credenciais
        );

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}