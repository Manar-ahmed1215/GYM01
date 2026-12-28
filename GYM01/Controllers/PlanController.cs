using GYM01.Services.Interfaces;
using GYM01.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;

namespace GYM01.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var planViewModels = await _planService.GetAllPlansAsync(ct);
            return View(planViewModels);
        }

        #region Edit
        #region Get
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var viewModel = await _planService.GetPlanByIdAsync(id, ct);
            if (viewModel is null)
            {
                TempData["ErrorMessage"] = "This Plan Can not Be Edited";
                return RedirectToAction(nameof(Index));
            }

            return View(viewModel);
        }
        #endregion

        #region Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateViewModel updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(updatedPlan);

            var updated = await _planService.UpdatePlanAsync(id, updatedPlan, ct);
            if (updated)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Plan Failed To Update");
            return View(updatedPlan);
        }
        #endregion
        #endregion

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Activation Toggled Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot toggle plan status while it has active or upcoming memberships.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}