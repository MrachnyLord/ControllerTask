using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers
{
    public class HomeController1 : Controller
    {
        public IActionResult Info()
        {
            ViewBag.Items = new List<string> { "Елемент списку 1", "Елемент списку 2", "Елемент списку 3" };
            return View();
        }
    }
}
