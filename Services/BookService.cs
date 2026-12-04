using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Exceptions;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Services;

public class BookService(AppDbContext db) : IBookService
{
    public async Task<PagedResult<BookDto>> GetAllAsync(BookQuery q)
    {
        var query = db.Books.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(q.Search))
            query = query.Where(b => b.Title.Contains(q.Search));

        if (q.AuthorId.HasValue)
            query = query.Where(b => b.AuthorId == q.AuthorId.Value);

        var total = await query.CountAsync();

        var items = await query
            .OrderBy(b => b.Title)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(b => new BookDto(b.Id, b.Title, b.Isbn, b.Price, b.PublishedYear, b.AuthorId, b.Author.Name))
            .ToListAsync();

        return new PagedResult<BookDto>(items, q.Page, q.PageSize, total);
    }

    public async Task<BookDto> GetByIdAsync(int id) =>
        await db.Books.AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new BookDto(b.Id, b.Title, b.Isbn, b.Price, b.PublishedYear, b.AuthorId, b.Author.Name))
            .FirstOrDefaultAsync()
        ?? throw new NotFoundException($"Book {id} not found.");

    public async Task<BookDto> CreateAsync(BookRequest request)
    {
        await EnsureAuthorExists(request.AuthorId);
        await EnsureIsbnUnique(request.Isbn);

        var book = new Book
        {
            Title = request.Title.Trim(),
            Isbn = request.Isbn.Trim(),
            Price = request.Price,
            PublishedYear = request.PublishedYear,
            AuthorId = request.AuthorId
        };

        db.Books.Add(book);
        await db.SaveChangesAsync();
        return await GetByIdAsync(book.Id);
    }

    public async Task<BookDto> UpdateAsync(int id, BookRequest request)
    {
        var book = await db.Books.FindAsync(id)
            ?? throw new NotFoundException($"Book {id} not found.");

        await EnsureAuthorExists(request.AuthorId);
        await EnsureIsbnUnique(request.Isbn, excludeId: id);

        book.Title = request.Title.Trim();
        book.Isbn = request.Isbn.Trim();
        book.Price = request.Price;
        book.PublishedYear = request.PublishedYear;
        book.AuthorId = request.AuthorId;

        await db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var book = await db.Books.FindAsync(id)
            ?? throw new NotFoundException($"Book {id} not found.");

        db.Books.Remove(book);
        await db.SaveChangesAsync();
    }

    private async Task EnsureAuthorExists(int authorId)
    {
        if (!await db.Authors.AnyAsync(a => a.Id == authorId))
            throw new NotFoundException($"Author {authorId} not found.");
    }

    private async Task EnsureIsbnUnique(string isbn, int? excludeId = null)
    {
        var trimmed = isbn.Trim();
        if (await db.Books.AnyAsync(b => b.Isbn == trimmed && b.Id != excludeId))
            throw new ConflictException($"A book with ISBN {trimmed} already exists.");
    }
}
