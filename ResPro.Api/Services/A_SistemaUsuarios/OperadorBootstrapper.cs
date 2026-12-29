
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ResPro.Api.Data;
using ResPro.Api.Models;

namespace ResPro.Api.Services.A_SistemaUsuarios;

public sealed class OperadorBootstrapper
{
    private readonly ResiControlContext _context;
    private readonly PasswordHasher<Usuario> _passwordHasher = new();

    public OperadorBootstrapper(ResiControlContext context)
    {
        _context = context;
    }

    public async Task CriarSeConfiguradoAsync(
        IConfiguration configuration)
    {
        var secao = configuration.GetSection("BootstrapOperador");

        var idEmpresaTexto = secao["IdEmpresa"];
        var email = secao["Email"];
        var senha = secao["Password"];
        var nome = secao["Name"];
        var cpf = secao["Cpf"];
        var telefone = secao["Phone"];
        var podeAnunciarTexto = secao["PodeAnunciar"];

        // Não executar quando o bootstrap não estiver configurado.
        if (idEmpresaTexto is null &&
            email is null &&
            senha is null &&
            nome is null &&
            cpf is null &&
            telefone is null)
        {
            return;
        }

        // Validar preenchimento dos campos obrigatórios.
        if (!int.TryParse(idEmpresaTexto, out int idEmpresa) ||
            idEmpresa <= 0 ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(senha) ||
            string.IsNullOrWhiteSpace(nome) ||
            string.IsNullOrWhiteSpace(cpf) ||
            string.IsNullOrWhiteSpace(telefone))
        {
            throw new InvalidOperationException(
                "BootstrapOperador requer IdEmpresa, Email, Password, " +
                "Name, Cpf e Phone.");
        }

        email = email.Trim().ToLowerInvariant();
        cpf = cpf.Trim();
        telefone = telefone.Trim();

        // Validar permissão de anúncios.
        bool podeAnunciar = false;

        if (!string.IsNullOrWhiteSpace(podeAnunciarTexto) &&
            !bool.TryParse(podeAnunciarTexto, out podeAnunciar))
        {
            throw new InvalidOperationException(
                "BootstrapOperador:PodeAnunciar deve ser true ou false.");
        }

        // Validar e-mail.
        if (!new EmailAddressAttribute().IsValid(email))
        {
            throw new InvalidOperationException(
                "BootstrapOperador:Email precisa ser válido.");
        }

        // Validar CPF.
        if (!Regex.IsMatch(cpf, @"^\d{11}$"))
        {
            throw new InvalidOperationException(
                "BootstrapOperador:Cpf deve conter 11 dígitos.");
        }

        // Validar telefone.
        if (telefone.Length > 20)
        {
            throw new InvalidOperationException(
                "BootstrapOperador:Phone deve ter no máximo 20 caracteres.");
        }

        // Validar senha.
        if (senha.Length < 8 || senha.Length > 128 ||
            !senha.Any(char.IsUpper) ||
            !senha.Any(char.IsLower) ||
            !senha.Any(char.IsDigit) ||
            !senha.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c)))
        {
            throw new InvalidOperationException(
                "BootstrapOperador:Password deve ter 8-128 caracteres, " +
                "incluindo maiúscula, minúscula, número e símbolo.");
        }

        // Verificar se a empresa existe.
        var empresa = await _context.Empresas
            .FirstOrDefaultAsync(e => e.IdEmpresa == idEmpresa);

        if (empresa == null)
        {
            throw new InvalidOperationException(
                "BootstrapOperador:Empresa não encontrada.");
        }

        // Operadores só podem pertencer a empresas aprovadas e ativas.
        if (empresa.Situacao != "APROVADA" ||
            empresa.Ativo != true)
        {
            throw new InvalidOperationException(
                "BootstrapOperador exige uma empresa aprovada e ativa.");
        }

        // Verificar se o e-mail já existe.
        var existente = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == email);

        if (existente != null)
        {
            if (existente.Cargo != "OPERADOR" ||
                existente.IdEmpresa != idEmpresa)
            {
                throw new InvalidOperationException(
                    "BootstrapOperador:Email já está associado a outro usuário.");
            }

            // Não duplicar um operador já cadastrado.
            return;
        }

        // Verificar se o CPF já existe.
        if (await _context.Usuarios.AnyAsync(u => u.Cpf == cpf))
        {
            throw new InvalidOperationException(
                "BootstrapOperador:Cpf já está cadastrado.");
        }

        // Criar operador vinculado à empresa.
        var operador = new Usuario
        {
            IdEmpresa = idEmpresa,
            Nome = nome.Trim(),
            Cpf = cpf,
            Email = email,
            Senha = string.Empty,
            Telefone = telefone,
            Cargo = "OPERADOR",
            DataCadastro = DateTime.Now,
            Ativo = true,
            PodeAnunciar = podeAnunciar
        };

        // Gerar hash seguro da senha.
        operador.Senha = _passwordHasher.HashPassword(
            operador,
            senha);

        _context.Usuarios.Add(operador);

        await _context.SaveChangesAsync();
    }
}
