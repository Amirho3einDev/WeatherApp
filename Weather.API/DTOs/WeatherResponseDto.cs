namespace Weather.API.DTOs
{
	public class WeatherResponseDto
	{ 
		public double Temperature { get; set; }
		public int Humidity { get; set; }
		public double WindSpeed { get; set; }
		public int? AQI { get; set; } 
		public Dictionary<string, double?> MainPollutants { get; set; }
		public double Lat { get; set; }
		public double Long { get; set; } 
	}
}
