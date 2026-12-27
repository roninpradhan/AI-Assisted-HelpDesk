using HelpDesk.Shared;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Core;

public class TicketService
{
    private readonly HelpDeskContext _db;

    public TicketService(HelpDeskContext db) => _db = db;

    // All tickets for one company, newest first
    public async Task<List<TicketDto>> GetForCompanyAsync(int companyId)
    {
        return await _db.Tickets
            .Where(t => t.CompanyId == companyId)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TicketDto(
                t.Id, t.Title, t.Description, t.Status, t.CreatedAt, t.Company.Name))
            .ToListAsync();
    }

    // One ticket, but only if it belongs to that company
    public async Task<TicketDto?> GetOneForCompanyAsync(int ticketId, int companyId)
    {
        return await _db.Tickets
            .Where(t => t.Id == ticketId && t.CompanyId == companyId)
            .Select(t => new TicketDto(
                t.Id, t.Title, t.Description, t.Status, t.CreatedAt, t.Company.Name))
            .FirstOrDefaultAsync();
    }

    // Save a new ticket
    public async Task<int> CreateAsync(CreateTicketDto input, int companyId, string userId)
    {
        var ticket = new Ticket
        {
            Title = input.Title,
            Description = input.Description,
            CompanyId = companyId,
            CreatedById = userId
        };

        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync();
        return ticket.Id;
    }
}