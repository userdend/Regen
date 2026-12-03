using Microsoft.AspNetCore.Mvc;

namespace Regen.Controllers;

public class HelpCenterController() : Controller
{
    public IActionResult Index() => View();
}
