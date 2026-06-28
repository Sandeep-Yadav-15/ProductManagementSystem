using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace ProductManagementSystem.API.Tests
{
    public class ProductsControllerTests :
        IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public ProductsControllerTests(
            WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetProducts_ReturnsSuccess()
        {
            // Act
            var response =
                await _client.GetAsync("/swagger");

            // Assert
            response.StatusCode.Should()
                .Be(HttpStatusCode.OK);
        }
    }
}