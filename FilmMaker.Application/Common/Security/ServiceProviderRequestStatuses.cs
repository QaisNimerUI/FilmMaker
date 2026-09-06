namespace FilmMaker.Application.Common.Security;

/// <summary>
/// Lifecycle of a <c>ServiceProviderRequest</c> - the request the buyer (production company or
/// location manager) sends to a chosen provider for one of their service requests.
/// <see cref="Cancelled"/> covers both the buyer withdrawing the request and the system closing
/// the sibling requests once another provider has accepted.
/// </summary>
public static class ServiceProviderRequestStatuses
{
    public const string Pending = "Pending";
    public const string Accepted = "Accepted";
    public const string Rejected = "Rejected";
    public const string Cancelled = "Cancelled";

    public static readonly string[] All = [Pending, Accepted, Rejected, Cancelled];

    public static bool IsKnown(string? status)
    {
        return status is not null && Array.Exists(All, value => string.Equals(value, status, StringComparison.Ordinal));
    }
}
