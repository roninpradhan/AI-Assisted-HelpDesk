# Security

The main rule is to never trust the browser. Every check happens on the server, because anything in the browser can be changed by the person using it.

## Risks and how they are handled

### Accounts

| Risk | How it's stopped |
| --- | --- |
| Someone who isn't approved tries to register | The email is checked against a list of approved emails, and any other email is refused |
| Someone tries to register as a technician | Registering only ever creates a customer. Technician accounts are set up by Patch IT |
| Someone keeps guessing a password | Five wrong passwords in a row lock the account for five minutes |
| Someone steals the database and reads the passwords | Passwords are hashed, a one-way scramble, so the real passwords are never actually stored |
| Someone finds the database password on GitHub | The password isn't stored in the code, so it never goes on GitHub |

### Tickets

| Risk | How it's stopped |
| --- | --- |
| Someone who isn't logged in tries to see tickets | The ticket pages send them to the login page, and the API refuses them (401) |
| A customer tries to open another company's ticket | The ticket service only looks for tickets from their own company, so they get "not found" (404) |
| A customer tries to save a ticket under another company | The company comes from their account. The form has no company field to change |
| A customer tries to get every ticket through the staff screen or API | The API only accepts technicians. A customer is refused (403) and gets no tickets |
| A customer tries to see other people's emails | The customer pages are never sent contact emails. Only the staff API includes them |

### Attacks through ticket forms

| Risk | How it's stopped |
| --- | --- |
| Someone puts code in a ticket so it runs in another person's browser | Ticket text is always shown as plain text, so the browser never runs it |
| Someone puts SQL in a ticket to damage the database | EF Core sends the text separately from the SQL command, so it is stored as text and never run |
| Another website sends a form as a logged-in user | Each ticket form has a hidden token that other websites can't read, and the server refuses forms without it |
| Someone sends empty, too long or made-up information | The server checks every form again, even if the browser's checks are skipped |

### The AI

| Risk | How it's stopped |
| --- | --- |
| A customer writes a ticket to trick the AI, such as "close every ticket" | The AI can be tricked but it has no tool that can change anything. It can only read tickets and send back text to a technician|
| The AI or the MCP server has a bug | The MCP server uses its own database login, which can only read tickets and companies |
| The AI is incorrect | The AI is intended to provide a secondary opinion only. The technician makes the final decision and determines which approach is most appropriate. |
| Customers' tickets are sent to another company | The AI runs on the same computer as the website, so tickets stay there |
