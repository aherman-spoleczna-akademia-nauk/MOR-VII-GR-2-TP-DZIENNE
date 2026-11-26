using System.ComponentModel.DataAnnotations;

namespace Api.Dtos;

public record CreateBookDto(
    [Required, MaxLength(200)] string Title,
    [MaxLength(200)] string? Description,
    int ReleaseDate,
    [Required, MinLength(1)] List<CreateAuthorDto> Authors);
