using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC.Entities;
using MVC.Repositories.Classes;
using MVC.Repositories.Interfaces;

namespace MVC.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository PlanRepo;
        private readonly IMembershipRepository MembershipRepo;
        public PlanController(IPlanRepository PlanRepo , IMembershipRepository MembershipRepo)
        {
            this.PlanRepo = PlanRepo;
            this.MembershipRepo = MembershipRepo;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await PlanRepo.GetAllAsync();
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            var plan = await PlanRepo.GetByIdAsync(id , ct);
            if (plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
            var hasMembership = await MembershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now ,ct);
            if (hasMembership) 
            { 
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Plan plan, CancellationToken ct = default){
        
            var planDB = await PlanRepo.GetByIdAsync(plan.Id);
            if (planDB is null || !planDB.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
            var hasMembership = await MembershipRepo.AnyAsync(M => M.PlanId == plan.Id && M.EndDate > DateTime.Now, ct);
            if (hasMembership)
            {
                return RedirectToAction(nameof(Index));
            }

            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.UpdatedDate = DateTime.Now;

            var result = await PlanRepo.UpdateAsync(ct);
            if (result > 0 )
            {
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again later...");
            return View(plan);
        }
    }
}
