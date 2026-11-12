using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TopupDist.WebUI.Models;
using TopupDist.WebUI.Services;

namespace TopupDist.WebUI.Controllers;

public class HomeController : Controller
{
    private readonly CatalogWebClient _catalogClient;

    public HomeController(CatalogWebClient catalogClient)
    {
        _catalogClient = catalogClient;
    }

    public async Task<IActionResult> Index(string? search, string? category)
    {
        var (games, error) = await _catalogClient.GetGamesAsync(search, category);

        var vm = new HomeViewModel
        {
            Games = games,
            Search = search,
            Category = category,
            WarningMessage = error
        };

        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
