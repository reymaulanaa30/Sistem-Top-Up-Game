using TopupDist.Contracts.DTOs;
using TopupDist.Contracts.Enums;

namespace TopupDist.WebUI.Models;

public class HomeViewModel
{
    public List<GameDto> Games { get; set; } = new();
    public string? Search { get; set; }
    public string? Category { get; set; }
    public string? WarningMessage { get; set; }
}

public class TopupDetailViewModel
{
    public GameDetailDto Game { get; set; } = default!;
    public Guid SelectedProductId { get; set; }
    public string TargetGameUserId { get; set; } = string.Empty;
    public string? TargetZoneId { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.QRIS;
    public string IdempotencyKey { get; set; } = Guid.NewGuid().ToString("N");
    public string? ErrorMessage { get; set; }
}

public class TransactionCheckViewModel
{
    public string? QueryOrderNumber { get; set; }
    public OrderResponse? Order { get; set; }
    public string? ErrorMessage { get; set; }
}

public class LoginViewModel
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
}

public class RegisterViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
}

