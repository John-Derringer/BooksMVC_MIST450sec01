using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BooksMVC_MIST450sec01.Migrations
{
    /// <inheritdoc />
    public partial class RemoveMyProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MyProperty",
                table: "Books");

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Book___Id", "Author", "DatePublished", "Description", "Genre", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "Salman Nasir", new DateTime(2025, 10, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "This book has no description", "Programming", "C# for Beginners", 19.99m },
                    { 2, "Adam Freeman", new DateTime(2026, 1, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "This book has no description", "Programming", "C# Advanced", 29.99m },
                    { 3, "Morgan Freeman", new DateTime(2024, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "This book has no description", "Programming", "ASP.NET for Beginners", 15.99m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 3);

            migrationBuilder.AddColumn<string>(
                name: "MyProperty",
                table: "Books",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
