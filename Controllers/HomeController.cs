using Microsoft.AspNetCore.Mvc;

namespace EVotingSystem.Controllers
{
    /// <summary>
    /// Home controller for public landing page
    /// </summary>
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}






