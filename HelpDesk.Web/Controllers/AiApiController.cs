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
    private readonly ChatService _chat;
    private readonly ILogger<AiApiController> _logger;

    public AiApiController(TicketService tickets, AiService ai, ChatService chat, ILogger<AiApiController> logger)
    {
        _tickets = tickets;
        _ai = ai;
        _chat = chat;
        _logger = logger;
    }

    // GET /api/ai/ideas/5 : possible causes and things to check for one ticket
    [HttpGet("ideas/{id:int}")]
    public async Task<ActionResult<TicketIdeasDto>> Ideas(int id)
    {
        var ticket = await _tickets.GetOneForAiAsync(id);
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

    // POST /api/ai/chat : a question about the tickets, answered using the MCP server
    [HttpPost("chat")]
    public async Task<ActionResult<ChatAnswerDto>> Chat(ChatQuestionDto input)
    {
        try
        {
            return await _chat.AskAsync(input.Question);
        }
        catch (Exception e)
        {
            // The AI or the MCP server didn't work. The reason is shown in the terminal, not to the user
            _logger.LogError(e, "PatchBot chat failed");
            return StatusCode(503);
        }
    }
}
