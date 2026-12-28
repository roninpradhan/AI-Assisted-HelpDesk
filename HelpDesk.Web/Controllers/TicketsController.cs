using HelpDesk.Core;
using HelpDesk.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Web.Controllers;

[Authorize(Roles = "Customer")]
[AutoValidateAntiforgeryToken]
public class TicketsController : Controller
{
    private readonly TicketService _tickets;
    private readonly UserManager<ApplicationUser> _users;

    public TicketsController(TicketService tickets, UserManager<ApplicationUser> users)
    {
        _tickets = tickets;
        _users = users;
    }

    // /Tickets : the list
    public async Task<IActionResult> Index()
    {
        var user = await _users.GetUserAsync(User);
        if (user?.CompanyId is not int companyId) return Forbid();

        var tickets = await _tickets.GetForCompanyAsync(companyId);
        return View(tickets);
    }

    // /Tickets/Create : show the empty form
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateTicketDto());
    }

    // The form was submitted : check it, then save it
    [HttpPost]
    public async Task<IActionResult> Create(CreateTicketDto input)
    {
        var user = await _users.GetUserAsync(User);
        if (user?.CompanyId is not int companyId) return Forbid();
        if (!ModelState.IsValid) return View(input);

        await _tickets.CreateAsync(input, companyId, user.Id);
        return RedirectToAction(nameof(Index));
    }

    // /Tickets/Details/5 : one ticket
    public async Task<IActionResult> Details(int id)
    {
        var user = await _users.GetUserAsync(User);
        if (user?.CompanyId is not int companyId) return Forbid();

        var ticket = await _tickets.GetOneForCompanyAsync(id, companyId);
        if (ticket is null) return NotFound();
        return View(ticket);
    }

    // The Close button was clicked
    [HttpPost]
    public async Task<IActionResult> Close(int id)
    {
        var user = await _users.GetUserAsync(User);
        if (user?.CompanyId is not int companyId) return Forbid();

        var closed = await _tickets.CloseForCompanyAsync(id, companyId);
        if (!closed) return NotFound();
        return RedirectToAction(nameof(Details), new { id });
    }
}
