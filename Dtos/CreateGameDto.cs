using System.ComponentModel.DataAnnotations;

namespace GameStore.Dtos;
public record CreatGameDto(
    [Required][StringLength(50)] string Name,
    [Required][StringLength(25)]string Genre,
    [Range(1,100)]decimal Price,
    DateOnly ReleaseDate
);