using Microsoft.EntityFrameworkCore;
using ResPro.Api.Data;
using ResPro.Api.Services.B_GestaoResiduos;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.ReferenceHandler =
        ReferenceHandler.IgnoreCycles);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration
    .GetConnectionString("ResiControl")
    ?? throw new InvalidOperationException("Conexão PostgreSQL (ResiControl) não configurada.");

builder.Services.AddDbContext<ResiControlContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IResiduoService, ResiduoService>();
builder.Services.AddScoped<ILocalArmazenamentoService, LocalArmazenamentoService>();
builder.Services.AddScoped<ILoteService, LoteService>();

builder.Services.AddCors(options =>
    options.AddPolicy("Angular", policy =>
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()));

var app = builder.Build();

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
