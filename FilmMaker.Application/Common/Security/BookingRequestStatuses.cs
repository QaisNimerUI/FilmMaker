namespace FilmMaker.Application.Common.Security;

public static class BookingRequestStatuses
{
    public const string Pending = "Pending";
    public const string Accepted = "Accepted";
    public const string Rejected = "Rejected";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";

    public static readonly string[] All = [Pending, Accepted, Rejected, Completed, Cancelled];

    public static bool IsKnown(string? status)
    {
        return status is not null && Array.Exists(All, value => string.Equals(value, status, StringComparison.Ordinal));
    }
}
