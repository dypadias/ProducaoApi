// ----------------------------------------------------
// FASE 1: REGISTRAR SERVIÇOS (USANDO 'builder')
// ----------------------------------------------------
using Microsoft.EntityFrameworkCore;
using ProducaoApi.Data;
using ProducaoApi.Models; // Adicione esta linha também!

var builder = WebApplication.CreateBuilder(args);

// Pega a string de conexão
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Registra o AppDbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Registra os serviços do Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// ----------------------------------------------------
// FASE 2: CONSTRUIR O APP E CONFIGURAR O PIPELINE (USANDO 'app')
// ----------------------------------------------------
var app = builder.Build();

app.UseDefaultFiles(); // Permite que a API encontre o 'index.html' automaticamente
app.UseStaticFiles();  // Habilita o serviço de arquivos da pasta wwwroot

// Configura o pipeline para usar o Swagger em ambiente de desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ----------------------------------------------------
// AQUI: DEFINIMOS NOSSOS ENDPOINTS (AS "PORTAS" DA API)
// ----------------------------------------------------
app.MapPost("/leitura", async (LeituraTemperatura novaLeitura, AppDbContext db) =>
{
    novaLeitura.HorarioLeitura = DateTime.UtcNow;
    db.LeiturasTemperatura.Add(novaLeitura);
    await db.SaveChangesAsync();
    return Results.Created($"/leitura/{novaLeitura.Id}", novaLeitura);
});

app.MapGet("/leituras/temperatura", async (AppDbContext db) =>
{
    // Busca as últimas 20 leituras no banco, ordenando pela mais recente primeiro.
    var ultimasLeituras = await db.LeiturasTemperatura
                                  .OrderByDescending(leitura => leitura.HorarioLeitura)
                                  .Take(20)
                                  .ToListAsync();

    // Retorna a lista de leituras como uma resposta JSON com status de sucesso (200 OK).
    return Results.Ok(ultimasLeituras);
});

// ----------------------------------------------------
// FASE FINAL: RODAR A APLICAÇÃO
// ----------------------------------------------------
app.Run();