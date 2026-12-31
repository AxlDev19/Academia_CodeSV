using AcademiaCodeSV.Api.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AcademiaDbContext>(opciones =>
{
    opciones.UseNpgsql(builder.Configuration.GetConnectionString("Academia"));
});

builder.Services.AddControllers()
    .AddJsonOptions(opciones =>
    {
        opciones.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapGet("/api/salud", (AcademiaDbContext db) =>
{
    var conectado = db.Database.CanConnect();
    return conectado
        ? Results.Ok(new { estado = "ok", baseDeDatos = "conectada" })
        : Results.Problem("No se pudo conectar a la base de datos", statusCode: 503);
});

app.Run();
