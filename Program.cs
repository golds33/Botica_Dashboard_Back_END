using BoticaOnlineAPI.Data;
using BoticaOnlineAPI.Repositories;
using BoticaOnlineAPI.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization; // NECESARIO para ReferenceHandler

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 33))
    )
);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy => policy.WithOrigins("http://localhost:3000") // URL del frontend
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

// Add services to the container.
builder.Services.AddControllers()
    // Configuración para el Serializador JSON (System.Text.Json)
    .AddJsonOptions(options =>
    {
        // 1. **Soluciona el Error 500 (Ciclo de Objetos)**: 
        // Permite la serialización de relaciones bidireccionales (Pedido -> PedidoItem -> Pedido).
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        
        // 2. Opcional: Convierte los nombres de propiedades a camelCase (estándar JS).
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IPrescripcionRepository, PrescripcionRepository>();
builder.Services.AddScoped<IPrescripcionService, PrescripcionService>();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.UseCors("AllowFrontend");
app.Run();
