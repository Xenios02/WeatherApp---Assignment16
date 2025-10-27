using Microsoft.AspNetCore.Mvc;
using WeatherApp.Models;

namespace WeatherApp.Controllers
{
    public class CityController : Controller
    {

        [Route("weather/{cityCode?}")]
        public IActionResult Details(string cityCode)
        {

            
            if (string.IsNullOrEmpty(cityCode))
            {
                
                return View();
            }

            var cityWeatherList = new CityWeatherListClass();

            CityWeather? cityWeather = cityWeatherList.List.Where(city => city.CityUniqueCode == cityCode).FirstOrDefault();

            return View(cityWeather);
        }
    }
}
