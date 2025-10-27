using Weather.API.Services; 

namespace Weather.API.Http.Extentions
{
	public static class HttpServiceExtention
	{
		public static void AddHttpServices(this IServiceCollection services)
		{
			services.AddHttpService<IWeatherService, WeatherService>();
		}
	}

}
