using System.ComponentModel.DataAnnotations;

namespace Api.Dtos;

public record CreateAuthorDto(
    [Required, MaxLength(100)] string FirstName,
    [Required, MaxLength(100)] string LastName);
