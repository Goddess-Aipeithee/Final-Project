# LOGIMA - Logistics Management System

A comprehensive Windows Forms application built with C# and .NET 10 for managing logistics operations, inventory, and task assignments in organizations.

## Project Overview

LOGIMA centralizes inventory management, personnel coordination, task tracking, and operational analytics into a single collaborative platform. It replaces manual spreadsheet-based systems with a professional, database-driven application.

## Features

### 1. **Authentication & Authorization**
- User registration with email validation
- Secure login with SHA256 password hashing
- Role-based access control (Administrator, Logistics Officer, Warehouse Staff, Personnel, Viewer)
- Organization-based multi-tenancy

### 2. **Inventory Management**
- Complete inventory tracking with categories
- Real-time stock level monitoring
- Automatic low stock and out-of-stock alerts
- Stock in/out transactions with audit trail
- Inventory value calculations
- Item assignment to personnel

### 3. **Task & Logistics Management**
- Task creation with deadline tracking
- Task assignment to team members
- Priority levels (LOW, MEDIUM, HIGH)
- Automatic deadline monitoring and overdue detection
- Task status tracking (Pending, In Progress, Completed, Overdue)
- Calendar/deadline view

### 4. **Team Management**
- Organization creation with unique team codes
- Team member invitations and approvals
- Role assignment and permission management
- Member activity tracking

### 5. **Dashboard & Analytics**
- Real-time KPI cards showing key metrics
- Inventory overview (total, available, low stock, out of stock)
- Task statistics (pending, in progress, completed, overdue)
- Recent activity log
- Inventory value calculations

### 6. **Activity Logging & Audit Trail**
- Complete audit trail of all system actions
- User activity tracking
- Timestamp logging for compliance

## Technology Stack

- **Language**: C# (.NET 10)
- **UI Framework**: Windows Forms
- **Database**: MySQL
- **Database Driver**: MySql.Data
- **Architecture**: 3-Tier (Presentation → Business Logic → Data Access)
- **Design Patterns**: Repository Pattern, Singleton, MVC-style separation

## Project Structure

```
Final Project/
├── Frames/                    # UI Forms
│   ├── UserLogin.cs          # Login screen
│   ├── CreateAccount.cs      # Account registration
│   ├── JoinCreateTeam.cs     # Organization join/create
│   ├── Dashboard.cs          # Main dashboard
│   ├── InventoryList.cs      # Inventory view
│   ├── AddEditItem.cs        # Inventory item form
│   ├── TasksList.cs          # Tasks view
│   ├── CreateEditTask.cs     # Task form
│   └── Personnel.cs          # Team members view
├── Models/                    # Data entities
│   └── User.cs              # Model classes
├── DAL/                      # Data Access Layer
│   ├── DatabaseProvider.cs   # Connection management
│   ├── UserRepository.cs     # User operations
│   ├── InventoryRepository.cs # Inventory operations
│   ├── TaskRepository.cs     # Task operations
│   ├── OrganizationRepository.cs # Organization operations
│   └── ...
├── BLL/                      # Business Logic Layer
│   ├── AuthenticationService.cs
│   ├── InventoryService.cs
│   ├── TaskService.cs
│   └── OrganizationService.cs
├── Utilities/
│   ├── Helpers.cs           # Validation, encryption, logging
│   └── DataLoader.cs        # Sample data loading
├── Documentation/
│   ├── SETUP_AND_TESTING_GUIDE.cs
│   └── BackendIntegrationGuide.cs
├── App.config               # Configuration file
├── LOGIMA_Database_Schema.sql # Database schema
└── Program.cs              # Entry point
```

## Installation & Setup

### Prerequisites
- .NET 10 SDK
- MySQL Server 8.0+
- Visual Studio 2022+ (or Visual Studio Code)

### Steps

1. **Clone Repository**
```bash
git clone https://github.com/Goddess-Aipeithee/Final-Project.git
cd Final-Project
```

2. **Setup Database**
```bash
# Open MySQL command line or MySQL Workbench
mysql -u root -p

# Run the schema script
source LOGIMA_Database_Schema.sql;
```

3. **Update Configuration**
Edit `App.config`:
```xml
<add name="LogimaConnection" 
	 connectionString="Server=localhost;Port=3306;Database=logima_db;User Id=root;Password=root;" 
	 providerName="MySql.Data.MySqlClient" />
```

4. **Build Project**
```bash
dotnet build
```

5. **Run Application**
```bash
dotnet run
```

6. **Load Sample Data**
- When prompted on first run, click "Yes" to load sample data
- Default credentials: `nj_castanarez` / `password123`

## Architecture

### 3-Tier Architecture

```
┌─────────────────────────────────┐
│  Presentation Layer (UI)        │
│  - Windows Forms                │
│  - User Interface Components    │
└──────────────┬──────────────────┘
			   │
┌──────────────▼──────────────────┐
│  Business Logic Layer (BLL)     │
│  - Services                     │
│  - Validation & Rules           │
│  - Calculations                 │
└──────────────┬──────────────────┘
			   │
┌──────────────▼──────────────────┐
│  Data Access Layer (DAL)        │
│  - Repositories                 │
│  - Database Operations          │
│  - Query Execution              │
└──────────────┬──────────────────┘
			   │
┌──────────────▼──────────────────┐
│  Database Layer                 │
│  - MySQL Database               │
│  - Tables & Relationships       │
└─────────────────────────────────┘
```

