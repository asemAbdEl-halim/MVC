using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC.Entities;
using MVC.Repositories.Classes;
using MVC.Repositories.Interfaces;
using MVC.ViewModels.Plan;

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
            var planVM = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });
            return View(planVM);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            var plan = await PlanRepo.GetByIdAsync(id , ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan can't Be Updated !";
                return RedirectToAction(nameof(Index));
            }
            var hasMembership = await MembershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now ,ct);
            if (hasMembership) 
            {
                TempData["ErrorMessage"] = "This Plan can't Be Updated !";
                return RedirectToAction(nameof(Index));
            }
            EditPlanViewModel planVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return View(planVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit( int id ,EditPlanViewModel plan, CancellationToken ct = default){
        
            var planDB = await PlanRepo.GetByIdAsync(id);
            if (planDB is null || !planDB.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan can't Be Updated !";
                return RedirectToAction(nameof(Index));
            }
            var hasMembership = await MembershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (hasMembership)
            {
                TempData["ErrorMessage"] = "This Plan can't Be Updated !";
                return RedirectToAction(nameof(Index));
            }

            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.UpdatedDate = DateTime.Now;

            var result = await PlanRepo.UpdateAsync(ct);
            if (result > 0 )
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again later...");
            return View(plan);
        }
    }
}
