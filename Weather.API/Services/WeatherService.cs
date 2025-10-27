using System.Net;
using Weather.API.DTOs;

namespace Weather.API.Services
{
	public interface IWeatherService
	{
		Task<WeatherResponseDto?> GetCityWeatherInfoAsync(string cityName);
	}

	public class WeatherService : IWeatherService
	{
		private readonly HttpClient _httpClient; 
		private readonly string _apiKey;

		public WeatherService(HttpClient httpClient, IConfiguration configuration)
		{
			_httpClient = httpClient;
			_httpClient.BaseAddress = new Uri(configuration["ExternalServices:Weather:BaseAddress"]);
			_apiKey = configuration["ExternalServices:Weather:ApiKey"] ;
		}

		public async Task<WeatherResponseDto?> GetCityWeatherInfoAsync(string cityName)
		{ 
			var weatherResp = await _httpClient.GetAsync($"/data/2.5/weather?q={cityName}&appid={_apiKey}&units=metric");

			if (weatherResp.StatusCode != HttpStatusCode.OK)
				return null;

			var weatherJson = await weatherResp.Content.ReadFromJsonAsync<OpenWeatherCurrentResponse>();
			if (weatherJson == null) return null;

			var lat = weatherJson.Coord.Lat;
			var lon = weatherJson.Coord.Lon;
			var airResp = await _httpClient.GetAsync($"/data/2.5/air_pollution?lat={lat}&lon={lon}&appid={_apiKey}");
			if (airResp.StatusCode != HttpStatusCode.OK)
				return null;

			var airJson = await airResp.Content.ReadFromJsonAsync<OpenWeatherAirPollutionResponse>();

			var dto = new WeatherResponseDto
			{
				Temperature = weatherJson.Main.Temp,
				Humidity = weatherJson.Main.Humidity,
				WindSpeed = weatherJson.Wind.Speed,
				Lat = lat,
				Long = lon,
			};

			if (airJson?.List != null && airJson.List.Any())
			{
				var item = airJson.List[0];
				dto.AQI = item.Main.Aqi;
				dto.MainPollutants = new Dictionary<string, double?>
				{
					["co"] = item.Components.Co,
					["no"] = item.Components.No,
					["no2"] = item.Components.No2,
					["o3"] = item.Components.O3,
					["so2"] = item.Components.So2,
					["pm2_5"] = item.Components.Pm2_5,
					["pm10"] = item.Components.Pm10,
					["nh3"] = item.Components.Nh3
				};
			}
			else
			{
				dto.AQI = null;
				dto.MainPollutants = new Dictionary<string, double?>();
			}

			return dto;
		}
	}
}
