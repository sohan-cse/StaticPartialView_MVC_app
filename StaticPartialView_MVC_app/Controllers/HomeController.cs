using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StaticPartialView_MVC_app.Models;

namespace StaticPartialView_MVC_app.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            Address address = new Address() {
                CompanyName="Farmer's Home",
                Road="Bonpara-Qadirabad Highway",
                City="Natore"
            };
            return View(address);
        }

        public IActionResult AboutUs()
        {
            Address address = new Address()
            {
                CompanyName = "Sohoj",
                Road = "Dhaka-Pabna Highway",
                City = "Pabna"
            };
            return View(address);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
