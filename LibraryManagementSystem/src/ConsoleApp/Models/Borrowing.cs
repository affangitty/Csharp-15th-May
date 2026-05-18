using ConsoleApp.Models.Enums;

namespace ConsoleApp.Models;

public class Borrowing
{
    public Guid Id { get; set; }
    public Guid MemberId { get; set; }
    public Guid BookCopyId { get; set; }
    public Guid BookId { get; set; }
    public DateTime CheckoutUtc { get; set; }
    public DateTime DueUtc { get; set; }
    public DateTime? ReturnedUtc { get; set; }
    public BorrowingStatus Status { get; set; } = BorrowingStatus.Active;

    public Member Member { get; set; } = null!;
    public BookCopy BookCopy { get; set; } = null!;
    public Book Book { get; set; } = null!;
    public Fine? Fine { get; set; }
}
