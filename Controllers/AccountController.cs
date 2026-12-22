using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductRentingSystem.Models;
using ProductRentingSystem.Services;
using ProductRentingSystem.ViewModels;
using System.Security.Claims;

namespace ProductRentingSystem.Controllers;

public class AccountController : Controller
{
    private readonly IUserService _userService;

    public AccountController(IUserService userService) => _userService = userService;

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _userService.GetByEmailAsync(model.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
        {
            ModelState.AddModelError("", "Invalid email or password.");
            return View(model);
        }

        if (!user.IsActive)
        {
            ModelState.AddModelError("", "Your account is deactivated. Contact admin.");
            return View(model);
        }

        await SignInUserAsync(user);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var existing = await _userService.GetByEmailAsync(model.Email);
        if (existing != null)
        {
            ModelState.AddModelError("", "Email already registered.");
            return View(model);
        }

        var user = new ApplicationUser
        {
            FullName = model.FullName,
            Email = model.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
            PhoneNumber = model.PhoneNumber,
            Role = model.Role,
            IsActive = true,
            IsApproved = model.Role == "Customer" // Owners need admin approval
        };

        await _userService.CreateAsync(user);

        TempData["Success"] = model.Role == "Owner"
            ? "Registered! Please wait for admin approval before adding products."
            : "Registration successful! Please login.";

        return RedirectToAction("Login");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied() => View();

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var user = await _userService.GetByIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return View(user);
    }

    // -----------------------------------------------------------
    // FORGOT PASSWORD / RESET PASSWORD
    // -----------------------------------------------------------

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ForgotPassword() => View();

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _userService.GetByEmailAsync(model.Email);

        // Never reveal whether the email exists (security best practice).
        if (user != null && user.IsActive)
        {
            var token = await _userService.CreatePasswordResetTokenAsync(model.Email);
            if (token != null)
            {
                var callbackUrl = Url.Action(
                    "ResetPassword",
                    "Account",
                    new { email = user.Email, token = token.Token },
                    Request.Scheme)!;

                // In production: send via SMTP / SendGrid.
                // For the demo, print to the console so the developer can copy the link.
                Console.WriteLine("====================================================");
                Console.WriteLine($"[PASSWORD RESET] Email  : {user.Email}");
                Console.WriteLine($"[PASSWORD RESET] Link   : {callbackUrl}");
                Console.WriteLine($"[PASSWORD RESET] Expires: {token.ExpiresAt:u}");
                Console.WriteLine("====================================================");
            }
        }

        TempData["Success"] =
            "If an account exists for that email, a password-reset link has been sent. " +
            "The link expires in 1 hour.";

        return RedirectToAction(nameof(ForgotPassword));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ResetPassword(string? email, string? token)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
        {
            ModelState.AddModelError("", "Invalid password reset link.");
            return View(new ResetPasswordViewModel
            {
                Email = email ?? string.Empty,
                Token = token ?? string.Empty
            });
        }

        return View(new ResetPasswordViewModel { Email = email, Token = token });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var ok = await _userService.ResetPasswordAsync(model.Email, model.Token, model.Password);
        if (!ok)
        {
            ModelState.AddModelError("", "The reset link is invalid, expired, or already used.");
            return View(model);
        }

        TempData["Success"] = "Password reset successfully. You can now sign in with your new password.";
        return RedirectToAction(nameof(Login));
    }

    // -----------------------------------------------------------

    private async Task SignInUserAsync(ApplicationUser user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = true });
    }
}