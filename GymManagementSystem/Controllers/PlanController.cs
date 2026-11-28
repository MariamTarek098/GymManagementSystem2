using GymManagementSystem.Contexts;
using GymManagementSystem.Repositories;
using GymManagementSystem.Repositories.Contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {

        //private PlanRepository planRepository = new PlanRepository();

        //private IPlanRepository planRepository = new PlanRepository();

        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(
            IPlanRepository planRepository,
            IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }



        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllAsync();

            return View(plans);
        }


        [HttpGet]

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can not be updated ";
                return RedirectToAction(nameof(Index));
            }



            var hasActiveMembership = await _membershipRepository.AnyAsync(
                m => m.PlanId == id && m.EndDate > DateTime.Now,
                ct);

            if (hasActiveMembership)
            {
                TempData["ErrorMessage"] = "This Plan Can not be edit becuse it has active memberships ";

                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

    }
}

