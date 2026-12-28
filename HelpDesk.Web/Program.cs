using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using HelpDesk.Core;
using HelpDesk.Web;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<HelpDeskContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<HelpDeskContext>();
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<TicketService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
    await SeedData.RunAsync(app);
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();






git add .
git commit -m "Add roles, approved emails and separate tickets by company" -m "- Customers can only view and manage their own company's tickets [Authorisation]
- Structure changed so now individual companies have their own ticketing pages technicians can look through rather then independent user tickets,
this allows members the same company to possibly help one another of things that may have been misunderstood
- Only approved emails can register, and their company is set from the approved list giving them access to the companies ticketing pages
- Technicians and customers have separate roles
- Customers from different companies cant see other companies tickets
- Test accounts are only created on my own computer, with the password kept out of the code to make sure its working"
git push