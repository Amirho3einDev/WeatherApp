using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Weather.API.DTOs;
using Weather.API.Services;

namespace Weather.API.Controllers
{
	public class WeatherController : BaseController
	{
		private readonly IWeatherService _weatherService;
		private readonly IMemoryCache _cahce;

		public WeatherController(IWeatherService weatherService, IMemoryCache cahce)
		{
			_weatherService = weatherService;
			_cahce = cahce;
		}

		[HttpGet]
		public async Task<IActionResult> Get([FromQuery] string cityName)
		{
			if (string.IsNullOrEmpty(cityName))
				return BadRequest("CityName Is Required!" );

			var cacheKey = "WeatherInfo_" + cityName.Trim();
			var result = _cahce.Get<WeatherResponseDto>(cacheKey);
			if (result is null)
			{
				result = await _weatherService.GetCityWeatherInfoAsync(cityName.Trim());
				if (result == null)
					return NotFound("City Not Found!" );

				_cahce.Set<WeatherResponseDto>(cacheKey, result, DateTimeOffset.Now.AddMinutes(5));
			} 

			return Ok(result);
		}
	}
}
