using Microsoft.AspNetCore.Mvc;
using SuperHeroAPI.Models;
using SuperHeroAPI.Services;

namespace SuperHeroAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuperHeroController : ControllerBase
    {
        private readonly ISuperHeroService _service;
        public SuperHeroController(ISuperHeroService superHeroService)
        {
            _service = superHeroService;
        }

        [HttpGet]
        public async Task<ActionResult<List<SuperHero>>> GetSuperHeroes()
        {
            var responce = _service.GetSuperHeroes();
            return Ok(responce);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SuperHero>> GetSuperHeroById(int id)
        {
            var responce = _service.GetSuperHeroById(id);

            if (responce == null)
                return NotFound("SuperHero not found");

            return Ok(responce);
        }

        [HttpPost]
        public async Task<ActionResult<List<SuperHero>>> AddSuperHero([FromBody] SuperHero newSuperHero)
        {
            var responce = _service.AddSuperHero(newSuperHero);

            return Ok(responce);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<SuperHero>> UpdateSuperHero(int id, [FromBody] SuperHero newHero)
        {
            var responce = _service.UpdateSuperHero(id, newHero);
            
            if (responce== null)
                return NotFound("SuperHero not found");

            return Ok(responce);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSuperHero(int id)
        {
            var responce = _service.DeleteSuperHero(id);

            if (!responce)
                return NotFound("SuperHero not found");

            return NoContent();
        }
    }
}
