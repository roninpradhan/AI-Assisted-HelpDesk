using System.Security.Claims;
using HelpDesk.Core;
using HelpDesk.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Web.Controllers;

[Authorize]
[AutoValidateAntiforgeryToken]
public class TicketsController : Controller
{
    // For today, everyone is in company 1 (Acme). Tomorrow this comes from the user.
    private const int CompanyId = 1;

    private readonly TicketService _tickets;

    public TicketsController(TicketService tickets) => _tickets = tickets;

    // /Tickets : the list
    public async Task<IActionResult> Index()
    {
        var tickets = await _tickets.GetForCompanyAsync(CompanyId);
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
        if (!ModelState.IsValid) return View(input);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        await _tickets.CreateAsync(input, CompanyId, userId);
        return RedirectToAction(nameof(Index));
    }

    // /Tickets/Details/5 : one ticket
    public async Task<IActionResult> Details(int id)
    {
        var ticket = await _tickets.GetOneForCompanyAsync(id, CompanyId);
        if (ticket is null) return NotFound();
        return View(ticket);
    }

    // The Close button was clicked
    [HttpPost]
    public async Task<IActionResult> Close(int id)
    {
        var closed = await _tickets.CloseForCompanyAsync(id, CompanyId);
        if (!closed) return NotFound();
        return RedirectToAction(nameof(Details), new { id });
    }
}
