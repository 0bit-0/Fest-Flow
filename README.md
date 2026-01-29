# FestFlow

A comprehensive event management system built with ASP.NET Core MVC that streamlines event organization, registration, and attendee management.

## Overview

FestFlow is a role-based event management platform designed to facilitate seamless coordination between event hosts, attendees, and administrators. The system provides an intuitive interface for creating, managing, and participating in events with features like real-time registration tracking, ticket management, and comprehensive dashboards.

## Features

### For Attendees
- Browse upcoming, ongoing, and past events
- Register for events and manage registrations
- View event details and host information
- Track registered events and tickets
- Access personalized dashboard with statistics

### For Hosts
- Create and manage events
- Track event registrations and attendees
- View registration statistics and analytics
- Monitor upcoming and completed events
- Manage event approvals

### For Administrators
- Oversee all platform activities
- Approve or reject event submissions
- Manage users and roles
- Access system-wide analytics

## Technology Stack

- **Framework**: ASP.NET Core MVC (.NET 6/7)
- **Database**: SQL Server / MySQL / PostgreSQL (via Entity Framework Core)
- **ORM**: Entity Framework Core
- **Frontend**: Razor Views, HTML5, CSS3, JavaScript
- **Authentication**: ASP.NET Core Identity / Session-based authentication
- **Architecture**: MVC Pattern with Repository Pattern (optional)

## Prerequisites

Before installing FestFlow, ensure you have the following installed:

- [.NET SDK 6.0 or later](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) or another supported database
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)
- Git (for cloning the repository)

## Installation

### 1. Clone the Repository

```bash
git clone https://github.com/0bit-0/Fest-Flow.git
cd festflow
```

### 2. Configure Database Connection

Open the `appsettings.json` file in the project root directory and update the connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=FestFlowDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

**Connection String Options:**

For **SQL Server with Windows Authentication**:
```
Server=localhost;Database=FestFlowDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

For **SQL Server with SQL Authentication**:
```
Server=localhost;Database=FestFlowDB;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;MultipleActiveResultSets=true;TrustServerCertificate=True
```

For **LocalDB** (SQL Server Express):
```
Server=(localdb)\\mssqllocaldb;Database=FestFlowDB;Trusted_Connection=True;MultipleActiveResultSets=true
```

### 3. Restore NuGet Packages

```bash
dotnet restore
```

### 4. Apply Database Migrations

Create and apply the initial database migration:

```bash
# Create initial migration (if not already created)
dotnet ef migrations add InitialCreate

# Update database with migrations
dotnet ef database update
```

**Note**: If you encounter any issues with Entity Framework tools, install them globally:

```bash
dotnet tool install --global dotnet-ef
```

### 5. Build the Project

```bash
dotnet build
```

### 6. Run the Application

```bash
dotnet run
```

The application will be available at:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`

## Database Schema

The application uses the following main entities:

- **Users**: Stores user information with role assignments (Host, Attendee, Admin)
- **Events**: Contains event details, including title, description, dates, and approval status
- **Registrations**: Tracks user registrations for events
- **Tickets**: Manages ticket information for registered attendees

## User Roles

FestFlow implements role-based access control with three primary roles:

1. **Participant/Attendee**: Can browse and register for events
2. **Host**: Can create and manage their own events
3. **Admin**: Has full system access and approval rights

### Creating Default Users

You can seed default users by creating a database seeder or manually registering through the application.

## Project Structure

```
FestFlow/
├── Controllers/
│   ├── HomeController.cs       # Main application controllers
|
├── Models/
│   ├── User.cs                 # User entity
│   ├── Event.cs                # Event entity
│   ├── Registration.cs         # Registration entity
│   ├── Ticket.cs               # Ticket entity
│   └── ViewModels/             # View models for different pages
├── Views/
│   ├── Home/
│   ├── Event/
│   └── Shared/
├── Data/
│   └── ApplicationDbContext.cs # Database context
├── wwwroot/                    # Static files (CSS, JS, images)
├── appsettings.json            # Configuration file
└── Program.cs                  # Application entry point
```

## Configuration

### Session Configuration

The application uses session-based authentication. Ensure session middleware is configured in `Program.cs`:

```csharp
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
```

### Entity Framework Configuration

Database context is configured with lazy loading and relationship mapping:

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```

## Key Features Implementation

### Event Categorization
- **Upcoming Events**: Events with start date in the future
- **Ongoing Events**: Events currently in progress
- **Past Events**: Completed events

### Dashboard Analytics
- Total registered events
- Upcoming events count
- Completed events count
- Available events for registration
- Registration statistics per event

## Troubleshooting

### Migration Issues

If you encounter migration errors:

```bash
# Remove all migrations
dotnet ef migrations remove

# Create fresh migration
dotnet ef migrations add InitialCreate

# Apply to database
dotnet ef database update
```

### Database Connection Issues

- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Ensure firewall allows SQL Server connections
- Verify database user permissions

### Port Already in Use

If the default port is occupied, modify `launchSettings.json`:

```json
"applicationUrl": "https://localhost:7001;http://localhost:5001"
```

## Development

### Adding New Migrations

When you modify entity models:

```bash
dotnet ef migrations add YourMigrationName
dotnet ef database update
```

### Running in Development Mode

```bash
dotnet run --environment Development
```

## Deployment

### Publishing the Application

```bash
dotnet publish -c Release -o ./publish
```

### IIS Deployment

1. Install [.NET Hosting Bundle](https://dotnet.microsoft.com/download/dotnet/thank-you/runtime-aspnetcore-6.0.0-windows-hosting-bundle-installer)
2. Create an IIS Application Pool with "No Managed Code"
3. Deploy published files to IIS wwwroot
4. Update `appsettings.json` with production connection string

### Azure Deployment

The application can be deployed to Azure App Service with Azure SQL Database.

## Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Support

For issues and questions:
- Create an issue in the GitHub repository
- Contact: chandandeep95012@gmail.com

## Acknowledgments

Built with ASP.NET Core MVC and Entity Framework Core for efficient event management.

---

**Version**: 1.0.0  
**Last Updated**: January 2026
