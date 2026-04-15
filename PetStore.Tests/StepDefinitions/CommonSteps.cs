using FluentAssertions;
using Reqnroll;
using System.Net;

namespace PetStore.Tests.StepDefinitions
{
    [Binding]
    public class CommonSteps
    {
        private readonly ScenarioContext _scenarioContext;

        public CommonSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [Then(@"the response status should be 200")]
        public void ThenTheResponseStatusShouldBe200()
        {
            var response = _scenarioContext.Get<HttpResponseMessage>("Response");
            response.StatusCode.Should().Be(HttpStatusCode.OK,
                because: $"expected 200 OK but got {(int)response.StatusCode} {response.StatusCode}");
        }

        [Then(@"the response status should be 404")]
        public void ThenTheResponseStatusShouldBe404()
        {
            var response = _scenarioContext.Get<HttpResponseMessage>("Response");
            response.StatusCode.Should().Be(HttpStatusCode.NotFound,
                because: $"expected 404 NotFound but got {(int)response.StatusCode} {response.StatusCode}");
        }

        [Then(@"the response status should be 400")]
        public void ThenTheResponseStatusShouldBe400()
        {
            var response = _scenarioContext.Get<HttpResponseMessage>("Response");
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest,
                because: $"expected 400 BadRequest but got {(int)response.StatusCode} {response.StatusCode}");
        }

        [Then(@"the response status should be 4xx or 5xx")]
        public void ThenTheResponseStatusShouldBe4xxOr5xx()
        {
            var response = _scenarioContext.Get<HttpResponseMessage>("Response");
            var statusCode = (int)response.StatusCode;
            statusCode.Should().BeGreaterThanOrEqualTo(400,
                because: $"Petstore API should reject invalid request body with 4xx/5xx, " +
                          $"but returned {statusCode} {response.StatusCode}. " +
                          $"Note: Petstore is a public demo API and may accept malformed bodies.");
        }
    }
}