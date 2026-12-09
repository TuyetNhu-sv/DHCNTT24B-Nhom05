namespace CafeHub.Infrastructure.Persistence.Seed;

/// <summary>Ten demo tables used by the QR flow until the admin table screen lands.</summary>
internal static class TableSeedData
{
    public static readonly object[] Tables = Build();

    private static object[] Build()
    {
        var tables = new List<object>();

        for (var number = 1; number <= 10; number++)
        {
            tables.Add(new
            {
                Id = Guid.Parse($"99999999-9999-9999-9999-{number:D12}"),
                Code = $"B{number:D2}",
                Name = $"Bàn {number:D2}",
                Area = number <= 6 ? "Tầng trệt" : "Tầng 1",
                IsDeleted = false,
                DeletedAtUtc = (DateTimeOffset?)null,
            });
        }

        return [.. tables];
    }
}
