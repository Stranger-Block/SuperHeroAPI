using SuperHeroAPI.Models;

namespace SuperHeroAPI.Services
{
    public class InMemorySuperHeroService : ISuperHeroService
    {
        private static readonly List<SuperHero> _superHeroes = new()
        {
            new SuperHero
            {
                Id = Guid.NewGuid(),
                FirstName = "Iron",
                LastName = "Man",
                Place = "India"
            },
            new SuperHero
            {
                Id = Guid.NewGuid(),
                FirstName = "Thor",
                LastName = "Thunder",
                Place = "UK"
            }
        };

        public Task<List<SuperHero>> GetSuperHeroesAsync()
        {
            var result = _superHeroes.ToList();
            return Task.FromResult(result);
        }

        public Task<SuperHero?> GetSuperHeroByIdAsync(Guid id)
        {
            var result = _superHeroes.FirstOrDefault(x => x.Id == id);
            return Task.FromResult(result);
        }

        public Task<SuperHero> AddSuperHeroAsync(SuperHero newSuperHero)
        {
            newSuperHero.Id = Guid.NewGuid();
            _superHeroes.Add(newSuperHero);

            return Task.FromResult(newSuperHero);
        }

        public Task<SuperHero?> UpdateSuperHeroAsync(Guid id, SuperHero updatedHero)
        {
            var result = _superHeroes.FirstOrDefault(x => x.Id == id);

            if (result == null)
                return Task.FromResult<SuperHero?>(null);

            result.FirstName = updatedHero.FirstName;
            result.LastName = updatedHero.LastName;
            result.Place = updatedHero.Place;

            return Task.FromResult<SuperHero?>(result);
        }

        public Task<bool> DeleteSuperHeroAsync(Guid id)
        {
            var result = _superHeroes.FirstOrDefault(x => x.Id == id);

            if (result == null)
                return Task.FromResult(false);

            _superHeroes.Remove(result);
            return Task.FromResult(true);
        }
    }
}
