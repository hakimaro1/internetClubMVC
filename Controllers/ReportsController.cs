using InternetClub.MVC.Data;
using InternetClub.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternetClub.MVC.Controllers;

[Authorize(Roles = InternetClub.MVC.Data.IdentitySeed.StaffRoleName)]
public sealed class ReportsController : Controller
{
    private readonly InternetClubContext _context;

    public ReportsController(InternetClubContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> StuffStats()
    {
        var rows = await _context.Visits.AsNoTracking()
            .Join(
                _context.Stuff.AsNoTracking(),
                v => v.StuffId,
                s => s.Id,
                (v, s) => new { Visit = v, Stuff = s }
            )
            .GroupBy(x => new { x.Stuff.Id, x.Stuff.FullName })
            .Select(g => new StuffStatsRow
            {
                StuffId = g.Key.Id,
                StuffFullName = g.Key.FullName ?? "",
                VisitsCount = g.Count(),
                TotalRevenue = g.Sum(x => x.Visit.TotalPrice),
                AverageDurationMinutes = g.Average(x => (double)x.Visit.Duration),
            })
            .OrderByDescending(x => x.TotalRevenue)
            .ToListAsync();

        return View(rows);
    }
}

