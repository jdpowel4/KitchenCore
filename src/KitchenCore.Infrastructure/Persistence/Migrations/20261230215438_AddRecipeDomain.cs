using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KitchenCore.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRecipeDomain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE "Units"
                SET "Category" =
                    CASE "Category"
                        WHEN 1 THEN 'Weight'
                        WHEN 2 THEN 'Volume'
                        WHEN 3 THEN 'Count'
                        ELSE "Category"
                    END;
            """);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Units",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                collation: "NOCASE",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Category",
                table: "Units",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<string>(
                name: "Abbreviation",
                table: "Units",
                type: "TEXT",
                maxLength: 15,
                nullable: false,
                collation: "NOCASE",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 15);

            migrationBuilder.CreateTable(
                name: "Business",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    LegalName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    DbaName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 254, nullable: false),
                    Website = table.Column<string>(type: "TEXT", maxLength: 2048, nullable: true),
                    Address = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Address2 = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    City = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    State = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ZipCode = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Country = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    LogoPath = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    SalesTaxRate = table.Column<decimal>(type: "TEXT", precision: 9, scale: 6, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Business", x => x.Id);
                    table.CheckConstraint("CK_Business_SalesTaxRate", "\"SalesTaxRate\" IS NULL OR (\"SalesTaxRate\" >= 0 AND \"SalesTaxRate\" <= 1)");
                });

            migrationBuilder.CreateTable(
                name: "RecipeCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false, collation: "NOCASE"),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RecipeTags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, collation: "NOCASE"),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeTags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Recipes",
                columns: table => new
                {
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 2500, nullable: true),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: true),
                    YieldQuantity = table.Column<decimal>(type: "TEXT", precision: 18, scale: 6, nullable: false),
                    YieldUnitId = table.Column<int>(type: "INTEGER", nullable: false),
                    ServingQuantity = table.Column<decimal>(type: "TEXT", precision: 18, scale: 6, nullable: false),
                    ServingUnitId = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsLocked = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recipes", x => x.ItemId);
                    table.ForeignKey(
                        name: "FK_Recipes_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Recipes_RecipeCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "RecipeCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Recipes_Units_ServingUnitId",
                        column: x => x.ServingUnitId,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Recipes_Units_YieldUnitId",
                        column: x => x.YieldUnitId,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InventoryEvents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EventType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    PurchaseId = table.Column<int>(type: "INTEGER", nullable: true),
                    RecipeId = table.Column<int>(type: "INTEGER", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryEvents_Purchases_PurchaseId",
                        column: x => x.PurchaseId,
                        principalTable: "Purchases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryEvents_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RecipeComponents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RecipeId = table.Column<int>(type: "INTEGER", nullable: false),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<decimal>(type: "TEXT", precision: 18, scale: 6, nullable: false),
                    UnitId = table.Column<int>(type: "INTEGER", nullable: false),
                    PreInstructions = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    PostInstructions = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeComponents", x => x.Id);
                    table.CheckConstraint("CK_RecipeComponents_Quantity", "\"Quantity\" >= 0");
                    table.CheckConstraint("CK_RecipeComponents_SortOrder", "\"SortOrder\" IS NULL OR \"SortOrder\" >= 0");
                    table.ForeignKey(
                        name: "FK_RecipeComponents_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecipeComponents_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RecipeComponents_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RecipeTagAssignments",
                columns: table => new
                {
                    RecipeId = table.Column<int>(type: "INTEGER", nullable: false),
                    RecipeTagId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeTagAssignments", x => new { x.RecipeId, x.RecipeTagId });
                    table.ForeignKey(
                        name: "FK_RecipeTagAssignments_RecipeTags_RecipeTagId",
                        column: x => x.RecipeTagId,
                        principalTable: "RecipeTags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RecipeTagAssignments_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InventoryLots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EventId = table.Column<int>(type: "INTEGER", nullable: false),
                    InventoryItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    PurchaseItemId = table.Column<int>(type: "INTEGER", nullable: true),
                    InventoryLocationId = table.Column<int>(type: "INTEGER", nullable: true),
                    OriginalBaseQuantity = table.Column<decimal>(type: "TEXT", precision: 18, scale: 6, nullable: false),
                    RemainingBaseQuantity = table.Column<decimal>(type: "TEXT", precision: 18, scale: 6, nullable: false),
                    BaseUnitCost = table.Column<decimal>(type: "TEXT", precision: 25, scale: 20, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryLots", x => x.Id);
                    table.CheckConstraint("CK_InventoryLots_BaseUnitCost", "\"BaseUnitCost\" > 0");
                    table.CheckConstraint("CK_InventoryLots_OriginalBaseQuantity", "\"OriginalBaseQuantity\" > 0");
                    table.CheckConstraint("CK_InventoryLots_RemainingBaseQuantity", "\"RemainingBaseQuantity\" >= 0 AND \"RemainingBaseQuantity\" <= \"OriginalBaseQuantity\"");
                    table.ForeignKey(
                        name: "FK_InventoryLots_InventoryEvents_EventId",
                        column: x => x.EventId,
                        principalTable: "InventoryEvents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryLots_InventoryItems_InventoryItemId",
                        column: x => x.InventoryItemId,
                        principalTable: "InventoryItems",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryLots_InventoryLocations_InventoryLocationId",
                        column: x => x.InventoryLocationId,
                        principalTable: "InventoryLocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryLots_PurchaseItems_PurchaseItemId",
                        column: x => x.PurchaseItemId,
                        principalTable: "PurchaseItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InventoryTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EventId = table.Column<int>(type: "INTEGER", nullable: false),
                    LotId = table.Column<int>(type: "INTEGER", nullable: false),
                    TransactionType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    QuantityChanged = table.Column<decimal>(type: "TEXT", precision: 18, scale: 6, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryTransactions", x => x.Id);
                    table.CheckConstraint("CK_InventoryTransactions_QuantityChanged", "\"QuantityChanged\" != 0");
                    table.ForeignKey(
                        name: "FK_InventoryTransactions_InventoryEvents_EventId",
                        column: x => x.EventId,
                        principalTable: "InventoryEvents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryTransactions_InventoryLots_LotId",
                        column: x => x.LotId,
                        principalTable: "InventoryLots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Units_Abbreviation",
                table: "Units",
                column: "Abbreviation",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Units_Name",
                table: "Units",
                column: "Name",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Units_Category",
                table: "Units",
                sql: "\"Category\" IN ('Weight', 'Volume', 'Count')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Units_Factor",
                table: "Units",
                sql: "\"Factor\" IS NULL OR \"Factor\" > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Purchases_FuelCharge",
                table: "Purchases",
                sql: "\"FuelCharge\" IS NULL OR \"FuelCharge\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Purchases_InvoiceTotal",
                table: "Purchases",
                sql: "\"InvoiceTotal\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Purchases_SalesTax",
                table: "Purchases",
                sql: "\"SalesTax\" IS NULL OR \"SalesTax\" >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryEvents_PurchaseId",
                table: "InventoryEvents",
                column: "PurchaseId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryEvents_RecipeId",
                table: "InventoryEvents",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryLots_EventId",
                table: "InventoryLots",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryLots_InventoryItemId",
                table: "InventoryLots",
                column: "InventoryItemId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryLots_InventoryLocationId",
                table: "InventoryLots",
                column: "InventoryLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryLots_PurchaseItemId",
                table: "InventoryLots",
                column: "PurchaseItemId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_EventId",
                table: "InventoryTransactions",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_LotId",
                table: "InventoryTransactions",
                column: "LotId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeCategories_Name",
                table: "RecipeCategories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecipeComponents_ItemId",
                table: "RecipeComponents",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeComponents_RecipeId",
                table: "RecipeComponents",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeComponents_UnitId",
                table: "RecipeComponents",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_CategoryId",
                table: "Recipes",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_ServingUnitId",
                table: "Recipes",
                column: "ServingUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_YieldUnitId",
                table: "Recipes",
                column: "YieldUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeTagAssignments_RecipeTagId",
                table: "RecipeTagAssignments",
                column: "RecipeTagId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeTags_Name",
                table: "RecipeTags",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Business");

            migrationBuilder.DropTable(
                name: "InventoryTransactions");

            migrationBuilder.DropTable(
                name: "RecipeComponents");

            migrationBuilder.DropTable(
                name: "RecipeTagAssignments");

            migrationBuilder.DropTable(
                name: "InventoryLots");

            migrationBuilder.DropTable(
                name: "RecipeTags");

            migrationBuilder.DropTable(
                name: "InventoryEvents");

            migrationBuilder.DropTable(
                name: "Recipes");

            migrationBuilder.DropTable(
                name: "RecipeCategories");

            migrationBuilder.DropIndex(
                name: "IX_Units_Abbreviation",
                table: "Units");

            migrationBuilder.DropIndex(
                name: "IX_Units_Name",
                table: "Units");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Units_Category",
                table: "Units");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Units_Factor",
                table: "Units");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Purchases_FuelCharge",
                table: "Purchases");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Purchases_InvoiceTotal",
                table: "Purchases");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Purchases_SalesTax",
                table: "Purchases");

            migrationBuilder.Sql("""
                UPDATE "Units"
                SET "Category" =
                    CASE "Category"
                        WHEN 'Weight' THEN 1
                        WHEN 'Volume' THEN 2
                        WHEN 'Count' THEN 3
                        ELSE "Category"
                    END;
            """);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Units",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 50,
                oldCollation: "NOCASE");

            migrationBuilder.AlterColumn<int>(
                name: "Category",
                table: "Units",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Abbreviation",
                table: "Units",
                type: "TEXT",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 15,
                oldCollation: "NOCASE");
        }
    }
}
