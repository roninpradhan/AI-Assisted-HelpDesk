using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Core;

public class HelpDeskContext : IdentityDbContext<ApplicationUser>
{
    public HelpDeskContext(DbContextOptions<HelpDeskContext> options)
        : base(options)
    {
    }

    // The tables
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<ApprovedEmail> ApprovedEmails => Set<ApprovedEmail>();

    // How the tables link
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // A user's CompanyId must be a real company
        builder.Entity<ApplicationUser>()
            .HasOne<Company>()
            .WithMany()
            .HasForeignKey(u => u.CompanyId);

        // A user who has tickets can't be deleted by accident
        builder.Entity<Ticket>()
            .HasOne(t => t.CreatedBy)
            .WithMany()
            .HasForeignKey(t => t.CreatedById)
            .OnDelete(DeleteBehavior.NoAction);
    }
}