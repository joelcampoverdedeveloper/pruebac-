using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using TestC.Application.DTOs;
using TestC; 

namespace TestC.IntegrationTests.Controllers
{
    /// <summary>
    /// Pruebas de integración para el controlador CalculatorController.
    /// </summary>
    public class CalculatorControllerTests : IClassFixture<WebApplicationFactory<Startup>>
    {
        private readonly WebApplicationFactory<Startup> _factory;
        private readonly HttpClient _client;

        public CalculatorControllerTests(WebApplicationFactory<Startup> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        [Theory]
        [InlineData(5, 3, 8.0)]
        [InlineData(2.5, 3.5, 6.0)]
        [InlineData(0, 0, 0.0)]
        [InlineData(-10, 5, -5.0)]
        public async Task Add_WithValidNumericValues_ReturnsOkAndCorrectSum(double value1, double value2, double expectedSum)
        {
            // Arrange
            var requestDto = new SumRequestDto { Value1 = value1, Value2 = value2 };
            var jsonContent = new StringContent(
                JsonSerializer.Serialize(requestDto),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _client.PostAsync("/api/calculator/add", jsonContent);

            // Assert
            response.EnsureSuccessStatusCode(); // Status Code 200-299
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var responseString = await response.Content.ReadAsStringAsync();
            var responseDto = JsonSerializer.Deserialize<SumResponseDto>(responseString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            Assert.NotNull(responseDto);
            Assert.Equal(expectedSum, responseDto.Sum); // AC-001, AC-002
        }

        [Fact]
        public async Task Add_WithNonNumericValue_ReturnsBadRequest()
        {
            // Arrange
            var jsonContent = new StringContent(
                "{\"value1\": \"abc\", \"value2\": 3}", // Escaped quotes for JSON string
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _client.PostAsync("/api/calculator/add", jsonContent);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode); // AC-003
            var responseString = await response.Content.ReadAsStringAsync();
            // Expecting ProblemDetails response, check for specific error message if possible
            Assert.Contains("The value 'abc' is not valid for Value1.", responseString);
        }

        [Fact]
        public async Task Add_WithMissingValue1Field_ReturnsBadRequest()
        {
            // Arrange
            var jsonContent = new StringContent(
                "{\"value2\": 3}", // Escaped quotes for JSON string
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _client.PostAsync("/api/calculator/add", jsonContent);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode); // AC-004
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.Contains("Value1 is required.", responseString);
        }

        [Fact]
        public async Task Add_WithMissingValue2Field_ReturnsBadRequest()
        {
            // Arrange
            var jsonContent = new StringContent(
                "{\"value1\": 5}", // Escaped quotes for JSON string
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _client.PostAsync("/api/calculator/add", jsonContent);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode); // AC-004
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.Contains("Value2 is required.", responseString);
        }

        [Fact]
        public async Task Add_WithExtraField_ReturnsOkAndCorrectSumIgnoringExtra()
        {
            // Arrange
            var jsonContent = new StringContent(
                "{\"value1\": 5, \"value2\": 3, \"value3\": 100}", // Escaped quotes for JSON string
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _client.PostAsync("/api/calculator/add", jsonContent);

            // Assert
            response.EnsureSuccessStatusCode();
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseString = await response.Content.ReadAsStringAsync();
            var responseDto = JsonSerializer.Deserialize<SumResponseDto>(responseString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            Assert.NotNull(responseDto);
            Assert.Equal(8.0, responseDto.Sum);
        }
    }
}