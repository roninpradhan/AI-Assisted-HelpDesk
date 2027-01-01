# Patch IT

Patch IT is an IT support company for small businesses. Businesses pay for a membership, and depending on their plan, a technician helps them over a call or visits them on site.

This project is the help desk the company would run on.

## What it is

Client companies that work with Patch IT have access to a 24/7 technician, who they can reach by opening a ticket. The technician will take the necessary steps to help them resolve any IT or software issues they may have. It is targeted towards businesses both online and in person.

Staff at a client company log in and create a ticket when something goes wrong, such as the wifi dropping out or a printer not working. They can follow its progress and see their own company's tickets, but never another company's.

Patch IT's technicians see every company's tickets on one screen, where they can update each one. An AI assistant called PatchBot suggests probable causes and helps them decide what to look at first.

**Front page**

![The front page, with Log in and Register buttons](images/front-page.png)

**Customer page**

![A customer's list of their company's tickets](images/customer-tickets.png)

**Staff screen with PatchBot**

![The staff screen, with the PatchBot chat box above every company's tickets](images/staff-screen.png)

## What it uses

| Technology | What it does here |
| --- | --- |
| C# MVC | Used for the customer pages, where they create, view and close their company's tickets |
| Blazor WebAssembly | Used for the staff screen, because technicians can filter tickets, change a status and ask the AI without the page reloading |
| C# API | Used to pass information between the staff screen and the server, and it checks the person is a technician first |
| MCP server | Used to let the AI look up tickets through two read-only tools, so it can't reach anything else or change a ticket |
| SQL Server | Used to store the users, companies and tickets. It runs in a container through OrbStack due to the current use of macOS |

## How it fits together

![Diagram of how the browser, website server, database and AI work together](images/how-it-works.png)

## How to use it

1. A customer registers with the work email their company has given to Patch IT. It is checked against a list of approved emails, and any other email is refused.
2. Registering links them to their company automatically. They then confirm their account and log in. Technician accounts can't be registered, they are set up by Patch IT.
3. A customer goes straight to their company's tickets, where they can create a ticket, check its progress or close it.
4. A technician goes straight to the staff screen, where they can see every company's tickets, change their status and ask PatchBot for help.

## Assumptions

- **Each company gives Patch IT a list of staff emails.** That is how the site knows who can register and which company they belong to.
- **People at the same company can see and close each other's tickets.** A shared problem, like the wifi being down, then doesn't get reported over and over.
- **The AI should help, not decide.** It can read tickets and make suggestions, but a technician makes every change.

## Improvements

- Those in the same company can comment on existing tickets based on their experience on a similar issue
- Improvements in PatchBot that can give technicians more accurate insight or give customers an indication on any solutions before they make a ticket
- Assigning a ticket to a technician who may be more knowledgeable on the select problem/claims on a ticket
- Memberships, where a company's subscription plan determines the level of support it receives, including services such as 24/7 on-site technician assistance

## How to run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), [Ollama](https://ollama.com/download), and Docker or [OrbStack](https://orbstack.dev) (on a Mac). Words in capitals, such as `YOUR-PASSWORD`, are for you to replace.

**1. Download the project**

```bash
git clone https://github.com/roninpradhan/Patch-IT.git
cd Patch-IT
```

**2. Start SQL Server**

Choose a password with at least 8 characters, including a capital letter, a number and a symbol.

```bash
docker run --platform linux/amd64 -e 'ACCEPT_EULA=Y' -e 'MSSQL_SA_PASSWORD=YOUR-PASSWORD' -p 1433:1433 --name helpdesk-sql -d mcr.microsoft.com/mssql/server:2022-latest
```

**3. Save the website's two secrets**

They are stored on your computer, not in the code. `SeedPassword` is the password the test users will log in with, and follows the same rules as above.

```bash
dotnet user-secrets set 'ConnectionStrings:DefaultConnection' 'Server=localhost,1433;Database=HelpDesk;User Id=sa;Password=YOUR-PASSWORD;TrustServerCertificate=True' --project HelpDesk.Web
dotnet user-secrets set 'SeedPassword' 'YOUR-TEST-PASSWORD' --project HelpDesk.Web
```

**4. Create the database**

```bash
dotnet tool install --global dotnet-ef
dotnet ef database update --project HelpDesk.Core --startup-project HelpDesk.Web
```

**5. Create the MCP server's read-only login**

Connect to `localhost` as `sa`, for example with the SQL Server extension in VS Code, and run this with a new password:

```sql
CREATE LOGIN helpdesk_mcp WITH PASSWORD = 'ANOTHER-PASSWORD';
GO
USE HelpDesk;
GO
CREATE USER helpdesk_mcp FOR LOGIN helpdesk_mcp;
GRANT SELECT ON dbo.Tickets TO helpdesk_mcp;
GRANT SELECT ON dbo.Companies TO helpdesk_mcp;
```

Then save it as the MCP server's secret:

```bash
dotnet user-secrets set 'ConnectionStrings:DefaultConnection' 'Server=localhost,1433;Database=HelpDesk;User Id=helpdesk_mcp;Password=ANOTHER-PASSWORD;TrustServerCertificate=True' --project HelpDesk.Mcp
```

**6. Download the AI**

Open Ollama, then:

```bash
ollama pull llama3.2
```

**7. Start the website**

```bash
dotnet run --project HelpDesk.Web
```

Open http://localhost:5090 and log in with your `SeedPassword`:

| Email | Who they are |
| --- | --- |
| `tess@patchit.test` | Technician |
| `anna@acme.test` | Customer at Company1 |
| `ben@birch.test` | Customer at Company2 |

To run the security tests, use `dotnet test`.
