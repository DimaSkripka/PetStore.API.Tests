using FluentAssertions;
using Reqnroll;
using System.Net;
using TestFramework.PetStore.Actions;
using TestFramework.PetStore.Commons;
using TestFramework.PetStore.Models;

namespace PetStore.Tests.StepDefinitions
{
    [Binding]
    public class GetPetSteps
    {
        private readonly PetStoreActions _petActions;
        private readonly ScenarioContext _scenarioContext;

        public GetPetSteps(PetStoreActions petActions, ScenarioContext scenarioContext)
        {
            _petActions = petActions;
            _scenarioContext = scenarioContext;
        }

        [Given(@"a pet with name ""(.*)"" and status ""(.*)"" exists in the store")]
        public async Task GivenAPetExistsInTheStore(string name, string status)
        {
            var uniqueName = $"{name}_{Guid.NewGuid():N}";
            var pet = new Pet
            {
                Name = uniqueName,
                Status = status,
                PhotoUrls = ["https://example.com/photo.jpg"]
            };

            var createdPet = await _petActions.AddPetAsync(pet);
            createdPet.Id.Should().BeGreaterThan(0,
                because: "created pet should have a valid ID");
            _scenarioContext["CreatedPet"] = createdPet;

            await PollingHelper.WaitUntilAsync(
                condition: async () =>
                {
                    var check = await _petActions.GetPetByIdRawAsync(createdPet.Id);
                    return check.IsSuccessStatusCode;
                },
                maxAttempts: 10,
                delayMs: 1000,
                timeoutMessage: $"Pet with ID {createdPet.Id} was not accessible after creation",
                apiPerformanceWarning:
                    $"GET /pet/{createdPet.Id} was not immediately consistent after POST. " +
                    $"API should guarantee read-after-write consistency. " +
                    $"This is a potential issue under high load scenarios.");
        }

        [Given(@"I have a non-existing pet ID (.*)")]
        public void GivenIHaveANonExistingPetId(long petId)
        {
            _scenarioContext["NonExistingPetId"] = petId;
        }

        [Given(@"I have an invalid pet ID ""(.*)""")]
        public void GivenIHaveAnInvalidPetId(string invalidId)
        {
            _scenarioContext["InvalidPetId"] = invalidId;
        }

        [When(@"I send a GET request for that pet by ID")]
        public async Task WhenISendAGetRequestForThatPetById()
        {
            long petId;

            if (_scenarioContext.ContainsKey("CreatedPet"))
            {
                var createdPet = _scenarioContext.Get<Pet>("CreatedPet");
                petId = createdPet.Id;
            }
            else
            {
                petId = _scenarioContext.Get<long>("NonExistingPetId");
            }

            var response = await _petActions.GetPetByIdRawAsync(petId);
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

        [When(@"I send a GET request with invalid ID")]
        public async Task WhenISendAGetRequestWithInvalidId()
        {
            var invalidId = _scenarioContext.Get<string>("InvalidPetId");
            var response = await _petActions.GetRawWithStringIdAsync(invalidId);
            _scenarioContext["Response"] = response;
        }

        [Then(@"the retrieved pet name should match ""(.*)""")]
        public void ThenTheRetrievedPetNameShouldMatch(string expectedName)
        {
            var createdPet = _scenarioContext.Get<Pet>("CreatedPet");
            var retrievedPet = _scenarioContext.Get<Pet>("RetrievedPet");
            retrievedPet.Name.Should().Be(createdPet.Name,
                because: $"retrieved pet name should match created pet name '{createdPet.Name}' but got '{retrievedPet.Name}'");
        }

        [Then(@"the retrieved pet status should match ""(.*)""")]
        public void ThenTheRetrievedPetStatusShouldMatch(string expectedStatus)
        {
            var retrievedPet = _scenarioContext.Get<Pet>("RetrievedPet");
            retrievedPet.Status.Should().Be(expectedStatus,
                because: $"retrieved pet status should be '{expectedStatus}' but got '{retrievedPet.Status}'");
        }

        [When(@"I send a GET request for non-existing pet")]
        public async Task WhenISendAGetRequestForNonExistingPet()
        {
            var petId = _scenarioContext.Get<long>("NonExistingPetId");
            var response = await _petActions.GetPetByIdRawAsync(petId);
            _scenarioContext["Response"] = response;
        }
    }
}