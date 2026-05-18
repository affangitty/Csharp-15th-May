using ConsoleApp.Models.Enums;

namespace ConsoleApp.Models;

public class BookCopy
{
    public Guid Id { get; set; }
    public Guid BookId { get; set; }
    public string CopyCode { get; set; } = string.Empty;
    public BookCopyStatus Status { get; set; } = BookCopyStatus.Available;

    public Book Book { get; set; } = null!;
    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
}
