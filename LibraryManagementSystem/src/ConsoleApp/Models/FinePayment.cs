namespace ConsoleApp.Models;

public class FinePayment
{
    public Guid Id { get; set; }
    public Guid FineId { get; set; }
    public Guid MemberId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAtUtc { get; set; }

    public Fine Fine { get; set; } = null!;
    public Member Member { get; set; } = null!;
}
