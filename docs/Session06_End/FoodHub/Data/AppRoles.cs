namespace FoodHub.Data;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Owner = "Owner";         // صاحب مطعم
    public const string Customer = "Customer";

    public static readonly string[] All = [Admin, Owner, Customer];
}

public static class AppClaims
{
    public const string FullName = "full_name";
}
