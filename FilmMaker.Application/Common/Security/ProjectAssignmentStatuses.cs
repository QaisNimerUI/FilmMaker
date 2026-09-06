namespace FilmMaker.Application.Common.Security;

public static class ProjectAssignmentStatuses
{
    public const string Pending = "Pending";
    public const string Accepted = "Accepted";
    public const string Rejected = "Rejected";
    public const string Cancelled = "Cancelled";
    public const string Ended = "Ended";

    public static readonly string[] All = [Pending, Accepted, Rejected, Cancelled, Ended];

    /// <summary>An assignment is "live" while it is awaiting a response or currently in effect.</summary>
    public static readonly string[] Live = [Pending, Accepted];

    public static bool IsKnown(string? status)
    {
        return status is not null && Array.Exists(All, value => string.Equals(value, status, StringComparison.Ordinal));
    }
}
