using Microsoft.Extensions.DependencyInjection;
using TestFramework.PetStore.Commons.HttpClient;

namespace TestFramework.PetStore.Commons.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBaseHttpClient(this IServiceCollection services, string baseUrl)
        {
            services.AddHttpClient<BaseHttpClient>(client =>
            {
                client.BaseAddress = new Uri(baseUrl);
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });

            return services;
        }

        public static IServiceCollection AddAppConfig(this IServiceCollection services, string configFilePath) =>
            services.AddSingleton(AppConfig.Load(configFilePath));

        public static IServiceCollection AddActions(this IServiceCollection services)
        {
            var actionTypes = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(t => t.IsClass
                    && !t.IsAbstract
                    && typeof(Actions.Actions).IsAssignableFrom(t));

            foreach (var actionType in actionTypes)
                services.AddTransient(actionType);

            return services;
        }
    }
}