using Microsoft.AspNetCore.Mvc;
using Regen.Data;

namespace Regen.Controllers;

public class LegalController(RegenContext db) : Controller
{

    public IActionResult PrivacyPolicy()
    {
        return View();
    }

    public IActionResult TermsOfService()
    {
        return View();
    }
}
