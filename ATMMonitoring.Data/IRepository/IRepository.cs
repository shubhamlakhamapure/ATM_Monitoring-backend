using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ATMMonitoring.Data.IRepository
{
    public interface IRepository<T> where T: class
    {
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> filter = null,
         Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "");

        public IEnumerable<T> GetAll(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "");

        Task<T> GetById(int id, string propertyName);


        Task<T> Add(T entity);


        Task<T> Delete(T entity);

        Task<T> Update(T entity);
        Task<List<T>> UpdateRange(List<T> entity);
    }
}
