using System.Net;

namespace Weather.API.Http.Handlers
{
	public class LoggingHandler : DelegatingHandler
	{
		private readonly ILogger<LoggingHandler> _logger; 
		public LoggingHandler(ILogger<LoggingHandler> logger)
		{
			_logger = logger; 
		}

		protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{

			var requestId = Guid.NewGuid();

			_logger.LogInformation("{RequestId} - Sending request to {Url}", requestId, request.RequestUri);

			if (request.Content != null)
			{
				string requestContent = await request.Content.ReadAsStringAsync();

				_logger.LogInformation("{RequestId} - Request Content: {RequestContent}", requestId, requestContent);
			}

			try
			{

				var response = await base.SendAsync(request, cancellationToken);


				_logger.LogInformation("{RequestId} - Response Status Code: {StatusCode}", requestId, response.StatusCode);

				if (response.Content != null)
				{
					string responseContent = await response.Content.ReadAsStringAsync();


					_logger.LogInformation("{RequestId} - Response Content: {ResponseContent}", requestId, responseContent);

				}

				if (response.StatusCode != HttpStatusCode.OK)
				{
					throw new HttpRequestException();
				}
				return response;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "{RequestId} - An unexpected error occurred while calling {Url}", requestId, request.RequestUri);

				throw;
			} 
		}
	}
}
