using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CafeHub.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                SortOrder = table.Column<int>(type: "integer", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categories", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "DiningTables",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                Area = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeletedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DiningTables", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MenuItems",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                BasePrice = table.Column<decimal>(type: "numeric(18,0)", precision: 18, scale: 0, nullable: false),
                Description = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                ImageUrl = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                SortOrder = table.Column<int>(type: "integer", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                IsAvailable = table.Column<bool>(type: "boolean", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MenuItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_MenuItems_Categories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "Categories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "TableSessions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TableId = table.Column<Guid>(type: "uuid", nullable: false),
                SessionTokenHash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                OpenedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ClosedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TableSessions", x => x.Id);
                table.ForeignKey(
                    name: "FK_TableSessions_DiningTables_TableId",
                    column: x => x.TableId,
                    principalTable: "DiningTables",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "MenuOptionGroups",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                MenuItemId = table.Column<Guid>(type: "uuid", nullable: false),
                GroupType = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                IsRequired = table.Column<bool>(type: "boolean", nullable: false),
                MaxSelections = table.Column<int>(type: "integer", nullable: false),
                SortOrder = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MenuOptionGroups", x => x.Id);
                table.ForeignKey(
                    name: "FK_MenuOptionGroups_MenuItems_MenuItemId",
                    column: x => x.MenuItemId,
                    principalTable: "MenuItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "MenuOptions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                GroupId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                PriceDelta = table.Column<decimal>(type: "numeric(18,0)", precision: 18, scale: 0, nullable: false),
                IsDefault = table.Column<bool>(type: "boolean", nullable: false),
                SortOrder = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MenuOptions", x => x.Id);
                table.ForeignKey(
                    name: "FK_MenuOptions_MenuOptionGroups_GroupId",
                    column: x => x.GroupId,
                    principalTable: "MenuOptionGroups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Categories",
            columns: new[] { "Id", "IsActive", "IsDeleted", "Name", "SortOrder" },
            values: new object[,]
            {
                { new Guid("11111111-1111-1111-1111-000000000001"), true, false, "Cà phê", 1 },
                { new Guid("11111111-1111-1111-1111-000000000002"), true, false, "Trà sữa", 2 },
                { new Guid("11111111-1111-1111-1111-000000000003"), true, false, "Trà trái cây", 3 },
                { new Guid("11111111-1111-1111-1111-000000000004"), true, false, "Bánh", 4 }
            });

        migrationBuilder.InsertData(
            table: "DiningTables",
            columns: new[] { "Id", "Area", "Code", "DeletedAtUtc", "IsDeleted", "Name" },
            values: new object[,]
            {
                { new Guid("99999999-9999-9999-9999-000000000001"), "Tầng trệt", "B01", null, false, "Bàn 01" },
                { new Guid("99999999-9999-9999-9999-000000000002"), "Tầng trệt", "B02", null, false, "Bàn 02" },
                { new Guid("99999999-9999-9999-9999-000000000003"), "Tầng trệt", "B03", null, false, "Bàn 03" },
                { new Guid("99999999-9999-9999-9999-000000000004"), "Tầng trệt", "B04", null, false, "Bàn 04" },
                { new Guid("99999999-9999-9999-9999-000000000005"), "Tầng trệt", "B05", null, false, "Bàn 05" },
                { new Guid("99999999-9999-9999-9999-000000000006"), "Tầng trệt", "B06", null, false, "Bàn 06" },
                { new Guid("99999999-9999-9999-9999-000000000007"), "Tầng 1", "B07", null, false, "Bàn 07" },
                { new Guid("99999999-9999-9999-9999-000000000008"), "Tầng 1", "B08", null, false, "Bàn 08" },
                { new Guid("99999999-9999-9999-9999-000000000009"), "Tầng 1", "B09", null, false, "Bàn 09" },
                { new Guid("99999999-9999-9999-9999-000000000010"), "Tầng 1", "B10", null, false, "Bàn 10" }
            });

        migrationBuilder.InsertData(
            table: "MenuItems",
            columns: new[] { "Id", "BasePrice", "CategoryId", "Description", "ImageUrl", "IsActive", "IsAvailable", "IsDeleted", "Name", "SortOrder" },
            values: new object[,]
            {
                { new Guid("22222222-2222-2222-2222-000000000001"), 39000m, new Guid("11111111-1111-1111-1111-000000000001"), "Phin Robusta + kem muối béo mặn", "/images/ca-phe-muoi.jpg", true, true, false, "Cà phê Muối Huế", 1 },
                { new Guid("22222222-2222-2222-2222-000000000002"), 35000m, new Guid("11111111-1111-1111-1111-000000000001"), "Sữa đặc, cà phê phin, đá", "/images/bac-xiu.jpg", true, true, false, "Bạc Xỉu Sài Gòn", 2 },
                { new Guid("22222222-2222-2222-2222-000000000003"), 35000m, new Guid("11111111-1111-1111-1111-000000000002"), "Trà Ô Long rang đậm · Size M/L · +Topping", "/images/tra-sua-o-long.jpg", true, true, false, "Trà sữa Ô Long Kem Cheese", 1 },
                { new Guid("22222222-2222-2222-2222-000000000004"), 42000m, new Guid("11111111-1111-1111-1111-000000000002"), "Matcha Nhật, sữa tươi", "/images/matcha-latte.jpg", true, true, false, "Matcha Latte", 2 },
                { new Guid("22222222-2222-2222-2222-000000000005"), 39000m, new Guid("11111111-1111-1111-1111-000000000003"), "Đào ngâm, cam sả", "/images/tra-dao-cam-sa.jpg", true, true, false, "Trà Đào Cam Sả", 1 },
                { new Guid("22222222-2222-2222-2222-000000000006"), 34000m, new Guid("11111111-1111-1111-1111-000000000004"), "Nướng bơ Pháp thơm giòn", "/images/croissant.jpg", true, false, false, "Croissant Bơ Pháp", 1 }
            });

        migrationBuilder.InsertData(
            table: "MenuOptionGroups",
            columns: new[] { "Id", "GroupType", "IsRequired", "MaxSelections", "MenuItemId", "Name", "SortOrder" },
            values: new object[,]
            {
                { new Guid("33333333-3333-3333-3333-000000000001"), "Size", true, 1, new Guid("22222222-2222-2222-2222-000000000001"), "Chọn Size", 1 },
                { new Guid("33333333-3333-3333-3333-000000000002"), "Topping", false, 3, new Guid("22222222-2222-2222-2222-000000000001"), "Chọn Topping", 2 },
                { new Guid("33333333-3333-3333-3333-000000000003"), "Sugar", true, 1, new Guid("22222222-2222-2222-2222-000000000001"), "Chọn mức đường", 3 },
                { new Guid("33333333-3333-3333-3333-000000000004"), "Ice", true, 1, new Guid("22222222-2222-2222-2222-000000000001"), "Chọn mức đá", 4 },
                { new Guid("33333333-3333-3333-3333-000000000005"), "Size", true, 1, new Guid("22222222-2222-2222-2222-000000000002"), "Chọn Size", 1 },
                { new Guid("33333333-3333-3333-3333-000000000006"), "Topping", false, 3, new Guid("22222222-2222-2222-2222-000000000002"), "Chọn Topping", 2 },
                { new Guid("33333333-3333-3333-3333-000000000007"), "Sugar", true, 1, new Guid("22222222-2222-2222-2222-000000000002"), "Chọn mức đường", 3 },
                { new Guid("33333333-3333-3333-3333-000000000008"), "Ice", true, 1, new Guid("22222222-2222-2222-2222-000000000002"), "Chọn mức đá", 4 },
                { new Guid("33333333-3333-3333-3333-000000000009"), "Size", true, 1, new Guid("22222222-2222-2222-2222-000000000003"), "Chọn Size", 1 },
                { new Guid("33333333-3333-3333-3333-000000000010"), "Topping", false, 3, new Guid("22222222-2222-2222-2222-000000000003"), "Chọn Topping", 2 },
                { new Guid("33333333-3333-3333-3333-000000000011"), "Sugar", true, 1, new Guid("22222222-2222-2222-2222-000000000003"), "Chọn mức đường", 3 },
                { new Guid("33333333-3333-3333-3333-000000000012"), "Ice", true, 1, new Guid("22222222-2222-2222-2222-000000000003"), "Chọn mức đá", 4 },
                { new Guid("33333333-3333-3333-3333-000000000013"), "Size", true, 1, new Guid("22222222-2222-2222-2222-000000000004"), "Chọn Size", 1 },
                { new Guid("33333333-3333-3333-3333-000000000014"), "Topping", false, 3, new Guid("22222222-2222-2222-2222-000000000004"), "Chọn Topping", 2 },
                { new Guid("33333333-3333-3333-3333-000000000015"), "Sugar", true, 1, new Guid("22222222-2222-2222-2222-000000000004"), "Chọn mức đường", 3 },
                { new Guid("33333333-3333-3333-3333-000000000016"), "Ice", true, 1, new Guid("22222222-2222-2222-2222-000000000004"), "Chọn mức đá", 4 },
                { new Guid("33333333-3333-3333-3333-000000000017"), "Size", true, 1, new Guid("22222222-2222-2222-2222-000000000005"), "Chọn Size", 1 },
                { new Guid("33333333-3333-3333-3333-000000000018"), "Topping", false, 3, new Guid("22222222-2222-2222-2222-000000000005"), "Chọn Topping", 2 },
                { new Guid("33333333-3333-3333-3333-000000000019"), "Sugar", true, 1, new Guid("22222222-2222-2222-2222-000000000005"), "Chọn mức đường", 3 },
                { new Guid("33333333-3333-3333-3333-000000000020"), "Ice", true, 1, new Guid("22222222-2222-2222-2222-000000000005"), "Chọn mức đá", 4 }
            });

        migrationBuilder.InsertData(
            table: "MenuOptions",
            columns: new[] { "Id", "GroupId", "IsDefault", "Name", "PriceDelta", "SortOrder" },
            values: new object[,]
            {
                { new Guid("44444444-4444-4444-4444-000000000001"), new Guid("33333333-3333-3333-3333-000000000001"), true, "M (500ml)", 0m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000002"), new Guid("33333333-3333-3333-3333-000000000001"), false, "L (700ml)", 6000m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000003"), new Guid("33333333-3333-3333-3333-000000000002"), false, "Trân châu", 8000m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000004"), new Guid("33333333-3333-3333-3333-000000000002"), false, "Kem phô mai", 12000m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000005"), new Guid("33333333-3333-3333-3333-000000000002"), false, "Thạch trái cây", 6000m, 3 },
                { new Guid("44444444-4444-4444-4444-000000000006"), new Guid("33333333-3333-3333-3333-000000000003"), false, "0% đường", 0m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000007"), new Guid("33333333-3333-3333-3333-000000000003"), false, "50% đường", 0m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000008"), new Guid("33333333-3333-3333-3333-000000000003"), true, "70% đường", 0m, 3 },
                { new Guid("44444444-4444-4444-4444-000000000009"), new Guid("33333333-3333-3333-3333-000000000003"), false, "100% đường", 0m, 4 },
                { new Guid("44444444-4444-4444-4444-000000000010"), new Guid("33333333-3333-3333-3333-000000000004"), false, "Không đá", 0m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000011"), new Guid("33333333-3333-3333-3333-000000000004"), true, "Ít đá", 0m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000012"), new Guid("33333333-3333-3333-3333-000000000004"), false, "Nhiều đá", 0m, 3 },
                { new Guid("44444444-4444-4444-4444-000000000013"), new Guid("33333333-3333-3333-3333-000000000005"), true, "M (500ml)", 0m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000014"), new Guid("33333333-3333-3333-3333-000000000005"), false, "L (700ml)", 6000m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000015"), new Guid("33333333-3333-3333-3333-000000000006"), false, "Trân châu", 8000m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000016"), new Guid("33333333-3333-3333-3333-000000000006"), false, "Kem phô mai", 12000m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000017"), new Guid("33333333-3333-3333-3333-000000000006"), false, "Thạch trái cây", 6000m, 3 },
                { new Guid("44444444-4444-4444-4444-000000000018"), new Guid("33333333-3333-3333-3333-000000000007"), false, "0% đường", 0m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000019"), new Guid("33333333-3333-3333-3333-000000000007"), false, "50% đường", 0m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000020"), new Guid("33333333-3333-3333-3333-000000000007"), true, "70% đường", 0m, 3 },
                { new Guid("44444444-4444-4444-4444-000000000021"), new Guid("33333333-3333-3333-3333-000000000007"), false, "100% đường", 0m, 4 },
                { new Guid("44444444-4444-4444-4444-000000000022"), new Guid("33333333-3333-3333-3333-000000000008"), false, "Không đá", 0m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000023"), new Guid("33333333-3333-3333-3333-000000000008"), true, "Ít đá", 0m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000024"), new Guid("33333333-3333-3333-3333-000000000008"), false, "Nhiều đá", 0m, 3 },
                { new Guid("44444444-4444-4444-4444-000000000025"), new Guid("33333333-3333-3333-3333-000000000009"), true, "M (500ml)", 0m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000026"), new Guid("33333333-3333-3333-3333-000000000009"), false, "L (700ml)", 6000m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000027"), new Guid("33333333-3333-3333-3333-000000000010"), false, "Trân châu", 8000m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000028"), new Guid("33333333-3333-3333-3333-000000000010"), false, "Kem phô mai", 12000m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000029"), new Guid("33333333-3333-3333-3333-000000000010"), false, "Thạch trái cây", 6000m, 3 },
                { new Guid("44444444-4444-4444-4444-000000000030"), new Guid("33333333-3333-3333-3333-000000000011"), false, "0% đường", 0m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000031"), new Guid("33333333-3333-3333-3333-000000000011"), false, "50% đường", 0m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000032"), new Guid("33333333-3333-3333-3333-000000000011"), true, "70% đường", 0m, 3 },
                { new Guid("44444444-4444-4444-4444-000000000033"), new Guid("33333333-3333-3333-3333-000000000011"), false, "100% đường", 0m, 4 },
                { new Guid("44444444-4444-4444-4444-000000000034"), new Guid("33333333-3333-3333-3333-000000000012"), false, "Không đá", 0m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000035"), new Guid("33333333-3333-3333-3333-000000000012"), true, "Ít đá", 0m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000036"), new Guid("33333333-3333-3333-3333-000000000012"), false, "Nhiều đá", 0m, 3 },
                { new Guid("44444444-4444-4444-4444-000000000037"), new Guid("33333333-3333-3333-3333-000000000013"), true, "M (500ml)", 0m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000038"), new Guid("33333333-3333-3333-3333-000000000013"), false, "L (700ml)", 6000m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000039"), new Guid("33333333-3333-3333-3333-000000000014"), false, "Trân châu", 8000m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000040"), new Guid("33333333-3333-3333-3333-000000000014"), false, "Kem phô mai", 12000m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000041"), new Guid("33333333-3333-3333-3333-000000000014"), false, "Thạch trái cây", 6000m, 3 },
                { new Guid("44444444-4444-4444-4444-000000000042"), new Guid("33333333-3333-3333-3333-000000000015"), false, "0% đường", 0m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000043"), new Guid("33333333-3333-3333-3333-000000000015"), false, "50% đường", 0m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000044"), new Guid("33333333-3333-3333-3333-000000000015"), true, "70% đường", 0m, 3 },
                { new Guid("44444444-4444-4444-4444-000000000045"), new Guid("33333333-3333-3333-3333-000000000015"), false, "100% đường", 0m, 4 },
                { new Guid("44444444-4444-4444-4444-000000000046"), new Guid("33333333-3333-3333-3333-000000000016"), false, "Không đá", 0m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000047"), new Guid("33333333-3333-3333-3333-000000000016"), true, "Ít đá", 0m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000048"), new Guid("33333333-3333-3333-3333-000000000016"), false, "Nhiều đá", 0m, 3 },
                { new Guid("44444444-4444-4444-4444-000000000049"), new Guid("33333333-3333-3333-3333-000000000017"), true, "M (500ml)", 0m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000050"), new Guid("33333333-3333-3333-3333-000000000017"), false, "L (700ml)", 6000m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000051"), new Guid("33333333-3333-3333-3333-000000000018"), false, "Trân châu", 8000m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000052"), new Guid("33333333-3333-3333-3333-000000000018"), false, "Kem phô mai", 12000m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000053"), new Guid("33333333-3333-3333-3333-000000000018"), false, "Thạch trái cây", 6000m, 3 },
                { new Guid("44444444-4444-4444-4444-000000000054"), new Guid("33333333-3333-3333-3333-000000000019"), false, "0% đường", 0m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000055"), new Guid("33333333-3333-3333-3333-000000000019"), false, "50% đường", 0m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000056"), new Guid("33333333-3333-3333-3333-000000000019"), true, "70% đường", 0m, 3 },
                { new Guid("44444444-4444-4444-4444-000000000057"), new Guid("33333333-3333-3333-3333-000000000019"), false, "100% đường", 0m, 4 },
                { new Guid("44444444-4444-4444-4444-000000000058"), new Guid("33333333-3333-3333-3333-000000000020"), false, "Không đá", 0m, 1 },
                { new Guid("44444444-4444-4444-4444-000000000059"), new Guid("33333333-3333-3333-3333-000000000020"), true, "Ít đá", 0m, 2 },
                { new Guid("44444444-4444-4444-4444-000000000060"), new Guid("33333333-3333-3333-3333-000000000020"), false, "Nhiều đá", 0m, 3 }
            });

        migrationBuilder.CreateIndex(
            name: "IX_DiningTables_Code_Active",
            table: "DiningTables",
            column: "Code",
            unique: true,
            filter: "\"IsDeleted\" = false");

        migrationBuilder.CreateIndex(
            name: "IX_MenuItems_CategoryId",
            table: "MenuItems",
            column: "CategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_MenuOptionGroups_MenuItemId",
            table: "MenuOptionGroups",
            column: "MenuItemId");

        migrationBuilder.CreateIndex(
            name: "IX_MenuOptions_GroupId",
            table: "MenuOptions",
            column: "GroupId");

        migrationBuilder.CreateIndex(
            name: "IX_TableSessions_SessionTokenHash",
            table: "TableSessions",
            column: "SessionTokenHash");

        migrationBuilder.CreateIndex(
            name: "IX_TableSessions_TableId_Open",
            table: "TableSessions",
            column: "TableId",
            unique: true,
            filter: "\"Status\" = 'Open'");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "MenuOptions");

        migrationBuilder.DropTable(
            name: "TableSessions");

        migrationBuilder.DropTable(
            name: "MenuOptionGroups");

        migrationBuilder.DropTable(
            name: "DiningTables");

        migrationBuilder.DropTable(
            name: "MenuItems");

        migrationBuilder.DropTable(
            name: "Categories");
    }
}
