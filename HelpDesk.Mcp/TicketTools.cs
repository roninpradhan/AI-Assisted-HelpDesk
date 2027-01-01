using System.ComponentModel;
using System.Text.Json;
using HelpDesk.Core;
using HelpDesk.Shared;
using ModelContextProtocol.Server;

namespace HelpDesk.Mcp;

// The only two things an AI app can do with the tickets. Both only read.
[McpServerToolType]
public static class TicketTools
{
    [McpServerTool(Name = "list_open_tickets", ReadOnly = true)]
    [Description("Lists up to 20 support tickets that aren't closed, newest first, with the company and status. Does not change anything.")]
    public static async Task<List<TicketDto>> ListOpenTickets(TicketService tickets)
    {
        return await tickets.GetOpenForAiAsync();
    }

    [McpServerTool(Name = "get_ticket", ReadOnly = true)]
    [Description("Gets one support ticket by its ID number. Does not change anything.")]
    public static async Task<string> GetTicket(
        TicketService tickets,
        [Description("The ticket's ID number")] int ticketId)
    {
        var ticket = await tickets.GetOneForAiAsync(ticketId);
        return ticket is null
            ? "There is no ticket with that ID."
            : JsonSerializer.Serialize(ticket);
    }
}
