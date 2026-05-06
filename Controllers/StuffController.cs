using InternetClub.MVC.Data;
using InternetClub.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternetClub.MVC.Controllers;

[Authorize(Roles = InternetClub.MVC.Data.IdentitySeed.StaffRoleName)]
public sealed class StuffController : Controller
{
    private readonly InternetClubContext _context;

    public StuffController(InternetClubContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var stuff = await _context.Stuff.AsNoTracking()
            .OrderBy(s => s.FullName)
            .ToListAsync();
        return View(stuff);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var entity = await _context.Stuff.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (entity is null)
        {
            return NotFound();
        }

        return View(entity);
    }

    public IActionResult Create() => View(new Stuff());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FullName,Enum")] Stuff stuff)
    {
        if (!ModelState.IsValid)
        {
            return View(stuff);
        }

        _context.Stuff.Add(stuff);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var entity = await _context.Stuff.FindAsync(id);
        if (entity is null)
        {
            return NotFound();
        }

        return View(entity);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Enum")] Stuff stuff)
    {
        if (id != stuff.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(stuff);
        }

        _context.Attach(stuff).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Stuff.AnyAsync(e => e.Id == stuff.Id))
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

        var entity = await _context.Stuff.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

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
        var entity = await _context.Stuff.FindAsync(id);
        if (entity is null)
        {
            return RedirectToAction(nameof(Index));
        }

        _context.Stuff.Remove(entity);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}

