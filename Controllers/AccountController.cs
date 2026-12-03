using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Regen.Services;

namespace Regen.Controllers;

[Authorize]
public class AccountController(AccountDeletionService accountDeletionService) : Controller
{
    public IActionResult Settings() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAccount(
          CancellationToken ct)
    {
        var userIdClaim = User.FindFirstValue("RegenUserId");

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        await accountDeletionService.DeleteAsync(userId, ct);

        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Login", "Auth");
    }
}
