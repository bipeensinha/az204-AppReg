using System.Diagnostics;
using Microsoft.AspNetCore.Authorization; // <-- Add this line!
using Microsoft.AspNetCore.Mvc;
using SimpleAzureADAuth.Models;

namespace SimpleAzureADAuth.Controllers;

[Authorize] // <-- Add this line!
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
