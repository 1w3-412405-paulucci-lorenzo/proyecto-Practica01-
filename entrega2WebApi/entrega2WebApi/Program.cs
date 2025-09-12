using proyecto_Practica01_.Data.Implementations;
using proyecto_Practica01_.Data.Interfaces;
using proyectoPractica01.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


// cadena de conexion
var connectionString = builder.Configuration.GetConnectionString("LorenzoDB")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// registrar dependencias
builder.Services.AddScoped<IDetalleRepository, DetalleRepository>();
builder.Services.AddScoped<IArticuloRepository, ArticuloRepository>();
builder.Services.AddScoped<IFacturaRepository, FacturaRepository>();

builder.Services.AddScoped<DetalleService>();


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
