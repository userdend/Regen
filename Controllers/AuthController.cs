using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Regen.Controllers;

public class AuthController : Controller
{
  public IActionResult Login()
  {
    if (User.Identity?.IsAuthenticated == true)
    {
      return RedirectToAction("Index", "Generator");
    }

    return View();
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public IActionResult GoogleLogin()
  {
    var properties = new AuthenticationProperties
    {
      RedirectUri = Url.Action("Index", "Generator")
    };

    return Challenge(
        properties,
        GoogleDefaults.AuthenticationScheme
    );
  }

  [Authorize]
  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Logout()
  {
    await HttpContext.SignOutAsync(
        CookieAuthenticationDefaults.AuthenticationScheme
    );

    return RedirectToAction("Login", "Auth");
  }
}
