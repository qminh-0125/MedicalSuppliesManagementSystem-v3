using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedicalSupplies.Mvc.Migrations
{
    /// <inheritdoc />
    public partial class AddLab5Fields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Supplies",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Supplies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Supplies",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Supplies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Supplies",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Supplies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Supplies",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "DeletedAt", "Description", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 5, 20, 8, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, null });

            migrationBuilder.UpdateData(
                table: "Supplies",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "DeletedAt", "Description", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 5, 21, 9, 30, 0, 0, DateTimeKind.Unspecified), null, null, false, null });

            migrationBuilder.UpdateData(
                table: "Supplies",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "DeletedAt", "Description", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 5, 22, 10, 15, 0, 0, DateTimeKind.Unspecified), null, null, false, null });

            migrationBuilder.UpdateData(
                table: "Supplies",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "DeletedAt", "Description", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 5, 20, 14, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, null });

            migrationBuilder.UpdateData(
                table: "Supplies",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "DeletedAt", "Description", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 5, 19, 8, 45, 0, 0, DateTimeKind.Unspecified), null, null, false, null });

            migrationBuilder.UpdateData(
                table: "Supplies",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "DeletedAt", "Description", "IsDeleted", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 5, 22, 16, 20, 0, 0, DateTimeKind.Unspecified), null, null, false, null });

            migrationBuilder.CreateIndex(
                name: "IX_Supplies_Sku",
                table: "Supplies",
                column: "Sku",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Supplies_Sku",
                table: "Supplies");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Supplies");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Supplies");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Supplies");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Supplies");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Supplies");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Supplies");
        }
    }
}
