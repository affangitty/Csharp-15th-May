namespace ConsoleApp.Models;

public class Book
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Isbn { get; set; }
    public Guid CategoryId { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public BookCategory Category { get; set; } = null!;
    public ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
}
