using System.Security.Claims;
using FoodHub.Data;
using FoodHub.Models;
using FoodHub.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FoodHub.Controllers;

// Session 6: Membership — Register / Login / Logout / Change password
// الفرق عن FinShark: هنا مفيش JWT — Identity بيعمل Cookie مشفّرة والمتصفح بيبعتها لوحده
public class AccountController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly ILogger<AccountController> _logger;

    public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager,
                             ILogger<AccountController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Register(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel vm, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
            return View(vm);

        var user = new AppUser { UserName = vm.Email, Email = vm.Email, FullName = vm.FullName.Trim() };
        var result = await _userManager.CreateAsync(user, vm.Password);   // بيعمل Hash للباسورد (PBKDF2) — زي اللي عملناه في C#

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(vm);
        }

        await _userManager.AddToRoleAsync(user, AppRoles.Customer);                       // Role
        await _userManager.AddClaimAsync(user, new Claim(AppClaims.FullName, user.FullName)); // Claim

        await _signInManager.SignInAsync(user, isPersistent: false);
        _logger.LogInformation("New customer registered: {Email}", vm.Email);

        return LocalRedirectSafe(returnUrl);
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
            return View(vm);

        // UserName = Email (عملناه كده في Register)
        var result = await _signInManager.PasswordSignInAsync(vm.Email, vm.Password, vm.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
            return LocalRedirectSafe(returnUrl);

        if (result.IsLockedOut)
        {
            _logger.LogWarning("Account locked out: {Email}", vm.Email);
            ModelState.AddModelError(string.Empty, "Too many failed attempts. Try again in 5 minutes.");
        }
        else
        {
            // نفس الرسالة للإيميل الغلط والباسورد الغلط → المهاجم ميعرفش أي إيميل موجود
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
        }

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    [HttpGet]
    [Authorize]
    public IActionResult ChangePassword() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var user = await _userManager.GetUserAsync(User);
        if (user is null)
            return Challenge();

        var result = await _userManager.ChangePasswordAsync(user, vm.CurrentPassword, vm.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(vm);
        }

        await _signInManager.RefreshSignInAsync(user);   // Cookie جديدة بالـ SecurityStamp الجديد
        TempData["Success"] = "Your password was changed.";
        return RedirectToAction("Index", "Home");
    }

    // Open Redirect protection: returnUrl لازم يكون جوه موقعنا
    // ?returnUrl=https://evil.com → يرجع للـ Home بدل ما يودّي المستخدم لموقع مزيّف
    private IActionResult LocalRedirectSafe(string? returnUrl) =>
        Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl!) : RedirectToAction("Index", "Home");
}
