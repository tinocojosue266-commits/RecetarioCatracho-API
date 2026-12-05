using System.IO;
using Microsoft.EntityFrameworkCore;
using Recetas.Api.Middleware;
using Recetas.Application;
using Recetas.Domain;
using Recetas.Infrastructure;
using Recetas.Infrastructure.Almacenamiento;

var builder = WebApplication.CreateBuilder(args);

// Configurar la API para aceptar conexiones desde la red local
builder.WebHost.UseUrls("http://0.0.0.0:5162");

// Configuración de controladores
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Conexión a SQL Server
builder.Services.AddDbContext<RecetasDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Registro de servicios
builder.Services.AddScoped<RecetaService>();
builder.Services.AddScoped<IRecetaRepository, RecetaRepository>();

// Configurar almacenamiento de imágenes y videos
builder.Services.AddScoped<ArchivoService>(provider =>
    new ArchivoService(
        Path.Combine(
            builder.Environment.ContentRootPath,
            "Archivos")));

// Servicio para almacenar imágenes y videos en el disco
builder.Services.AddSingleton<ArchivoService>(sp =>
    new ArchivoService(
        Path.Combine(
            builder.Environment.ContentRootPath,
            "wwwroot",
            "uploads")));

var app = builder.Build();

// Middleware para manejar excepciones
app.UseMiddleware<ExceptionMiddleware>();

// Configuración de Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redireccionar a HTTPS solamente fuera del entorno de desarrollo
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

// Habilitar controladores
app.MapControllers();

app.Run();