using HelpDesk.Core;
using HelpDesk.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Web.Controllers;

[ApiController]
[Route("api/tickets")]
[Authorize(Roles = "Technician")]
public class TicketsApiController : ControllerBase
{
    private readonly TicketService _tickets;

    public TicketsApiController(TicketService tickets) => _tickets = tickets;

    // GET /api/tickets : every company's tickets
    [HttpGet]
    public async Task<ActionResult<List<StaffTicketDto>>> GetAll()
    {
        return await _tickets.GetAllAsync();
    }

    // PUT /api/tickets/5/status : change one ticket's status
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, ChangeTicketStatusDto input)
    {
        var found = await _tickets.ChangeStatusAsync(id, input.Status!.Value);
        if (!found) return NotFound();
        return NoContent();
    }
}
