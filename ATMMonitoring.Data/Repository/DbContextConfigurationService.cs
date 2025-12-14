using ATMMonitoring.Data.IRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Text;

namespace ATMMonitoring.Data.Repository
{
    public class DbContextConfigurationService : IDbContextConfigurationService
    {
        private readonly IConfiguration _configuration;

        public DbContextConfigurationService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void ConfigureDbContext<TContext>(IServiceCollection services, string connectionStringName) where TContext : DbContext
        {
            string encodedConnectionString = _configuration.GetConnectionString(connectionStringName);

            if (string.IsNullOrEmpty(encodedConnectionString))
            {
                throw new InvalidOperationException($"The encoded connection string for '{connectionStringName}' is not configured properly.");
            }

            string decodedConnectionString;
            try
            {
                decodedConnectionString = Encoding.UTF8.GetString(Convert.FromBase64String(encodedConnectionString));
            }
            catch (FormatException ex)
            {
                throw new InvalidOperationException($"The encoded connection string for '{connectionStringName}' is not a valid Base64 string.", ex);
            }

            if (string.IsNullOrEmpty(decodedConnectionString))
            {
                throw new InvalidOperationException($"The decoded connection string for '{connectionStringName}' is null or empty.");
            }

            services.AddDbContext<TContext>(options =>
                options.UseSqlServer(decodedConnectionString));
        }
    }
}
