using System.Data;
using Dapper;
using POS.Api.Common;
using POS.Api.Models;

namespace POS.Api.Repositories;

public interface IOrderRepository
{
    Task<(int Id, string OrderNumber)> OpenAsync(int cashierId, string? tableNumber);
    Task AddLineAsync(int orderId, OrderLine line);
    Task UpdateLineQuantityAsync(int orderLineId, decimal quantity, decimal lineTotal);
    Task DeleteLineAsync(int orderLineId);
    Task CheckoutAsync(Order order);
    Task<Order?> GetByNumberAsync(string orderNumber);
    Task<Order?> GetByIdAsync(int id);
    Task<IEnumerable<Order>> GetOpenAsync();
    Task<IEnumerable<Order>> GetHistoryAsync(DateTime start, DateTime end);
}

internal class OrderOpenResult
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
}

public class OrderRepository : IOrderRepository
{
    private readonly IDbConnectionFactory _factory;
    public OrderRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<(int Id, string OrderNumber)> OpenAsync(int cashierId, string? tableNumber)
    {
        using var conn = _factory.CreateConnection();
        var result = await conn.QueryFirstAsync<OrderOpenResult>(
            "sp_Order_Open", new { CashierId = cashierId, TableNumber = tableNumber },
            commandType: CommandType.StoredProcedure);
        return (result.Id, result.OrderNumber);
    }

    public async Task AddLineAsync(int orderId, OrderLine line)
    {
        using var conn = _factory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("OrderId", orderId);
        p.Add("ItemId", line.ItemId);
        p.Add("DealId", line.DealId);
        p.Add("Quantity", line.Quantity);
        p.Add("UnitPrice", line.UnitPrice);
        p.Add("LineTotal", line.LineTotal);
        p.Add("KotNumber", line.KotNumber);
        await conn.ExecuteAsync(
            "sp_OrderItem_Create", p, commandType: CommandType.StoredProcedure);
    }

    public async Task UpdateLineQuantityAsync(int orderLineId, decimal quantity, decimal lineTotal)
    {
        using var conn = _factory.CreateConnection();
        await conn.ExecuteAsync(
            "sp_OrderItem_UpdateQuantity", new { Id = orderLineId, Quantity = quantity, LineTotal = lineTotal },
            commandType: CommandType.StoredProcedure);
    }

    public async Task DeleteLineAsync(int orderLineId)
    {
        using var conn = _factory.CreateConnection();
        await conn.ExecuteAsync(
            "sp_OrderItem_Delete", new { Id = orderLineId },
            commandType: CommandType.StoredProcedure);
    }

    public async Task CheckoutAsync(Order order)
    {
        using var conn = _factory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("Id", order.Id);
        p.Add("Subtotal", order.Subtotal);
        p.Add("DiscountPercent", order.DiscountPercent);
        p.Add("DiscountAmount", order.DiscountAmount);
        p.Add("TaxPercent", order.TaxPercent);
        p.Add("TaxAmount", order.TaxAmount);
        p.Add("Total", order.Total);
        p.Add("PaymentMethod", order.PaymentMethod);
        p.Add("AmountReceived", order.AmountReceived);
        await conn.ExecuteAsync(
            "sp_Order_Checkout", p, commandType: CommandType.StoredProcedure);
    }

    public async Task<Order?> GetByNumberAsync(string orderNumber)
    {
        using var conn = _factory.CreateConnection();
        using var multi = await conn.QueryMultipleAsync(
            "sp_Order_GetByNumber", new { OrderNumber = orderNumber },
            commandType: CommandType.StoredProcedure);

        var order = await multi.ReadFirstOrDefaultAsync<Order>();
        if (order is null) return null;
        order.Lines = (await multi.ReadAsync<OrderLine>()).ToList();
        return order;
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        using var conn = _factory.CreateConnection();
        using var multi = await conn.QueryMultipleAsync(
            "sp_Order_GetById", new { Id = id },
            commandType: CommandType.StoredProcedure);

        var order = await multi.ReadFirstOrDefaultAsync<Order>();
        if (order is null) return null;
        order.Lines = (await multi.ReadAsync<OrderLine>()).ToList();
        return order;
    }

    public async Task<IEnumerable<Order>> GetOpenAsync()
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<Order>(
            "sp_Order_GetOpen", commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<Order>> GetHistoryAsync(DateTime start, DateTime end)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<Order>(
            "sp_Order_GetHistory", new { StartDate = start, EndDate = end },
            commandType: CommandType.StoredProcedure);
    }
}
