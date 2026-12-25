using Microsoft.AspNetCore.Mvc;
using MVC.Services.Interfaces;
using MVC.ViewModels.Trainer;

namespace MVC.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerServices trainerServices;

        public TrainerController(ITrainerServices trainerServices)
        {
            this.trainerServices = trainerServices;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await trainerServices.GetAllMembersAsync(ct);
            return View(result);
        }

        // Details
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await trainerServices.GetTrainerDetailsAsync(id, ct);

            if (result is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";

                return RedirectToAction(nameof(Index));
            }

            return View(result);
        }

        // Create GET
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Create POST
        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel newTrainer,CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(newTrainer);

            var result = await trainerServices.AddAsync(newTrainer, ct);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Email or Phone already exists!");

                return View(newTrainer);
            }

            TempData["SuccessMessage"] = "Trainer Created Successfully";

            return RedirectToAction(nameof(Index));
        }

        // Edit GET
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var result = await trainerServices.GetTrainerForUpdateAsync(id, ct);

            if (result is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";

                return RedirectToAction(nameof(Index));
            }

            return View(result);
        }

        // Edit POST
        [HttpPost]
        public async Task<IActionResult> Edit(int id,TrainerToUpdateViewModel updateTrainer,CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(updateTrainer);

            var result = await trainerServices.UpdateAsync(id, updateTrainer, ct);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Email or Phone already exists or Update Failed!");

                return View(updateTrainer);
            }

            TempData["SuccessMessage"] = "Trainer Updated Successfully";

            return RedirectToAction(nameof(Index));
        }

        // Delete GET
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var result = await trainerServices.GetTrainerDetailsAsync(id, ct);

            if (result is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";

                return RedirectToAction(nameof(Index));
            }

            return View(result);
        }

        // Delete POST
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await trainerServices.DeleteAsync(id, ct);

            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to Delete Trainer!";

                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Trainer Deleted Successfully";

            return RedirectToAction(nameof(Index));
        }
    }
}
