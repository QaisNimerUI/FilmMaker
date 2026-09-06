namespace FilmMaker.Application.Common.Security;

/// <summary>The entity kinds an admin moderation action can target (stored in <c>ModerationAction.TargetEntityType</c>).</summary>
public static class ModerationTargetTypes
{
    public const string User = "User";
    public const string Location = "Location";
    public const string Service = "Service";
    public const string LocationMedia = "LocationMedia";
    public const string ServiceImage = "ServiceImage";

    public static readonly string[] All = [User, Location, Service, LocationMedia, ServiceImage];

    public static bool IsKnown(string? value)
    {
        return value is not null && Array.Exists(All, item => string.Equals(item, value, StringComparison.Ordinal));
    }
}
