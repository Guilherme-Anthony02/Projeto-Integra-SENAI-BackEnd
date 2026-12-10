
using Microsoft.EntityFrameworkCore;
using ResPro.Api.Data;
using System.Text.Json.Serialization;
using ResPro.Api.Services.A_SistemaUsuarios;

var builder = WebApplication.CreateBuilder(args);

// Configuração dos Controllers.
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.ReferenceHandler =
        ReferenceHandler.IgnoreCycles);

// Configuração do Swagger.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Conexão com o banco de dados MySQL.
var connectionString = builder.Configuration
    .GetConnectionString("ResiControl")
    ?? throw new InvalidOperationException(
        "Conexão MySQL não configurada.");

builder.Services.AddDbContext<ResiControlContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    ));

// Configuração do CORS.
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

// Services da Pessoa A.
builder.Services.AddScoped<SolicitacaoCadastroService>();

var app = builder.Build();

// Configuração do Swagger.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("Angular");

app.UseAuthorization();

app.MapControllers();

app.Run();
