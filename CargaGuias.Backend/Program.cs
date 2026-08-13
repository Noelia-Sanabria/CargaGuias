using CargaGuias.Abstractions.Interfaces;
using CargaGuias.Backend.Services;
using CargaGuias.Data.EF;
using CargaGuias.Data.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers API
builder.Services.AddControllers();

// Conexión a MySQL
var connectionString = builder.Configuration.GetConnectionString("CargaGuias");

builder.Services.AddDbContext<CargaGuiasContext>(options =>
    options.UseMySQL(connectionString!));

// Inyección de dependencias
builder.Services.AddScoped<ITramiteRepository, TramiteRepository>();

builder.Services.AddScoped<ICartaPorteExtractor, CartaPorteExtractor>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();