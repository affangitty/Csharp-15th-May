using ConsoleApp.Models.Enums;

namespace ConsoleApp.Models;

public static class BorrowingRules
{
    public const decimal LateFinePerDay = 10m;
    public const decimal MaxUnpaidFineForBorrowing = 500m;

    public static (int maxActive, int maxDays) GetLimits(MembershipType type) =>
        type switch
        {
            MembershipType.Basic => (2, 7),
            MembershipType.Student => (3, 10),
            MembershipType.Premium => (5, 15),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };

    public static int CalculateLateDays(DateTime returnedUtc, DateTime dueUtc)
    {
        if (returnedUtc <= dueUtc)
        {
            return 0;
        }

        var calendarDays = (returnedUtc.Date - dueUtc.Date).Days;
        return calendarDays == 0 ? 1 : calendarDays;
    }
}
