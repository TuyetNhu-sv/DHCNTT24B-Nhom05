using CafeHub.Domain.Common;

namespace CafeHub.Domain.Tables;

/// <summary>
/// A physical table in the café. The <see cref="Code"/> is printed on the QR sticker and is the
/// only identifier a guest sends when scanning; it can be rotated when a sticker is damaged.
/// </summary>
public sealed class DiningTable : AggregateRoot
{
    private DiningTable()
    {
        Code = null!;
        Name = null!;
    }

    public DiningTable(string code, string name, string? area = null)
    {
        Code = NormalizeCode(code);
        Name = RequireName(name);
        Area = NormalizeOptional(area);
    }

    public string Code { get; private set; }

    public string Name { get; private set; }

    public string? Area { get; private set; }

    public bool IsDeleted { get; private set; }

    public DateTimeOffset? DeletedAtUtc { get; private set; }

    /// <summary>
    /// Normalizes a QR table code so lookups are case-insensitive without relying on a
    /// case-insensitive database collation.
    /// </summary>
    public static string NormalizeCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Table code is required.");
        }

        return code.Trim().ToUpperInvariant();
    }

    public void Rename(string name, string? area)
    {
        Name = RequireName(name);
        Area = NormalizeOptional(area);
    }

    public void Archive(DateTimeOffset archivedAtUtc)
    {
        if (IsDeleted)
        {
            return;
        }

        IsDeleted = true;
        DeletedAtUtc = archivedAtUtc.ToUniversalTime();
    }

    private static string RequireName(string name) =>
        string.IsNullOrWhiteSpace(name)
            ? throw new DomainException("Table name is required.")
            : name.Trim();

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
