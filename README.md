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
| C# MVC | Used for the customer pages, where they create, view and close their company's tickets.|
| Blazor WebAssembly | Used for the staff screen, because technicians can filter tickets, change a status and ask the AI without the page reloading|
| C# API | Used to pass information between the staff screen and the server, and it checks the person is a technician first|
| MCP server | used to let the AI look up tickets through two read-only tools, so it can't reach anything else or change a ticket|
| SQL Server | used to store the users, companies and tickets. It runs in a container through OrbStack due to the current use of macOS|

## How it fits together

![Diagram of how the browser, website server, database and AI work together](images/how-it-works.png)

## How to run it

<!-- Exact steps for someone with a clean computer. Name the secrets they need to set, but never write the values. -->

1. Authorised email registers for an account


## Assumptions

<!-- The three to five that matter most, from DECISIONS.md. -->

-

## What's missing

<!-- Known weaknesses, and what you would do next. -->

-
