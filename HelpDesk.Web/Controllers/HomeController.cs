using System.Diagnostics;
using HelpDesk.Core;
using HelpDesk.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Web.Controllers;

public class HomeController : Controller
{
    private readonly SignInManager<ApplicationUser> _signIn;

    public HomeController(SignInManager<ApplicationUser> signIn) => _signIn = signIn;

    // / : logged-in people go straight to their own screen, everyone else sees the front page
    public IActionResult Index()
    {
        if (User.IsInRole("Technician")) return Redirect("/staff/");
        if (User.IsInRole("Customer")) return RedirectToAction("Index", "Tickets");
        return View();
    }

    // The Log out button, on the customer pages and the staff screen
    [HttpPost("/logout")]
    public async Task<IActionResult> Logout()
    {
        await _signIn.SignOutAsync();
        return Redirect("/");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
