using Microsoft.AspNetCore.Mvc;
using SuperHeroAPI.Models;

namespace SuperHeroAPI.Services
{
    public interface ISuperHeroService
    {
        List<SuperHero> GetSuperHeroes();
        SuperHero? GetSuperHeroById(int id);
        SuperHero AddSuperHero(SuperHero newSuperHero);
        SuperHero? UpdateSuperHero(int id, SuperHero newHero);
        bool DeleteSuperHero(int id);
    }
}
