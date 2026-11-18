using CoffeeOrderingApp.API.Models;
using CoffeeOrderingApp.API.Data;
using Microsoft.EntityFrameworkCore;

namespace CoffeeOrderingApp.API.Services
{
    public class CoffeeService
    {
        private readonly CoffeeDbContext _context;

        public CoffeeService(CoffeeDbContext context)
        {
            _context = context;
        }

        public async Task<List<Coffee>> GetAllCoffeesAsync()
        {
            return await _context.Coffees.ToListAsync();
        }

        public async Task<Coffee?> GetCoffeeByIdAsync(int id)
        {
            return await _context.Coffees.FindAsync(id);
        }

        public async Task<Coffee> AddCoffeeAsync(Coffee coffee)
        {
            _context.Coffees.Add(coffee);
            await _context.SaveChangesAsync();
            return coffee;
        }

        public async Task<bool> DeleteCoffeeAsync(int id)
        {
            Coffee? coffee = await _context.Coffees.FindAsync(id);

            if (coffee == null)
            {
                return false;
            }

            _context.Coffees.Remove(coffee);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdatedCoffeeAsync(int id, Coffee updatedCoffee)
        {
            Coffee? existingCoffee = await _context.Coffees.FindAsync(id);

            if(existingCoffee == null)
            {
                return false;
            }

            existingCoffee.Name = updatedCoffee.Name;
            existingCoffee.Price = updatedCoffee.Price;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
