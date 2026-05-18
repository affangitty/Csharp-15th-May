using ConsoleApp.Models;
using ConsoleApp.Models.Enums;

namespace ConsoleApp.Interfaces;

public interface IBookCatalogRepository
{
    Task AddCategoryAsync(BookCategory category, CancellationToken ct = default);
    Task<IReadOnlyList<BookCategory>> GetCategoriesOrderedNoTrackAsync(CancellationToken ct = default);
    Task<bool> CategoryExistsAsync(Guid categoryId, CancellationToken ct = default);
    Task<BookCategory?> GetCategoryByNameExactNoTrackAsync(string name, CancellationToken ct = default);
    Task AddBookAsync(Book book, CancellationToken ct = default);
    Task<Book?> GetBookAsync(Guid bookId, CancellationToken ct = default);
    Task<IReadOnlyList<Book>> GetByTitleExactNoTrackAsync(string title, CancellationToken ct = default);
    Task<bool> CopyCodeExistsAsync(string copyCode, CancellationToken ct = default);
    Task<BookCopy?> GetCopyByCodeExactNoTrackAsync(string copyCode, CancellationToken ct = default);
    Task<BookCopy?> GetCopyByCodeTrackedAsync(string copyCode, CancellationToken ct = default);
    Task AddBookCopyAsync(BookCopy copy, CancellationToken ct = default);
    Task<IReadOnlyList<Book>> SearchBooksNoTrackAsync(string? title, string? author, string? categoryName, CancellationToken ct = default);
    Task<IReadOnlyList<(Book Book, int AvailableCopies)>> GetBooksWithAvailableCopyCountsNoTrackAsync(CancellationToken ct = default);
    Task<BookCopy?> GetCopyTrackedAsync(Guid copyId, CancellationToken ct = default);
    Task<bool> HasActiveBorrowingOnCopyAsync(Guid copyId, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
