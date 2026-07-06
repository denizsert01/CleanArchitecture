using System.Reflection;

namespace CleanArchitecture.WebApi.Configurations
{
    public static class DependencyInjection
    {
        public static IServiceCollection InstallServices(
            this IServiceCollection services,
            IConfiguration configuration,
            IHostBuilder host,
            params Assembly[] assemblies)
        {
            // implemetlediğimiz listeyi elde et
            IEnumerable<IServiceInstaller> serviceInstallers = assemblies
                .SelectMany(s => s.DefinedTypes)
                .Where(IsAssignableToType<IServiceInstaller>)
                .Select(Activator.CreateInstance)
                .Cast<IServiceInstaller>();

            //install methodlarını tek tek çalıştır
            foreach (IServiceInstaller serviceInstaller in serviceInstallers)
            {
                serviceInstaller.Install(services, configuration, host);
            }

            return services;

            // class 
            static bool IsAssignableToType<T>(TypeInfo typeInfo)
             => typeof(T).IsAssignableFrom(typeInfo) &&
             !typeInfo.IsInterface &&
             !typeInfo.IsAbstract;

        }


    }
}
