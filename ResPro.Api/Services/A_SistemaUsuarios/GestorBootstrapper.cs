
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ResPro.Api.Data;
using ResPro.Api.Models;

namespace ResPro.Api.Services.A_SistemaUsuarios;

public sealed class GestorBootstrapper
{
    private readonly ResiControlContext _context;
    private readonly PasswordHasher<Usuario> _passwordHasher = new();

    public GestorBootstrapper(ResiControlContext context)
    {
        _context = context;
    }

    public async Task CriarSeConfiguradoAsync(
        IConfiguration configuration)
    {
        var secao = configuration.GetSection("BootstrapGestor");

        var idEmpresaTexto = secao["IdEmpresa"];
        var email = secao["Email"];
        var senha = secao["Password"];
        var nome = secao["Name"];
        var cpf = secao["Cpf"];
        var telefone = secao["Phone"];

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

        // Validar preenchimento dos campos.
        if (!int.TryParse(idEmpresaTexto, out int idEmpresa) ||
            idEmpresa <= 0 ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(senha) ||
            string.IsNullOrWhiteSpace(nome) ||
            string.IsNullOrWhiteSpace(cpf) ||
            string.IsNullOrWhiteSpace(telefone))
        {
            throw new InvalidOperationException(
                "BootstrapGestor requer IdEmpresa, Email, Password, " +
                "Name, Cpf e Phone.");
        }

        email = email.Trim().ToLowerInvariant();
        cpf = cpf.Trim();
        telefone = telefone.Trim();

        // Validar e-mail.
        if (!new EmailAddressAttribute().IsValid(email))
        {
            throw new InvalidOperationException(
                "BootstrapGestor:Email precisa ser válido.");
        }

        // Validar CPF.
        if (!Regex.IsMatch(cpf, @"^\d{11}$"))
        {
            throw new InvalidOperationException(
                "BootstrapGestor:Cpf deve conter 11 dígitos.");
        }

        // Validar telefone.
        if (telefone.Length > 20)
        {
            throw new InvalidOperationException(
                "BootstrapGestor:Phone deve ter no máximo 20 caracteres.");
        }

        // Validar senha.
        if (senha.Length < 8 || senha.Length > 128 ||
            !senha.Any(char.IsUpper) ||
            !senha.Any(char.IsLower) ||
            !senha.Any(char.IsDigit) ||
            !senha.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c)))
        {
            throw new InvalidOperationException(
                "BootstrapGestor:Password deve ter 8-128 caracteres, " +
                "incluindo maiúscula, minúscula, número e símbolo.");
        }

        // Verificar se a empresa existe e está aprovada.
        var empresa = await _context.Empresas
            .FirstOrDefaultAsync(e => e.IdEmpresa == idEmpresa);

        if (empresa == null)
        {
            throw new InvalidOperationException(
                "BootstrapGestor:Empresa não encontrada.");
        }

        if (empresa.Situacao != "APROVADA" ||
            empresa.Ativo != true)
        {
            throw new InvalidOperationException(
                "BootstrapGestor exige uma empresa aprovada e ativa.");
        }

        // Verificar se o e-mail já existe.
        var existente = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == email);

        if (existente != null)
        {
            if (existente.Cargo != "GESTOR" ||
                existente.IdEmpresa != idEmpresa)
            {
                throw new InvalidOperationException(
                    "BootstrapGestor:Email já está associado a outro usuário.");
            }

            // Não duplicar um gestor já cadastrado.
            return;
        }

        // Verificar se o CPF já existe.
        if (await _context.Usuarios.AnyAsync(u => u.Cpf == cpf))
        {
            throw new InvalidOperationException(
                "BootstrapGestor:Cpf já está cadastrado.");
        }

        // Criar gestor vinculado à empresa.
        var gestor = new Usuario
        {
            IdEmpresa = idEmpresa,
            Nome = nome.Trim(),
            Cpf = cpf,
            Email = email,
            Senha = string.Empty,
            Telefone = telefone,
            Cargo = "GESTOR",
            DataCadastro = DateTime.Now,
            Ativo = true,
            PodeAnunciar = true
        };
        // Gerar hash seguro da senha.
        gestor.Senha = _passwordHasher.HashPassword(
            gestor,
            senha);

        _context.Usuarios.Add(gestor);

        await _context.SaveChangesAsync();
    }
}
