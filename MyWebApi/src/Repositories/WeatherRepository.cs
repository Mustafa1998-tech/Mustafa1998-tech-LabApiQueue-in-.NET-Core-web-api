using Microsoft.EntityFrameworkCore;
using MyWebApi.Data;
using MyWebApi.Models;

namespace MyWebApi.Repositories
{
    public class WeatherRepository : IWeatherRepository
    {
        private readonly AppDbContext _context;

        public WeatherRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<WeatherForecast>> GetAllWeatherForecastsAsync()
        {
            return await _context.WeatherForecasts.AsNoTracking().ToListAsync();
        }

        public async Task<WeatherForecast> GetWeatherForecastByIdAsync(int id)
        {
            var entity = await _context.WeatherForecasts.FindAsync(id);
            return entity!;
        }

        public async Task AddWeatherForecastAsync(WeatherForecast weatherForecast)
        {
            await _context.WeatherForecasts.AddAsync(weatherForecast);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateWeatherForecastAsync(WeatherForecast weatherForecast)
        {
            _context.WeatherForecasts.Update(weatherForecast);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteWeatherForecastAsync(int id)
        {
            var entity = await _context.WeatherForecasts.FindAsync(id);
            if (entity != null)
            {
                _context.WeatherForecasts.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
