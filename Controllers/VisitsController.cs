using InternetClub.MVC.Data;
using InternetClub.MVC.Models;
using InternetClub.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternetClub.MVC.Controllers;

[Authorize(Roles = InternetClub.MVC.Data.IdentitySeed.StaffRoleName)]
public sealed class VisitsController : Controller
{
    private readonly InternetClubContext _context;

    public VisitsController(InternetClubContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Visits
            .AsNoTracking()
            .Include(v => v.Client)
            .Include(v => v.Service)
            .Include(v => v.Stuff)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(v =>
                (v.Client != null && ((v.Client.LastName ?? "").Contains(s) || (v.Client.FirstName ?? "").Contains(s))) ||
                (v.Service != null && (v.Service.Title ?? "").Contains(s)) ||
                (v.Stuff != null && (v.Stuff.FullName ?? "").Contains(s)));
        }

        var visits = await query.OrderByDescending(v => v.Id).ToListAsync();

        return View(new VisitsIndexViewModel
        {
            Visits = visits,
            Search = search,
        });
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var entity = await _context.Visits
            .AsNoTracking()
            .Include(v => v.Client)
            .Include(v => v.Service)
            .Include(v => v.Stuff)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (entity is null)
        {
            return NotFound();
        }

        return View(entity);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new VisitFormViewModel
        {
            Visit = new Visit
            {
                StartDateTime = new TimeOnly(10, 0),
                Duration = 60,
            },
            Options = await VisitFormOptionsFactory.BuildAsync(_context),
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(Prefix = "Visit")] Visit visit)
    {
        var vm = new VisitFormViewModel
        {
            Visit = visit,
            Options = await VisitFormOptionsFactory.BuildAsync(_context, visit.ClientId, visit.ServiceId, visit.StuffId),
        };

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var servicePrice = await _context.Services.AsNoTracking()
            .Where(s => s.Id == visit.ServiceId)
            .Select(s => s.PriceMinutes)
            .FirstOrDefaultAsync();

        visit.TotalPrice = visit.Duration * servicePrice;

        _context.Visits.Add(visit);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var entity = await _context.Visits.FirstOrDefaultAsync(v => v.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        return View(new VisitFormViewModel
        {
            Visit = entity,
            Options = await VisitFormOptionsFactory.BuildAsync(_context, entity.ClientId, entity.ServiceId, entity.StuffId),
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind(Prefix = "Visit")] Visit visit)
    {
        if (id != visit.Id)
        {
            return NotFound();
        }

        var vm = new VisitFormViewModel
        {
            Visit = visit,
            Options = await VisitFormOptionsFactory.BuildAsync(_context, visit.ClientId, visit.ServiceId, visit.StuffId),
        };

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var servicePrice = await _context.Services.AsNoTracking()
            .Where(s => s.Id == visit.ServiceId)
            .Select(s => s.PriceMinutes)
            .FirstOrDefaultAsync();

        visit.TotalPrice = visit.Duration * servicePrice;

        _context.Attach(visit).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Visits.AnyAsync(e => e.Id == visit.Id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var entity = await _context.Visits
            .AsNoTracking()
            .Include(v => v.Client)
            .Include(v => v.Service)
            .Include(v => v.Stuff)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (entity is null)
        {
            return NotFound();
        }

        return View(entity);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var entity = await _context.Visits.FindAsync(id);
        if (entity is null)
        {
            return RedirectToAction(nameof(Index));
        }

        _context.Visits.Remove(entity);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}

