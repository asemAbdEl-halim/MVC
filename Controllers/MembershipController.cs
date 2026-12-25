using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers
{
    public class MembershipController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
