using CityTransport.Data;
using CityTransport.Data.Interfaces;
using CityTransport.Data.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ---- EF Core: DbContext ----
// appsettings.json must contain:
// "ConnectionStrings": { "Default": "Server=(localdb)\\MSSQLLocalDB;Database=CityTransportDB;Trusted_Connection=True;TrustServerCertificate=True" }
builder.Services.AddDbContext<CityTransportContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// ---- Repository DI ----
// Use the EF-backed repository for the assignment submission.
builder.Services.AddScoped<IRouteRepository, DatabaseRouteRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
