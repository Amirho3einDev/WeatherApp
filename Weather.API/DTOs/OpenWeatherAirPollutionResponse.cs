namespace Weather.API.DTOs
{
	public class OpenWeatherAirPollutionResponse
	{
		public AirList[] List { get; set; } = Array.Empty<AirList>();
	}

	public class AirList
	{
		public AirMain Main { get; set; } = default!;
		public Components Components { get; set; } = default!;
		public long Dt { get; set; }
	}

	public class AirMain
	{
		public int Aqi { get; set; }
	}

	public class Components
	{
		public double Co { get; set; }
		public double No { get; set; }
		public double No2 { get; set; }
		public double O3 { get; set; }
		public double So2 { get; set; }
		public double Pm2_5 { get; set; }
		public double Pm10 { get; set; }
		public double Nh3 { get; set; }
	}
}
