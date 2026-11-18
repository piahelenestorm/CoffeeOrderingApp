using CoffeeOrderingApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CoffeeOrderingApp.API.Data;

public class CoffeeDbContext : DbContext
{
    public CoffeeDbContext(DbContextOptions<CoffeeDbContext> options)
        : base(options)
    {
    }

    public DbSet<Coffee> Coffees { get; set; }
}