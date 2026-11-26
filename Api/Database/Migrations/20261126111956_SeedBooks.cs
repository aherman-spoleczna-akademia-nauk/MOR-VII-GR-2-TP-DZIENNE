using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Api.Database.Migrations;

/// <inheritdoc />
public partial class _20261126111956_SeedBooks : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Description",
            table: "Books",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(2000)",
            oldMaxLength: 2000);

        migrationBuilder.InsertData(
            table: "Authors",
            columns: new[] { "AuthorId", "FirstName", "LastName" },
            values: new object[,]
            {
                { new Guid("0193a000-0000-7000-8000-000000000001"), "Bolesław", "Prus" },
                { new Guid("0193a000-0000-7000-8000-000000000002"), "Adam", "Mickiewicz" },
                { new Guid("0193a000-0000-7000-8000-000000000003"), "Henryk", "Sienkiewicz" },
                { new Guid("0193a000-0000-7000-8000-000000000004"), "Stanisław", "Lem" },
                { new Guid("0193a000-0000-7000-8000-000000000005"), "Terry", "Pratchett" },
                { new Guid("0193a000-0000-7000-8000-000000000006"), "Neil", "Gaiman" }
            });

        migrationBuilder.InsertData(
            table: "Books",
            columns: new[] { "BookId", "Description", "RelaseDate", "Title" },
            values: new object[,]
            {
                { new Guid("0193a000-0000-7000-8000-000000000101"), "Powieść o Stanisławie Wokulskim, kupcu zakochanym w arystokratce Izabeli Łęckiej, na tle Warszawy końca XIX wieku.", 1890, "Lalka" },
                { new Guid("0193a000-0000-7000-8000-000000000102"), "Epopeja narodowa o szlacheckim sporze Sopliców z Horeszkami, osadzona na Litwie w latach 1811-1812.", 1834, "Pan Tadeusz" },
                { new Guid("0193a000-0000-7000-8000-000000000103"), "Powieść historyczna o miłości Winicjusza i Ligii w Rzymie za panowania Nerona i prześladowań chrześcijan.", 1896, "Quo Vadis" },
                { new Guid("0193a000-0000-7000-8000-000000000104"), "Pierwsza część Trylogii, opowiadająca o powstaniu Chmielnickiego i losach Skrzetuskiego, Heleny i Bohuna.", 1884, "Ogniem i mieczem" },
                { new Guid("0193a000-0000-7000-8000-000000000105"), "Powieść science fiction o próbach kontaktu ludzi z oceanem pokrywającym planetę Solaris.", 1961, "Solaris" },
                { new Guid("0193a000-0000-7000-8000-000000000106"), "Humorystyczna opowieść o aniele i demonie, którzy próbują powstrzymać nadchodzący koniec świata.", 1990, "Dobry omen" }
            });

        migrationBuilder.InsertData(
            table: "BookAuthors",
            columns: new[] { "AuthorsAuthorId", "BooksBookId" },
            values: new object[,]
            {
                { new Guid("0193a000-0000-7000-8000-000000000001"), new Guid("0193a000-0000-7000-8000-000000000101") },
                { new Guid("0193a000-0000-7000-8000-000000000002"), new Guid("0193a000-0000-7000-8000-000000000102") },
                { new Guid("0193a000-0000-7000-8000-000000000003"), new Guid("0193a000-0000-7000-8000-000000000103") },
                { new Guid("0193a000-0000-7000-8000-000000000003"), new Guid("0193a000-0000-7000-8000-000000000104") },
                { new Guid("0193a000-0000-7000-8000-000000000004"), new Guid("0193a000-0000-7000-8000-000000000105") },
                { new Guid("0193a000-0000-7000-8000-000000000005"), new Guid("0193a000-0000-7000-8000-000000000106") },
                { new Guid("0193a000-0000-7000-8000-000000000006"), new Guid("0193a000-0000-7000-8000-000000000106") }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "BookAuthors",
            keyColumns: new[] { "AuthorsAuthorId", "BooksBookId" },
            keyValues: new object[] { new Guid("0193a000-0000-7000-8000-000000000001"), new Guid("0193a000-0000-7000-8000-000000000101") });

        migrationBuilder.DeleteData(
            table: "BookAuthors",
            keyColumns: new[] { "AuthorsAuthorId", "BooksBookId" },
            keyValues: new object[] { new Guid("0193a000-0000-7000-8000-000000000002"), new Guid("0193a000-0000-7000-8000-000000000102") });

        migrationBuilder.DeleteData(
            table: "BookAuthors",
            keyColumns: new[] { "AuthorsAuthorId", "BooksBookId" },
            keyValues: new object[] { new Guid("0193a000-0000-7000-8000-000000000003"), new Guid("0193a000-0000-7000-8000-000000000103") });

        migrationBuilder.DeleteData(
            table: "BookAuthors",
            keyColumns: new[] { "AuthorsAuthorId", "BooksBookId" },
            keyValues: new object[] { new Guid("0193a000-0000-7000-8000-000000000003"), new Guid("0193a000-0000-7000-8000-000000000104") });

        migrationBuilder.DeleteData(
            table: "BookAuthors",
            keyColumns: new[] { "AuthorsAuthorId", "BooksBookId" },
            keyValues: new object[] { new Guid("0193a000-0000-7000-8000-000000000004"), new Guid("0193a000-0000-7000-8000-000000000105") });

        migrationBuilder.DeleteData(
            table: "BookAuthors",
            keyColumns: new[] { "AuthorsAuthorId", "BooksBookId" },
            keyValues: new object[] { new Guid("0193a000-0000-7000-8000-000000000005"), new Guid("0193a000-0000-7000-8000-000000000106") });

        migrationBuilder.DeleteData(
            table: "BookAuthors",
            keyColumns: new[] { "AuthorsAuthorId", "BooksBookId" },
            keyValues: new object[] { new Guid("0193a000-0000-7000-8000-000000000006"), new Guid("0193a000-0000-7000-8000-000000000106") });

        migrationBuilder.DeleteData(
            table: "Authors",
            keyColumn: "AuthorId",
            keyValue: new Guid("0193a000-0000-7000-8000-000000000001"));

        migrationBuilder.DeleteData(
            table: "Authors",
            keyColumn: "AuthorId",
            keyValue: new Guid("0193a000-0000-7000-8000-000000000002"));

        migrationBuilder.DeleteData(
            table: "Authors",
            keyColumn: "AuthorId",
            keyValue: new Guid("0193a000-0000-7000-8000-000000000003"));

        migrationBuilder.DeleteData(
            table: "Authors",
            keyColumn: "AuthorId",
            keyValue: new Guid("0193a000-0000-7000-8000-000000000004"));

        migrationBuilder.DeleteData(
            table: "Authors",
            keyColumn: "AuthorId",
            keyValue: new Guid("0193a000-0000-7000-8000-000000000005"));

        migrationBuilder.DeleteData(
            table: "Authors",
            keyColumn: "AuthorId",
            keyValue: new Guid("0193a000-0000-7000-8000-000000000006"));

        migrationBuilder.DeleteData(
            table: "Books",
            keyColumn: "BookId",
            keyValue: new Guid("0193a000-0000-7000-8000-000000000101"));

        migrationBuilder.DeleteData(
            table: "Books",
            keyColumn: "BookId",
            keyValue: new Guid("0193a000-0000-7000-8000-000000000102"));

        migrationBuilder.DeleteData(
            table: "Books",
            keyColumn: "BookId",
            keyValue: new Guid("0193a000-0000-7000-8000-000000000103"));

        migrationBuilder.DeleteData(
            table: "Books",
            keyColumn: "BookId",
            keyValue: new Guid("0193a000-0000-7000-8000-000000000104"));

        migrationBuilder.DeleteData(
            table: "Books",
            keyColumn: "BookId",
            keyValue: new Guid("0193a000-0000-7000-8000-000000000105"));

        migrationBuilder.DeleteData(
            table: "Books",
            keyColumn: "BookId",
            keyValue: new Guid("0193a000-0000-7000-8000-000000000106"));

        migrationBuilder.AlterColumn<string>(
            name: "Description",
            table: "Books",
            type: "nvarchar(2000)",
            maxLength: 2000,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200);
    }
}
