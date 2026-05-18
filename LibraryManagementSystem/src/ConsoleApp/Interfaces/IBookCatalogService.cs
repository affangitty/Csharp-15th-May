using ConsoleApp.Models;
using ConsoleApp.Models.Enums;

namespace ConsoleApp.Interfaces;

public interface IBookCatalogService
{
    Task<BookCategory> AddCategoryAsync(string name, string? description, CancellationToken ct = default);
    Task<IReadOnlyList<BookCategory>> GetCategoriesAsync(CancellationToken ct = default);
    Task<Book> AddBookAsync(string title, string author, string? isbn, string categoryName, CancellationToken ct = default);
    Task<BookCategory> ResolveCategoryAsync(string categoryName, CancellationToken ct = default);
    Task<Book> ResolveBookAsync(string title, string? author = null, CancellationToken ct = default);
    Task<BookCopy> AddBookCopyAsync(string bookTitle, string copyCode, string? author = null, CancellationToken ct = default);
    Task<IReadOnlyList<Book>> SearchBooksAsync(string? title, string? author, string? categoryName, CancellationToken ct = default);
    Task<IReadOnlyList<(Book Book, int AvailableCopies)>> GetBooksWithAvailableCopyCountsAsync(CancellationToken ct = default);
    Task<BookCopy> ResolveCopyAsync(string copyCode, CancellationToken ct = default);
    Task SetCopyStatusAsync(string copyCode, BookCopyStatus status, CancellationToken ct = default);
}
