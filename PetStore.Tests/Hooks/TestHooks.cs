using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Reqnroll;
using Reqnroll.BoDi;
using TestFramework.PetStore.Actions;
using TestFramework.PetStore.Commons;
using TestFramework.PetStore.Commons.Extensions;
using TestFramework.PetStore.Models;

namespace PetStore.Tests.Hooks
{
    [Binding]
    public class TestHooks
    {
        private readonly IObjectContainer _objectContainer;
        private readonly ScenarioContext _scenarioContext;

        public TestHooks(IObjectContainer objectContainer, ScenarioContext scenarioContext)
        {
            _objectContainer = objectContainer;
            _scenarioContext = scenarioContext;
        }

        [BeforeScenario]
        public void BeforeScenario()
        {
            var configPath = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "appsettings.json"));

            var services = new ServiceCollection();

            services.AddLogging(builder =>
            {
                builder.ClearProviders();
                builder.AddConsole();
                builder.SetMinimumLevel(LogLevel.Information);
            });

            var config = AppConfig.Load(configPath);
            var baseUrl = config.Config.Services?.PetStoreBaseUrl
                ?? throw new InvalidOperationException("PetStoreBaseUrl is not configured");

            services
                .AddAppConfig(configPath)
                .AddBaseHttpClient(baseUrl)
                .AddActions();

            var serviceProvider = services.BuildServiceProvider();

            _objectContainer.RegisterInstanceAs(serviceProvider.GetRequiredService<PetStoreActions>());
        }

        [AfterScenario]
        public async Task AfterScenario()
        {
            if (!_scenarioContext.ContainsKey("CreatedPet"))
                return;

            var createdPet = _scenarioContext.Get<Pet>("CreatedPet");

            if (createdPet?.Id is null or 0 || createdPet.Id == long.MaxValue)
                return;

            try
            {
                var petActions = _objectContainer.Resolve<PetStoreActions>();
                await petActions.DeletePetAsync(createdPet.Id);
            }
            catch (Exception ex)
            {
                TestContext.Progress.WriteLine(
                    $"[CLEANUP WARNING] Failed to delete pet with ID {createdPet.Id} after scenario. " +
                    $"Reason: {ex.Message}");
            }
        }
    }
}