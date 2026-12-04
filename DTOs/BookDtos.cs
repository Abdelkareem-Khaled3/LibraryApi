using System.ComponentModel.DataAnnotations;

namespace LibraryApi.DTOs;

public record BookDto(
    int Id,
    string Title,
    string Isbn,
    decimal Price,
    int PublishedYear,
    int AuthorId,
    string AuthorName);

public class BookRequest
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(20, MinimumLength = 10)]
    public string Isbn { get; set; } = string.Empty;

    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    [Range(1000, 2100)]
    public int PublishedYear { get; set; }

    [Range(1, int.MaxValue)]
    public int AuthorId { get; set; }
}

public class BookQuery
{
    public string? Search { get; set; }
    public int? AuthorId { get; set; }

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
