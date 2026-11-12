namespace TopupDist.Contracts.Enums;

public enum UserRole
{
    Customer = 0,
    Admin = 1
}

public enum GameCategory
{
    Topup = 0,
    Voucher = 1
}

public enum OrderStatus
{
    Pending = 0,
    Paid = 1,
    Processing = 2,
    Success = 3,
    Failed = 4,
    Refunded = 5
}

public enum PaymentMethod
{
    QRIS = 0,
    VA_BCA = 1,
    VA_BRI = 2,
    GOPAY = 3,
    OVO = 4
}

public enum PaymentStatus
{
    Unpaid = 0,
    Paid = 1,
    Expired = 2,
    Failed = 3
}

public enum FulfillmentStatus
{
    Queued = 0,
    Processing = 1,
    Success = 2,
    Failed = 3
}

