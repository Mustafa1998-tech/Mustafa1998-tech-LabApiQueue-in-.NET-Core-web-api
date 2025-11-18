using AutoMapper;
using MyWebApi.DTOs;
using MyWebApi.Models;

namespace MyWebApi.Config
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<WeatherForecast, WeatherForecastDto>();
            CreateMap<WeatherForecastDto, WeatherForecast>();
        }
    }
}