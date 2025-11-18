using MyWebApi.Models;

namespace MyWebApi.Repositories
{
    public interface IWeatherRepository
    {
        Task<IEnumerable<WeatherForecast>> GetAllWeatherForecastsAsync();
        Task<WeatherForecast> GetWeatherForecastByIdAsync(int id);
        Task AddWeatherForecastAsync(WeatherForecast weatherForecast);
        Task UpdateWeatherForecastAsync(WeatherForecast weatherForecast);
        Task DeleteWeatherForecastAsync(int id);
    }
}