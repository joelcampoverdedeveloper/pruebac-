using System.Threading.Tasks;
using Xunit;
using TestC.Application.DTOs;
using TestC.Application.Services;

namespace TestC.UnitTests.Application.Services
{
    /// <summary>
    /// Pruebas unitarias para el servicio de aplicación SumApplicationService.
    /// </summary>
    public class SumApplicationServiceTests
    {
        [Fact]
        public async Task Add_WithValidIntegers_ReturnsCorrectSum()
        {
            // Arrange
            var service = new SumApplicationService();
            var request = new SumRequestDto { Value1 = 5, Value2 = 3 };

            // Act
            var result = await service.Add(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(8, result.Sum); // AC-001
        }

        [Fact]
        public async Task Add_WithValidFloats_ReturnsCorrectSum()
        {
            // Arrange
            var service = new SumApplicationService();
            var request = new SumRequestDto { Value1 = 2.5, Value2 = 3.5 };

            // Act
            var result = await service.Add(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(6.0, result.Sum); // AC-002
        }

        [Fact]
        public async Task Add_WithZeroValues_ReturnsZero()
        {
            // Arrange
            var service = new SumApplicationService();
            var request = new SumRequestDto { Value1 = 0, Value2 = 0 };

            // Act
            var result = await service.Add(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.Sum);
        }

        [Fact]
        public async Task Add_WithNegativeValues_ReturnsCorrectSum()
        {
            // Arrange
            var service = new SumApplicationService();
            var request = new SumRequestDto { Value1 = -5, Value2 = -3 };

            // Act
            var result = await service.Add(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(-8, result.Sum);
        }

        [Fact]
        public async Task Add_WithMixedPositiveAndNegativeValues_ReturnsCorrectSum()
        {
            // Arrange
            var service = new SumApplicationService();
            var request = new SumRequestDto { Value1 = 10, Value2 = -3 };

            // Act
            var result = await service.Add(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(7, result.Sum);
        }
    }
}