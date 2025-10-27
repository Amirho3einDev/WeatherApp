using Weather.API.Http.Handlers;

namespace Weather.API.Http.Extentions
{
	public static class HttpClientHandlerExtention
	{
		public static IServiceCollection AddHttpService<TClient, TImpl>
			(this IServiceCollection services)
			where TClient : class
			where TImpl : class, TClient
		{ 
			services.AddHttpClient<TClient, TImpl>().AddHttpMessageHandler(sp =>
			{ 
				return new LoggingHandler(sp.GetRequiredService<ILogger<LoggingHandler>>());
			});
			 
			return services;
		}
	}


}
