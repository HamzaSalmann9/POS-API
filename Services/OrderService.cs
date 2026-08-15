using POS.Api.DTOs;
using POS.Api.Models;
using POS.Api.Repositories;

namespace POS.Api.Services;

public interface IOrderService
{
    Task<Order> OpenAsync(OpenOrderRequest request, int cashierId);
    Task<Order> AddLineAsync(int orderId, OrderLineRequest request);
    Task<(int KotNumber, Order Order)> PrintKotAsync(int orderId, CreateKotRequest request);
    Task RemoveLineAsync(int orderLineId);
    Task<Order> CheckoutAsync(int orderId, CheckoutOrderRequest request);
    Task<Order?> GetByNumberAsync(string orderNumber);
    Task<Order?> GetByIdAsync(int id);
    Task<IEnumerable<Order>> GetOpenAsync();
    Task<PagedResult<Order>> GetHistoryAsync(DateTime start, DateTime end, PagingQuery paging);
}

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orders;
    private readonly IItemRepository _items;
    private readonly IDealRepository _deals;

    public OrderService(IOrderRepository orders, IItemRepository items, IDealRepository deals)
    {
        _orders = orders;
        _items = items;
        _deals = deals;
    }

    public async Task<Order> OpenAsync(OpenOrderRequest request, int cashierId)
    {
        if (!string.IsNullOrWhiteSpace(request.TableNumber))
        {
            var openOrders = await _orders.GetOpenAsync();
            if (openOrders.Any(o => string.Equals(o.TableNumber, request.TableNumber, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException($"Table {request.TableNumber} already has an active order.");
        }

        var (id, _) = await _orders.OpenAsync(cashierId, request.TableNumber);
        return await _orders.GetByIdAsync(id) ?? throw new InvalidOperationException("Order vanished after creation.");
    }

    private async Task<(int? ItemId, int? DealId, decimal UnitPrice, string Name)> ResolveLineAsync(OrderLineRequest request)
    {
        if (request.ItemId is int itemId)
        {
            var item = await _items.GetByIdAsync(itemId)
                ?? throw new KeyNotFoundException($"Item {itemId} not found.");
            if (item.ItemType != "Product")
                throw new ArgumentException($"'{item.Name}' is a raw ingredient and can't be sold directly.");
            return (item.Id, null, item.Price ?? 0, item.Name);
        }

        if (request.DealId is int dealId)
        {
            var deal = await _deals.GetByIdAsync(dealId)
                ?? throw new KeyNotFoundException($"Deal {dealId} not found.");
            return (null, deal.Id, deal.Price, deal.Name);
        }

        throw new ArgumentException("Each order line needs an ItemId or a DealId.");
    }

    public async Task<Order> AddLineAsync(int orderId, OrderLineRequest request)
    {
        var order = await _orders.GetByIdAsync(orderId)
            ?? throw new KeyNotFoundException($"Order {orderId} not found.");
        if (order.Status != "Open")
            throw new ArgumentException("Can't add items to an order that's already checked out.");
        if (request.Quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        var (itemId, dealId, unitPrice, _) = await ResolveLineAsync(request);

        var existingLine = order.Lines.FirstOrDefault(l => l.ItemId == itemId && l.DealId == dealId);
        if (existingLine is not null)
        {
            var newQuantity = existingLine.Quantity + request.Quantity;
            var newLineTotal = unitPrice * newQuantity;
            await _orders.UpdateLineQuantityAsync(existingLine.Id, newQuantity, newLineTotal);
        }
        else
        {
            var line = new OrderLine
            {
                ItemId = itemId,
                DealId = dealId,
                Quantity = request.Quantity,
                UnitPrice = unitPrice,
                LineTotal = unitPrice * request.Quantity,
            };
            await _orders.AddLineAsync(orderId, line);
        }

        return await _orders.GetByIdAsync(orderId) ?? throw new InvalidOperationException("Order vanished after update.");
    }

    public async Task<(int KotNumber, Order Order)> PrintKotAsync(int orderId, CreateKotRequest request)
    {
        var order = await _orders.GetByIdAsync(orderId)
            ?? throw new KeyNotFoundException($"Order {orderId} not found.");
        if (order.Status != "Open")
            throw new ArgumentException("Can't send a KOT for an order that's already checked out.");
        if (request.Lines.Count == 0)
            throw new ArgumentException("Select at least one item for the KOT.");

        var nextKot = order.Lines.Select(l => l.KotNumber ?? 0).DefaultIfEmpty(0).Max() + 1;

        foreach (var lineRequest in request.Lines)
        {
            if (lineRequest.Quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            var (itemId, dealId, unitPrice, _) = await ResolveLineAsync(lineRequest);
            var line = new OrderLine
            {
                ItemId = itemId,
                DealId = dealId,
                Quantity = lineRequest.Quantity,
                UnitPrice = unitPrice,
                LineTotal = unitPrice * lineRequest.Quantity,
                KotNumber = nextKot,
            };
            await _orders.AddLineAsync(orderId, line);
        }

        var updated = await _orders.GetByIdAsync(orderId) ?? throw new InvalidOperationException("Order vanished after KOT.");
        return (nextKot, updated);
    }

    public Task RemoveLineAsync(int orderLineId) => _orders.DeleteLineAsync(orderLineId);

    public async Task<Order> CheckoutAsync(int orderId, CheckoutOrderRequest request)
    {
        var order = await _orders.GetByIdAsync(orderId)
            ?? throw new KeyNotFoundException($"Order {orderId} not found.");
        if (order.Status != "Open")
            throw new ArgumentException("This order has already been checked out.");
        if (order.Lines.Count == 0)
            throw new ArgumentException("Can't check out an order with no items.");

        var subtotal = order.Lines.Sum(l => l.LineTotal);

        decimal discountPercent = request.DiscountPercent;
        decimal discountAmount;
        if (discountPercent > 0)
        {
            discountAmount = Math.Round(subtotal * discountPercent / 100m, 2);
        }
        else
        {
            discountAmount = request.DiscountAmount;
            discountPercent = subtotal > 0 ? Math.Round(discountAmount / subtotal * 100m, 2) : 0;
        }

        var taxableAmount = subtotal - discountAmount;
        var taxAmount = Math.Round(taxableAmount * request.TaxPercent / 100m, 2);
        var total = taxableAmount + taxAmount;

        if (request.AmountReceived is decimal received && received < total)
            throw new ArgumentException($"Amount received (Rs {received:0.00}) can't be less than the total (Rs {total:0.00}).");

        order.Subtotal = subtotal;
        order.DiscountPercent = discountPercent;
        order.DiscountAmount = discountAmount;
        order.TaxPercent = request.TaxPercent;
        order.TaxAmount = taxAmount;
        order.Total = total;
        order.PaymentMethod = request.PaymentMethod;
        order.AmountReceived = request.AmountReceived;

        await _orders.CheckoutAsync(order);
        return await _orders.GetByIdAsync(orderId) ?? throw new InvalidOperationException("Order vanished after checkout.");
    }

    public Task<Order?> GetByNumberAsync(string orderNumber) => _orders.GetByNumberAsync(orderNumber);
    public Task<Order?> GetByIdAsync(int id) => _orders.GetByIdAsync(id);
    public Task<IEnumerable<Order>> GetOpenAsync() => _orders.GetOpenAsync();

    public async Task<PagedResult<Order>> GetHistoryAsync(DateTime start, DateTime end, PagingQuery paging)
    {
        var orders = (await _orders.GetHistoryAsync(start, end)).ToList();
        var page = paging.SafePage;
        var pageSize = paging.SafePageSize;

        return new PagedResult<Order>
        {
            Items = orders.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = orders.Count,
        };
    }
}
