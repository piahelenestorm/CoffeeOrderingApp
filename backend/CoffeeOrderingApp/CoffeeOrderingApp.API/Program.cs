using CoffeeOrderingApp.API.Services;
using CoffeeOrderingApp.API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddScoped<CoffeeService>();

builder.Services.AddDbContext<CoffeeDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("CoffeeDatabase")
    )
);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
