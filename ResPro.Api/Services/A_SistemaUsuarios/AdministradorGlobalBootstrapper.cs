using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ResPro.Api.Data;
using ResPro.Api.Models;

namespace ResPro.Api.Services.A_SistemaUsuarios;

public sealed class AdministradorGlobalBootstrapper
{
    private readonly ResiControlContext _context;
    private readonly PasswordHasher<Usuario> _passwordHasher = new();

    public AdministradorGlobalBootstrapper(ResiControlContext context)
    {
        _context = context;
    }

    public async Task CriarSeConfiguradoAsync(IConfiguration configuration)
    {
        var secao = configuration.GetSection("BootstrapAdmin");
        var email = secao["Email"];
        var senha = secao["Password"];
        var nome = secao["Name"];
        var cpf = secao["Cpf"];
        var telefone = secao["Phone"];

        if (email is null && senha is null && nome is null &&
            cpf is null && telefone is null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(senha) ||
            string.IsNullOrWhiteSpace(nome) ||
            string.IsNullOrWhiteSpace(cpf) ||
            string.IsNullOrWhiteSpace(telefone))
        {
            throw new InvalidOperationException(
                "BootstrapAdmin requer Email, Password, Name, Cpf e Phone.");
        }

        email = email.Trim().ToLowerInvariant();
        cpf = cpf.Trim();
        telefone = telefone.Trim();

        if (!new EmailAddressAttribute().IsValid(email))
        {
            throw new InvalidOperationException(
                "BootstrapAdmin:Email precisa ser um e-mail válido.");
        }

        if (!Regex.IsMatch(cpf, @"^\d{11}$"))
        {
            throw new InvalidOperationException(
                "BootstrapAdmin:Cpf deve conter 11 dígitos.");
        }

        if (telefone.Length > 20)
        {
            throw new InvalidOperationException(
                "BootstrapAdmin:Phone deve ter no máximo 20 caracteres.");
        }

        if (senha.Length < 8 || senha.Length > 128 ||
            !senha.Any(char.IsUpper) ||
            !senha.Any(char.IsLower) ||
            !senha.Any(char.IsDigit) ||
            !senha.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c)))
        {
            throw new InvalidOperationException(
                "BootstrapAdmin:Password deve ter 8-128 caracteres, " +
                "incluindo maiúscula, minúscula, número e símbolo.");
        }

        var existente = await _context.Usuarios
            .FirstOrDefaultAsync(usuario => usuario.Email == email);

        if (existente != null)
        {
            if (existente.Cargo != "ADMINISTRADOR" ||
                existente.IdEmpresa.HasValue)
            {
                throw new InvalidOperationException(
                    "BootstrapAdmin:Email já está associado a um usuário " +
                    "que não é administrador global.");
            }

            return;
        }

        if (await _context.Usuarios.AnyAsync(usuario => usuario.Cpf == cpf))
        {
            throw new InvalidOperationException(
                "BootstrapAdmin:Cpf já está cadastrado.");
        }

        var administrador = new Usuario
        {
            IdEmpresa = null,
            Nome = nome.Trim(),
            Cpf = cpf,
            Email = email,
            Senha = string.Empty,
            Telefone = telefone,
            Cargo = "ADMINISTRADOR",
            DataCadastro = DateTime.Now,
            Ativo = true,
            PodeAnunciar = false
        };

        administrador.Senha = _passwordHasher.HashPassword(
            administrador,
            senha);

        _context.Usuarios.Add(administrador);
        await _context.SaveChangesAsync();
    }
}
