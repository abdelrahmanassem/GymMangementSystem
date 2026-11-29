using GymManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly GymDbContext _context;
    public DashboardController(GymDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalMembers = await _context.Members.CountAsync();
        ViewBag.ActiveMemberships = await _context.MemberPlans
            .CountAsync(mp => mp.EndDate > DateTime.Now && mp.IsActive);
        ViewBag.ActivePlans = await _context.Plans.CountAsync(p => p.IsActive);
        ViewBag.UpcomingSessions = await _context.Sessions
            .Include(s => s.Trainer)
            .Where(s => s.StartDate > DateTime.Now)
            .OrderBy(s => s.StartDate)
            .Take(5)
            .ToListAsync();

        var revenue = await _context.MemberPlans
            .Include(mp => mp.Plan)
            .Where(mp => mp.StartDate.Month == DateTime.Now.Month && mp.StartDate.Year == DateTime.Now.Year)
            .SumAsync(mp => (decimal?)mp.Plan!.Price) ?? 0;
        ViewBag.MonthlyRevenue = revenue;

        return View();
    }
}