using Dtos;

namespace Services.Interfaces
{
    public interface IUpdateHeroService
    {
        Task Perform(int id, UpdateHeroDto hero);
    }
} 