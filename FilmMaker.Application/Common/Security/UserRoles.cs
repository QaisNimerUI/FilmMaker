namespace FilmMaker.Application.Common.Security;

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string LocationManager = "LocationManager";
    public const string LocationOwner = "LocationOwner";
    public const string ProductionCompany = "ProductionCompany";
    public const string ServiceProvider = "ServiceProvider";

    public static readonly string[] PublicSignupRoles =
    [
        LocationManager,
        LocationOwner,
        ProductionCompany,
        ServiceProvider
    ];

    public static bool CanSignupPublicly(string role)
    {
        return PublicSignupRoles.Contains(role, StringComparer.OrdinalIgnoreCase);
    }

    public static string? NormalizePublicSignupRole(string role)
    {
        return PublicSignupRoles.FirstOrDefault(
            allowedRole => string.Equals(allowedRole, role, StringComparison.OrdinalIgnoreCase));
    }
}
