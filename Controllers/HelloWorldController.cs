using Microsoft.AspNetCore.Mvc;

namespace MotoApp_CassidyPerry.Controllers
{
    public class HelloWorldController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Welcome()
        {
            ViewData["Message"] = "This is the Welcome page!";
            return View();
        }


    }
}
