using Microsoft.AspNetCore.Mvc;
using SuperHeroAPI.Dtos;
using SuperHeroAPI.Models;
using SuperHeroAPI.Services;

namespace SuperHeroAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuperHeroController : ControllerBase
    {
        private readonly ISuperHeroService _service;
        public SuperHeroController(ISuperHeroService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<SuperHero>>> GetSuperHeroes()
        {
            var response = await _service.GetSuperHeroesAsync();

            if (response == null)
                NotFoundResponse("SuperHero not found");

            return Ok(response);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<SuperHero>> GetSuperHeroById(Guid id)
        {
            var response = await _service.GetSuperHeroByIdAsync(id);

            if (response == null)
                NotFoundResponse("SuperHeros not found");

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<SuperHero>> AddSuperHero(CreateSuperHeroDto newSuperHero)
        {
            var hero = new SuperHero
            {
                FirstName = newSuperHero.FirstName,
                LastName = newSuperHero.LastName,
                Place = newSuperHero.Place
            };

            var createdHero = await _service.AddSuperHeroAsync(hero);

            return CreatedAtAction(
                nameof(GetSuperHeroById),
                new { id = createdHero.Id },
                createdHero);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<SuperHero>> UpdateSuperHero(Guid id, UpdateSuperHeroDto newHero)
        {
            var hero = new SuperHero
            {
                FirstName = newHero.FirstName,
                LastName = newHero.LastName,
                Place = newHero.Place
            };

            var response = await _service.UpdateSuperHeroAsync(id, hero);

            if (response == null)
                NotFoundResponse("SuperHero not found");

            return Ok(response);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteSuperHero(Guid id)
        {
            var response = await _service.DeleteSuperHeroAsync(id);

            if (!response)
                NotFoundResponse("SuperHero not found");

            return NoContent();
        }

        private IActionResult NotFoundResponse(string final_message)
        {
            return NotFound(new { message = final_message });
        }
    }
}
