using Api.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Database;

/// <summary>
/// Dane początkowe (seed) dodawane do bazy przy jej tworzeniu (przez migrację).
/// Identyfikatory muszą być stałe, aby EF Core nie generował zmian przy każdej migracji.
/// </summary>
public static class DbSeed
{
    private static readonly Guid PrusId = Guid.Parse("0193a000-0000-7000-8000-000000000001");
    private static readonly Guid MickiewiczId = Guid.Parse("0193a000-0000-7000-8000-000000000002");
    private static readonly Guid SienkiewiczId = Guid.Parse("0193a000-0000-7000-8000-000000000003");
    private static readonly Guid LemId = Guid.Parse("0193a000-0000-7000-8000-000000000004");
    private static readonly Guid PratchettId = Guid.Parse("0193a000-0000-7000-8000-000000000005");
    private static readonly Guid GaimanId = Guid.Parse("0193a000-0000-7000-8000-000000000006");

    private static readonly Guid LalkaId = Guid.Parse("0193a000-0000-7000-8000-000000000101");
    private static readonly Guid PanTadeuszId = Guid.Parse("0193a000-0000-7000-8000-000000000102");
    private static readonly Guid QuoVadisId = Guid.Parse("0193a000-0000-7000-8000-000000000103");
    private static readonly Guid OgniemIMieczemId = Guid.Parse("0193a000-0000-7000-8000-000000000104");
    private static readonly Guid SolarisId = Guid.Parse("0193a000-0000-7000-8000-000000000105");
    private static readonly Guid DobryOmenId = Guid.Parse("0193a000-0000-7000-8000-000000000106");

    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>().HasData(
            new Author { AuthorId = PrusId, FirstName = "Bolesław", LastName = "Prus" },
            new Author { AuthorId = MickiewiczId, FirstName = "Adam", LastName = "Mickiewicz" },
            new Author { AuthorId = SienkiewiczId, FirstName = "Henryk", LastName = "Sienkiewicz" },
            new Author { AuthorId = LemId, FirstName = "Stanisław", LastName = "Lem" },
            new Author { AuthorId = PratchettId, FirstName = "Terry", LastName = "Pratchett" },
            new Author { AuthorId = GaimanId, FirstName = "Neil", LastName = "Gaiman" });

        modelBuilder.Entity<Book>().HasData(
            new Book
            {
                BookId = LalkaId,
                Title = "Lalka",
                Description = "Powieść o Stanisławie Wokulskim, kupcu zakochanym w arystokratce Izabeli Łęckiej, na tle Warszawy końca XIX wieku.",
                RelaseDate = 1890
            },
            new Book
            {
                BookId = PanTadeuszId,
                Title = "Pan Tadeusz",
                Description = "Epopeja narodowa o szlacheckim sporze Sopliców z Horeszkami, osadzona na Litwie w latach 1811-1812.",
                RelaseDate = 1834
            },
            new Book
            {
                BookId = QuoVadisId,
                Title = "Quo Vadis",
                Description = "Powieść historyczna o miłości Winicjusza i Ligii w Rzymie za panowania Nerona i prześladowań chrześcijan.",
                RelaseDate = 1896
            },
            new Book
            {
                BookId = OgniemIMieczemId,
                Title = "Ogniem i mieczem",
                Description = "Pierwsza część Trylogii, opowiadająca o powstaniu Chmielnickiego i losach Skrzetuskiego, Heleny i Bohuna.",
                RelaseDate = 1884
            },
            new Book
            {
                BookId = SolarisId,
                Title = "Solaris",
                Description = "Powieść science fiction o próbach kontaktu ludzi z oceanem pokrywającym planetę Solaris.",
                RelaseDate = 1961
            },
            new Book
            {
                BookId = DobryOmenId,
                Title = "Dobry omen",
                Description = "Humorystyczna opowieść o aniele i demonie, którzy próbują powstrzymać nadchodzący koniec świata.",
                RelaseDate = 1990
            });

        // Tabela łącząca BookAuthors (relacja wiele-do-wielu)
        modelBuilder.Entity<Book>()
            .HasMany(b => b.Authors)
            .WithMany(a => a.Books)
            .UsingEntity(j => j.HasData(
                new { BooksBookId = LalkaId, AuthorsAuthorId = PrusId },
                new { BooksBookId = PanTadeuszId, AuthorsAuthorId = MickiewiczId },
                new { BooksBookId = QuoVadisId, AuthorsAuthorId = SienkiewiczId },
                new { BooksBookId = OgniemIMieczemId, AuthorsAuthorId = SienkiewiczId },
                new { BooksBookId = SolarisId, AuthorsAuthorId = LemId },
                new { BooksBookId = DobryOmenId, AuthorsAuthorId = PratchettId },
                new { BooksBookId = DobryOmenId, AuthorsAuthorId = GaimanId }));
    }
}
