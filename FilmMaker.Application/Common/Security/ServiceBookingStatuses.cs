namespace FilmMaker.Application.Common.Security;

/// <summary>
/// Lifecycle of a <c>ServiceBooking</c>. Created as <see cref="Confirmed"/> the moment a provider
/// accepts a service provider request; the later transitions (completion, cancellation, and any
/// contract / payment wiring) belong to the booking and payment phase.
/// </summary>
public static class ServiceBookingStatuses
{
    public const string Confirmed = "Confirmed";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";

    public static readonly string[] All = [Confirmed, Completed, Cancelled];

    public static bool IsKnown(string? status)
    {
        return status is not null && Array.Exists(All, value => string.Equals(value, status, StringComparison.Ordinal));
    }
}
