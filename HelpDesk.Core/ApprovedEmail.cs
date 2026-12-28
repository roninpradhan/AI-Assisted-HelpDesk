using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Core;

// Blueprint for the ApprovedEmails table: who is allowed to register
[Index(nameof(Email), IsUnique = true)]
public class ApprovedEmail
{
    public int Id { get; set; }
    public string Email { get; set; } = "";

    // The company this person works for
    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;
}
