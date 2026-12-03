using Microsoft.EntityFrameworkCore;
using Project1.Data;
using Project1.Repositories.Interfaces;

namespace Project1.Repositories.implementations
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly ITIContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(ITIContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.AsNoTracking().ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}