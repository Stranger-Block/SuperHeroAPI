using Microsoft.AspNetCore.Mvc;
using SuperHeroAPI.Models;

namespace SuperHeroAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuperHeroController : ControllerBase
    {
        private static readonly List<SuperHero> _superHeroes = new()
        {
            new SuperHero
            {
                Id = 1,
                FirstName = "Iron",
                LastName = "Man",
                Place = "India"
            },
            new SuperHero
            {
                Id = 2,
                FirstName = "Thor",
                LastName = "Thunder",
                Place = "UK"
            }
        };

        [HttpGet]
        public ActionResult<List<SuperHero>> GetSuperHeroes()
        {
            return Ok(_superHeroes);
        }

        [HttpGet("{id}")]
        public ActionResult<SuperHero> GetSuperHeroById(int id)
        {
            SuperHero? superhero = _superHeroes.Find(x => x.Id == id);

            if (superhero == null)
                return NotFound("SuperHero not found");

            return Ok(superhero);
        }

        [HttpPost]
        public ActionResult<List<SuperHero>> AddSuperHero([FromBody] SuperHero newSuperHero)
        {
            _superHeroes.Add(newSuperHero);

            return Ok(_superHeroes);
        }

        [HttpPut("{id}")]
        public ActionResult<SuperHero> UpdateSuperHero(int id, [FromBody] SuperHero newHero)
        {
            SuperHero? superhero = _superHeroes.Find(x => x.Id == id);

            if (superhero == null)
                return NotFound("SuperHero not found");

            superhero.FirstName = newHero.FirstName;
            superhero.LastName = newHero.LastName;
            superhero.Place = newHero.Place;

            return Ok(superhero);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteSuperHero(int id)
        {
            SuperHero? superhero = _superHeroes.Find(x => x.Id == id);

            if (superhero == null)
                return NotFound("SuperHero not found");

            _superHeroes.Remove(superhero);
            return NoContent();
        }
    }
}
