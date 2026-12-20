using System.Net;
using System.Net.Http.Json;
using DTOs;
using IntegrationTests.Infrastructure;

namespace IntegrationTests
{
    [Collection(DatabaseCollection.Name)]
    public class UsersApiTests
    {
        private const string UsersRoute = "api/users";
        private const string LoginRoute = "api/users/login";
        private const string FirstName = "Dana";
        private const string LastName = "Levi";
        private const string UpdatedLastName = "Cohen";
        private const string Password = "Str0ng!Passw0rd";
        private const string WrongPassword = "wrong-password";
        private const string InvalidEmail = "not-an-email";

        private readonly HttpClient _client;

        public UsersApiTests(DatabaseFixture fixture)
        {
            _client = fixture.Factory.CreateClient();
        }

        // Each test registers its own user, so tests don't depend on each other.
        private static string CreateUniqueEmail() => $"user-{Guid.NewGuid():N}@example.com";

        private async Task<HttpResponseMessage> RegisterAsync(string email)
        {
            return await _client.PostAsJsonAsync(UsersRoute, new UserDTORequest(email, FirstName, LastName, Password));
        }

        [Fact]
        public async Task Register_ValidUser_ReturnsCreatedWithLocation()
        {
            string email = CreateUniqueEmail();

            HttpResponseMessage response = await RegisterAsync(email);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.NotNull(response.Headers.Location);
            UserDTOResponse? user = await response.Content.ReadFromJsonAsync<UserDTOResponse>();
            Assert.NotNull(user);
            Assert.True(user.userId > 0);
            Assert.Equal(email, user.email);
        }

        [Fact]
        public async Task GetUserById_AfterRegister_ReturnsSameUser()
        {
            HttpResponseMessage registerResponse = await RegisterAsync(CreateUniqueEmail());
            UserDTOResponse? registeredUser = await registerResponse.Content.ReadFromJsonAsync<UserDTOResponse>();

            HttpResponseMessage response = await _client.GetAsync(registerResponse.Headers.Location);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(registeredUser, await response.Content.ReadFromJsonAsync<UserDTOResponse>());
        }

        [Fact]
        public async Task GetUserById_MissingUser_ReturnsNotFound()
        {
            HttpResponseMessage response = await _client.GetAsync($"{UsersRoute}/{SeedData.MissingId}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Register_InvalidEmail_ReturnsBadRequest()
        {
            HttpResponseMessage response = await RegisterAsync(InvalidEmail);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Login_CorrectPassword_ReturnsCreatedWithUser()
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync(LoginRoute, new UserDTOLogin(SeedData.UserEmail, SeedData.UserPassword));

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            UserDTOResponseLogin? user = await response.Content.ReadFromJsonAsync<UserDTOResponseLogin>();
            Assert.NotNull(user);
            Assert.Equal(SeedData.UserFirstName, user.firstName);
        }

        [Fact]
        public async Task Login_WrongPassword_ReturnsNotFound()
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync(LoginRoute, new UserDTOLogin(SeedData.UserEmail, WrongPassword));

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task UpdateUser_ExistingUser_SavesChanges()
        {
            string email = CreateUniqueEmail();
            HttpResponseMessage registerResponse = await RegisterAsync(email);
            UserDTOResponse? registeredUser = await registerResponse.Content.ReadFromJsonAsync<UserDTOResponse>();
            Assert.NotNull(registeredUser);
            string userRoute = $"{UsersRoute}/{registeredUser.userId}";

            HttpResponseMessage updateResponse = await _client.PutAsJsonAsync(userRoute, new UserDTORequest(email, FirstName, UpdatedLastName, Password));

            Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
            UserDTOResponse? savedUser = await _client.GetFromJsonAsync<UserDTOResponse>(userRoute);
            Assert.NotNull(savedUser);
            Assert.Equal(UpdatedLastName, savedUser.lastName);
        }

        [Fact]
        public async Task UpdateUser_MissingUser_ReturnsNotFound()
        {
            UserDTORequest request = new(CreateUniqueEmail(), FirstName, LastName, Password);

            HttpResponseMessage response = await _client.PutAsJsonAsync($"{UsersRoute}/{SeedData.MissingId}", request);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
