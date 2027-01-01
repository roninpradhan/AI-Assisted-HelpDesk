using System.ComponentModel.DataAnnotations;
using HelpDesk.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HelpDesk.Web.Areas.Identity.Pages.Account;

public class LoginModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signIn;

    public LoginModel(SignInManager<ApplicationUser> signIn) => _signIn = signIn;

    [BindProperty]
    public LoginForm Input { get; set; } = new();

    // The page they were trying to open before they were asked to log in
    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    // The Log in button was clicked
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        // Five wrong passwords in a row locks the account for five minutes
        var result = await _signIn.PasswordSignInAsync(
            Input.Email.Trim(), Input.Password, Input.RememberMe, lockoutOnFailure: true);

        // Only go back to a page on this site, never to another website
        if (result.Succeeded) return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : "/");

        ModelState.AddModelError("", result.IsLockedOut
            ? "Too many wrong passwords. Wait five minutes, then try again."
            : "That didn't work. Check your email and password, and that you've confirmed your email.");
        return Page();
    }
}

// What the form is allowed to send in
public class LoginForm
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Display(Name = "Keep me logged in")]
    public bool RememberMe { get; set; }
}
