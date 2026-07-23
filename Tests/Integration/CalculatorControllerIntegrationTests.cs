using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http;
using System.Threading.Tasks;

namespace TestC_.Tests.Integration
{
    /// <summary>
    /// Pruebas de integración para CalculatorController.
    /// </summary>
    public class CalculatorControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public CalculatorControllerIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        // TODO: Implementar pruebas de integración para CalculatorController
    }
}