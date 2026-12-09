using CafeHub.Application.Common.Exceptions;
using CafeHub.Application.Features.Orders;
using CafeHub.Domain.Menu;
using CafeHub.Domain.Orders;
using CafeHub.Domain.Sessions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CafeHub.Infrastructure.Persistence;

public sealed class OrderStore(CafeHubDbContext dbContext) : IOrderStore
{
    private sealed record MenuItemRow(Guid Id, string Name, decimal BasePrice, bool IsAvailable);
    private sealed record OptionRow(Guid Id, string Name, decimal PriceDelta, MenuOptionGroupType GroupType, Guid MenuItemId, Guid GroupId);
    private sealed record GroupRow(Guid Id, Guid MenuItemId, MenuOptionGroupType GroupType, string Name, bool IsRequired, int MaxSelections);
    private sealed record GroupOptionRow(Guid GroupId, string Name);

    public async Task<PlaceOrderResponse> PlaceAsync(
        string sessionTokenHash,
        string? idempotencyKey,
        string? customerLabel,
        IReadOnlyList<PlaceOrderItemRequest> items,
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken = default)
    {
        var session = await GetOpenSessionAsync(sessionTokenHash, nowUtc, cancellationToken);

        if (!string.IsNullOrWhiteSpace(idempotencyKey))
        {
            var existing = await FindByIdempotencyKeyAsync(session.Id, idempotencyKey, cancellationToken);
            if (existing is not null)
            {
                return existing;
            }
        }

        var builtItems = await BuildItemsAsync(items, cancellationToken);
        var orderNumber = await NextOrderNumberAsync(nowUtc, cancellationToken);
        var order = Order.Place(session.Id, orderNumber, customerLabel, nowUtc, idempotencyKey, builtItems);
        dbContext.Orders.Add(order);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsIdempotencyConflict(ex) && !string.IsNullOrWhiteSpace(idempotencyKey))
        {
            dbContext.Entry(order).State = EntityState.Detached;
            var existing = await FindByIdempotencyKeyAsync(session.Id, idempotencyKey, cancellationToken);
            if (existing is not null)
            {
                return existing;
            }

            throw;
        }

