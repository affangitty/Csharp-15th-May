using ConsoleApp.Exceptions;
using ConsoleApp.Interfaces;
using ConsoleApp.Models;
using ConsoleApp.Models.Enums;

namespace ConsoleApp.Services;

public sealed class BorrowingService : IBorrowingService
{
    private readonly IBorrowingRepository _borrowings;

    public BorrowingService(IBorrowingRepository borrowings)
    {
        _borrowings = borrowings;
    }

    public Task<Borrowing> BorrowAsync(Guid memberId, Guid bookCopyId, CancellationToken ct = default) =>
        _borrowings.ExecuteInTransactionAsync(innerCt => BorrowCoreAsync(memberId, bookCopyId, innerCt), ct);

    public async Task<Borrowing> ResolveBorrowingForReturnAsync(string borrowingIdOrCopyCode, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(borrowingIdOrCopyCode))
        {
            throw new LibraryValidationException("Enter the borrowing id or copy code.");
        }

        var input = borrowingIdOrCopyCode.Trim();

        Borrowing? borrowing;
        if (Guid.TryParse(input, out var id))
        {
            borrowing = await _borrowings.GetBorrowingNoTrackAsync(id, ct);
        }
        else
        {
            borrowing = await _borrowings.GetActiveBorrowingByCopyCodeNoTrackAsync(input, ct);
        }

        if (borrowing is null)
        {
            throw new LibraryValidationException(
                Guid.TryParse(input, out _)
                    ? "Borrowing record not found."
                    : $"No active borrowing found for copy code '{input}'.");
        }

        if (borrowing.Status != BorrowingStatus.Active)
        {
            throw new LibraryValidationException("This borrowing is already returned.");
        }

        return borrowing;
    }

    public Task<Borrowing> ReturnAsync(Guid borrowingId, DateTime? returnedAtUtc = null, CancellationToken ct = default)
    {
        var returnedAt = returnedAtUtc ?? DateTime.UtcNow;
        return _borrowings.ExecuteInTransactionAsync(
            innerCt => ReturnCoreAsync(borrowingId, returnedAt, innerCt),
            ct);
    }

    private async Task<Borrowing> BorrowCoreAsync(Guid memberId, Guid bookCopyId, CancellationToken ct)
    {
        var member = await _borrowings.GetMemberNoTrackAsync(memberId, ct)
                     ?? throw new LibraryValidationException("Member not found.");

        if (!member.IsActive)
        {
            throw new LibraryValidationException("Member is inactive and cannot borrow.");
        }

        var unpaid = await _borrowings.SumUnpaidFinesForMemberAsync(memberId, ct);
        if (unpaid > BorrowingRules.MaxUnpaidFineForBorrowing)
        {
            throw new LibraryValidationException(
                $"Borrowing blocked: unpaid fines total ₹{unpaid:N2}, which exceeds ₹{BorrowingRules.MaxUnpaidFineForBorrowing:N0}.");
        }

        var (maxActive, maxDays) = BorrowingRules.GetLimits(member.MembershipType);
        var activeCount = await _borrowings.CountActiveBorrowingsAsync(memberId, ct);
        if (activeCount >= maxActive)
        {
            throw new LibraryValidationException(
                $"Borrowing limit reached for {member.MembershipType} membership ({maxActive} active loans).");
        }

        var copy = await _borrowings.GetCopyWithBookNoTrackAsync(bookCopyId, ct)
                   ?? throw new LibraryValidationException("Book copy not found.");

        if (copy.Status != BookCopyStatus.Available)
        {
            throw new LibraryValidationException("Book copy is not available for borrowing.");
        }

        if (await _borrowings.HasActiveBorrowingOnSameBookAsync(memberId, copy.BookId, ct))
        {
            throw new LibraryValidationException(
                "This member already has an active loan for this book (same title/work).");
        }

        var checkout = DateTime.UtcNow;
        var due = checkout.AddDays(maxDays);

        var borrowing = new Borrowing
        {
            Id = Guid.NewGuid(),
            MemberId = memberId,
            BookCopyId = copy.Id,
            BookId = copy.BookId,
            CheckoutUtc = checkout,
            DueUtc = due,
            ReturnedUtc = null,
            Status = BorrowingStatus.Active
        };

        _borrowings.AddBorrowing(borrowing);
        await _borrowings.SetCopyStatusAsync(copy.Id, BookCopyStatus.Borrowed, ct);
        await _borrowings.SaveChangesAsync(ct);
        return borrowing;
    }

    private async Task<Borrowing> ReturnCoreAsync(Guid borrowingId, DateTime returnedAt, CancellationToken ct)
    {
        var borrowing = await _borrowings.GetBorrowingTrackedForReturnAsync(borrowingId, ct)
                        ?? throw new LibraryValidationException("Borrowing record not found.");

        if (borrowing.Status != BorrowingStatus.Active)
        {
            throw new LibraryValidationException("This borrowing is already returned.");
        }

        borrowing.ReturnedUtc = returnedAt;
        borrowing.Status = BorrowingStatus.Returned;

        await _borrowings.SetCopyStatusAsync(borrowing.BookCopyId, BookCopyStatus.Available, ct);

        var lateDays = BorrowingRules.CalculateLateDays(returnedAt, borrowing.DueUtc);
        if (lateDays > 0)
        {
            var fineAmount = lateDays * BorrowingRules.LateFinePerDay;
            var fine = new Fine
            {
                Id = Guid.NewGuid(),
                MemberId = borrowing.MemberId,
                BorrowingId = borrowing.Id,
                Amount = fineAmount,
                AmountPaid = 0m,
                CreatedAtUtc = returnedAt
            };

            _borrowings.AddFine(fine);
        }

        await _borrowings.SaveChangesAsync(ct);
        return borrowing;
    }
}
