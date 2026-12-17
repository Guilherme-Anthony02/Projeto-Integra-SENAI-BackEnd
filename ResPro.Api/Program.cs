using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ResPro.Api.Data;
using ResPro.Api.Services.A_SistemaUsuarios;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// CONFIGURAÇÃO DOS CONTROLLERS

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.ReferenceHandler =
        ReferenceHandler.IgnoreCycles);

// CONFIGURAÇÃO DO SWAGGER

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ResPro API",
        Version = "v1"
    });

    // Autenticação JWT no Swagger.
    options.AddSecurityDefinition("Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Informe o token JWT recebido no login."
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
});

// CONEXÃO COM O BANCO DE DADOS MYSQL

var connectionString = builder.Configuration
    .GetConnectionString("ResiControl")
    ?? throw new InvalidOperationException(
        "Conexão MySQL não configurada.");

var conexaoTeste =
new MySqlConnector.MySqlConnectionStringBuilder(connectionString);

Console.WriteLine("===== TESTE DE CONEXÃO =====");
Console.WriteLine($"Servidor: {conexaoTeste.Server}");
Console.WriteLine($"Porta: {conexaoTeste.Port}");
Console.WriteLine($"Banco: {conexaoTeste.Database}");
Console.WriteLine($"Usuário: {conexaoTeste.UserID}");
Console.WriteLine($"Senha vazia: {string.IsNullOrEmpty(conexaoTeste.Password)}");
Console.WriteLine("============================");

builder.Services.AddDbContext<ResiControlContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    ));

// CONFIGURAÇÃO DO JWT

var jwtKey = builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(jwtKey))
{
    if (builder.Environment.IsDevelopment())
    {
        jwtKey = Convert.ToBase64String(
            System.Security.Cryptography
                .RandomNumberGenerator.GetBytes(64));

        builder.Configuration["Jwt:Key"] = jwtKey;
    }
    else
    {
        throw new InvalidOperationException(
            "Chave JWT não configurada.");
    }
}

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException(
        "Issuer JWT não configurado.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException(
        "Audience JWT não configurado.");

if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "A chave JWT deve possuir pelo menos 32 bytes.");
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)),

            ClockSkew = TimeSpan.Zero
        };
});

// CONFIGURAÇÃO DA AUTORIZAÇÃO

builder.Services.AddAuthorization();

// CONFIGURAÇÃO DO CORS

builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// SERVICES DA PESSOA A

builder.Services.AddScoped<SolicitacaoCadastroService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UsuarioService>();

var app = builder.Build();

// CONFIGURAÇÃO DO SWAGGER

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("Angular");

// AUTENTICAÇÃO E AUTORIZAÇÃO

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();