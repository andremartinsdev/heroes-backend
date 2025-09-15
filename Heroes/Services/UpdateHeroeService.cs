using Domain;
using Dtos;
using Heroes.Repository.Interfaces;
using Services.Interfaces;

namespace Services
{
    public class UpdateHeroService : IUpdateHeroService
    {
        private readonly IHeroRepository _heroRepository;

        public UpdateHeroService(IHeroRepository heroRepository)
        {
            _heroRepository = heroRepository;
        }

        public async Task Perform(int id, UpdateHeroDto hero)
        {
            var existingHero = await _heroRepository.GetByIdAsync(id);
            if (existingHero == null)
            {
                throw new ArgumentException($"Herói com ID {id} não encontrado.");
            }

            existingHero.Name = hero.Name;
            existingHero.Description = hero.Description;
            existingHero.Weight = hero.Weight;
            existingHero.Height = hero.Height;
            existingHero.DateOfBirth = hero.DateOfBirth;

            await _heroRepository.UpdateAsync(existingHero);
        }
    }
} 