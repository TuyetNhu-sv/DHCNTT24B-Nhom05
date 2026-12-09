using CafeHub.Application.Features.Orders;
using Microsoft.EntityFrameworkCore;

namespace CafeHub.Infrastructure.Persistence;

/// <summary>
/// No-tracking read model for the orders of one table session. Snapshots are mapped in memory
/// so enum-to-string formatting and modifier ordering stay deterministic.
/// </summary>
public sealed class OrderReader(CafeHubDbContext dbContext) : IOrderReader
{
    public async Task<IReadOnlyList<OrderSummaryResponse>> GetBySessionIdAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        var orders = await dbContext.Orders
            .AsNoTracking()
            .Where(order => order.TableSessionId == sessionId)
            .Include(order => order.Items)
            .ThenInclude(item => item.Modifiers)
            .OrderBy(order => order.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return orders
            .Select(order => new OrderSummaryResponse(
                order.Id,
                order.OrderNumber,
                order.Status.ToString(),
                order.CustomerLabel,
                order.SubtotalAmount,
                order.CreatedAtUtc,
                order.RowVersion,
                order.Items
                    .OrderBy(item => item.ItemNameSnapshot, StringComparer.Ordinal)
                    .ThenBy(item => item.Id)
                    .Select(item => new OrderItemResponse(
                        item.Id,
                        item.MenuItemId,
                        item.ItemNameSnapshot,
                        item.BasePriceSnapshot,
                        item.Quantity,
                        item.UnitTotalPrice,
                        item.LineTotalAmount,
                        item.SugarLevelSnapshot,
                        item.IceLevelSnapshot,
                        item.Note,
                        item.Modifiers
                            .OrderBy(modifier => modifier.ModifierType)
                            .ThenBy(modifier => modifier.OptionNameSnapshot, StringComparer.Ordinal)
                            .Select(modifier => new OrderModifierResponse(
                                modifier.ModifierType.ToString(),
                                modifier.OptionId,
                                modifier.OptionNameSnapshot,
                                modifier.PriceDeltaSnapshot,
                                modifier.Quantity))
                            .ToList()))
                    .ToList()))
            .ToList();
    }
}
