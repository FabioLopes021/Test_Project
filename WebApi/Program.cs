using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// 1. Configurar a Connection String para o Docker
var connectionString = "Server=localhost;Database=BibliotecaDb;User Id=sa;Password=SenhaForte123!;TrustServerCertificate=True;";
// 2. Registar o DbContext da tua camada Infrastructure
builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseSqlServer(connectionString));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// 3. Criar a base de dados automaticamente (Truque para Testes)
// Isto lê o teu código na Infrastructure e cria as tabelas no Docker
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Adiciona isto para teres a interface visual
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
