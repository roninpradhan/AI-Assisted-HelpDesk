using System.ComponentModel.DataAnnotations;
using HelpDesk.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Web.Areas.Identity.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly HelpDeskContext _db;
    private readonly UserManager<ApplicationUser> _users;

    public RegisterModel(HelpDeskContext db, UserManager<ApplicationUser> users)
    {
        _db = db;
        _users = users;
    }

    [BindProperty]
    public RegisterForm Input { get; set; } = new();

    // The Register button was clicked
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        // Is this email on the approved list?
        var email = Input.Email.Trim().ToLowerInvariant();
        var approved = await _db.ApprovedEmails.FirstOrDefaultAsync(a => a.Email == email);
        if (approved is null)
        {
            ModelState.AddModelError("", "This email isn't approved. Ask your company to contact Patch IT.");
            return Page();
        }

        // The company comes from the list, never from the form
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            CompanyId = approved.CompanyId
        };

        var result = await _users.CreateAsync(user, Input.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);
            return Page();
        }

        await _users.AddToRoleAsync(user, "Customer");
        return RedirectToPage("RegisterConfirmation", new { email });
    }
}

// What the form is allowed to send in
public class RegisterForm
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [DataType(DataType.Password), Display(Name = "Confirm password")]
    [Compare(nameof(Password), ErrorMessage = "The passwords don't match.")]
    public string ConfirmPassword { get; set; } = "";
}
