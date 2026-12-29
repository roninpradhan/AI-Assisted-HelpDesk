using HelpDesk.Core;
using HelpDesk.Shared;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Tests;

public class TicketSecurityTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly HelpDeskContext _db;
    private readonly TicketService _tickets;
    private readonly int _acme, _birch, _annasTicket, _bensTicket;

    // Runs before every test: a new empty database with one ticket per company
    public TicketSecurityTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();
        _db = new HelpDeskContext(
            new DbContextOptionsBuilder<HelpDeskContext>().UseSqlite(_connection).Options);
        _db.Database.EnsureCreated();
        _tickets = new TicketService(_db);

        var acme = new Company { Name = "Acme" };
        var birch = new Company { Name = "Birch" };
        var anna = new ApplicationUser { UserName = "anna", Email = "anna@acme.test" };
        var ben = new ApplicationUser { UserName = "ben", Email = "ben@birch.test" };
        var annasTicket = new Ticket { Title = "Anna's ticket", Company = acme, CreatedBy = anna };
        var bensTicket = new Ticket { Title = "Ben's ticket", Company = birch, CreatedBy = ben };
        _db.AddRange(annasTicket, bensTicket);
        _db.SaveChanges();

        (_acme, _birch) = (acme.Id, birch.Id);
        (_annasTicket, _bensTicket) = (annasTicket.Id, bensTicket.Id);
    }

    [Fact]
    public async Task Bens_list_only_has_Birch_tickets()
    {
        var list = await _tickets.GetForCompanyAsync(_birch);

        Assert.Equal(_bensTicket, Assert.Single(list).Id);
    }

    [Fact]
    public async Task Ben_cannot_open_Annas_ticket()
    {
        var ticket = await _tickets.GetOneForCompanyAsync(_annasTicket, _birch);

        Assert.Null(ticket);
    }

    [Fact]
    public async Task Ben_cannot_close_Annas_ticket()
    {
        var closed = await _tickets.CloseForCompanyAsync(_annasTicket, _birch);

        Assert.False(closed);
        var ticket = await _tickets.GetOneForCompanyAsync(_annasTicket, _acme);
        Assert.Equal(TicketStatus.Open, ticket!.Status);
    }

    [Fact]
    public async Task Anna_can_open_and_close_her_own_ticket()
    {
        Assert.NotNull(await _tickets.GetOneForCompanyAsync(_annasTicket, _acme));
        Assert.True(await _tickets.CloseForCompanyAsync(_annasTicket, _acme));
    }

    [Fact]
    public async Task Technicians_get_every_companys_tickets()
    {
        var list = await _tickets.GetAllAsync();

        Assert.Equal(2, list.Count);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }
}
