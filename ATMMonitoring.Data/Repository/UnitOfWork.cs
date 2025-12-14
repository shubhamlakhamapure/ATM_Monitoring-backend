using ATMMonitoring.Data.IRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace ATMMonitoring.Data.Repository
{
    public class UnitOfWork :IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext dbContext)
        {
            _context = dbContext;
        }

        public IRepository<T> Repository<T>() where T : class
        {
            IRepository<T> Repository = new Repository<T>(_context);
            return Repository;
        }
        public void Save()
        {
            _context.SaveChanges();

        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
            //return true;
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
    }
}
