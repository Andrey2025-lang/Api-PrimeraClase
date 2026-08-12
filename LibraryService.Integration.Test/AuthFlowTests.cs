using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using LibraryService.Application.DTO;
using LibraryService.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Newtonsoft.Json;
using LibraryService.WebAPI;
using Xunit;

namespace LibraryService.Tests
{
    public class AuthFlowTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public AuthFlowTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        private HttpClient CreateSqliteClient()
        {
            var context = new LibraryContext(new DbContextOptionsBuilder<LibraryContext>()
                .UseSqlite("DataSource=:memory:")
                .Options);

            return _factory.WithWebHostBuilder(builder =>
                builder.ConfigureServices(services =>
                {
                    services.RemoveAll(typeof(LibraryContext));
                    services.AddSingleton(context);
                })
            ).CreateClient();
        }

        [Fact]
        public async Task Login_WithAdminCredentials_ReturnsToken()
        {
            using var client = CreateSqliteClient();

            var response = await client.PostAsync("/login",
                new StringContent("{\"email\":\"admin\",\"password\":\"1234\"}", Encoding.UTF8, "application/json"));

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var body = JsonConvert.DeserializeObject<TokenResponse>(await response.Content.ReadAsStringAsync());
            body.Should().NotBeNull();
            body!.token.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
        {
            using var client = CreateSqliteClient();

            var response = await client.PostAsync("/login",
                new StringContent("{\"email\":\"admin\",\"password\":\"wrong\"}", Encoding.UTF8, "application/json"));

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }
    }
}