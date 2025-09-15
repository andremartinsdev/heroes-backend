using Domain;

namespace Heroes.Repository.Interfaces
{
    public interface IHeroRepository
    {
        Task<List<HeroDomain>> GetAllAsync();
        Task<HeroDomain> GetByIdAsync(int id);
        Task Create(HeroDomain entity);
        Task UpdateAsync(HeroDomain entity);
        Task DeleteAsync(int id);
    }
}