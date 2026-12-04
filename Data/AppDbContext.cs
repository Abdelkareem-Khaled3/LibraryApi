using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(e =>
        {
            e.Property(a => a.Name).IsRequired().HasMaxLength(100);
            e.Property(a => a.Bio).HasMaxLength(1000);
        });

        modelBuilder.Entity<Book>(e =>
        {
            e.Property(b => b.Title).IsRequired().HasMaxLength(200);
            e.Property(b => b.Isbn).IsRequired().HasMaxLength(20);
            e.Property(b => b.Price).HasPrecision(18, 2);
            e.HasIndex(b => b.Isbn).IsUnique();

            e.HasOne(b => b.Author)
             .WithMany(a => a.Books)
             .HasForeignKey(b => b.AuthorId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Seed data
        modelBuilder.Entity<Author>().HasData(
            new Author { Id = 1, Name = "Naguib Mahfouz", Bio = "Egyptian writer, Nobel Prize in Literature 1988." },
            new Author { Id = 2, Name = "Taha Hussein", Bio = "Egyptian writer and intellectual." });

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Palace Walk", Isbn = "9780385264662", Price = 250m, PublishedYear = 1956, AuthorId = 1 },
            new Book { Id = 2, Title = "The Harafish", Isbn = "9780385420259", Price = 180m, PublishedYear = 1977, AuthorId = 1 },
            new Book { Id = 3, Title = "The Days", Isbn = "9789774247002", Price = 150m, PublishedYear = 1929, AuthorId = 2 });
    }
}
