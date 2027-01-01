# Decisions log

## Setup

### .NET version

- **What I chose:**  .NET version 10
- **Why:** .NET 10 allows for a good starter template and toolkit to build the site. With the starter site, the MVC template provides a registration and login feature, which will later be used for standard users and staff members to access their own screens once logged in, with the standard user getting access to a C# MVC website to manage their own tickets and a staff member having a Blazor screen to access and manage user tickets. Overall, the .NET 10 version was chosen over the newer version as it's been released for longer. Over the past year it's been used for far more real-world applications than version 11, and there is a far greater chance any vulnerabilities have already been found, reported and resolved, which is far less likely with .NET 11.

### SQL Server version

- **What I chose:** SQL Server 2022
- **What happened first:** I originally tried version 2025, which failed ("Exited 133"). I suspect this was due to my Mac's M2 chip being incompatible.
- **Why this fixed it:** Switched to version 2022 which ran with no issues
- **Why we need an SQL serve** When tickets are created from a user they need to be stored 

### Use of OrbStack

- **Why we use OrbStack** The SQL server can't run on an macOS, so OrbStack runs it in a container

### Giving the Blazor project its own address

- **The problem:** When I connected my projects, the build failed. The Web and Client (Blazor) projects both had a copy of the same styling file, Bootstrap, at the same address, so .NET couldn't tell which one to use.
- **What I changed:** I gave the Client project its own address, `/staff`, by adding one line to `HelpDesk.Client.csproj`.
- **Why it worked:** The two files no longer share an address, so .NET can tell them apart. `/staff` is also where the staff screen will be.

### EF Core

- **What I chose:** Entity Framework Core (EF Core) version 10 which came with the .NET 10 website templet
- **Why:** SQL (Structured Query Language) servers store the data in SQL while the website is written in C#, for them to comminicate with one another the EF core translated between the two languages. 

### SQLite for the tests

- **What I chose:** SQLite, added as a package to the Tests project only
- **Why:** Smaller then the actual SQL servers for temporary testing and keeping tests away from actual data

### Llama 3.2 through Ollama

- **What I chose:** Llama 3.2, a free AI model that runs on my own computer through Ollama
- **Why:** It is free, and ticket information stays on my computer instead of being sent to another company, also a basic AI for the application itll be used for 

### MCP server

- **What I chose:** An MCP server with two tools, which list the open tickets and look up one ticket
- **Why:** The AI can only use the tools it is given, so it can read tickets but can't change them


