using Heroes.Repository.Interfaces;
using Services.Interfaces;

namespace Services
{
    public class DeleteHeroService : IDeleteHeroService
    {
        private readonly IHeroRepository _heroRepository;

        public DeleteHeroService(IHeroRepository heroRepository)
        {
            _heroRepository = heroRepository;
        }

        public async Task Perform(int id)
        {
            await _heroRepository.DeleteAsync(id);
        }
    }
}