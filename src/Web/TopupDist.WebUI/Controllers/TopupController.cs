using Microsoft.AspNetCore.Mvc;
using TopupDist.Contracts.DTOs;
using TopupDist.WebUI.Models;
using TopupDist.WebUI.Services;

namespace TopupDist.WebUI.Controllers;

public class TopupController : Controller
{
    private readonly CatalogWebClient _catalogClient;
    private readonly OrderWebClient _orderClient;

    public TopupController(CatalogWebClient catalogClient, OrderWebClient orderClient)
    {
        _catalogClient = catalogClient;
        _orderClient = orderClient;
    }

    [HttpGet("topup/{slug}")]
    public async Task<IActionResult> Detail(string slug)
    {
        var game = await _catalogClient.GetGameBySlugAsync(slug);
        if (game is null)
        {
            return NotFound("Game atau voucher tidak ditemukan.");
        }

        var vm = new TopupDetailViewModel
        {
            Game = game,
            SelectedProductId = game.Products.FirstOrDefault()?.Id ?? Guid.Empty,
            IdempotencyKey = Guid.NewGuid().ToString("N")
        };

        return View(vm);
    }

    [HttpPost("topup/{slug}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Detail(string slug, TopupDetailViewModel model)
    {
        var game = await _catalogClient.GetGameBySlugAsync(slug);
        if (game is null)
        {
            return NotFound();
        }
        model.Game = game;

        if (model.SelectedProductId == Guid.Empty || string.IsNullOrWhiteSpace(model.TargetGameUserId))
        {
            model.ErrorMessage = "Pilih nominal produk dan masukkan User ID / Email tujuan.";
            return View(model);
        }

        if (game.RequiresZoneId && string.IsNullOrWhiteSpace(model.TargetZoneId))
        {
            model.ErrorMessage = $"Game {game.Name} membutuhkan Zone / Server ID.";
            return View(model);
        }

        Guid? userId = Guid.TryParse(HttpContext.Session.GetString("UserId"), out var parsed) ? parsed : null;
        var token = HttpContext.Session.GetString("AccessToken");

        var req = new CreateOrderRequest(
            model.SelectedProductId,
            model.TargetGameUserId,
            model.TargetZoneId,
            model.PaymentMethod,
            userId);

        var (order, error) = await _orderClient.CreateOrderAsync(req, model.IdempotencyKey, token);
        if (order is null)
        {
            model.ErrorMessage = error ?? "Gagal membuat pesanan.";
            return View(model);
        }

        return RedirectToAction("Check", "Transaction", new { orderNumber = order.OrderNumber });
    }
}

