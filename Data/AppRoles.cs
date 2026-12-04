namespace FoodHub.Data;

// أسماء الـ Roles في مكان واحد → مفيش "admin" هنا و "Admin" هناك
public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Owner = "Owner";         // صاحب مطعم
    public const string Customer = "Customer";

    public static readonly string[] All = [Admin, Owner, Customer];
}

// أسماء الـ Claims اللي إحنا بنضيفها
public static class AppClaims
{
    public const string FullName = "full_name";
}
