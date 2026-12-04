using LibraryApi.DTOs;

namespace LibraryApi.Services;

public interface IBookService
{
    Task<PagedResult<BookDto>> GetAllAsync(BookQuery query);
    Task<BookDto> GetByIdAsync(int id);
    Task<BookDto> CreateAsync(BookRequest request);
    Task<BookDto> UpdateAsync(int id, BookRequest request);
    Task DeleteAsync(int id);
}
