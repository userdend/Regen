using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Regen.Models.ViewModels.Admin;
using Regen.Models;
using Regen.Data;

namespace Regen.Controllers.Admin;

[Authorize(Roles = "Admin")]
public class PackageController(RegenContext db) : Controller
{
    public IActionResult Add()
    {
        return View();
    }
    public async Task<IActionResult> List()
    {
        var packages = await db.CreditPackages
            .Where(p => p.IsActive)
            .OrderBy(p => p.Amount)
            .ToListAsync();

        return View(packages);
    }
    public IActionResult Edit() => View();
    public IActionResult Print() => View();
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Store(CreateCreditPackageViewModel model)
    {
        var exists = await db.CreditPackages
       .AnyAsync(x => x.StripePriceId == model.StripePriceId);

        if (exists)
        {
            ModelState.AddModelError(
                nameof(model.StripePriceId),
                "This Stripe Price ID already exists."
            );
        }

        if (!ModelState.IsValid)
        {
            return View("Add", model);
        }

        var package = new CreditPackage
        {
            Name = model.Name,
            Credits = model.Credits,
            Amount = model.Amount,
            Currency = model.Currency,
            StripePriceId = model.StripePriceId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        db.CreditPackages.Add(package);

        await db.SaveChangesAsync();

        return RedirectToAction("List");
    }
}