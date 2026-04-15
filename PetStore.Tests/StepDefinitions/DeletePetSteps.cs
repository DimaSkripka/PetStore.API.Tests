using FluentAssertions;
using Reqnroll;
using System.Net;
using TestFramework.PetStore.Actions;
using TestFramework.PetStore.Models;

namespace PetStore.Tests.StepDefinitions
{
    [Binding]
    public class DeletePetSteps
    {
        private readonly PetStoreActions _petActions;
        private readonly ScenarioContext _scenarioContext;

        public DeletePetSteps(PetStoreActions petActions, ScenarioContext scenarioContext)
        {
            _petActions = petActions;
            _scenarioContext = scenarioContext;
        }

        [When(@"I send a DELETE request for that pet by ID")]
        public async Task WhenISendADeleteRequestForThatPetById()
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

            var response = await _petActions.DeletePetAsync(petId);
            _scenarioContext["Response"] = response;
        }

        [When(@"I send a DELETE request with invalid ID")]
        public async Task WhenISendADeleteRequestWithInvalidId()
        {
            var invalidId = _scenarioContext.Get<string>("InvalidPetId");
            var response = await _petActions.DeleteRawWithStringIdAsync(invalidId);
            _scenarioContext["Response"] = response;
        }

        [Then(@"sending a GET request for that pet should return 404")]
        public async Task ThenSendingAGetRequestForThatPetShouldReturn404()
        {
            var createdPet = _scenarioContext.Get<Pet>("CreatedPet");
            var response = await _petActions.GetPetByIdRawAsync(createdPet.Id);
            response.StatusCode.Should().Be(HttpStatusCode.NotFound,
                because: $"deleted pet GET should return 404 but got {(int)response.StatusCode} {response.StatusCode}");
        }
    }
}