using Domain;
using Dtos;

namespace Heroes.Services.Interfaces
{
    public interface ICreateHeroService
    {
        Task Perform(CreateHeroDto hero);
    }
}