using Microsoft.AspNetCore.Mvc;
using CoffeeOrderingApp.API.Models;
using CoffeeOrderingApp.API.Services;

namespace CoffeeOrderingApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoffeesController : ControllerBase
    {
        private readonly CoffeeService _coffeeService;

        public CoffeesController(CoffeeService coffeeService)
        {
            _coffeeService = coffeeService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Coffee>>> Get()

        {
            List<Coffee> coffees = await _coffeeService.GetAllCoffeesAsync();

            return Ok(coffees);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Coffee>> GetById(int id)
        {
            Coffee? coffee = await _coffeeService.GetCoffeeByIdAsync(id);

            if (coffee == null)
            {
                return NotFound();
            }
            return Ok(coffee);
        }

        [HttpPost]
        public async Task<ActionResult<Coffee>> Create(Coffee coffee)
        {
            Coffee createdCoffee = await _coffeeService.AddCoffeeAsync(coffee);

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdCoffee.Id },
                createdCoffee
                );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete (int id)
        {
            bool isDeleted = await _coffeeService.DeleteCoffeeAsync(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Coffee updatedCoffee)
        {
            bool isUpdated = await _coffeeService.UpdatedCoffeeAsync(id, updatedCoffee);

            if (!isUpdated)
            {
                return NotFound();
            }

            return NoContent();
        }
    }

}
