using ConsoleApp.Models.Enums;

namespace ConsoleApp.Models;

public class Member
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public MembershipType MembershipType { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }

    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
    public ICollection<Fine> Fines { get; set; } = new List<Fine>();
    public ICollection<FinePayment> FinePayments { get; set; } = new List<FinePayment>();
}
