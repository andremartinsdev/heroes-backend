using Domain;
using Dtos;
using Heroes.Repository.Interfaces;
using Heroes.Services.Interfaces;
using Services.Interfaces;

namespace Heroes.Services
{
    public class CreateHeroService : ICreateHeroService
    {
        private readonly IHeroRepository _heroRepository;

        public CreateHeroService(IHeroRepository heroRepository)
        {
            _heroRepository = heroRepository;
        }

        public async Task Perform(CreateHeroDto hero)
        {
            var entity = new HeroDomain
            {
                Name = hero.Name,
                Description = hero.Description,
                Weight = hero.Weight,
                Height = hero.Height,
                DateOfBirth = hero.DateOfBirth,
            };

            await _heroRepository.Create(entity);
        }
    }
}