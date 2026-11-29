using GymManagement.Data;
using GymManagement.Models;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers;

[Authorize]
public class MemberPlanController : Controller
{
    private readonly GymDbContext _context;
    public MemberPlanController(GymDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var list = await _context.MemberPlans
            .Include(mp => mp.Member)
            .Include(mp => mp.Plan)
            .OrderByDescending(mp => mp.StartDate)
            .ToListAsync();
        return View(list);
    }

    private async Task LoadDropdownsAsync(MemberPlanCreateViewModel vm)
    {
        vm.Members = await _context.Members
            .Select(m => new SelectListItem(m.Name, m.Id.ToString()))
            .ToListAsync();
        vm.Plans = await _context.Plans
            .Where(p => p.IsActive)
            .Select(p => new SelectListItem($"{p.Name} ({p.DurationDays} days) - {p.Price:C}", p.Id.ToString()))
            .ToListAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var vm = new MemberPlanCreateViewModel();
        await LoadDropdownsAsync(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MemberPlanCreateViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(vm);
            return View(vm);
        }

        // Rule: only one active membership per member
        var hasActive = await _context.MemberPlans
            .AnyAsync(mp => mp.MemberId == vm.MemberId && mp.EndDate > DateTime.Now && mp.IsActive);
        if (hasActive)
        {
            ModelState.AddModelError(string.Empty, "Member already has an active membership");
            await LoadDropdownsAsync(vm);
            return View(vm);
        }

        var plan = await _context.Plans.FindAsync(vm.PlanId);
        if (plan == null || !plan.IsActive)
        {
            ModelState.AddModelError(nameof(vm.PlanId), "Plan is not active");
            await LoadDropdownsAsync(vm);
            return View(vm);
        }

        var mp = new MemberPlan
        {
            MemberId = vm.MemberId,
            PlanId = vm.PlanId,
            StartDate = DateTime.Now,
            EndDate = DateTime.Now.AddDays(plan.DurationDays),
            IsActive = true
        };

        _context.MemberPlans.Add(mp);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Membership created";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var mp = await _context.MemberPlans.FindAsync(id);
        if (mp == null) return NotFound();

        mp.IsActive = false;
        await _context.SaveChangesAsync();
        TempData["Success"] = "Membership cancelled";
        return RedirectToAction(nameof(Index));
    }
}