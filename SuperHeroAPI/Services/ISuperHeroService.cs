using Microsoft.AspNetCore.Mvc;
using SuperHeroAPI.Models;

namespace SuperHeroAPI.Services
{
    public interface ISuperHeroService
    {
        Task<List<SuperHero>> GetSuperHeroesAsync();
        Task<SuperHero?> GetSuperHeroByIdAsync(Guid id);
        Task<SuperHero> AddSuperHeroAsync(SuperHero newSuperHero);
        Task<SuperHero?> UpdateSuperHeroAsync(Guid id, SuperHero updatedHero);
        Task<bool> DeleteSuperHeroAsync(Guid id);
    }
}