        return ToResponse(order);
    }

    public async Task<PlaceOrderResponse> UpdateAsync(
        string sessionTokenHash,
        Guid orderId,
        uint rowVersion,
        IReadOnlyList<PlaceOrderItemRequest> items,
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken = default)
    {
        var session = await GetOpenSessionAsync(sessionTokenHash, nowUtc, cancellationToken);
        var order = await dbContext.Orders
            .Include(x => x.Items)
            .ThenInclude(x => x.Modifiers)
            .FirstOrDefaultAsync(x => x.Id == orderId && x.TableSessionId == session.Id, cancellationToken)
            ?? throw new NotFoundException("order", orderId);

        EnsureRowVersion(order, rowVersion);

        var builtItems = await BuildItemsAsync(items, cancellationToken);
        dbContext.OrderItemModifiers.RemoveRange(order.Items.SelectMany(x => x.Modifiers));
        dbContext.OrderItems.RemoveRange(order.Items);
        order.UpdateItems(builtItems);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("concurrency.conflict", "Đơn đã được cập nhật bởi thao tác khác. Vui lòng tải lại.");
        }

        return ToResponse(order);
    }

    public async Task<PlaceOrderResponse> CancelAsync(
        string sessionTokenHash,
        Guid orderId,
        uint rowVersion,
        string? reason,
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken = default)
    {
        var session = await GetSessionByTokenAsync(sessionTokenHash, cancellationToken);
        if (session.Status != TableSessionStatus.Open)
        {
            throw new GoneException("session.closed", "This table session has ended.");
        }

        var order = await dbContext.Orders
            .FirstOrDefaultAsync(x => x.Id == orderId && x.TableSessionId == session.Id, cancellationToken)
            ?? throw new NotFoundException("order", orderId);

        EnsureRowVersion(order, rowVersion);
        order.Cancel(reason ?? string.Empty, nowUtc);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("concurrency.conflict", "Đơn đã được cập nhật bởi thao tác khác. Vui lòng tải lại.");
        }

        return ToResponse(order);
    }

    private async Task<TableSession> GetOpenSessionAsync(string sessionTokenHash, DateTimeOffset nowUtc, CancellationToken cancellationToken)
    {
        var session = await GetSessionByTokenAsync(sessionTokenHash, cancellationToken);
        if (session.Status != TableSessionStatus.Open)
        {
            throw new GoneException("session.closed", "This table session has ended.");
        }

        if (session.IsExpired(nowUtc))
        {
            throw new GoneException("session.closed", "This table session has expired. Please scan the QR code again.");
        }

        return session;
    }

    private async Task<TableSession> GetSessionByTokenAsync(string sessionTokenHash, CancellationToken cancellationToken) =>
        await dbContext.TableSessions.FirstOrDefaultAsync(x => x.SessionTokenHash == sessionTokenHash, cancellationToken)
        ?? throw new NotFoundException("session");

    private async Task<PlaceOrderResponse?> FindByIdempotencyKeyAsync(Guid sessionId, string idempotencyKey, CancellationToken cancellationToken) =>
        await dbContext.Orders
            .AsNoTracking()
            .Where(x => x.TableSessionId == sessionId && x.IdempotencyKey == idempotencyKey)
            .Select(x => new PlaceOrderResponse(x.Id, x.OrderNumber, x.Status.ToString(), x.SubtotalAmount, x.RowVersion))
            .FirstOrDefaultAsync(cancellationToken);

    private static void EnsureRowVersion(Order order, uint rowVersion)
    {
        if (rowVersion != 0 && order.RowVersion != rowVersion)
        {
            throw new ConflictException("concurrency.conflict", "Đơn đã được cập nhật bởi thao tác khác. Vui lòng tải lại.");
        }
    }

    private async Task<List<OrderItem>> BuildItemsAsync(IReadOnlyList<PlaceOrderItemRequest> items, CancellationToken cancellationToken)
    {
        var menuItemIds = items.Select(x => x.MenuItemId).Distinct().ToArray();
        var menuItems = await dbContext.MenuItems
            .AsNoTracking()
            .Where(x => menuItemIds.Contains(x.Id) && x.IsActive && !x.IsDeleted)
            .Select(x => new MenuItemRow(x.Id, x.Name, x.BasePrice, x.IsAvailable))
            .ToListAsync(cancellationToken);
        var menuItemMap = menuItems.ToDictionary(x => x.Id);

        foreach (var requested in items)
        {
            if (!menuItemMap.TryGetValue(requested.MenuItemId, out var menuItem))
            {
                throw new NotFoundException("menu_item", requested.MenuItemId);
            }
            if (!menuItem.IsAvailable)
            {
                throw new ConflictException("menu_item.unavailable", $"Món '{menuItem.Name}' hiện tạm hết.");
            }
        }

        var optionIds = items
            .SelectMany(x => (x.ToppingSelections ?? []).Select(t => t.OptionId).Concat(x.SizeOptionId is { } id ? [id] : []))
            .Distinct()
            .ToArray();

        var options = optionIds.Length == 0
            ? []
            : await dbContext.MenuOptions
                .AsNoTracking()
                .Where(x => optionIds.Contains(x.Id))
                .Join(dbContext.MenuOptionGroups.AsNoTracking(),
                    option => option.GroupId,
                    group => group.Id,
                    (option, group) => new OptionRow(option.Id, option.Name, option.PriceDelta, group.GroupType, group.MenuItemId, group.Id))
                .ToListAsync(cancellationToken);
        var optionMap = options.ToDictionary(x => x.Id);

        var groups = await dbContext.MenuOptionGroups
            .AsNoTracking()
            .Where(g => menuItemIds.Contains(g.MenuItemId))
            .Select(g => new GroupRow(g.Id, g.MenuItemId, g.GroupType, g.Name, g.IsRequired, g.MaxSelections))
            .ToListAsync(cancellationToken);

        var groupIds = groups.Select(g => g.Id).ToArray();
        var allGroupOptions = groupIds.Length == 0
            ? []
            : await dbContext.MenuOptions
                .AsNoTracking()
                .Where(o => groupIds.Contains(o.GroupId))
                .Select(o => new GroupOptionRow(o.GroupId, o.Name))
                .ToListAsync(cancellationToken);

        var result = new List<OrderItem>(items.Count);
        foreach (var requested in items)
        {
            var menuItem = menuItemMap[requested.MenuItemId];
            var itemGroups = groups.Where(g => g.MenuItemId == menuItem.Id).ToList();
            var drafts = new List<OrderItemModifierDraft>();

            var sizeGroup = itemGroups.FirstOrDefault(g => g.GroupType == MenuOptionGroupType.Size);
            if (sizeGroup is not null && sizeGroup.IsRequired && requested.SizeOptionId is null)
            {
                throw new ValidationException(new Dictionary<string, string[]>
                {
                    ["items.sizeOptionId"] = ["Vui lòng chọn size."]
                });
            }

            if (requested.SizeOptionId is { } sizeOptionId)
            {
                if (!optionMap.TryGetValue(sizeOptionId, out var sizeOption) ||
                    sizeOption.MenuItemId != menuItem.Id || sizeOption.GroupType != MenuOptionGroupType.Size)
                {
                    throw new ValidationException(new Dictionary<string, string[]> { ["items.sizeOptionId"] = ["Size không hợp lệ."] });
                }

                drafts.Add(new OrderItemModifierDraft(OrderModifierType.Size, sizeOption.Id, sizeOption.Name, sizeOption.PriceDelta, 1));
            }

            var toppings = requested.ToppingSelections ?? [];
            var toppingGroup = itemGroups.FirstOrDefault(g => g.GroupType == MenuOptionGroupType.Topping);
            if (toppingGroup is not null && toppings.Count > toppingGroup.MaxSelections)
            {
                throw new ValidationException(new Dictionary<string, string[]>
                {
                    ["items.toppingSelections"] = [$"Chỉ được chọn tối đa {toppingGroup.MaxSelections} topping."]
                });
            }

            if (toppings.GroupBy(x => x.OptionId).Any(g => g.Count() > 1))
            {
                throw new ValidationException(new Dictionary<string, string[]> { ["items.toppingSelections"] = ["Topping bị trùng."] });
            }

            foreach (var topping in toppings)
            {
                if (!optionMap.TryGetValue(topping.OptionId, out var option) ||
                    option.MenuItemId != menuItem.Id || option.GroupType != MenuOptionGroupType.Topping)
                {
                    throw new ValidationException(new Dictionary<string, string[]> { ["items.toppingSelections"] = ["Topping không hợp lệ."] });
                }

                drafts.Add(new OrderItemModifierDraft(OrderModifierType.Topping, option.Id, option.Name, option.PriceDelta, topping.Quantity));
            }

            var sugar = NormalizeLevel(requested.SugarLevel, itemGroups, allGroupOptions, MenuOptionGroupType.Sugar, "items.sugarLevel", "Mức đường không hợp lệ.");
            var ice = NormalizeLevel(requested.IceLevel, itemGroups, allGroupOptions, MenuOptionGroupType.Ice, "items.iceLevel", "Mức đá không hợp lệ.");

            result.Add(OrderItem.Create(
                menuItem.Id,
                menuItem.Name,
                menuItem.BasePrice,
                requested.Quantity,
                sugar,
                ice,
                requested.Note,
                drafts));
        }

        return result;
    }

    private static string? NormalizeLevel(
        string? value,
        List<GroupRow> itemGroups,
        List<GroupOptionRow> allGroupOptions,
        MenuOptionGroupType groupType,
        string field,
        string message)
    {
        var group = itemGroups.FirstOrDefault(g => g.GroupType == groupType);
        if (string.IsNullOrWhiteSpace(value))
        {
            if (group is not null && group.IsRequired)
            {
                throw new ValidationException(new Dictionary<string, string[]> { [field] = [message] });
            }

            return null;
        }

        var trimmed = value.Trim();
        if (group is null)
        {
            return trimmed;
        }

        var allowed = allGroupOptions
            .Where(x => x.GroupId == group.Id)
            .Select(x => x.Name)
            .ToList();

        if (allowed.Count > 0 && !allowed.Any(x => string.Equals(x, trimmed, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ValidationException(new Dictionary<string, string[]> { [field] = [message] });
        }

        return allowed.FirstOrDefault(x => string.Equals(x, trimmed, StringComparison.OrdinalIgnoreCase)) ?? trimmed;
    }

    private async Task<string> NextOrderNumberAsync(DateTimeOffset nowUtc, CancellationToken cancellationToken)
    {
        var local = nowUtc.ToOffset(TimeSpan.FromHours(7));
        var dateKey = local.ToString("yyyyMMdd");
        var counter = await dbContext.OrderNumberCounters.FirstOrDefaultAsync(x => x.DateKey == dateKey, cancellationToken);
        if (counter is null)
        {
            counter = new OrderNumberCounter(dateKey, 0);
            dbContext.OrderNumberCounters.Add(counter);
        }

        counter.Next();
        return $"ORD-{dateKey}-{counter.LastValue:0000}";
    }

    private static PlaceOrderResponse ToResponse(Order order) =>
        new(order.Id, order.OrderNumber, order.Status.ToString(), order.SubtotalAmount, order.RowVersion);

    private static bool IsIdempotencyConflict(DbUpdateException exception) =>
        exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
}
