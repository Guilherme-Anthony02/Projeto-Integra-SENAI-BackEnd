using Microsoft.EntityFrameworkCore;
using ResPro.Api.Data;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Registra os controllers e evita ciclos ao serializar relacionamentos.
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

// Swagger: documentação e teste das rotas da API.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Conexão com o MySQL. Configure a senha nos segredos do usuário.
var connectionString = builder.Configuration.GetConnectionString("ResiControl");
if (!string.IsNullOrWhiteSpace(connectionString))
{
    builder.Services.AddDbContext<ResiControlContext>(options =>
        options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
}

// Permite que o Angular local envie requisições à API durante o desenvolvimento.
builder.Services.AddCors(options => options.AddPolicy("Angular", policy =>
    policy.WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("Angular");
}

if (string.IsNullOrWhiteSpace(connectionString))
    app.Logger.LogWarning("Conexão MySQL não configurada. Configure ConnectionStrings:ResiControl antes de implementar/testar os controllers.");

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
