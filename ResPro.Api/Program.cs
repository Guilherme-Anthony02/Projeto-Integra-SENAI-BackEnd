using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

using ResPro.Api.Data;
using ResPro.Api.Services.A_SistemaUsuarios;
using ResPro.Api.Services.B_GestaoResiduos;
using ResPro.Api.Services.C_Marketplace;
using ResPro.Api.Services.D_Negociacoes;
using ResPro.Api.Services.Imagens;

using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// CONFIGURAÇÃO DOS CONTROLLERS
// ==========================================

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.ReferenceHandler =
        ReferenceHandler.IgnoreCycles);
builder.Services.AddHttpContextAccessor();

// ==========================================
// CONFIGURAÇÃO DO SWAGGER
// ==========================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ResPro API",
        Version = "v1"
    });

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

// ==========================================
// CONEXÃO COM O BANCO DE DADOS MYSQL
// ==========================================

var connectionString = builder.Configuration
    .GetConnectionString("ResiControl")
    ?? throw new InvalidOperationException(
        "Conexão MySQL não configurada.");

builder.Services.AddDbContext<ResiControlContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    ));

// ==========================================
// CONFIGURAÇÃO DO JWT
// ==========================================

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

// ==========================================
// AUTENTICAÇÃO JWT
// ==========================================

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

    // ==========================================
    // VALIDAÇÃO DA SITUAÇÃO ATUAL DO USUÁRIO
    // ==========================================

    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {
            var principal = context.Principal;

            if (principal == null)
            {
                context.Fail("Usuário não autenticado.");
                return;
            }

            // Identificar o usuário pelo token JWT.

            var idUsuarioClaim = principal.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(
                    idUsuarioClaim,
                    out int idUsuario) ||
                idUsuario <= 0)
            {
                context.Fail("Identificação de usuário inválida.");
                return;
            }

            // Obter o contexto do banco de dados.

            var dbContext = context.HttpContext
                .RequestServices
                .GetRequiredService<ResiControlContext>();

            // Consultar a situação atual do usuário.

            var usuario = await dbContext.Usuarios
                .AsNoTracking()
                .Where(u => u.IdUsuario == idUsuario)
                .Select(u => new
                {
                    u.IdUsuario,
                    u.IdEmpresa,
                    u.Cargo,
                    u.Ativo,
                    u.PodeAnunciar,

                    EmpresaAtiva = u.Empresa != null &&
                        u.Empresa.Ativo == true,
                    SituacaoEmpresa = u.Empresa == null
                        ? null
                        : u.Empresa.Situacao
                })
                .FirstOrDefaultAsync(
                    context.HttpContext.RequestAborted);

            // Verificar se o usuário ainda existe.

            if (usuario == null)
            {
                context.Fail("Usuário não encontrado.");
                return;
            }

            // Verificar se o usuário está ativo.

            if (usuario.Ativo != true)
            {
                context.Fail("Usuário desativado.");
                return;
            }

            // Verificar se o perfil de acesso é válido.

            if (usuario.Cargo != "ADMINISTRADOR" &&
                usuario.Cargo != "GESTOR" &&
                usuario.Cargo != "OPERADOR")
            {
                context.Fail("Perfil de acesso inválido.");
                return;
            }

            // Verificar se o cargo foi alterado
            // desde a emissão do token.

            var cargoToken = principal.FindFirst(
                ClaimTypes.Role)?.Value;

            if (cargoToken != usuario.Cargo)
            {
                context.Fail(
                    "Perfil de acesso alterado. Realize um novo login.");

                return;
            }

            // Verificar o vínculo com a empresa.

            var idEmpresaClaim = principal.FindFirst(
                "idEmpresa")?.Value;

            bool vinculoEmpresaInvalido =
                usuario.IdEmpresa.HasValue
                    ? !int.TryParse(
                        idEmpresaClaim,
                        out int idEmpresaToken) ||
                      idEmpresaToken != usuario.IdEmpresa.Value
                    : usuario.Cargo != "ADMINISTRADOR" ||
                      idEmpresaClaim != null;

            if (vinculoEmpresaInvalido)
            {
                context.Fail(
                    "Vínculo empresarial inválido ou alterado.");

                return;
            }

            // ==========================================
            // VALIDAÇÃO DA EMPRESA
            // ==========================================

            // Administradores não dependem da aprovação
            // da empresa para acessar o painel administrativo.

            if (usuario.Cargo != "ADMINISTRADOR")
            {
                if (usuario.SituacaoEmpresa != "APROVADA")
                {
                    context.Fail(
                        "A empresa não está aprovada.");

                    return;
                }

                if (usuario.EmpresaAtiva != true)
                {
                    context.Fail(
                        "A empresa está suspensa ou inativa.");

                    return;
                }
            }

            // ==========================================
            // ATUALIZAR PERMISSÃO DE ANÚNCIOS
            // ==========================================

            bool podeAnunciar =
                usuario.Cargo == "GESTOR" ||
                (
                    usuario.Cargo == "OPERADOR" &&
                    usuario.PodeAnunciar
                );

            if (principal.Identity is ClaimsIdentity identity)
            {
                // Remover a permissão antiga do token.

                var permissoesAntigas = identity
                    .FindAll("podeAnunciar")
                    .ToList();

                foreach (var permissao in permissoesAntigas)
                {
                    identity.RemoveClaim(permissao);
                }

                // Adicionar a permissão atual do banco.

                identity.AddClaim(
                    new Claim(
                        "podeAnunciar",
                        podeAnunciar ? "true" : "false"
                    )
                );
            }
            else
            {
                context.Fail("Identidade de usuário inválida.");
                return;
            }
        }
    };
});

