using AutoMapper;
using MyWebApi.DTOs;
using MyWebApi.Models;
using MyWebApi.Repositories;

namespace MyWebApi.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly IWeatherRepository _repository;
        private readonly IMapper _mapper;

        public WeatherService(IWeatherRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<WeatherForecastDto>> GetWeatherForecastsAsync()
        {
            var entities = await _repository.GetAllWeatherForecastsAsync();
            return _mapper.Map<IEnumerable<WeatherForecastDto>>(entities);
        }

        public async Task<WeatherForecastDto> GetWeatherForecastByIdAsync(int id)
        {
            var entity = await _repository.GetWeatherForecastByIdAsync(id);
            return _mapper.Map<WeatherForecastDto>(entity);
        }

        public async Task<WeatherForecastDto> CreateWeatherForecastAsync(WeatherForecastDto weatherForecastDto)
        {
            var entity = _mapper.Map<WeatherForecast>(weatherForecastDto);
            await _repository.AddWeatherForecastAsync(entity);
            return _mapper.Map<WeatherForecastDto>(entity);
        }

        public async Task<bool> UpdateWeatherForecastAsync(int id, WeatherForecastDto weatherForecastDto)
        {
            var existing = await _repository.GetWeatherForecastByIdAsync(id);
            if (existing == null)
            {
                return false;
            }

            _mapper.Map(weatherForecastDto, existing);
            existing.Id = id;
            await _repository.UpdateWeatherForecastAsync(existing);
            return true;
        }

        public async Task<bool> DeleteWeatherForecastAsync(int id)
        {
            var existing = await _repository.GetWeatherForecastByIdAsync(id);
            if (existing == null)
            {
                return false;
            }

            await _repository.DeleteWeatherForecastAsync(id);
            return true;
        }
    }
}
