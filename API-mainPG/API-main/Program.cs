using Microsoft.EntityFrameworkCore;
using ProductosApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Leer provider desde appsettings
var configuration = builder.Configuration;
var provider = configuration.GetValue<string>("Provider")?.ToLowerInvariant();

if (provider == "sqlserver")
{
    var conn = configuration.GetConnectionString("SqlServer");
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(conn));
}
else // por defecto MySql
{
    var conn = configuration.GetConnectionString("MySql");
    // Pomelo MySQL; ServerVersion auto detect (si Pomelo lo soporta en tu versión)
    var serverVersion = new Pomelo.EntityFrameworkCore.MySql.Infrastructure.ServerVersion(new Version(8, 0, 33));
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseMySql(conn, serverVersion));
}

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
