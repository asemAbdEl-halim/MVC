using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC.Entities;
using MVC.Repositories.Classes;
using MVC.Repositories.Interfaces;
using MVC.Services.Interfaces;
using MVC.ViewModels.Plan;

namespace MVC.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var planVM = await planService.GetAllPlanAsync(ct);

            return View(planVM);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
           var planVM = await planService.GetPlanToUpdateAsync(id, ct);
            if (planVM is null)
            {
                TempData["ErrorMessage"] = "This Plan can't Be Updated !";
                return RedirectToAction(nameof(Index));
            }
            return View(planVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit( int id ,EditPlanViewModel plan, CancellationToken ct = default){
            if (!ModelState.IsValid) return View(plan);
        
            var result = await planService.UpdatePlanAsync(id, plan, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again later...");
                return View(plan);
            }
        }

        public async Task<IActionResult> ToggleStatus(int id , CancellationToken ct = default)
        {
            var result = await planService.ToggleActiveStatusAsync(id, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Plan status toggled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Change Plan Status, Please try again later...";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
