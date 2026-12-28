using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Shared;

public class ChangeTicketStatusDto
{
    [Required, EnumDataType(typeof(TicketStatus))]
    public TicketStatus? Status { get; set; }
}
