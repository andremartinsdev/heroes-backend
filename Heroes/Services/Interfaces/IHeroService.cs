using Domain;
using System.Collections.Generic;
using System.Threading.Tasks;
using Services.Interfaces;

namespace Services.Interfaces
{
    public interface IHeroService
    {
        Task AddAsync(HeroDomain entity);
        Task DeleteAsync(int id);
        Task<HeroDomain> GetByIdAsync(int id);
        Task<List<HeroDomain>> GetAllAsync();
    }
}