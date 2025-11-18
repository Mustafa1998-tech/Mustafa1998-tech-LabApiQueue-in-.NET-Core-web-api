# MyWebApi

## Overview
MyWebApi is a .NET 8 Web API project that provides weather forecast data. It includes endpoints for retrieving and posting weather information, utilizing a clean architecture with separation of concerns.

## Features
- RESTful API for weather forecasts
- Data transfer objects (DTOs) for efficient data handling
- Dependency injection for services and repositories
- Entity Framework Core for data access
- AutoMapper for object mapping
- Unit tests for controller functionality

## Project Structure
```
MyWebApi
├── src
│   ├── MyWebApi.csproj
│   ├── Program.cs
│   ├── Controllers
│   │   └── WeatherForecastController.cs
│   ├── Models
│   │   └── WeatherForecast.cs
│   ├── DTOs
│   │   └── WeatherForecastDto.cs
│   ├── Services
│   │   └── IWeatherService.cs
│   ├── Repositories
│   │   └── IWeatherRepository.cs
│   ├── Data
│   │   ├── AppDbContext.cs
│   │   └── Migrations
│   ├── Config
│   │   └── MappingProfile.cs
│   ├── Properties
│   │   └── launchSettings.json
│   ├── appsettings.json
│   └── appsettings.Development.json
├── tests
│   └── MyWebApi.Tests
│       ├── MyWebApi.Tests.csproj
│       └── Controllers
│           └── WeatherForecastControllerTests.cs
├── MyWebApi.sln
├── Dockerfile
├── .dockerignore
├── .gitignore
└── README.md
```

## Setup Instructions
1. Clone the repository:
   ```
   git clone <repository-url>
   ```
2. Navigate to the project directory:
   ```
   cd MyWebApi/src
   ```
3. Restore the dependencies:
   ```
   dotnet restore
   ```
4. Run the application:
   ```
   dotnet run
   ```

## Usage
- **GET /weatherforecast**: Retrieve a list of weather forecasts.
- **POST /weatherforecast**: Create a new weather forecast entry.

## Testing
To run the unit tests, navigate to the test project directory and execute:
```
dotnet test
```

## Docker
To build the Docker image, run:
```
docker build -t mywebapi .
```
To run the Docker container:
```
docker run -p 5000:80 mywebapi
```

## Contributing
Contributions are welcome! Please open an issue or submit a pull request for any enhancements or bug fixes.