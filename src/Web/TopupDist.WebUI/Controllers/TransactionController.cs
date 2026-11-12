using Microsoft.AspNetCore.Mvc;
using TopupDist.WebUI.Models;
using TopupDist.WebUI.Services;

namespace TopupDist.WebUI.Controllers;

public class TransactionController : Controller
{
    private readonly OrderWebClient _orderClient;

    public TransactionController(OrderWebClient orderClient)
    {
        _orderClient = orderClient;
    }

    [HttpGet]
    public async Task<IActionResult> Check(string? orderNumber)
    {
        var vm = new TransactionCheckViewModel { QueryOrderNumber = orderNumber };

        if (!string.IsNullOrWhiteSpace(orderNumber))
        {
            vm.Order = await _orderClient.GetOrderByNumberAsync(orderNumber.Trim());
            if (vm.Order is null)
            {
                vm.ErrorMessage = $"Transaksi dengan nomor '{orderNumber}' tidak ditemukan.";
            }
        }

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> History()
    {
        Guid? userId = Guid.TryParse(HttpContext.Session.GetString("UserId"), out var parsed) ? parsed : null;
        var (orders, error) = await _orderClient.GetHistoryAsync(userId);
        ViewBag.ErrorMessage = error;
        return View(orders);
    }
}

