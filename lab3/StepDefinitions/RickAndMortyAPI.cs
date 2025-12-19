using RestSharp;
using TechTalk.SpecFlow;
using NUnit.Framework;

namespace RickAndMortyApiSteps
{
    [Binding]
    public class RickAndMortyApiSteps
    {
        private RestClient _client;
        private RestResponse _response;

        [Given(@"Rick and Morty API is available")]
        public void GivenRickAndMortyApiIsAvailable()
        {
            _client = new RestClient("https://rickandmortyapi.com/api/");
        }

        [When(@"I send GET request to ""(.*)""")]
        public void WhenISendGETRequestTo(string endpoint)
        {
            var request = new RestRequest(endpoint, Method.Get);
            _response = _client.Execute(request);
        }

        [Then(@"response status code should be (\d+)")]
        public void ThenResponseStatusCodeShouldBe(int statusCode)
        {
            Assert.AreEqual(statusCode, (int)_response.StatusCode);
        }

        [Then(@"response should contain ""(.*)""")]
        public void ThenResponseShouldContain(string expectedText)
        {
            Assert.IsTrue(_response.Content.Contains(expectedText));
        }
    }
}
