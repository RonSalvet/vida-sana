using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VidaSana.Models;

namespace VidaSana.Controllers;

// Solo muestra la página de error general.
public class HomeController : Controller
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
