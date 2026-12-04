using System.ComponentModel.DataAnnotations;
using FoodHub.Binders;
using FoodHub.Helpers;
using FoodHub.Validation;

namespace FoodHub.Tests;

// [Theory] = نفس الـ Test بأكتر من input
public class HelpersTests
{
    [Theory]
    [InlineData("Pizza Corner!", "pizza-corner")]
    [InlineData("  Koshary   El Tahrir ", "koshary-el-tahrir")]
    [InlineData("Burger Lab 2", "burger-lab-2")]
    public void Slugify_MakesUrlFriendlySlugs(string input, string expected)
    {
        Assert.Equal(expected, SlugHelper.Slugify(input));
    }

    [Fact]
    public void Slugify_ArabicOnlyName_ReturnsShortRandomSlug()
    {
        var slug = SlugHelper.Slugify("كشري التحرير");
        Assert.Equal(8, slug.Length);
    }

    [Theory]
    [InlineData("١٢٠", "120")]
    [InlineData("120 EGP", "120")]
    [InlineData("١٢٠٫٥ ج.م", "120.5")]
    [InlineData("1,500", "1500")]
    public void FlexibleDecimal_Normalize_HandlesArabicDigitsAndSuffixes(string raw, string expected)
    {
        Assert.Equal(expected, FlexibleDecimalModelBinder.Normalize(raw));
    }

    [Theory]
    [InlineData("01012345678", true)]
    [InlineData("0151 234 5678", true)]
    [InlineData("01312345678", false)]   // 013 مش شبكة مصرية
    [InlineData("0101234567", false)]    // 10 أرقام بس
    [InlineData("", true)]               // الفاضي مسؤولية [Required]
    public void EgyptianPhone_ValidatesNumbers(string phone, bool expectedValid)
    {
        var attribute = new EgyptianPhoneAttribute();
        var context = new ValidationContext(new object()) { MemberName = "Phone", DisplayName = "Phone" };

        var result = attribute.GetValidationResult(phone, context);

        Assert.Equal(expectedValid, result == ValidationResult.Success);
    }
}
