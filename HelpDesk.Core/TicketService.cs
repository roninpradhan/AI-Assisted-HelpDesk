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

    // Close a ticket, but only if it belongs to that company
    public async Task<bool> CloseForCompanyAsync(int ticketId, int companyId)
    {
        var ticket = await _db.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId && t.CompanyId == companyId);

        if (ticket is null) return false;

        ticket.Status = TicketStatus.Closed;
        await _db.SaveChangesAsync();
        return true;
    }

    // Staff only: every company's tickets, newest first
    public async Task<List<StaffTicketDto>> GetAllAsync()
    {
        return await _db.Tickets
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new StaffTicketDto(
                t.Id, t.Title, t.Description, t.Status, t.CreatedAt,
                t.Company.Name, t.CreatedBy.Email ?? ""))
            .ToListAsync();
    }

    // Staff only: change any ticket's status
    public async Task<bool> ChangeStatusAsync(int ticketId, TicketStatus status)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId);
        if (ticket is null) return false;

        ticket.Status = status;
        await _db.SaveChangesAsync();
        return true;
    }

    // For AI tools: up to 20 tickets that aren't closed, without anyone's email
    public async Task<List<TicketDto>> GetOpenForAiAsync()
    {
        return await _db.Tickets
            .Where(t => t.Status != TicketStatus.Closed)
            .OrderByDescending(t => t.CreatedAt)
            .Take(20)
            .Select(t => new TicketDto(
                t.Id, t.Title, t.Description, t.Status, t.CreatedAt, t.Company.Name))
            .ToListAsync();
    }

    // For AI tools: one ticket, without anyone's email
    public async Task<TicketDto?> GetOneForAiAsync(int ticketId)
    {
        return await _db.Tickets
            .Where(t => t.Id == ticketId)
            .Select(t => new TicketDto(
                t.Id, t.Title, t.Description, t.Status, t.CreatedAt, t.Company.Name))
            .FirstOrDefaultAsync();
    }
}
