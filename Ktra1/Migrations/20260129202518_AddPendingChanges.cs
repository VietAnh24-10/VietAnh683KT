using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ktra1.Migrations
{
    /// <inheritdoc />
    public partial class AddPendingChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "683_Deadlines",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "DueDate" },
                values: new object[] { new DateTime(2026, 1, 30, 3, 25, 17, 283, DateTimeKind.Local).AddTicks(571), new DateTime(2026, 2, 4, 3, 25, 17, 282, DateTimeKind.Local).AddTicks(9688) });

            migrationBuilder.UpdateData(
                table: "683_Deadlines",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "DueDate" },
                values: new object[] { new DateTime(2026, 1, 30, 3, 25, 17, 283, DateTimeKind.Local).AddTicks(1099), new DateTime(2026, 2, 1, 3, 25, 17, 283, DateTimeKind.Local).AddTicks(1093) });

            migrationBuilder.UpdateData(
                table: "683_Deadlines",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "DueDate" },
                values: new object[] { new DateTime(2026, 1, 30, 3, 25, 17, 283, DateTimeKind.Local).AddTicks(1113), new DateTime(2026, 1, 30, 23, 25, 17, 283, DateTimeKind.Local).AddTicks(1102) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "683_Deadlines",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "DueDate" },
                values: new object[] { new DateTime(2026, 1, 30, 3, 24, 44, 901, DateTimeKind.Local).AddTicks(9808), new DateTime(2026, 2, 4, 3, 24, 44, 901, DateTimeKind.Local).AddTicks(8843) });

            migrationBuilder.UpdateData(
                table: "683_Deadlines",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "DueDate" },
                values: new object[] { new DateTime(2026, 1, 30, 3, 24, 44, 902, DateTimeKind.Local).AddTicks(199), new DateTime(2026, 2, 1, 3, 24, 44, 902, DateTimeKind.Local).AddTicks(192) });

            migrationBuilder.UpdateData(
                table: "683_Deadlines",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "DueDate" },
                values: new object[] { new DateTime(2026, 1, 30, 3, 24, 44, 902, DateTimeKind.Local).AddTicks(218), new DateTime(2026, 1, 30, 23, 24, 44, 902, DateTimeKind.Local).AddTicks(202) });
        }
    }
}
