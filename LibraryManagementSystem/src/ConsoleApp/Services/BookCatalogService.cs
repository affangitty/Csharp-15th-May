using ConsoleApp.Exceptions;
using ConsoleApp.Interfaces;
using ConsoleApp.Models;
using ConsoleApp.Models.Enums;

namespace ConsoleApp.Services;

public sealed class BookCatalogService : IBookCatalogService
{
    private readonly IBookCatalogRepository _catalog;

    public BookCatalogService(IBookCatalogRepository catalog)
    {
        _catalog = catalog;
    }

    public async Task<BookCategory> AddCategoryAsync(string name, string? description, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new LibraryValidationException("Category name is required.");
        }

        var category = new BookCategory
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim()
        };

        await _catalog.AddCategoryAsync(category, ct);
        return category;
    }

    public Task<IReadOnlyList<BookCategory>> GetCategoriesAsync(CancellationToken ct = default) =>
        _catalog.GetCategoriesOrderedNoTrackAsync(ct);

    public async Task<BookCategory> ResolveCategoryAsync(string categoryName, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(categoryName))
        {
            throw new LibraryValidationException("Category name is required.");
        }

        return await _catalog.GetCategoryByNameExactNoTrackAsync(categoryName, ct)
               ?? throw new LibraryValidationException($"Category '{categoryName.Trim()}' not found. Add it under Book Management → Add category.");
    }

    public async Task<Book> AddBookAsync(string title, string author, string? isbn, string categoryName, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
        {
            throw new LibraryValidationException("Title and author are required.");
        }

        var category = await ResolveCategoryAsync(categoryName, ct);

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Author = author.Trim(),
            Isbn = string.IsNullOrWhiteSpace(isbn) ? null : isbn.Trim(),
            CategoryId = category.Id,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _catalog.AddBookAsync(book, ct);
        return book;
    }

    public async Task<Book> ResolveBookAsync(string title, string? author = null, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new LibraryValidationException("Book title is required.");
        }

        var matches = await _catalog.GetByTitleExactNoTrackAsync(title, ct);
        if (!string.IsNullOrWhiteSpace(author))
        {
            var authorNorm = author.Trim().ToLowerInvariant();
            matches = matches.Where(b => b.Author.ToLower() == authorNorm).ToList();
        }

        return matches.Count switch
        {
            0 => throw new LibraryValidationException($"No book found with title '{title.Trim()}'."),
            1 => matches[0],
            _ => throw new LibraryValidationException(
                $"Multiple books titled '{title.Trim()}'. Enter the author when prompted, or search books to confirm.")
        };
    }

    public async Task<BookCopy> AddBookCopyAsync(string bookTitle, string copyCode, string? author = null, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(copyCode))
        {
            throw new LibraryValidationException("Copy code is required.");
        }

        var book = await ResolveBookAsync(bookTitle, author, ct);

        var normalized = copyCode.Trim();
        if (await _catalog.CopyCodeExistsAsync(normalized, ct))
        {
            throw new LibraryValidationException("Copy code must be unique.");
        }

        var copy = new BookCopy
        {
            Id = Guid.NewGuid(),
            BookId = book.Id,
            CopyCode = normalized,
            Status = BookCopyStatus.Available
        };

        await _catalog.AddBookCopyAsync(copy, ct);
        return copy;
    }

    public Task<IReadOnlyList<Book>> SearchBooksAsync(string? title, string? author, string? categoryName, CancellationToken ct = default) =>
        _catalog.SearchBooksNoTrackAsync(title, author, categoryName, ct);

    public Task<IReadOnlyList<(Book Book, int AvailableCopies)>> GetBooksWithAvailableCopyCountsAsync(CancellationToken ct = default) =>
        _catalog.GetBooksWithAvailableCopyCountsNoTrackAsync(ct);

    public async Task<BookCopy> ResolveCopyAsync(string copyCode, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(copyCode))
        {
            throw new LibraryValidationException("Copy code is required.");
        }

        return await _catalog.GetCopyByCodeExactNoTrackAsync(copyCode, ct)
               ?? throw new LibraryValidationException($"No copy found with code '{copyCode.Trim()}'.");
    }

    public async Task SetCopyStatusAsync(string copyCode, BookCopyStatus status, CancellationToken ct = default)
    {
        var copy = await _catalog.GetCopyByCodeTrackedAsync(copyCode, ct)
                   ?? throw new LibraryValidationException($"No copy found with code '{copyCode.Trim()}'.");

        if (await _catalog.HasActiveBorrowingOnCopyAsync(copy.Id, ct) && status is BookCopyStatus.Damaged or BookCopyStatus.Unavailable)
        {
            throw new LibraryValidationException("Cannot mark an actively borrowed copy as damaged/unavailable. Return it first.");
        }

        copy.Status = status;
        await _catalog.SaveChangesAsync(ct);
    }
}
