namespace Api.Dtos;

public record BookDto(
    Guid BookId,
    string Title,
    string Description,
    int ReleaseDate,
    IReadOnlyList<AuthorDto> Authors);
