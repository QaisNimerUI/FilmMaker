namespace FilmMaker.Application.Common.Security;

/// <summary>Lifecycle of a <c>LocationManagementAssignment</c> - a manager's request to manage a location directly for its owner.</summary>
public static class LocationManagementStatuses
{
    public const string Pending = "Pending";
    public const string Accepted = "Accepted";
    public const string Rejected = "Rejected";
    public const string Cancelled = "Cancelled";

    public static readonly string[] All = [Pending, Accepted, Rejected, Cancelled];
    public static readonly string[] Live = [Pending, Accepted];

    public static bool IsKnown(string? status)
    {
        return status is not null && Array.Exists(All, value => string.Equals(value, status, StringComparison.Ordinal));
    }
}
