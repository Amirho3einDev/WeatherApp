namespace Weather.API.DTOs
{ 
	public class OpenWeatherCurrentResponse
	{
		public Coord Coord { get; set; }
		public WeatherMain Main { get; set; } 
		public Wind Wind { get; set; } 
		public string Name { get; set; } 
	}

	public class Coord
	{
		public double Lon { get; set; }
		public double Lat { get; set; }
	}

	public class WeatherMain
	{
		public double Temp { get; set; }
		public int Pressure { get; set; }
		public int Humidity { get; set; }
	}

	public class Wind
	{
		public double Speed { get; set; }
		public double? Deg { get; set; }
	}
	 
}
