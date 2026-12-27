using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Shared;

public class CreateTicketDto
{
    [Required, StringLength(100)]
    public string Title { get; set; } = "";

    [Required, StringLength(2000)]
    public string Description { get; set; } = "";
}