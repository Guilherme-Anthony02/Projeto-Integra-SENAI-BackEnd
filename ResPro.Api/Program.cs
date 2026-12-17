using Microsoft.EntityFrameworkCore;
using ResPro.Api.Data;
using System.Text.Json.Serialization;

using ResPro.Api.Services.C_Marketplace;
using ResPro.Api.Services.Imagens;

using ResPro.Api.Services.B_GestaoResiduos;
using ResPro.Api.Services.D_Negociacoes;

var builder = WebApplication.CreateBuilder(args);

// Registra os controllers e evita ciclos nos relacionamentos.
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.ReferenceHandler =
        ReferenceHandler.IgnoreCycles);

// Configuração do Swagger.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Conexão com o banco de dados MySQL.
var connectionString = builder.Configuration
    .GetConnectionString("ResiControl")
    ?? throw new InvalidOperationException("Conexão MySQL não configurada.");

builder.Services.AddDbContext<ResiControlContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    ));

// Permite a comunicação entre o Angular e a API.
builder.Services.AddCors(options =>
    options.AddPolicy("Angular", policy =>
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()));

// Serviços do Marketplace.
builder.Services.AddScoped<IAnuncioService, AnuncioService>();
builder.Services.AddScoped<IImagemService, ImagemService>();
builder.Services.AddScoped<IUsuarioMarketplace, UsuarioMarketplaceNaoConfigurado>();

// Serviços de Gestão de Resíduos.
builder.Services.AddScoped<IResiduoService, ResiduoService>();

var app = builder.Build();

// Configuração do ambiente de desenvolvimento.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("Angular");
app.UseAuthorization();
app.MapControllers();

app.Run();