using System.ComponentModel.DataAnnotations;

namespace LibraryApi.DTOs;

public record AuthorDto(int Id, string Name, string? Bio, int BooksCount);

public class AuthorRequest
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Bio { get; set; }
}
