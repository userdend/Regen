using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Regen.Models;
using Regen.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Regen.Data;
using Regen.Services;
using Microsoft.EntityFrameworkCore;

namespace Regen.Controllers;

public class PricingController(RegenContext db, GeoLocationService geoLocationService,
    ILogger<GeneratorController> logger) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        // Get client IP
        var userIp = HttpContext.Connection.RemoteIpAddress?.ToString();

        // Get country code
        var countryCode = !string.IsNullOrEmpty(userIp)
            ? await geoLocationService.GetCountryCodeAsync(userIp)
            : null;

        // Determine pricing
        var currency = countryCode == "MY" || countryCode == null
            ? "MYR"
            : "USD";

        logger.LogInformation(
            "User IP: {IP}, Country: {Country}, Currency: {Currency}",
            userIp,
            countryCode,
            currency
        );

        var packages = await db.CreditPackages
            .Where(p => p.Currency == currency)
            .Where(p => p.IsActive)
            .OrderBy(p => p.Amount)
            .ToListAsync();

        return View(packages);
    }
}
