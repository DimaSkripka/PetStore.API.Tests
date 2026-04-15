using FluentAssertions;
using Reqnroll;
using System.Net;
using TestFramework.PetStore.Actions;
using TestFramework.PetStore.Commons;
using TestFramework.PetStore.Models;

namespace PetStore.Tests.StepDefinitions
{
    [Binding]
    public class PetLifecycleSteps
    {
        private readonly PetStoreActions _petActions;
        private readonly ScenarioContext _scenarioContext;

        public PetLifecycleSteps(PetStoreActions petActions, ScenarioContext scenarioContext)
        {
            _petActions = petActions;
            _scenarioContext = scenarioContext;
        }

        [When(@"I send a GET request for the created pet")]
        public async Task WhenISendAGetRequestForTheCreatedPet()
        {
            var createdPet = _scenarioContext.Get<Pet>("CreatedPet");
            var response = await _petActions.GetPetByIdRawAsync(createdPet.Id);
            _scenarioContext["Response"] = response;

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var pet = System.Text.Json.JsonSerializer.Deserialize<Pet>(content,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
                    });
                _scenarioContext["RetrievedPet"] = pet;
            }
        }

        [When(@"I send a DELETE request for the created pet")]
        public async Task WhenISendADeleteRequestForTheCreatedPet()
        {
            var createdPet = _scenarioContext.Get<Pet>("CreatedPet");
            var response = await _petActions.DeletePetAsync(createdPet.Id);
            _scenarioContext["Response"] = response;
        }

        [Then(@"the retrieved pet data should match the created pet")]
        public void ThenTheRetrievedPetDataShouldMatchTheCreatedPet()
        {
            var createdPet = _scenarioContext.Get<Pet>("CreatedPet");
            var retrievedPet = _scenarioContext.Get<Pet>("RetrievedPet");

            retrievedPet.Id.Should().Be(createdPet.Id,
                because: $"retrieved pet ID should match created pet ID {createdPet.Id}");
            retrievedPet.Name.Should().Be(createdPet.Name,
                because: $"retrieved pet name should match '{createdPet.Name}' but got '{retrievedPet.Name}'");
            retrievedPet.Status.Should().Be(createdPet.Status,
                because: $"retrieved pet status should match '{createdPet.Status}' but got '{retrievedPet.Status}'");
        }

        [Then(@"the created pet should not have long\.MaxValue as ID")]
        public void ThenTheCreatedPetShouldNotHaveLongMaxValueAsID()
        {
            var createdPet = _scenarioContext.Get<Pet>("CreatedPet");
            createdPet.Id.Should().NotBe(long.MaxValue,
                because: $"Petstore returned long.MaxValue ({long.MaxValue}) as pet ID under concurrent load. " +
                         $"API must guarantee unique ID generation for all requests.");
        }

        [Given(@"multiple pets are created concurrently")]
        public async Task GivenMultiplePetsAreCreatedConcurrently()
        {
            var petNames = new[] { "ConcurrentPet1", "ConcurrentPet2", "ConcurrentPet3", "ConcurrentPet4", "ConcurrentPet5" };

            var tasks = petNames.Select(name => _petActions.AddPetRawAsync(new Pet
            {
                Name = $"{name}_{Guid.NewGuid():N}",
                Status = "available",
                PhotoUrls = ["https://example.com/photo.jpg"]
            }));

            var responses = await Task.WhenAll(tasks);
            var createdPets = new List<Pet>();

            foreach (var response in responses)
            {
                var content = await response.Content.ReadAsStringAsync();
                var pet = System.Text.Json.JsonSerializer.Deserialize<Pet>(content,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
                    });
                if (pet != null)
                    createdPets.Add(pet);
            }

            _scenarioContext["ConcurrentPets"] = createdPets;
        }

        [Then(@"all pets should have unique valid IDs")]
        public void ThenAllPetsShouldHaveUniqueValidIDs()
        {
            var pets = _scenarioContext.Get<List<Pet>>("ConcurrentPets");
            var ids = pets.Select(p => p.Id).ToList();

            ids.Should().OnlyHaveUniqueItems(
                because: "each concurrently created pet should have a unique ID, " +
                         "duplicate IDs indicate API concurrency issues");

            ids.Should().AllSatisfy(id =>
                id.Should().BeGreaterThan(0,
                    because: "all pet IDs should be valid positive numbers"));
        }

        [Then(@"all pets should be immediately retrievable after creation")]
        public async Task ThenAllPetsShouldBeImmediatelyRetrievableAfterCreation()
        {
            var pets = _scenarioContext.Get<List<Pet>>("ConcurrentPets");

            foreach (var pet in pets)
            {
                await PollingHelper.WaitUntilAsync(
                    condition: async () =>
                    {
                        var check = await _petActions.GetPetByIdRawAsync(pet.Id);
                        return check.IsSuccessStatusCode;
                    },
                    maxAttempts: 5,
                    delayMs: 500,
                    timeoutMessage: $"Pet with ID {pet.Id} was not retrievable after concurrent creation",
                    apiPerformanceWarning:
                        $"GET /pet/{pet.Id} required retries after concurrent POST. " +
                        $"API should guarantee read-after-write consistency under concurrent load.");
            }
        }

        [Then(@"no pet should have long\.MaxValue as ID")]
        public void ThenNoPetShouldHaveLongMaxValueAsID()
        {
            var pets = _scenarioContext.Get<List<Pet>>("ConcurrentPets");

            pets.Should().AllSatisfy(pet =>
                pet.Id.Should().NotBe(long.MaxValue,
                    because: $"Petstore returned long.MaxValue ({long.MaxValue}) for pet '{pet.Name}'. " +
                             $"This indicates the API failed to generate a unique ID under concurrent load. " +
                             $"API must guarantee unique ID generation for all concurrent requests."));
        }
    }
}