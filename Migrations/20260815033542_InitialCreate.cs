using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    AssigneeName = table.Column<string>(type: "text", nullable: false),
                    Priority = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    DueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "AssigneeName", "DueDate", "Priority", "Status", "Title" },
                values: new object[,]
                {
                    { 1, "Alice", new DateTime(2026, 8, 16, 9, 5, 42, 230, DateTimeKind.Utc).AddTicks(5509), "High", "Done", "Set up PostgreSQL" },
                    { 2, "Bob", new DateTime(2026, 8, 17, 9, 5, 42, 232, DateTimeKind.Utc).AddTicks(8691), "Medium", "In Progress", "Create UI Wireframes" },
                    { 3, "Charlie", new DateTime(2026, 8, 18, 9, 5, 42, 232, DateTimeKind.Utc).AddTicks(8723), "High", "To Do", "Write API Controllers" },
                    { 4, "Alice", new DateTime(2026, 8, 19, 9, 5, 42, 232, DateTimeKind.Utc).AddTicks(8727), "Low", "Done", "Configure Git Repo" },
                    { 5, "Bob", new DateTime(2026, 8, 20, 9, 5, 42, 232, DateTimeKind.Utc).AddTicks(8730), "Medium", "To Do", "Finalize Presentation" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tasks");
        }
    }
}
