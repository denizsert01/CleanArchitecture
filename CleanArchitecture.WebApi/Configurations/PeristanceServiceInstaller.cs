
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Persistance.Context;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace CleanArchitecture.WebApi.Configurations
{
    public sealed class PeristanceServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration, IHostBuilder host)
        {
            // automapper persistance katmanında kendi yapısını otomatik bulacak
            services.AddAutoMapper(typeof(CleanArchitecture.Persistance.AssemblyReference).Assembly);

            // sql baglantisi
            string connectionString = configuration.GetConnectionString("SqlServer");
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

            // password özelleştirmesi
            services.AddIdentity<User, Role>(options =>
            {
                options.Password.RequireNonAlphanumeric = false; //özel karakter veya boşluk
                options.Password.RequiredLength = 1;
                options.Password.RequireUppercase = false;
            }).AddEntityFrameworkStores<AppDbContext>();

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .Enrich.FromLogContext() // detaylı loglama için
                .WriteTo.Console()
                .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day) // - koyma sebebi ayarıyla beraber her gün yeni dosyaya kaydettirmek
                .WriteTo.MSSqlServer(
                connectionString: connectionString,
                tableName: "Logs",
                autoCreateSqlTable: true)
                .CreateLogger();

            host.UseSerilog();
        }
    }
}
