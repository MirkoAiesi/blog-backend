using Microsoft.EntityFrameworkCore;
using YourNamespace.Data;
var builder = WebApplication.CreateBuilder(args);

// Ajouter les services au conteneur
builder.Services.AddControllers();

// Connection string PostgreSQL
var connectionString = "Host=localhost;Database=testdb;Username=postgres;Password=admin";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));
// Ajouter Swagger
builder.Services.AddEndpointsApiExplorer();  // Pour minimal APIs
builder.Services.AddSwaggerGen();

// Ajouter DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

// Configurer Swagger middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
