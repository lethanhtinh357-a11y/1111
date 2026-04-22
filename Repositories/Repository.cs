using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using System.Linq.Expressions;

namespace SupermarketManagement.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly SupermarketContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(SupermarketContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public IQueryable<T> GetAll() => _dbSet.AsQueryable();

        public Task<T?> GetByIdAsync(object id) => _dbSet.FindAsync(id).AsTask();

        public Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate) =>
            _dbSet.FirstOrDefaultAsync(predicate);

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        public void Remove(T entity)
        {
            _dbSet.Remove(entity);
        }

        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}

