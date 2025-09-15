using Domain;
using Dtos;

namespace Services.Interfaces
{
    public interface IGetHeroService
    {
        Task<IEnumerable<GetHeroDto>> Perform();
    }
}