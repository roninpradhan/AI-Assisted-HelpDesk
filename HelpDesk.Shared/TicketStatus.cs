using System.Text.Json.Serialization;

namespace HelpDesk.Shared;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TicketStatus
{
    Open,
    InProgress,
    Closed
}