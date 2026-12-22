using Microsoft.AspNetCore.Mvc;
using MVC.Services.Interfaces;
using MVC.ViewModels.Member;

namespace MVC.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        public MemberController(IMemberService memberService)
        {
            this.memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await memberService.GetAllMembersAsync(ct);
            return View(result);
        }


        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await memberService.GetMemberDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel newMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(newMember);

            var result = await memberService.AddAsync(newMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to Create Member !");
                return View(newMember);
            }

            //TempData["ErrorMessage"] = "Email or Phone already exists";
            //return View(newMember);


            TempData["SuccessMessage"] = "Member Created successfully";
            return RedirectToAction(nameof(Index));
        }
        

     // Edit GET

        [HttpGet]
        public async Task<IActionResult> Edit(
            int id,
            CancellationToken ct = default)
        {
            var result = await memberService.GetMemberForUpdateAsync(id, ct);

            if (result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";

                return RedirectToAction(nameof(Index));
            }

            return View(result);
        }

        // Edit POST

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            UpdateMemberViewModel updatedMember,
            CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(updatedMember);

            var result = await memberService.UpdateAsync(
                id,
                updatedMember,
                ct);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Email or Phone already exists, or Update failed!");

                return View(updatedMember);
            }

            TempData["SuccessMessage"] = "Member Updated successfully";

            return RedirectToAction(nameof(Index));
        }

        // Delete GET

        [HttpGet]
        public async Task<IActionResult> Delete(int id,CancellationToken ct = default)
        {
            var result = await memberService.GetMemberDetailsAsync(id, ct);

            if (result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";

                return RedirectToAction(nameof(Index));
            }

            return View(result);
        }

        // Delete POST

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed( int id,CancellationToken ct = default)
        {
            var result = await memberService.DeleteAsync(id, ct);

            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to Delete Member!";

                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Member Deleted successfully";

            return RedirectToAction(nameof(Index));
        }
    }
}

