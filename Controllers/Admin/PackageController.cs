using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Regen.Models.ViewModels.Admin;
using Regen.Models;
using Regen.Data;

namespace Regen.Controllers.Admin;

[Authorize(Roles = "Admin")]
public class PackageController(
    RegenContext db,
    ILogger<GoogleFormController> logger
) : Controller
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
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var package = await db.CreditPackages
            .FirstOrDefaultAsync(x => x.Id == id);

        if (package == null)
        {
            return NotFound();
        }

        var model = new EditCreditPackageViewModel
        {
            Id = package.Id,
            Name = package.Name,
            Credits = package.Credits,
            Amount = package.Amount,
            Currency = package.Currency,
            StripePriceId = package.StripePriceId
        };

        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(EditCreditPackageViewModel model)
    {
        var package = await db.CreditPackages
            .FirstOrDefaultAsync(x => x.Id == model.Id);

        if (package == null)
        {
            return NotFound();
        }

        // Check duplicate Stripe Price ID (excluding current package)
        var exists = await db.CreditPackages.AnyAsync(x => x.StripePriceId == model.StripePriceId && x.Id != model.Id);

        if (exists)
        {
            ModelState.AddModelError(
                nameof(model.StripePriceId),
                "This Stripe Price ID already exists."
            );
        }

        if (!ModelState.IsValid)
        {
            return View("Edit", model);
        }

        package.Name = model.Name;
        package.Credits = model.Credits;
        package.Amount = model.Amount;
        package.Currency = model.Currency;
        package.StripePriceId = model.StripePriceId;
        package.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();

        return RedirectToAction("List");
    }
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