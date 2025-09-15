using Domain;
using Dtos;
using Heroes.Repository.Interfaces;
using Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services
{
    public class GetHeroService : IGetHeroService
    {
        private readonly IHeroRepository _heroRepository;

        public GetHeroService(IHeroRepository heroRepository)
        {
            _heroRepository = heroRepository;
        }

        public async Task<IEnumerable<GetHeroDto>> Perform()
        {
            var entity = await _heroRepository.GetAllAsync();

            if (entity == null)
            {
                return new List<GetHeroDto>();
            }

            return entity.Select(h => new GetHeroDto
            {
                Id = h.Id,
                Name = h.Name,
                Description = h.Description,
                DateOfBirth = h.DateOfBirth,
                Height = h.Height,
                Weight = h.Weight
                
            }).ToList();
        }

        internal async Task DeleteAsync(int heroIdToDelete)
        {
            throw new NotImplementedException();
        }

        internal async Task<IAsyncEnumerable<HeroDomain>?> GetAllAsync()
        {
            throw new NotImplementedException();
        }
    }
}