using ConsoleApp.Data;
using ConsoleApp.Interfaces;
using ConsoleApp.Models;
using ConsoleApp.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp.Repositories;

public sealed class BookCatalogRepository : IBookCatalogRepository
{
    private readonly LibraryDbContext _db;

    public BookCatalogRepository(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task AddCategoryAsync(BookCategory category, CancellationToken ct = default)
    {
        _db.BookCategories.Add(category);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<BookCategory>> GetCategoriesOrderedNoTrackAsync(CancellationToken ct = default)
    {
        var list = await _db.BookCategories.OrderBy(c => c.Name).AsNoTracking().ToListAsync(ct);
        return list;
    }

    public Task<bool> CategoryExistsAsync(Guid categoryId, CancellationToken ct = default) =>
        _db.BookCategories.AnyAsync(c => c.Id == categoryId, ct);

    public Task<BookCategory?> GetCategoryByNameExactNoTrackAsync(string name, CancellationToken ct = default)
    {
        var normalized = name.Trim().ToLowerInvariant();
        return _db.BookCategories.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Name.ToLower() == normalized, ct);
    }

    public async Task AddBookAsync(Book book, CancellationToken ct = default)
    {
        _db.Books.Add(book);
        await _db.SaveChangesAsync(ct);
    }

    public Task<Book?> GetBookAsync(Guid bookId, CancellationToken ct = default) =>
        _db.Books.FirstOrDefaultAsync(b => b.Id == bookId, ct);

    public async Task<IReadOnlyList<Book>> GetByTitleExactNoTrackAsync(string title, CancellationToken ct = default)
    {
        var normalized = title.Trim().ToLowerInvariant();
        return await _db.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .Where(b => b.Title.ToLower() == normalized)
            .OrderBy(b => b.Author)
            .ToListAsync(ct);
    }

    public Task<bool> CopyCodeExistsAsync(string copyCode, CancellationToken ct = default) =>
        _db.BookCopies.AnyAsync(c => c.CopyCode == copyCode, ct);

    public Task<BookCopy?> GetCopyByCodeExactNoTrackAsync(string copyCode, CancellationToken ct = default) =>
        _db.BookCopies
            .AsNoTracking()
            .Include(c => c.Book)
            .FirstOrDefaultAsync(c => c.CopyCode.ToLower() == copyCode.Trim().ToLowerInvariant(), ct);

    public Task<BookCopy?> GetCopyByCodeTrackedAsync(string copyCode, CancellationToken ct = default) =>
        _db.BookCopies
            .Include(c => c.Book)
            .FirstOrDefaultAsync(c => c.CopyCode.ToLower() == copyCode.Trim().ToLowerInvariant(), ct);

    public async Task AddBookCopyAsync(BookCopy copy, CancellationToken ct = default)
    {
        _db.BookCopies.Add(copy);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Book>> SearchBooksNoTrackAsync(
        string? title,
        string? author,
        string? categoryName,
        CancellationToken ct = default)
    {
        var query = _db.Books
            .Include(b => b.Category)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
        {
            var t = title.Trim();
            query = query.Where(b => EF.Functions.ILike(b.Title, $"%{t}%"));
        }

        if (!string.IsNullOrWhiteSpace(author))
        {
            var a = author.Trim();
            query = query.Where(b => EF.Functions.ILike(b.Author, $"%{a}%"));
        }

        if (!string.IsNullOrWhiteSpace(categoryName))
        {
            var c = categoryName.Trim();
            query = query.Where(b => EF.Functions.ILike(b.Category.Name, $"%{c}%"));
        }

        return await query.OrderBy(b => b.Title).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<(Book Book, int AvailableCopies)>> GetBooksWithAvailableCopyCountsNoTrackAsync(
        CancellationToken ct = default)
    {
        var data = await _db.Books
            .AsNoTracking()
            .OrderBy(b => b.Title)
            .Select(b => new
            {
                Book = b,
                Available = b.Copies.Count(c => c.Status == BookCopyStatus.Available)
            })
            .ToListAsync(ct);

        return data.Select(x => (x.Book, x.Available)).ToList();
    }

    public Task<BookCopy?> GetCopyTrackedAsync(Guid copyId, CancellationToken ct = default) =>
        _db.BookCopies.FirstOrDefaultAsync(c => c.Id == copyId, ct);

    public Task<bool> HasActiveBorrowingOnCopyAsync(Guid copyId, CancellationToken ct = default) =>
        _db.Borrowings.AnyAsync(br => br.BookCopyId == copyId && br.Status == BorrowingStatus.Active, ct);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _db.SaveChangesAsync(ct);
}
