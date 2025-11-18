using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace MyWebApi.Tests.Controllers
{
    public class WeatherForecastControllerTests
    {
        private readonly WeatherForecastController _controller;
        private readonly Mock<IWeatherService> _mockService;
        private readonly Mock<ILogger<WeatherForecastController>> _mockLogger;

        public WeatherForecastControllerTests()
        {
            _mockService = new Mock<IWeatherService>();
            _mockLogger = new Mock<ILogger<WeatherForecastController>>();
            _controller = new WeatherForecastController(_mockService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetWeatherForecast_ReturnsOkResult_WithWeatherForecasts()
        {
            // Arrange
            var weatherForecasts = new List<WeatherForecast>
            {
                new WeatherForecast { Date = DateTime.Now, TemperatureC = 25, Summary = "Sunny" }
            };
            _mockService.Setup(service => service.GetWeatherForecastsAsync()).ReturnsAsync(weatherForecasts);

            // Act
            var result = await _controller.GetWeatherForecast();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnForecasts = Assert.IsAssignableFrom<IEnumerable<WeatherForecastDto>>(okResult.Value);
            Assert.Single(returnForecasts);
        }

        [Fact]
        public async Task GetWeatherForecast_ReturnsNotFound_WhenNoForecasts()
        {
            // Arrange
            _mockService.Setup(service => service.GetWeatherForecastsAsync()).ReturnsAsync(new List<WeatherForecast>());

            // Act
            var result = await _controller.GetWeatherForecast();

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        // Additional tests for other endpoints can be added here
    }
}