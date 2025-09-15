using Domain;
using Heroes.Database;
using Heroes.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class HeroRepository: IHeroRepository
    {
        private readonly HeroesDbContext _context;

        public HeroRepository(HeroesDbContext context)
        {
            _context = context;
        }

        public async Task<List<HeroDomain>> GetAllAsync()
        {
            return await _context.Set<HeroDomain>().ToListAsync();
        }

        public async Task<HeroDomain> GetByIdAsync(int id)
        {
            return await _context.Set<HeroDomain>().FindAsync(id);
        }

        public async Task Create(HeroDomain entity)
        {
            _context.Set<HeroDomain>().Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(HeroDomain entity)
        {
            _context.Set<HeroDomain>().Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Set<HeroDomain>().FindAsync(id);
            if (entity != null)
            {
                _context.Set<HeroDomain>().Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}