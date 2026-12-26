using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Core;

public class HelpDeskContext : IdentityDbContext<ApplicationUser>
{
    public HelpDeskContext(DbContextOptions<HelpDeskContext> options)
        : base(options)
    {
    }
}