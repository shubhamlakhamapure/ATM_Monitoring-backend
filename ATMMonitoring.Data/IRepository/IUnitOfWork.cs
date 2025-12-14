using System;
using System.Collections.Generic;
using System.Text;

namespace ATMMonitoring.Data.IRepository
{
    public interface IUnitOfWork
    {
        IRepository<T> Repository<T>() where T : class;
        void Save();
        Task SaveAsync();
    }
}
