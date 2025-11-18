using MyWebApi.DTOs;

namespace MyWebApi.Services
{
    public interface IWeatherService
    {
        Task<IEnumerable<WeatherForecastDto>> GetWeatherForecastsAsync();
        Task<WeatherForecastDto> GetWeatherForecastByIdAsync(int id);
        Task<WeatherForecastDto> CreateWeatherForecastAsync(WeatherForecastDto weatherForecastDto);
        Task<bool> UpdateWeatherForecastAsync(int id, WeatherForecastDto weatherForecastDto);
        Task<bool> DeleteWeatherForecastAsync(int id);
    }
}