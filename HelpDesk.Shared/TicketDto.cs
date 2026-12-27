namespace HelpDesk.Shared;

public record TicketDto(
    int Id,
    string Title,
    string Description,
    TicketStatus Status,
    DateTime CreatedAt,
    string CompanyName);