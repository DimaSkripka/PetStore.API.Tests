using FluentAssertions;
using Reqnroll;
using System.Net;
using TestFramework.PetStore.Actions;
using TestFramework.PetStore.Models;

namespace PetStore.Tests.StepDefinitions
{
    [Binding]
    public class AddPetSteps
    {
        private readonly PetStoreActions _petActions;
        private readonly ScenarioContext _scenarioContext;

        public AddPetSteps(PetStoreActions petActions, ScenarioContext scenarioContext)
        {
            _petActions = petActions;
            _scenarioContext = scenarioContext;
        }

        [Given(@"I have a valid pet with name ""(.*)"" and status ""(.*)""")]
        public void GivenIHaveAValidPetWithNameAndStatus(string name, string status)
        {
            var pet = new Pet
            {
                Name = name,
                Status = status,
                PhotoUrls = ["https://example.com/photo.jpg"]
            };
            _scenarioContext["Pet"] = pet;
        }

        [Given(@"I have a pet with full details name ""(.*)"" category ""(.*)"" and status ""(.*)""")]
        public void GivenIHaveAPetWithFullDetails(string name, string categoryName, string status)
        {
            var pet = new Pet
            {
                Name = name,
                Status = status,
                PhotoUrls = ["https://example.com/photo.jpg"],
                Category = new Category { Id = 1, Name = categoryName },
                Tags = [new Tag { Id = 1, Name = "test-tag" }]
            };
            _scenarioContext["Pet"] = pet;
        }

        [Given(@"I have an invalid pet request body")]
        public void GivenIHaveAnInvalidPetRequestBody()
        {
            _scenarioContext["InvalidBody"] = new { invalid = "data", foo = 123 };
        }

        [When(@"I send a POST request to add the pet")]
        public async Task WhenISendAPostRequestToAddThePet()
        {
            var pet = _scenarioContext.Get<Pet>("Pet");
            var response = await _petActions.AddPetRawAsync(pet);
            _scenarioContext["Response"] = response;

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var createdPet = System.Text.Json.JsonSerializer.Deserialize<Pet>(content,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
                    });
                _scenarioContext["CreatedPet"] = createdPet;
            }
        }

        [When(@"I send a POST request with invalid body")]
        public async Task WhenISendAPostRequestWithInvalidBody()
        {
            var body = _scenarioContext["InvalidBody"];
            var response = await _petActions.AddPetRawAsync(body);
            _scenarioContext["Response"] = response;
        }

        [Then(@"the response should contain the pet with name ""(.*)""")]
        public void ThenTheResponseShouldContainThePetWithName(string expectedName)
        {
            var createdPet = _scenarioContext.Get<Pet>("CreatedPet");
            createdPet.Name.Should().StartWith(expectedName,
                because: $"response pet name should start with '{expectedName}' but got '{createdPet.Name}'");
        }

        [Then(@"the response should contain a valid pet ID")]
        public void ThenTheResponseShouldContainAValidPetID()
        {
            var createdPet = _scenarioContext.Get<Pet>("CreatedPet");
            createdPet.Id.Should().BeGreaterThan(0,
                because: $"created pet should have valid ID greater than 0 but got {createdPet.Id}");
        }

        [Then(@"the pet should have category ""(.*)""")]
        public void ThenThePetShouldHaveCategory(string expectedCategory)
        {
            var createdPet = _scenarioContext.Get<Pet>("CreatedPet");
            createdPet.Category.Should().NotBeNull(
                because: "pet category should not be null");
            createdPet.Category!.Name.Should().Be(expectedCategory,
                because: $"pet category should be '{expectedCategory}' but got '{createdPet.Category?.Name}'");
        }

        [Then(@"I should be able to retrieve the pet by its ID")]
        public async Task ThenIShouldBeAbleToRetrieveThePetByItsID()
        {
            var createdPet = _scenarioContext.Get<Pet>("CreatedPet");
            var getResponse = await _petActions.GetPetByIdRawAsync(createdPet.Id);
            getResponse.StatusCode.Should().Be(HttpStatusCode.OK,
                because: $"GET /pet/{createdPet.Id} after creation should return 200 but got {(int)getResponse.StatusCode}");
        }
    }
}