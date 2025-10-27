using Microsoft.AspNetCore.Mvc;
using WeatherApp.Models;
using System.Linq;
namespace WeatherApp.Controllers
{
    public class HomeController : Controller
    {
        [Route("/")]
        public IActionResult Index()
        {

            var cityWeatherList=new CityWeatherListClass();

            var weatherList = cityWeatherList.List;

            

            return View(weatherList);
        }
    }
}
