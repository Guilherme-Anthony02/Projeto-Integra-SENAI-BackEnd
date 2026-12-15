using Microsoft.EntityFrameworkCore;
using ResPro.Api.Data;
using ResPro.Api.Services.B_GestaoResiduos;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Registra os controllers e evita ciclos nos relacionamentos.
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.ReferenceHandler =
        ReferenceHandler.IgnoreCycles);

// C_Marketplace
builder.Services.AddScoped<IAnuncioService, AnuncioService>();
if (builder.Environment.IsDevelopment())
    builder.Services.AddScoped<IUsuarioMarketplace, UsuarioMarketplaceProvisorio>();
else
    builder.Services.AddScoped<IUsuarioMarketplace, UsuarioMarketplaceNaoConfigurado>();

// Imagens
builder.Services.Configure<ImagensOptions>(builder.Configuration.GetSection("Imagens"));
builder.Services.AddSingleton<IImagemService, ImagemService>();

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

// Services do módulo B (Gestão de Resíduos).
builder.Services.AddScoped<IResiduoService, ResiduoService>();
builder.Services.AddScoped<ILocalArmazenamentoService, LocalArmazenamentoService>();
builder.Services.AddScoped<ILoteService, LoteService>();

// Permite a comunicação entre o Angular e a API.
builder.Services.AddCors(options =>
    options.AddPolicy("Angular", policy =>
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()));

var app = builder.Build();

// Configuração do ambiente de desenvolvimento.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var imagemService = app.Services.GetRequiredService<IImagemService>();
Directory.CreateDirectory(imagemService.PastaRaiz);
app.UseStaticFiles(new StaticFileOptions { FileProvider = new PhysicalFileProvider(imagemService.PastaRaiz), RequestPath = "/api/imagens" });

app.UseHttpsRedirection();
app.UseCors("Angular");
app.UseAuthorization();
app.MapControllers();

app.Run();
