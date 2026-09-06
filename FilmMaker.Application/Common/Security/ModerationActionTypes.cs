namespace FilmMaker.Application.Common.Security;

/// <summary>
/// The moderation verbs an admin can apply (stored in <c>ModerationAction.ActionType</c>). Given
/// the schema, <see cref="Disable"/> / <see cref="Delete"/> both deactivate the target and
/// <see cref="Enable"/> / <see cref="Restore"/> both reactivate it - the distinct verbs are kept
/// for the audit trail. <see cref="Hide"/> is only supported for a <c>Location</c> (makes it
/// non-public without deactivating it).
/// </summary>
public static class ModerationActionTypes
{
    public const string Disable = "Disable";
    public const string Enable = "Enable";
    public const string Hide = "Hide";
    public const string Delete = "Delete";
    public const string Restore = "Restore";

    public static readonly string[] All = [Disable, Enable, Hide, Delete, Restore];

    public static bool IsKnown(string? value)
    {
        return value is not null && Array.Exists(All, item => string.Equals(item, value, StringComparison.Ordinal));
    }
}
