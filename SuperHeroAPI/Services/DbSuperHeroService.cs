using SuperHeroAPI.Data;
using Microsoft.EntityFrameworkCore;
using SuperHeroAPI.Models;

namespace SuperHeroAPI.Services
{
    public class DbSuperHeroService(DataContext dataContext) : ISuperHeroService
    {
        private readonly DataContext _dataContext = dataContext;

        public async Task<List<SuperHero>> GetSuperHeroesAsync()
        {
            var result = await _dataContext.SuperHeroes.ToListAsync();

            return result;
        }

        public async Task<SuperHero?> GetSuperHeroByIdAsync(Guid id)
        {
            var result = await _dataContext.SuperHeroes.FindAsync(id);

            return result;
        }

        public async Task<SuperHero> AddSuperHeroAsync(SuperHero newSuperHero)
        {
            newSuperHero.Id = Guid.NewGuid();
            _dataContext.SuperHeroes.Add(newSuperHero);

            await _dataContext.SaveChangesAsync();

            return newSuperHero;
        }

        public async Task<SuperHero?> UpdateSuperHeroAsync(Guid id, SuperHero updatedHero)
        {
            SuperHero? result = await _dataContext.SuperHeroes.FindAsync(id);

            if (result == null)
                return null ;

            result.FirstName = updatedHero.FirstName;
            result.LastName = updatedHero.LastName;
            result.Place = updatedHero.Place;

            await _dataContext.SaveChangesAsync();

            return result;
        }

        public async Task<bool> DeleteSuperHeroAsync(Guid id)
        {
            var result = await _dataContext.SuperHeroes.FindAsync(id);

            if (result == null)
                return false;

            _dataContext.SuperHeroes.Remove(result);

            await _dataContext.SaveChangesAsync();
            return true;
        }
    }
}
