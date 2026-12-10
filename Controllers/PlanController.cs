using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC.Repositories.Classes;
using MVC.Repositories.Interfaces;

namespace MVC.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository PlanRepo = new PlanRepository();
        //public planController(PlanRepository PlanRepo)
        //{
        //    this.PlanRepo = PlanRepo;
        //}

        public async Task<IActionResult> Index()
        {
            var plans = await PlanRepo.GetAllAsync();
            return View(plans);
        }
    }
}
