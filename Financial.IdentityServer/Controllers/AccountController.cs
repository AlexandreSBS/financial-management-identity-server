using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Financial.IdentityServer.Data;
using System.Security.Claims;

namespace Financial.IdentityServer.Controllers;

[Route("[controller]")]
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ILogger<AccountController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
    }

    [HttpGet("Login")]
    public async Task<IActionResult> Login(string? returnUrl = null)
    {
        // Check if user is already authenticated
        if (User?.Identity?.IsAuthenticated == true)
        {
            return LocalRedirect(returnUrl ?? "~/");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost("Login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            ModelState.AddModelError(string.Empty, "Email and password are required.");
            return View();
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            _logger.LogWarning($"Login failed: User not found with email {email}");
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View();
        }

        var result = await _signInManager.PasswordSignInAsync(
            user.UserName ?? email,
            password,
            isPersistent: false,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            _logger.LogInformation($"User {email} logged in successfully.");

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return LocalRedirect("~/");
        }

        if (result.IsLockedOut)
        {
            _logger.LogWarning($"User {email} account locked out.");
            ModelState.AddModelError(string.Empty, "Account locked. Please try again later.");
        }
        else
        {
            _logger.LogWarning($"Login failed for user {email}: Invalid credentials");
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
        }

        return View();
    }

    [HttpGet("Logout")]
    public async Task<IActionResult> Logout(string? logoutId)
    {
        await _signInManager.SignOutAsync();
        _logger.LogInformation("User logged out.");

        if (!string.IsNullOrEmpty(logoutId))
        {
            return LocalRedirect($"~/connect/endsession?logoutId={logoutId}");
        }

        return LocalRedirect("~/");
    }

    [HttpPost("Logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LogoutPost(string? logoutId)
    {
        await _signInManager.SignOutAsync();
        _logger.LogInformation("User logged out.");

        if (!string.IsNullOrEmpty(logoutId))
        {
            return LocalRedirect($"~/connect/endsession?logoutId={logoutId}");
        }

        return LocalRedirect("~/");
    }
}
