namespace HelpDesk.Shared;

public static class TicketStatusLabels
{
    // The status as people read it: "In progress", not "InProgress"
    public static string Label(this TicketStatus status) =>
        status == TicketStatus.InProgress ? "In progress" : status.ToString();
}
