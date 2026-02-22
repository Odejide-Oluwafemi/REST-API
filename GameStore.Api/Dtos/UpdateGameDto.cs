using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record UpdateGameDto(
    [Required, StringLength(100)] string Name,
    [Required, Range(10.00, 500.99)] decimal Price,
    [Range(1, 50)] int GenreId,
    DateOnly ReleaseDate
);
