using Microsoft.AspNetCore.Mvc;
using TopupDist.Contracts.DTOs;
using TopupDist.WebUI.Models;
using TopupDist.WebUI.Services;

namespace TopupDist.WebUI.Controllers;

public class AccountController : Controller
{
    private readonly AuthWebClient _authClient;

    public AccountController(AuthWebClient authClient)
    {
        _authClient = authClient;
    }

    [HttpGet]
    public IActionResult Login() => View(new LoginViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Password))
        {
            model.ErrorMessage = "Email dan password wajib diisi.";
            return View(model);
        }

        var (auth, error) = await _authClient.LoginAsync(new LoginRequest(model.Email, model.Password));
        if (auth is null)
        {
            model.ErrorMessage = error;
            return View(model);
        }

        SaveAuthSession(auth);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.FullName) || string.IsNullOrWhiteSpace(model.Email) || model.Password.Length < 6)
        {
            model.ErrorMessage = "Lengkapi semua field (password minimal 6 karakter).";
            return View(model);
        }

        var (auth, error) = await _authClient.RegisterAsync(new RegisterRequest(model.FullName, model.Email, model.Password));
        if (auth is null)
        {
            model.ErrorMessage = error;
            return View(model);
        }

        SaveAuthSession(auth);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }

    private void SaveAuthSession(AuthResponse auth)
    {
        HttpContext.Session.SetString("AccessToken", auth.AccessToken);
        HttpContext.Session.SetString("UserId", auth.UserId.ToString());
        HttpContext.Session.SetString("UserName", auth.FullName);
        HttpContext.Session.SetString("UserRole", auth.Role);
    }
}

