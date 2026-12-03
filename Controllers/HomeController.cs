using Microsoft.AspNetCore.Mvc;

namespace Regen.Controllers;

public class HomeController() : Controller
{
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Generator");
        }

        return RedirectToAction("Login", "Auth");
    }
}
