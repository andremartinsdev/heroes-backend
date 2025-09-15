using Domain;

namespace Services.Interfaces
{
    public interface IGetHeroByIdService
    {
        Task<HeroDomain> Perform(int id);
    }
}