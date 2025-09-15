using Dtos;

namespace Services.Interfaces
{
    public interface IDeleteHeroService
    {
        Task Perform(int id);
    }
}