// ==========================================
// CONFIGURAÇÃO DA AUTORIZAÇÃO
// ==========================================

builder.Services.AddAuthorization(options =>
{
    // Política de autorização para publicação de anúncios.

    options.AddPolicy("PodeAnunciar", policy =>
    {
        policy.RequireAuthenticatedUser();

        policy.RequireRole(
            "GESTOR",
            "OPERADOR"
        );

        policy.RequireClaim(
            "podeAnunciar",
            "true"
        );
    });
});

// ==========================================
// CONFIGURAÇÃO DO CORS
// ==========================================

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

// ==========================================
// CONFIGURAÇÃO DOS SERVICES
// ==========================================

// ------------------------------------------
// MÓDULO A - SISTEMA E USUÁRIOS
// ------------------------------------------

builder.Services.AddScoped<SolicitacaoCadastroService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<AdministradorGlobalBootstrapper>();
builder.Services.AddScoped<GestorBootstrapper>();
builder.Services.AddScoped<OperadorBootstrapper>();


// ------------------------------------------
// MÓDULO B - GESTÃO DE RESÍDUOS
// ------------------------------------------

builder.Services.AddScoped<IResiduoService, ResiduoService>();
builder.Services.AddScoped<ILocalArmazenamentoService, LocalArmazenamentoService>();
builder.Services.AddScoped<ILoteService, LoteService>();


// ------------------------------------------
// MÓDULO C - MARKETPLACE
// ------------------------------------------

builder.Services.AddScoped<IAnuncioService, AnuncioService>();

// Serviço responsável pelas imagens dos anúncios.
builder.Services.AddScoped<IImagemService, ImagemService>();

// Identificação provisória do usuário do Marketplace.
builder.Services.AddScoped<IUsuarioMarketplace, UsuarioMarketplaceAutenticado>();

// Configurações de armazenamento das imagens.
builder.Services.Configure<ImagensOptions>(
    builder.Configuration.GetSection("Imagens"));


// ------------------------------------------
// MÓDULO D - NEGOCIAÇÕES
// ------------------------------------------

builder.Services.AddScoped<NegociacoesService>();
builder.Services.AddScoped<DestinacoesService>();
builder.Services.AddScoped<ItensNegociacaoService>();
builder.Services.AddScoped<MensagensService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var adminBootstrapper = scope.ServiceProvider
        .GetRequiredService<AdministradorGlobalBootstrapper>();

    await adminBootstrapper.CriarSeConfiguradoAsync(
        builder.Configuration);

    var gestorBootstrapper = scope.ServiceProvider
        .GetRequiredService<GestorBootstrapper>();

    await gestorBootstrapper.CriarSeConfiguradoAsync(
        builder.Configuration);

    var operadorBootstrapper = scope.ServiceProvider
    .GetRequiredService<OperadorBootstrapper>();

    await operadorBootstrapper.CriarSeConfiguradoAsync(
        builder.Configuration);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("Angular");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();