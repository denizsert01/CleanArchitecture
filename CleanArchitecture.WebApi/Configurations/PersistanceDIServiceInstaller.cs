
using CleanArchitecture.Application.Services;
using CleanArchitecture.Domain.Repositories;
using CleanArchitecture.Persistance.Context;
using CleanArchitecture.Persistance.Repositories;
using CleanArchitecture.Persistance.Services;
using CleanArchitecture.WebApi.Middleware;
using GenericRepository;

namespace CleanArchitecture.WebApi.Configurations
{
    public sealed class PersistanceDIServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration, IHostBuilder host)
        {            
            services.AddScoped<ICarService, CarService>();

            // ExceptionMiddleware her çağrıldığında bir instance türetilir ve yaşam süresi olur
            services.AddTransient<ExceptionMiddleware>();

            //// generic repository'nin dependency injectionu
            services.AddScoped<IUnitOfWork>(cfr => cfr.GetRequiredService<AppDbContext>());

            // ICarRepository instance'ını türetmek istediğimizde CarRepository türet
            services.AddScoped<ICarRepository, CarRepository>();

            services.AddScoped<IAuthService, AuthService>();

            services.AddScoped<IRoleService, RoleService>();

            services.AddScoped<IUserRoleService, UserRoleService>();
            services.AddScoped<IUserRoleRepository, UserRoleRepository>();
            
        }

    }
}
