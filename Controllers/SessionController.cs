using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers
{
    public class SessionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
