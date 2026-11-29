using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Regen.Models;
using Regen.Data;

namespace Regen.Controllers.Admin;

[Authorize(Roles = "Admin")]
public class PackageController(RegenContext db) : Controller
{
    public IActionResult Add() => View();
    public async Task<IActionResult> List()
    {
        var packages = await db.CreditPackages
            .Where(p => p.IsActive)
            .OrderBy(p => p.Amount)
            .ToListAsync();

        return View(packages);
    }
    public IActionResult Edit() => View();
    public IActionResult Preview() => View();
    public IActionResult Print() => View();

}