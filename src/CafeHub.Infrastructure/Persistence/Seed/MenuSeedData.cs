using CafeHub.Domain.Menu;

namespace CafeHub.Infrastructure.Persistence.Seed;

/// <summary>
/// Temporary catalog seed for the tracer bullet. US-09 will replace it with admin CRUD.
/// Ids are fixed so migrations stay deterministic and repeatable.
/// </summary>
internal static class MenuSeedData
{
    public static readonly object[] Categories =
    [
        new { Id = CategoryId(1), Name = "Cà phê", SortOrder = 1, IsActive = true, IsDeleted = false },
        new { Id = CategoryId(2), Name = "Trà sữa", SortOrder = 2, IsActive = true, IsDeleted = false },
        new { Id = CategoryId(3), Name = "Trà trái cây", SortOrder = 3, IsActive = true, IsDeleted = false },
        new { Id = CategoryId(4), Name = "Bánh", SortOrder = 4, IsActive = true, IsDeleted = false },
    ];

    public static readonly object[] Items =
    [
        new
        {
            Id = ItemId(1),
            CategoryId = CategoryId(1),
            Name = "Cà phê Muối Huế",
            Description = "Phin Robusta + kem muối béo mặn",
            BasePrice = 39_000m,
            ImageUrl = "/images/ca-phe-muoi.jpg",
            SortOrder = 1,
            IsActive = true,
            IsAvailable = true,
            IsDeleted = false,
        },
        new
        {
            Id = ItemId(2),
            CategoryId = CategoryId(1),
            Name = "Bạc Xỉu Sài Gòn",
            Description = "Sữa đặc, cà phê phin, đá",
            BasePrice = 35_000m,
            ImageUrl = "/images/bac-xiu.jpg",
            SortOrder = 2,
            IsActive = true,
            IsAvailable = true,
            IsDeleted = false,
        },
        new
        {
            Id = ItemId(3),
            CategoryId = CategoryId(2),
            Name = "Trà sữa Ô Long Kem Cheese",
            Description = "Trà Ô Long rang đậm · Size M/L · +Topping",
            BasePrice = 35_000m,
            ImageUrl = "/images/tra-sua-o-long.jpg",
            SortOrder = 1,
            IsActive = true,
            IsAvailable = true,
            IsDeleted = false,
        },
        new
        {
            Id = ItemId(4),
            CategoryId = CategoryId(2),
            Name = "Matcha Latte",
            Description = "Matcha Nhật, sữa tươi",
            BasePrice = 42_000m,
            ImageUrl = "/images/matcha-latte.jpg",
            SortOrder = 2,
            IsActive = true,
            IsAvailable = true,
            IsDeleted = false,
        },
        new
        {
            Id = ItemId(5),
            CategoryId = CategoryId(3),
            Name = "Trà Đào Cam Sả",
            Description = "Đào ngâm, cam sả",
            BasePrice = 39_000m,
            ImageUrl = "/images/tra-dao-cam-sa.jpg",
            SortOrder = 1,
            IsActive = true,
            IsAvailable = true,
            IsDeleted = false,
        },
        new
        {
            Id = ItemId(6),
            CategoryId = CategoryId(4),
            Name = "Croissant Bơ Pháp",
            Description = "Nướng bơ Pháp thơm giòn",
            BasePrice = 34_000m,
            ImageUrl = "/images/croissant.jpg",
            SortOrder = 1,
            IsActive = true,
            IsAvailable = false,
            IsDeleted = false,
        },
    ];

    public static readonly object[] Groups;
    public static readonly object[] Options;

    static MenuSeedData()
    {
        var groups = new List<object>();
        var options = new List<object>();
        var groupNumber = 0;
        var optionNumber = 0;

        foreach (var itemId in new[] { ItemId(1), ItemId(2), ItemId(3), ItemId(4), ItemId(5) })
        {
            var sizeGroupId = NextGroupId(ref groupNumber);
            groups.Add(Group(sizeGroupId, itemId, MenuOptionGroupType.Size, "Chọn Size", true, 1, 1));
            AddOption(options, ref optionNumber, sizeGroupId, "M (500ml)", 0, true, 1);
            AddOption(options, ref optionNumber, sizeGroupId, "L (700ml)", 6_000m, false, 2);

            var toppingGroupId = NextGroupId(ref groupNumber);
            groups.Add(Group(toppingGroupId, itemId, MenuOptionGroupType.Topping, "Chọn Topping", false, 3, 2));
            AddOption(options, ref optionNumber, toppingGroupId, "Trân châu", 8_000m, false, 1);
            AddOption(options, ref optionNumber, toppingGroupId, "Kem phô mai", 12_000m, false, 2);
            AddOption(options, ref optionNumber, toppingGroupId, "Thạch trái cây", 6_000m, false, 3);

            var sugarGroupId = NextGroupId(ref groupNumber);
            groups.Add(Group(sugarGroupId, itemId, MenuOptionGroupType.Sugar, "Chọn mức đường", true, 1, 3));
            AddOption(options, ref optionNumber, sugarGroupId, "0% đường", 0, false, 1);
            AddOption(options, ref optionNumber, sugarGroupId, "50% đường", 0, false, 2);
            AddOption(options, ref optionNumber, sugarGroupId, "70% đường", 0, true, 3);
            AddOption(options, ref optionNumber, sugarGroupId, "100% đường", 0, false, 4);

            var iceGroupId = NextGroupId(ref groupNumber);
            groups.Add(Group(iceGroupId, itemId, MenuOptionGroupType.Ice, "Chọn mức đá", true, 1, 4));
            AddOption(options, ref optionNumber, iceGroupId, "Không đá", 0, false, 1);
            AddOption(options, ref optionNumber, iceGroupId, "Ít đá", 0, true, 2);
            AddOption(options, ref optionNumber, iceGroupId, "Nhiều đá", 0, false, 3);
        }

        Groups = [.. groups];
        Options = [.. options];
    }

    private static Guid CategoryId(int number) =>
        Guid.Parse($"11111111-1111-1111-1111-{number:D12}");

    private static Guid ItemId(int number) =>
        Guid.Parse($"22222222-2222-2222-2222-{number:D12}");

    private static Guid NextGroupId(ref int number)
    {
        number++;
        return Guid.Parse($"33333333-3333-3333-3333-{number:D12}");
    }

    private static void AddOption(
        List<object> options,
        ref int number,
        Guid groupId,
        string name,
        decimal priceDelta,
        bool isDefault,
        int sortOrder)
    {
        number++;
        options.Add(new
        {
            Id = Guid.Parse($"44444444-4444-4444-4444-{number:D12}"),
            GroupId = groupId,
            Name = name,
            PriceDelta = priceDelta,
            IsDefault = isDefault,
            SortOrder = sortOrder,
        });
    }

    private static object Group(
        Guid id,
        Guid menuItemId,
        MenuOptionGroupType groupType,
        string name,
        bool isRequired,
        int maxSelections,
        int sortOrder) =>
        new
        {
            Id = id,
            MenuItemId = menuItemId,
            GroupType = groupType,
            Name = name,
            IsRequired = isRequired,
            MaxSelections = maxSelections,
            SortOrder = sortOrder,
        };
}
