using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using MyWebApi.Controllers;
using MyWebApi.Services;
using MyWebApi.DTOs;
using MyWebApi.Models;
using System;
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
            _controller = new WeatherForecastController(_mockService.Object);
        }

        [Fact]
        public async Task Get_ReturnsOkResult_WithWeatherForecasts()
        {
            // Arrange
            var weatherForecasts = new List<WeatherForecastDto>
            {
                new WeatherForecastDto { Date = DateTime.Now, TemperatureC = 25, Summary = "Sunny" }
            };
            _mockService.Setup(service => service.GetWeatherForecastsAsync()).ReturnsAsync(weatherForecasts);

            // Act
            var result = await _controller.Get();

            // Assert
            var actionResult = Assert.IsType<ActionResult<IEnumerable<WeatherForecastDto>>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnForecasts = Assert.IsAssignableFrom<IEnumerable<WeatherForecastDto>>(okResult.Value);
            Assert.Single(returnForecasts);
        }

        [Fact]
        public async Task Get_ReturnsOkResult_WhenNoForecasts()
        {
            // Arrange
            var weatherForecasts = new List<WeatherForecastDto>();
            _mockService.Setup(service => service.GetWeatherForecastsAsync()).ReturnsAsync(weatherForecasts);

            // Act
            var result = await _controller.Get();

            // Assert
            var actionResult = Assert.IsType<ActionResult<IEnumerable<WeatherForecastDto>>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnForecasts = Assert.IsAssignableFrom<IEnumerable<WeatherForecastDto>>(okResult.Value);
            Assert.Empty(returnForecasts);
        }

        // Additional tests for other endpoints can be added here
    }
}