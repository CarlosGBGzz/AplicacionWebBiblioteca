using BackendBiblioteca.Data;
using Microsoft.EntityFrameworkCore;
using BackendBiblioteca.Endpoints;
using BackendBiblioteca.Services;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";

builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var conectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(conectionString))
{
    throw new InvalidOperationException(
        "No se encontró la cadena de conexión DefaultConnection."
    );
}

builder.Services.AddOpenApi();
builder.Services.AddScoped<LibroService>();
builder.Services.AddScoped<LectorService>();
builder.Services.AddScoped<PrestamoService>();
builder.Services.AddDbContext<BibliotecaDbContext>(options =>
{
    options.UseMySql(
            conectionString,
            new MySqlServerVersion( new Version(8,4,13))
        );
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseHttpsRedirection();

app.MapLibrosEndpoints();
app.MapLectorEndpoint();
app.MapPrestamoEnpoint();

app.MapFallbackToFile("index.html");

app.Run();