## Database Schema

### Core Tables
- **users**: User accounts and authentication
- **organizations**: Company/organization records
- **team_members**: User membership in organizations
- **categories**: Inventory categories
- **inventory**: Inventory items with stock levels
- **inventory_transactions**: Stock movement history
- **tasks**: Tasks and assignments
- **notifications**: System notifications
- **activity_log**: Audit trail

## Usage Guide

### Login
1. Enter username and password
2. System validates credentials against database
3. Loads user organization and role

### Dashboard
- View KPI cards with real-time metrics
- See recent activity log
- Quick access to main features

### Inventory Management
- View all inventory items by category
- Search and filter items
- Add/edit/delete items
- Track stock levels
- View low stock alerts

### Task Management
- Create tasks with deadline and priority
- Assign to team members
- Track progress
- View overdue tasks

### Team Management
- Create organization with unique team code
- Invite team members
- Manage roles and permissions

## Key Services

### AuthenticationService
```csharp
var authService = new AuthenticationService();
var result = authService.Login(username, password);
```

### InventoryService
```csharp
var inventoryService = new InventoryService();
var stats = inventoryService.GetInventoryStats(organizationId);
inventoryService.StockIn(itemId, quantity, userId, organizationId, notes);
```

### TaskService
```csharp
var taskService = new TaskService();
var stats = taskService.GetTaskStats(organizationId);
var task = taskService.CreateTask(logisticTask, organizationId, userId);
```

## Utilities

### Validation Helper
```csharp
ValidationHelper.IsValidEmail(email);
ValidationHelper.IsStrongPassword(password);
ValidationHelper.IsValidUsername(username);
```

### Encryption Helper
```csharp
EncryptionHelper.HashPassword(password);
EncryptionHelper.VerifyPassword(password, hash);
EncryptionHelper.GenerateRandomString(length);
```

### Logger
```csharp
Logger.LogInfo("Information message");
Logger.LogWarning("Warning message");
Logger.LogError("Error message", exception);
Logger.LogDebug("Debug message");
```

## Configuration

### App.config Settings
```xml
<connectionStrings>
  <add name="LogimaConnection" 
	   connectionString="..." 
	   providerName="MySql.Data.MySqlClient" />
</connectionStrings>

<appSettings>
  <add key="ApplicationName" value="LOGIMA" />
  <add key="EnableLogging" value="true" />
  <add key="AutoLogoutMinutes" value="30" />
</appSettings>
```

## Testing

### Test Accounts
- **Administrator**: nj_castanarez / password123
- **Logistics Officer**: ana_santos / password123
- **Warehouse Staff**: mark_johnson / password123

### Test Data
Sample data includes:
- 3 users with different roles
- 1 organization with sample data
- 5 inventory items with various stock levels
- 3 sample tasks

## Troubleshooting

### Database Connection Issues
- Verify MySQL server is running
- Check connection string in App.config
- Ensure credentials are correct
- Verify port 3306 is accessible

### Build Errors
- Clean build: `dotnet clean && dotnet build`
- Restore packages: `dotnet restore`
- Install MySql.Data: `dotnet add package MySql.Data`

### Login Issues
- Verify sample data was loaded
- Check username and password (note case sensitivity)
- Review application logs in `%APPDATA%/LOGIMA/Logs/`

## Development Roadmap

### Completed
- [x] UI Frames (1200x800 px)
- [x] Database Schema (MySQL)
- [x] Authentication & Authorization
- [x] Inventory Management Backend
- [x] Task Management Backend
- [x] Activity Logging
- [x] Dashboard with KPIs

### In Progress
- [ ] Connect remaining forms to backend services
- [ ] Search and filtering functionality
- [ ] Advanced analytics and reports
- [ ] Export to PDF/Excel

### Planned
- [ ] Mobile app (React Native)
- [ ] Web version (ASP.NET Core)
- [ ] Advanced notifications
- [ ] Integration with external systems
- [ ] Performance optimization

## Security Considerations

- Passwords are hashed using SHA256
- SQL injection prevention through parameterized queries
- Role-based access control
- Activity logging for audit trail
- Connection string should be secured in production

## License

This project is for educational purposes. See LICENSE file for details.

## Contributors

- NJ Castañarez - Project Lead
- ICPEP-SE UM Davao

## Support

For issues, questions, or contributions:
- GitHub: https://github.com/Goddess-Aipeithee/Final-Project
- Email: contact@example.com

## Version History

- **1.0.0** (Current) - Initial release with core features
  - Authentication & authorization
  - Inventory management
  - Task management
  - Dashboard & analytics
  - Activity logging

---

**Last Updated**: 2024
**Status**: Active Development
