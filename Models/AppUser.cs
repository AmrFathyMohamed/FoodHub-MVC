using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace FoodHub.Models
{
    // S6 Identity: المستخدم بتاعنا
    // IdentityUser فيه جاهز: Id, UserName, Email, PasswordHash, PhoneNumber, LockoutEnd, AccessFailedCount ...
    // إحنا بنزوّد بس الحاجات الخاصة بـ FoodHub → بتبقى أعمدة زيادة في جدول AspNetUsers
    public class AppUser : IdentityUser
    {
        // الاسم اللي بيظهر في الـ Navbar (عن طريق Claim في AppClaimsPrincipalFactory)
        [Required,StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        // عنوان التوصيل الافتراضي — بيتعدل من صفحة Manage
        [StringLength(200)]
        public string? DefaultAddress { get; set; }

        // تاريخ إنشاء الحساب
        public DateTime CreateAt { get; set; } = DateTime.Now;
    }
}
