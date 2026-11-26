using Api.Dtos;

namespace Api.Services;

public interface IBookService
{
    Task<IReadOnlyList<BookDto>> GetBooksAsync(string? title, string? author, CancellationToken cancellationToken = default);
    Task<BookDto?> GetBookByIdAsync(Guid bookId, CancellationToken cancellationToken = default);
    Task<BookDto> AddBookAsync(CreateBookDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteBookAsync(Guid bookId, CancellationToken cancellationToken = default);
}
