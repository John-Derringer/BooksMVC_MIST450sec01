using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BooksMVC_MIST450sec01.Migrations
{
    /// <inheritdoc />
    public partial class AddingMoreSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Book___Id", "Author", "DatePublished", "Description", "Genre", "Name", "Price" },
                values: new object[,]
                {
                    { 4, "J.R.R. Tolkien", new DateTime(1937, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "A fantasy adventure about Bilbo Baggins and his journey.", "Fantasy", "The Hobbit", 14.99m },
                    { 5, "Agatha Christie", new DateTime(1934, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A detective investigates a murder aboard a luxury train.", "Mystery", "Murder on the Orient Express", 12.99m },
                    { 6, "Jane Austen", new DateTime(1813, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "A classic story of love, relationships and social expectations.", "Romance", "Pride and Prejudice", 11.99m },
                    { 7, "Andy Weir", new DateTime(2011, 9, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "An astronaut struggles to survive alone on Mars.", "Science Fiction", "The Martian", 16.99m },
                    { 8, "Stephen King", new DateTime(1977, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "A writer encounters terrifying events at an isolated hotel.", "Horror", "The Shining", 15.99m },
                    { 9, "Jon Krakauer", new DateTime(1996, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "The true story of a young man's journey into the Alaskan wilderness.", "Adventure", "Into the Wild", 13.99m },
                    { 10, "Dan Brown", new DateTime(2003, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "A symbologist investigates a mysterious murder and a series of hidden clues.", "Thriller", "The Da Vinci Code", 14.99m },
                    { 11, "Stieg Larsson", new DateTime(2005, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A journalist and a hacker investigate a decades-old disappearance.", "Thriller", "The Girl with the Dragon Tattoo", 15.99m },
                    { 12, "Harper Lee", new DateTime(1960, 7, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "A young girl experiences issues of justice and morality in the American South.", "Fiction", "To Kill a Mockingbird", 13.99m },
                    { 13, "F. Scott Fitzgerald", new DateTime(1925, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "A story of wealth, ambition, love, and the American Dream.", "Fiction", "The Great Gatsby", 12.99m },
                    { 14, "Markus Zusak", new DateTime(2005, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A young girl discovers the power of books during World War II Germany.", "Historical Fiction", "The Book Thief", 14.99m },
                    { 15, "Anthony Doerr", new DateTime(2014, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Two lives become intertwined during World War II.", "Historical Fiction", "All the Light We Cannot See", 16.99m },
                    { 16, "Bill Bryson", new DateTime(1998, 5, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "A humorous account of hiking the Appalachian Trail.", "Travel", "A Walk in the Woods", 13.99m },
                    { 17, "Paul Theroux", new DateTime(1975, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A travel writer explores the world through a series of railway journeys.", "Travel", "The Great Railway Bazaar", 15.99m },
                    { 18, "Walter Isaacson", new DateTime(2011, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "A detailed account of the life and career of Apple co-founder Steve Jobs.", "Biography", "Steve Jobs", 18.99m },
                    { 19, "Ron Chernow", new DateTime(2004, 4, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "The life story of Alexander Hamilton and his role in American history.", "Biography", "Alexander Hamilton", 17.99m },
                    { 20, "Lorraine Hansberry", new DateTime(1959, 3, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "A family struggles with dreams, identity, and opportunity in Chicago.", "Drama", "A Raisin in the Sun", 11.99m },
                    { 21, "Arthur Miller", new DateTime(1949, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "A traveling salesman confronts his dreams and disappointments.", "Drama", "Death of a Salesman", 12.99m },
                    { 22, "Douglas Adams", new DateTime(1979, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "An ordinary man travels through space in a hilarious intergalactic adventure.", "Comedy", "The Hitchhiker's Guide to the Galaxy", 13.99m },
                    { 23, "Jerome K. Jerome", new DateTime(1889, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Three friends embark on a comic boating holiday along the River Thames.", "Comedy", "Three Men in a Boat", 10.99m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Book___Id",
                keyValue: 23);
        }
    }
}
