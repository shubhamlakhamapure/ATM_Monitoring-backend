using ATMMonitoring.Data.IRepository;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ATMMonitoring.Data.Repository
{
    public class Repository<T> : IDisposable, IRepository<T> where T : class
    {
        private readonly DbSet<T> _dbSet;
        private readonly ApplicationDbContext _context;

        public Repository( ApplicationDbContext context)
        {
            _context = context;
        }

        #region IDisposable Members

        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        #endregion


        public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "")
        {
            IQueryable<T> query = _dbSet;

            if (filter is not null)
            {
                query = query.Where(filter);
            }

            foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            if (orderBy != null)
            {
                return await orderBy(query).ToListAsync();
            }
            else
            {
                return query.AsNoTracking().ToList();
            }

        }

        public IEnumerable<T> GetAll(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "")
        {
            IQueryable<T> Query = _dbSet;

            if (filter != null)
            {
                Query = Query.Where(filter);
            }

            foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                Query = Query.Include(includeProperty); // Assign back to Query
            }

            if (orderBy != null)
            {
                return orderBy(Query).ToList();
            }
            else
            {
                return Query.AsNoTracking().ToList();
            }
        }

        public async Task<T> GetById(int id, string propertyName)
        {
            return await _dbSet.AsNoTracking().FirstOrDefaultAsync(e => EF.Property<int>(e, $"{propertyName}") == id);
        }

        public async Task<T> Add(T entity)
        {
            await _dbSet.AddAsync(entity);
            return entity;
        }

        public async Task<T> Delete(T entity)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
            {
                _dbSet.Attach(entity);
            }
            _dbSet.Remove(entity);
            return entity;
        }

        public async Task DeleteById(int id)
        {
            var entityToDelete = await _dbSet.FindAsync(id);
            var T = Delete(entityToDelete);
        }

        public async Task<T> Update(T entity)
        {

            _dbSet.Update(entity);
            _context.Entry(entity).State |= EntityState.Modified;
            return entity;
        }

        public async Task<List<T>> UpdateRange(List<T> entity)
        {
            IEnumerable<T> obj = entity;
            _dbSet.UpdateRange(obj);
            return entity;
        }




    }
}
