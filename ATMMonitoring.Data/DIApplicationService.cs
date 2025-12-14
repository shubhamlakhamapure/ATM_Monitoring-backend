using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using ATMMonitoring.Data.Repository;
using ATMMonitoring.Data.IRepository;

namespace ATMMonitoring.Data
{
    public static class DIApplicationService
    {

        public static IServiceCollection AddDIServices(this IServiceCollection services)
        {

            //services.AddAutoMapper(typeof(MapperConfig));

            services.AddSingleton<IDbContextConfigurationService, DbContextConfigurationService>();
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddTransient<IUserService, UserService>();
            //services.AddTransient<IBankService, BankService>();
            //services.AddTransient<IDepartmentService, DepartmentService>();
            //services.AddTransient<IMenuService, MenuService>();



            services.AddTransient<AuthLdapService>();
            services.AddTransient<IAuthService, AuthService>();

            //services.AddTransient<IATMStatusService, ATMStatusService>();
            //services.AddTransient<IATMDeviceTypeService, ATMDeviceTypeService>();
            //services.AddTransient<IATMCategoryService, ATMCategoryService>();
            //services.AddTransient<IATMModelService, ATMModelService>();
            //services.AddTransient<IATMSeverityService, ATMSeverityService>();
            //services.AddTransient<IATMStatusGroup, ATMStatusGroupService>();
            //services.AddTransient<IATMTicketStatusService, ATMTicketStatusService>();
            //services.AddTransient<ITicketEngineService, TicketEngineService>();
            //services.AddTransient<IATMsService, ATMsService>();




            return services;
        }

    }
}
