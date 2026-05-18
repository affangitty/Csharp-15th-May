namespace ConsoleApp.Models;

public class Fine
{
    public Guid Id { get; set; }
    public Guid MemberId { get; set; }
    public Guid BorrowingId { get; set; }
    public decimal Amount { get; set; }
    public decimal AmountPaid { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public Member Member { get; set; } = null!;
    public Borrowing Borrowing { get; set; } = null!;
    public ICollection<FinePayment> Payments { get; set; } = new List<FinePayment>();
}
