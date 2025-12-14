using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace ATMMonitoring.Data.IRepository
{
    public interface IDbContextConfigurationService
    {
        void ConfigureDbContext<TContext>(IServiceCollection services, string connectionStringName) where TContext : DbContext;
    }
}
