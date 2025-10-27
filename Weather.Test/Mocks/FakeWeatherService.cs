using Weather.API.DTOs;
using Weather.API.Services;

namespace Weather.Test.Mocks
{
	public class FakeWeatherService : IWeatherService
	{ 
		public async Task<WeatherResponseDto> GetCityWeatherInfoAsync(string city)
		{
			return await Task.FromResult(new WeatherResponseDto
			{ 
				Temperature = 25
			});
		}
	}
}
