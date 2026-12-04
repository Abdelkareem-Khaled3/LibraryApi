using LibraryApi.DTOs;

namespace LibraryApi.Services;

public interface IAuthorService
{
    Task<List<AuthorDto>> GetAllAsync();
    Task<AuthorDto> GetByIdAsync(int id);
    Task<AuthorDto> CreateAsync(AuthorRequest request);
    Task<AuthorDto> UpdateAsync(int id, AuthorRequest request);
    Task DeleteAsync(int id);
}
