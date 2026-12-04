using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Exceptions;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Services;

public class AuthorService(AppDbContext db) : IAuthorService
{
    public Task<List<AuthorDto>> GetAllAsync() =>
        db.Authors.AsNoTracking()
            .OrderBy(a => a.Name)
            .Select(a => new AuthorDto(a.Id, a.Name, a.Bio, a.Books.Count))
            .ToListAsync();

    public async Task<AuthorDto> GetByIdAsync(int id) =>
        await db.Authors.AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new AuthorDto(a.Id, a.Name, a.Bio, a.Books.Count))
            .FirstOrDefaultAsync()
        ?? throw new NotFoundException($"Author {id} not found.");

    public async Task<AuthorDto> CreateAsync(AuthorRequest request)
    {
        var author = new Author { Name = request.Name.Trim(), Bio = request.Bio };
        db.Authors.Add(author);
        await db.SaveChangesAsync();
        return new AuthorDto(author.Id, author.Name, author.Bio, 0);
    }

    public async Task<AuthorDto> UpdateAsync(int id, AuthorRequest request)
    {
        var author = await db.Authors.FindAsync(id)
            ?? throw new NotFoundException($"Author {id} not found.");

        author.Name = request.Name.Trim();
        author.Bio = request.Bio;
        await db.SaveChangesAsync();

        var count = await db.Books.CountAsync(b => b.AuthorId == id);
        return new AuthorDto(author.Id, author.Name, author.Bio, count);
    }

    public async Task DeleteAsync(int id)
    {
        var author = await db.Authors.FindAsync(id)
            ?? throw new NotFoundException($"Author {id} not found.");

        if (await db.Books.AnyAsync(b => b.AuthorId == id))
            throw new ConflictException("Cannot delete an author who still has books.");

        db.Authors.Remove(author);
        await db.SaveChangesAsync();
    }
}
