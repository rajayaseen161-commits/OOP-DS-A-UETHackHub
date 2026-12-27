# UETHackHub
A web platform for running university hackathons: team formation, project submission, judging and leaderboards.

**Built with:** C#, ASP.NET Core MVC (.NET 10), Entity Framework Core, SQL Server, ASP.NET Identity, MailKit

## How to run
1. Install Visual Studio 2026 (ASP.NET workload) and SQL Server LocalDB.
2. Clone the repo and open `UETHackHub/UETHackHub.slnx`.
3. Right-click the project, choose **Manage User Secrets** and add:
   ```json
   { "EmailSettings": { "Email": "you@gmail.com", "AppPassword": "your-app-password" } }
   ```
4. In the Package Manager Console, run `Update-Database`.
5. Press F5.
6. For admin access, register `2026sds10@student.uet.edu.pk`, then restart the app.

## Structure
- `Controllers/`: request handling
- `Models/`: entities and view models
- `Views/`: Razor pages
- `Services/`: email, OTP, role seeding
- `Data/`, `Migrations/`: database
