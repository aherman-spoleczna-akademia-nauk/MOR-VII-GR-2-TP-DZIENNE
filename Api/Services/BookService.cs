using Api.Database;
using Api.Database.Entities;
using Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Api.Services;

public class BookService(AppDbContext context) : IBookService
{
    public async Task<IReadOnlyList<BookDto>> GetBooksAsync(string? title, string? author, CancellationToken cancellationToken = default)
    {
        var query = context.Books.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
        {
            var t = title.Trim();
            query = query.Where(b => b.Title.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(author))
        {
            var a = author.Trim();
            query = query.Where(b => b.Authors.Any(x =>
                x.FirstName.Contains(a) ||
                x.LastName.Contains(a) ||
                (x.FirstName + " " + x.LastName).Contains(a)));
        }

        return await query
            .OrderBy(b => b.Title)
            .Select(b => new BookDto(
                b.BookId,
                b.Title,
                b.Description,
                b.RelaseDate,
                b.Authors
                    .OrderBy(x => x.LastName)
                    .Select(x => new AuthorDto(x.AuthorId, x.FirstName, x.LastName))
                    .ToList()))
            .ToListAsync(cancellationToken);
    }

    public async Task<BookDto?> GetBookByIdAsync(Guid bookId, CancellationToken cancellationToken = default)
    {
        var book = await context.Books
            .AsNoTracking()
            .Include(b => b.Authors)
            .FirstOrDefaultAsync(b => b.BookId == bookId, cancellationToken);

        return book is null ? null : ToDto(book);
    }

    public async Task<BookDto> AddBookAsync(CreateBookDto dto, CancellationToken cancellationToken = default)
    {
        var book = new Book
        {
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim() ?? string.Empty,
            RelaseDate = dto.ReleaseDate
        };

        // Usuwamy duplikaty autorów w obrębie żądania
        var requestedAuthors = dto.Authors
            .Select(a => (FirstName: a.FirstName.Trim(), LastName: a.LastName.Trim()))
            .DistinctBy(a => (a.FirstName.ToLowerInvariant(), a.LastName.ToLowerInvariant()));

        foreach (var (firstName, lastName) in requestedAuthors)
        {
            // Jeśli autor już istnieje w bazie - używamy go, w przeciwnym razie tworzymy nowego
            var existing = await context.Authors.FirstOrDefaultAsync(
                a => a.FirstName == firstName && a.LastName == lastName,
                cancellationToken);

            book.Authors.Add(existing ?? new Author { FirstName = firstName, LastName = lastName });
        }

        context.Books.Add(book);
        await context.SaveChangesAsync(cancellationToken);

        return ToDto(book);
    }

    public async Task<bool> DeleteBookAsync(Guid bookId, CancellationToken cancellationToken = default)
    {
        var deleted = await context.Books
            .Where(b => b.BookId == bookId)
            .ExecuteDeleteAsync(cancellationToken);

        return deleted > 0;
    }

    private static BookDto ToDto(Book book) => new(
        book.BookId,
        book.Title,
        book.Description,
        book.RelaseDate,
        book.Authors
            .OrderBy(a => a.LastName)
            .Select(a => new AuthorDto(a.AuthorId, a.FirstName, a.LastName))
            .ToList());
}
