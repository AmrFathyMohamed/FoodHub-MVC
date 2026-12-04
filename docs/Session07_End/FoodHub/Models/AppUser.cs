using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace FoodHub.Models;

// IdentityUser فيه Email, PasswordHash, PhoneNumber, LockoutEnd ... إحنا بنزوّد اللي محتاجينه
public class AppUser : IdentityUser
{
    [StringLength(80)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(200)]
    public string? DefaultAddress { get; set; }
}
