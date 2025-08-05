# Coffee Shop Management System

A comprehensive ASP.NET Core Blazor application for managing coffee shop operations with MudBlazor UI components.

## Features

### 🎯 Core Business Features
- **User Management**: Employee accounts with role-based access (Admin, Branch Manager, Cashier, Server, Barista)
- **Product Management**: Full CRUD operations for menu items with inventory tracking
- **Order Processing**: Complete order lifecycle from creation to payment
- **Revenue Analytics**: Comprehensive reporting by shift, day, employee, and branch
- **Work Shift Management**: Employee scheduling and attendance tracking
- **Inventory Control**: Stock level monitoring with low-stock alerts

### 🎨 User Interface
- Modern Material Design with MudBlazor components
- Responsive design for desktop and mobile devices
- Dark/Light theme support
- Intuitive navigation with role-based menus

### 🔐 Security & Authentication
- ASP.NET Core Identity integration
- Role-based authorization
- Secure password policies
- Session management

## Technology Stack

- **Backend**: ASP.NET Core 8.0, Entity Framework Core
- **Frontend**: Blazor Server, MudBlazor UI Components
- **Database**: SQL Server (LocalDB for development)
- **Authentication**: ASP.NET Core Identity
- **Architecture**: Clean Architecture with Service Layer

## Getting Started

### Prerequisites
- .NET 8.0 SDK
- Visual Studio 2022 or VS Code
- SQL Server LocalDB (included with Visual Studio)

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd CoffeeShopManagement
   ```

2. **Restore packages**
   ```bash
   dotnet restore
   ```

3. **Update database connection string** (if needed)
   
   Edit `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CoffeeShopManagement;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

4. **Create and seed the database**
   ```bash
   dotnet ef database update
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Access the application**
   
   Open your browser and navigate to `https://localhost:7000` (or the port shown in the console)

## Project Structure

```
CoffeeShopManagement/
├── Components/
│   ├── Dialogs/           # Reusable dialog components
│   ├── Layout/            # Layout components (NavMenu, MainLayout)
│   └── Pages/             # Razor pages/components
├── Data/
│   └── ApplicationDbContext.cs    # Entity Framework context
├── Models/                # Data models and entities
├── Services/              # Business logic layer
│   ├── Interfaces/        # Service interfaces
│   └── Implementations/   # Service implementations
├── wwwroot/              # Static files
└── Program.cs            # Application entry point
```

## Database Schema

### Core Entities
- **ApplicationUser**: Extended Identity user with employee information
- **Branch**: Coffee shop locations
- **Product**: Menu items with pricing and inventory
- **Order**: Customer orders with items and payment info
- **WorkShift**: Employee work schedules
- **CheckInOut**: Employee attendance tracking

### Key Relationships
- Users belong to Branches
- Orders contain multiple OrderItems
- Users can have multiple Roles
- WorkShifts track employee attendance

## User Roles & Permissions

### Admin (Chủ quán / Quản lý hệ thống)
- Full system access
- User management
- System configuration
- All reports and analytics

### Branch Manager (Quản lý chi nhánh)
- Branch-specific operations
- Staff management for their branch
- Branch reports and analytics
- Inventory management

### Cashier (Thu ngân)
- Order processing
- Payment handling
- Basic reporting

### Server (Nhân viên phục vụ)
- Order taking
- Order status updates
- Table management

### Barista/Kitchen (Barista / Bếp)
- Order preparation
- Inventory usage tracking
- Product status updates

## API Endpoints

The application uses Blazor Server, so most interactions are handled through SignalR. However, the service layer provides these key operations:

### User Management
- User CRUD operations
- Role assignment
- Attendance tracking

### Product Management
- Product CRUD operations
- Inventory updates
- Stock level monitoring

### Order Processing
- Order creation and updates
- Payment processing
- Status management

### Revenue Reporting
- Daily/Weekly/Monthly reports
- Employee performance
- Product analytics

## Configuration

### Database Configuration
Update `appsettings.json` for different database providers:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "your-connection-string-here"
  }
}
```

### Identity Configuration
Password policies and login settings are configured in `Program.cs`:

```csharp
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
})
```

## Sample Data

The application includes seed data:
- Default branch: "Main Branch"
- Sample products: Espresso, Cappuccino, Latte, Americano, Croissant
- Product categories: Coffee, Tea, Pastry, Sandwich, Dessert, Beverage

## Development

### Adding New Features

1. **Create Models**: Add new entities in the `Models` folder
2. **Update DbContext**: Add DbSets and configure relationships
3. **Create Services**: Implement business logic in the `Services` folder
4. **Build UI**: Create Blazor components in the `Components` folder
5. **Update Navigation**: Add menu items in `NavMenu.razor`

### Running Migrations

```bash
# Add a new migration
dotnet ef migrations add YourMigrationName

# Update database
dotnet ef database update
```

### Code Style
- Follow C# naming conventions
- Use async/await for database operations
- Implement proper error handling
- Add XML documentation for public APIs

## Deployment

### Production Deployment

1. **Update connection string** for production database
2. **Configure authentication** settings
3. **Build for production**:
   ```bash
   dotnet publish -c Release -o ./publish
   ```
4. **Deploy to IIS** or cloud hosting service

### Environment Variables
Set these for production:
- `ASPNETCORE_ENVIRONMENT=Production`
- Database connection strings
- Authentication secrets

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Support

For support and questions:
- Create an issue in the repository
- Check the documentation
- Review the code comments

## Roadmap

Future enhancements:
- [ ] Mobile app integration
- [ ] Advanced analytics dashboard
- [ ] Customer loyalty program
- [ ] Online ordering system
- [ ] Integration with POS hardware
- [ ] Multi-language support
- [ ] Advanced reporting with charts