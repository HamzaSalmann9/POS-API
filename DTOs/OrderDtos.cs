namespace POS.Api.DTOs;

// ---------- Orders / Checkout (open-tab model) ----------
public record OpenOrderRequest(string? TableNumber);

public record OrderLineRequest(int? ItemId, int? DealId, decimal Quantity);

public record CheckoutOrderRequest(
    decimal DiscountPercent,
    decimal DiscountAmount,
    decimal TaxPercent,
    string PaymentMethod,
    decimal? AmountReceived
);

// KOT: a batch of items being sent to the kitchen for an already-open order
public record CreateKotRequest(List<OrderLineRequest> Lines);
