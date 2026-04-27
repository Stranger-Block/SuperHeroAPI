using SuperHeroAPI.Models;

namespace SuperHeroAPI.Services
{
    public class SuperHeroService : ISuperHeroService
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


        public List<SuperHero> GetSuperHeroes()
        {
            return _superHeroes;
        }

        public SuperHero? GetSuperHeroById(int id)
        {
            SuperHero? superhero = _superHeroes.Find(x => x.Id == id);

            if (superhero == null)
                return null;

            return superhero;
        }
        public SuperHero AddSuperHero(SuperHero newSuperHero)
        {
            _superHeroes.Add(newSuperHero);

            return newSuperHero;
        }         

        public SuperHero? UpdateSuperHero(int id, SuperHero newHero)
        {
            SuperHero? superhero = _superHeroes.Find(x => x.Id == id);

            if (superhero == null)
                return null;

            superhero.FirstName = newHero.FirstName;
            superhero.LastName = newHero.LastName;
            superhero.Place = newHero.Place;

            return superhero;
        }
        public bool DeleteSuperHero(int id)
        {
            SuperHero? superhero = _superHeroes.Find(x => x.Id == id);

            if (superhero == null)
                return false;

            _superHeroes.Remove(superhero);
            return true;
        }
    }
}
