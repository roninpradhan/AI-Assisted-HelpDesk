namespace HelpDesk.Shared;

public record StaffTicketDto(
    int Id,
    string Title,
    string Description,
    TicketStatus Status,
    DateTime CreatedAt,
    string CompanyName,
    string CreatedByEmail);
