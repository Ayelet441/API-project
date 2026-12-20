using System.Net;
using System.Net.Http.Json;
using IntegrationTests.Infrastructure;

namespace IntegrationTests
{
    [Collection(DatabaseCollection.Name)]
    public class PasswordApiTests
    {
        private const string PasswordRoute = "api/password";
        private const string StrongPassword = "Tr0mbone!Galaxy#Pickle42";
        private const int MinScore = 0;
        private const int MaxScore = 4;

        private readonly HttpClient _client;

        public PasswordApiTests(DatabaseFixture fixture)
        {
            _client = fixture.Factory.CreateClient();
        }

        [Fact]
        public async Task CheckPassword_ReturnsOkWithScoreInRange()
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync(PasswordRoute, StrongPassword);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            int score = await response.Content.ReadFromJsonAsync<int>();
            Assert.InRange(score, MinScore, MaxScore);
        }
    }
}
