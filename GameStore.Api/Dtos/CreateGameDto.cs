using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record CreateGameDto(
    [Required, StringLength(30)] string Name,
    [Required, Range(10.00, 500.99)] decimal Price,
    [Range(1, 50)] int GenreId,
    DateOnly ReleaseDate
);
