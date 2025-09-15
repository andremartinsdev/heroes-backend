using Domain;
using Heroes.Repository.Interfaces;
using Services.Interfaces;

namespace Services
{
    public class GetHeroByIdService : IGetHeroByIdService
    {
        private readonly IHeroRepository _heroRepository;

        public GetHeroByIdService(IHeroRepository heroRepository)
        {
            _heroRepository = heroRepository;
        }

        public async Task<HeroDomain> Perform(int id)
        {
            return await _heroRepository.GetByIdAsync(id);
        }

        internal async Task<IAsyncEnumerable<object>> GetByIdAsync(int v)
        {
            throw new NotImplementedException();
        }
    }
}