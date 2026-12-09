using CafeHub.Domain.Common;

namespace CafeHub.Domain.Orders;

public enum OrderStatus
{
    Pending = 0,
    Preparing = 1,
    Served = 2,
    Paid = 3,
    Cancelled = 4,
}
