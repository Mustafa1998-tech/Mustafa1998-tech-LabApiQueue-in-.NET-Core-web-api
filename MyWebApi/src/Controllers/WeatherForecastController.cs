using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyWebApi.Models;
using MyWebApi.DTOs;
using MyWebApi.Services;

namespace MyWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly IWeatherService _weatherService;

        public WeatherForecastController(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WeatherForecastDto>>> Get()
        {
            var forecasts = await _weatherService.GetWeatherForecastsAsync();
            return Ok(forecasts);
        }

        [HttpPost]
        public async Task<ActionResult<WeatherForecastDto>> Post([FromBody] WeatherForecastDto forecastDto)
        {
            if (forecastDto == null)
            {
                return BadRequest();
            }

            var createdForecast = await _weatherService.CreateWeatherForecastAsync(forecastDto);
            return CreatedAtAction(nameof(Get), new { id = createdForecast.Id }, createdForecast);
        }
    }
}