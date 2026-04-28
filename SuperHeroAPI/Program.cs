using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SuperHeroAPI.Data;
using SuperHeroAPI.Models;
using SuperHeroAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<ISuperHeroService, InMemorySuperHeroService>();
builder.Services.AddScoped<ISuperHeroService, DbSuperHeroService>();

builder.Services.AddDbContext<DataContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/", () => "Hello World!")
   .Produces(200, typeof(string));

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();