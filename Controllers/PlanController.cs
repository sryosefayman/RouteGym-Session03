using Microsoft.AspNetCore.Mvc;
using RouteGym.Models;
using RouteGym.Repositories;

namespace RouteGym.Controllers;

public class PlanController : Controller
{
    private readonly IPlanRepository _planRepository;

    public PlanController(IPlanRepository planRepository)
    {
        _planRepository = planRepository;
    }

    public IActionResult Index()
    {
        var plans = _planRepository.GetAll();
        return View(plans);
    }

    public IActionResult Edit(int id)
    {
        var plan = _planRepository.GetById(id);
        if (plan is null)
        {

            TempData["ErrorMessage"] = "Plan not found.";
            return RedirectToAction(nameof(Index));
        }
        return View(plan);
    }

    [HttpPost]
    public IActionResult Edit(int id, Plan formPlan)
    {

        formPlan.Id = id;

        if (!ModelState.IsValid)
            return View(formPlan);

        var plan = _planRepository.GetById(id);
        if (plan is null)
        {
            TempData["ErrorMessage"] = "Plan not found.";
            return RedirectToAction(nameof(Index));
        }

        plan.Price = formPlan.Price;
        plan.DurationDays = formPlan.DurationDays;
        plan.Description = formPlan.Description;

        _planRepository.Update(plan);
        _planRepository.Save();

        TempData["SuccessMessage"] = $"Plan \"{plan.Name}\" updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult ToggleStatus(int id)
    {
        var plan = _planRepository.GetById(id);
        if (plan is null)
        {
            TempData["ErrorMessage"] = "Plan not found.";
            return RedirectToAction(nameof(Index));
        }

        plan.IsActive = !plan.IsActive;
        _planRepository.Update(plan);
        _planRepository.Save();

        TempData["SuccessMessage"] = plan.IsActive
            ? $"Plan \"{plan.Name}\" activated."
            : $"Plan \"{plan.Name}\" deactivated.";
        return RedirectToAction(nameof(Index));
    }
}
