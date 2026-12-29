using System.Text.Json;
using HelpDesk.Core;
using HelpDesk.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Web.Controllers;

[ApiController]
[Route("api/ai")]
[Authorize(Roles = "Technician")]
public class AiApiController : ControllerBase
{
    private readonly TicketService _tickets;
    private readonly AiService _ai;

    public AiApiController(TicketService tickets, AiService ai)
    {
        _tickets = tickets;
        _ai = ai;
    }

    // GET /api/ai/ideas/5 : possible causes and things to check for one ticket
    [HttpGet("ideas/{id:int}")]
    public async Task<ActionResult<TicketIdeasDto>> Ideas(int id)
    {
        var all = await _tickets.GetAllAsync();
        var ticket = all.FirstOrDefault(t => t.Id == id);
        if (ticket is null) return NotFound();

        try
        {
            return await _ai.GetIdeasAsync(ticket);
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or JsonException)
        {
            // The AI is off, too slow, or gave a broken answer
            return StatusCode(503);
        }
    }
}
