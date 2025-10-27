using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Weather.API.Controllers;
using Weather.Test.Mocks;

namespace Weather.Test.Tests
{
	public class Weather
	{
		[Fact]
		public void Get_WithEmptyCity_ReturnsOkResult()
		{
			var fakeWeatherService = new FakeWeatherService();
			var memoryCache = new MemoryCache(new MemoryCacheOptions());
			var controller = new WeatherController(fakeWeatherService, memoryCache);

			var result = controller.Get("").Result;

			var res = Assert.IsType<BadRequestObjectResult>(result);
			Assert.Equal("CityName Is Required!", res.Value);
		}

	}
}