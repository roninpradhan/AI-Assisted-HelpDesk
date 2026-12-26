using Microsoft.AspNetCore.Identity;

namespace HelpDesk.Core;

public class ApplicationUser : IdentityUser
{
    public int? CompanyId { get; set; }
}