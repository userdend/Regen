using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Regen.Models;
using Regen.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Regen.Data;
using Microsoft.EntityFrameworkCore;

namespace Regen.Controllers;

public class PricingController(RegenContext db) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var packages = await db.CreditPackages
            .Where(p => p.Currency == "USD")
            .Where(p => p.IsActive)
            .OrderBy(p => p.Amount)
            .ToListAsync();

        return View(packages);
    }
}
