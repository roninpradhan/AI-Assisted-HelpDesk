using HelpDesk.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Web;

// Creates test roles, companies and users. Only runs on my own computer.
public static class SeedData
{
    public static async Task RunAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HelpDeskContext>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var password = app.Configuration["SeedPassword"]
            ?? throw new InvalidOperationException("SeedPassword is missing from user secrets.");

        // The two roles
        foreach (var role in new[] { "Customer", "Technician" })
        {
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));
        }

        // The two companies
        var acmeId = await GetCompanyIdAsync(db, "Acme");
        var birchId = await GetCompanyIdAsync(db, "Birch");

        // The approved emails each company sent us
        await ApproveEmailAsync(db, "anna@acme.test", acmeId);
        await ApproveEmailAsync(db, "john@acme.test", acmeId);
        await ApproveEmailAsync(db, "ben@birch.test", birchId);

        // The three people
        await AddUserAsync(users, "anna@acme.test", password, "Customer", acmeId);
        await AddUserAsync(users, "ben@birch.test", password, "Customer", birchId);
        await AddUserAsync(users, "tess@patchit.test", password, "Technician", null);

        // Realistic tickets for testing the AI
        await AddTicketAsync(db, "Wifi keeps dropping", "Upstairs office, it cuts out every few minutes", "anna@acme.test", acmeId);
        await AddTicketAsync(db, "No internet", "I can't load any websites since this morning", "anna@acme.test", acmeId);
        await AddTicketAsync(db, "Video calls freezing", "Everyone on the wireless is having trouble", "anna@acme.test", acmeId);
        await AddTicketAsync(db, "Paper jam", "The printer near reception says paper jam but I can't see any", "anna@acme.test", acmeId);
        await AddTicketAsync(db, "Laptop very slow", "Takes ten minutes to start and the fan is loud", "anna@acme.test", acmeId);
        await AddTicketAsync(db, "Wifi slow in meeting room", "Only in the big meeting room", "ben@birch.test", birchId);
        await AddTicketAsync(db, "Can't open a spreadsheet", "It says the file is locked by another user", "ben@birch.test", birchId);
    }

    // Finds a company, or adds it if it isn't there
    private static async Task<int> GetCompanyIdAsync(HelpDeskContext db, string name)
    {
        var company = await db.Companies.FirstOrDefaultAsync(c => c.Name == name);
        if (company is null)
        {
            company = new Company { Name = name };
            db.Companies.Add(company);
            await db.SaveChangesAsync();
        }
        return company.Id;
    }

    // Adds an email to the approved list, unless it's already there
    private static async Task ApproveEmailAsync(HelpDeskContext db, string email, int companyId)
    {
        if (await db.ApprovedEmails.AnyAsync(a => a.Email == email)) return;

        db.ApprovedEmails.Add(new ApprovedEmail { Email = email, CompanyId = companyId });
        await db.SaveChangesAsync();
    }

    // Adds a ticket, unless it's already there
    private static async Task AddTicketAsync(
        HelpDeskContext db, string title, string description, string email, int companyId)
    {
        if (await db.Tickets.AnyAsync(t => t.Title == title && t.CompanyId == companyId)) return;

        var user = await db.Users.FirstAsync(u => u.Email == email);
        db.Tickets.Add(new Ticket
        {
            Title = title,
            Description = description,
            CompanyId = companyId,
            CreatedById = user.Id
        });
        await db.SaveChangesAsync();
    }

    // Adds a user with a role and company, unless they already exist
    private static async Task AddUserAsync(
        UserManager<ApplicationUser> users, string email, string password, string role, int? companyId)
    {
        if (await users.FindByEmailAsync(email) is not null) return;

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            CompanyId = companyId
        };

        var result = await users.CreateAsync(user, password);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));

        await users.AddToRoleAsync(user, role);
    }
}
