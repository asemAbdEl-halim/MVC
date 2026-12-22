using Microsoft.AspNetCore.Mvc;
using MVC.Services.Interfaces;

namespace MVC.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerServices trainerServices;

        public TrainerController(ITrainerServices trainerServices)
        {
            this.trainerServices = trainerServices;
        }
        public async Task<IActionResult> IndexAsync(CancellationToken ct = default)
        {
            var result = await trainerServices.GetAllMembersAsync(ct);
            return View(result);
        }
    }
}
