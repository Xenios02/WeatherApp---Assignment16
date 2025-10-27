using Microsoft.Extensions.Primitives;

namespace WeatherApp.Models
{ 

    public class CityWeatherListClass
    {
        public List<CityWeather> List = new List<CityWeather>
            {
                new CityWeather
                {
                    CityUniqueCode = "LDN",
                    CityName = "London",
                    DateAndTime = new DateTime(2030, 1, 1, 8, 0, 0),
                    TemperatureFarenheit = 33
                },
                new CityWeather
                {
                    CityUniqueCode = "NYC",
                    CityName = "New York",
                    DateAndTime = new DateTime(2030, 1, 1, 3, 0, 0),
                    TemperatureFarenheit = 60
                },
                new CityWeather
                {
                    CityUniqueCode = "PAR",
                    CityName = "Paris",
                    DateAndTime = new DateTime(2030, 1, 1, 3, 0, 0),
                    TemperatureFarenheit = 82
                }
            };
    }

    public class CityWeather
    {


        public string? CityUniqueCode { get; set; }
        public string? CityName { get; set; }

        public DateTime? DateAndTime { get; set; }

        public int? TemperatureFarenheit { get; set; }
    }
}
