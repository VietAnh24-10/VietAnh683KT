using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Ktra1.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "683_Deadlines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaskName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", maxLength: 2147483647, nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Complexity = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_683_Deadlines", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "683_Members",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PanicLevel = table.Column<int>(type: "int", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_683_Members", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "683_Assignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MemberId = table.Column<int>(type: "int", nullable: false),
                    DeadlineId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AssignedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_683_Assignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_683_Assignments_683_Deadlines_DeadlineId",
                        column: x => x.DeadlineId,
                        principalTable: "683_Deadlines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_683_Assignments_683_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "683_Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "683_Deadlines",
                columns: new[] { "Id", "Complexity", "CreatedDate", "Description", "DueDate", "TaskName" },
                values: new object[,]
                {
                    { 1, 3, new DateTime(2026, 1, 30, 3, 24, 44, 901, DateTimeKind.Local).AddTicks(9808), "Sửa lỗi đăng nhập không hoạt động", new DateTime(2026, 2, 4, 3, 24, 44, 901, DateTimeKind.Local).AddTicks(8843), "Fix bug login" },
                    { 2, 4, new DateTime(2026, 1, 30, 3, 24, 44, 902, DateTimeKind.Local).AddTicks(199), "Thiết kế schema cho hệ thống mới", new DateTime(2026, 2, 1, 3, 24, 44, 902, DateTimeKind.Local).AddTicks(192), "Thiết kế Database" },
                    { 3, 5, new DateTime(2026, 1, 30, 3, 24, 44, 902, DateTimeKind.Local).AddTicks(218), "Tái cấu trúc toàn bộ API theo chuẩn REST", new DateTime(2026, 1, 30, 23, 24, 44, 902, DateTimeKind.Local).AddTicks(202), "Tái cấu trúc API" }
                });

            migrationBuilder.InsertData(
                table: "683_Members",
                columns: new[] { "Id", "Email", "FullName", "PanicLevel", "Role" },
                values: new object[,]
                {
                    { 1, "vietanh@example.com", "Đặng Việt Anh", 15, "Leader" },
                    { 2, "vana@example.com", "Nguyễn Văn A", 85, "Member" },
                    { 3, "thib@example.com", "Trần Thị B", 45, "Member" },
                    { 4, "hoangc@example.com", "Lê Hoàng C", 25, "Member" },
                    { 5, "minhd@example.com", "Phạm Minh D", 60, "Member" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_683_Assignments_DeadlineId",
                table: "683_Assignments",
                column: "DeadlineId");

            migrationBuilder.CreateIndex(
                name: "IX_683_Assignments_MemberId",
                table: "683_Assignments",
                column: "MemberId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "683_Assignments");

            migrationBuilder.DropTable(
                name: "683_Deadlines");

            migrationBuilder.DropTable(
                name: "683_Members");
        }
    }
}
