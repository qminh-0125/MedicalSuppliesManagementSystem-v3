using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MedicalSupplies.Mvc.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Issues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipientName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Issues", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SupplyCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplyCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Supplies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sku = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Supplier = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    MinStock = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Supplies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Supplies_SupplyCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "SupplyCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IssueItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IssueId = table.Column<int>(type: "int", nullable: false),
                    SupplyId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IssueItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IssueItems_Issues_IssueId",
                        column: x => x.IssueId,
                        principalTable: "Issues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IssueItems_Supplies_SupplyId",
                        column: x => x.SupplyId,
                        principalTable: "Supplies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Issues",
                columns: new[] { "Id", "IssueDate", "RecipientName", "TotalValue" },
                values: new object[] { 1, new DateTime(2026, 6, 15, 8, 30, 0, 0, DateTimeKind.Unspecified), "Khoa Cấp cứu", 125000m });

            migrationBuilder.InsertData(
                table: "SupplyCategories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Dụng cụ bảo hộ (PPE)" },
                    { 2, "Thiết bị y tế" },
                    { 3, "Vật tư tiêu hao" }
                });

            migrationBuilder.InsertData(
                table: "Supplies",
                columns: new[] { "Id", "CategoryId", "LastUpdatedAt", "MinStock", "Name", "Quantity", "Sku", "Supplier", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 5, 20, 8, 0, 0, 0, DateTimeKind.Unspecified), 50, "Khẩu trang N95", 150, "PPE-MSK-001", "3M Medical", 25000m },
                    { 2, 2, new DateTime(2026, 5, 21, 9, 30, 0, 0, DateTimeKind.Unspecified), 5, "Máy đo huyết áp", 4, "EQP-BPM-002", "Omron Healthcare", 1200000m },
                    { 3, 3, new DateTime(2026, 5, 22, 10, 15, 0, 0, DateTimeKind.Unspecified), 20, "Cồn y tế 70 độ", 0, "CVS-ALC-003", "Pharmacity", 15000m },
                    { 4, 1, new DateTime(2026, 5, 20, 14, 0, 0, 0, DateTimeKind.Unspecified), 10, "Găng tay cao su", 30, "PPE-GLV-004", "VGlove", 85000m },
                    { 5, 3, new DateTime(2026, 5, 19, 8, 45, 0, 0, DateTimeKind.Unspecified), 100, "Bơm kim tiêm 5ml", 500, "CVS-SYR-005", "Vinahook", 2000m },
                    { 6, 3, new DateTime(2026, 5, 22, 16, 20, 0, 0, DateTimeKind.Unspecified), 50, "Băng gạc y tế", 15, "CVS-BDG-006", "BaoThach", 5000m }
                });

            migrationBuilder.InsertData(
                table: "IssueItems",
                columns: new[] { "Id", "IssueId", "Quantity", "SupplyId", "UnitPrice" },
                values: new object[] { 1, 1, 5, 1, 25000m });

            migrationBuilder.CreateIndex(
                name: "IX_IssueItems_IssueId",
                table: "IssueItems",
                column: "IssueId");

            migrationBuilder.CreateIndex(
                name: "IX_IssueItems_SupplyId",
                table: "IssueItems",
                column: "SupplyId");

            migrationBuilder.CreateIndex(
                name: "IX_Supplies_CategoryId",
                table: "Supplies",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IssueItems");

            migrationBuilder.DropTable(
                name: "Issues");

            migrationBuilder.DropTable(
                name: "Supplies");

            migrationBuilder.DropTable(
                name: "SupplyCategories");
        }
    }
}
