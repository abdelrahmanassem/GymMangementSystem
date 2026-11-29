using AutoMapper;
using GymManagement.Data;
using GymManagement.Models;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers;

[Authorize]
public class PlanController : Controller
{
    private readonly GymDbContext _context;
    private readonly IMapper _mapper;

    public PlanController(GymDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index()
    {
        var plans = await _context.Plans.ToListAsync();
        return View(plans);
    }

    public async Task<IActionResult> Details(int id)
    {
        var plan = await _context.Plans.FindAsync(id);
        if (plan == null) return NotFound();
        return View(plan);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var plan = await _context.Plans.FindAsync(id);
        if (plan == null) return NotFound();

        var hasActiveMemberships = await _context.MemberPlans
            .AnyAsync(mp => mp.PlanId == id && mp.EndDate > DateTime.Now && mp.IsActive);
        if (hasActiveMemberships)
        {
            TempData["Error"] = "Cannot edit plan with active memberships";
            return RedirectToAction(nameof(Index));
        }

        return View(_mapper.Map<PlanEditViewModel>(plan));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(PlanEditViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var plan = await _context.Plans.FindAsync(vm.Id);
        if (plan == null) return NotFound();

        _mapper.Map(vm, plan);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Plan updated";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        var plan = await _context.Plans.FindAsync(id);
        if (plan == null) return NotFound();

        if (plan.IsActive)
        {
            var hasActiveMemberships = await _context.MemberPlans
                .AnyAsync(mp => mp.PlanId == id && mp.EndDate > DateTime.Now && mp.IsActive);
            if (hasActiveMemberships)
            {
                TempData["Error"] = "Cannot deactivate plan with active memberships";
                return RedirectToAction(nameof(Index));
            }
        }

        plan.IsActive = !plan.IsActive;
        await _context.SaveChangesAsync();
        TempData["Success"] = plan.IsActive ? "Plan activated" : "Plan deactivated";
        return RedirectToAction(nameof(Index));
    }
}