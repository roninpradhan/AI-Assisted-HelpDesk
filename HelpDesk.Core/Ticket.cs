using HelpDesk.Shared;

namespace HelpDesk.Core;

// Blueprint for the Tickets table
public class Ticket
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Which company the ticket belongs to
    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    // Who created it
    public string CreatedById { get; set; } = "";
    public ApplicationUser CreatedBy { get; set; } = null!;
}
