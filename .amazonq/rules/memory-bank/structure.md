# POS System - Project Structure

## Directory Organization

```
POS System/
├── .amazonq/rules/memory-bank/     # Documentation and rules
├── POS System/                     # Main solution directory
│   └── POS System/                 # Core application project
│       ├── Core/                   # Infrastructure and extensions
│       │   └── ServiceCollectionExtensions.cs
│       ├── Data/                   # Data access layer
│       │   ├── Entities/           # Database entity models
│       │   │   ├── AuditLog.cs     # System activity tracking
│       │   │   ├── Role.cs         # User role definitions
│       │   │   └── User.cs         # User account model
│       │   ├── Repositories/       # Data access abstractions
│       │   │   ├── IRepository.cs  # Generic repository interface
│       │   │   ├── IUnitOfWork.cs  # Transaction management interface
│       │   │   ├── Repository.cs   # Generic repository implementation
│       │   │   └── UnitOfWork.cs   # Transaction management implementation
│       │   └── POSDbContext.cs     # Entity Framework context
│       ├── Models/                 # Data transfer objects (empty - future use)
│       ├── Services/               # Business logic layer
│       │   ├── AuthenticationService.cs      # User authentication logic
│       │   ├── DatabaseService.cs            # Database management
│       │   ├── IAuthenticationService.cs     # Authentication interface
│       │   └── IDatabaseService.cs           # Database interface
│       ├── ViewModels/             # MVVM view models (empty - future use)
│       ├── Views/                  # User interface components
│       │   ├── LoginWindow.xaml    # Login interface
│       │   └── LoginWindow.xaml.cs # Login code-behind
│       ├── Plans/                  # Project documentation
│       │   ├── Development_Phases_and_Tasks.md
│       │   ├── POS_System_SRS_WinUI_SQLite.md
│       │   └── POS-System-SRS-Detailed.md
│       ├── Properties/PublishProfiles/  # Deployment configurations
│       ├── App.xaml                # Application definition
│       ├── App.xaml.cs             # Application startup logic
│       ├── MainWindow.xaml         # Main application window
│       ├── MainWindow.xaml.cs      # Main window code-behind
│       ├── POS System.csproj       # Project configuration
│       └── README.md               # Project documentation
└── POS System.sln                  # Visual Studio solution file
```

## Core Components & Relationships

### Data Layer Architecture
- **Entities**: Domain models representing database tables
- **DbContext**: Entity Framework configuration with SQLCipher encryption
- **Repository Pattern**: Abstraction layer for data access operations
- **Unit of Work**: Transaction management and coordination

### Service Layer Architecture
- **Authentication Service**: User login, session management, role-based access
- **Database Service**: Database initialization, backup, and maintenance
- **Dependency Injection**: Service registration and lifecycle management

### Presentation Layer Architecture
- **MVVM Pattern**: Model-View-ViewModel separation of concerns
- **WinUI 3**: Modern Windows UI framework
- **Views**: XAML-based user interface components
- **ViewModels**: Data binding and UI logic (planned for Phase 2)

## Architectural Patterns

### Repository Pattern Implementation
```
IRepository<T> → Repository<T> → Specific Entity Operations
IUnitOfWork → UnitOfWork → Transaction Coordination
```

### Dependency Injection Structure
```
App.xaml.cs → ServiceCollectionExtensions → Service Registration
Services → Constructor Injection → Loose Coupling
```

### MVVM Pattern (Planned)
```
View (XAML) ↔ ViewModel ↔ Model/Service
Data Binding ↔ Commands ↔ Business Logic
```

## Security Architecture

### Authentication Flow
1. User credentials → AuthenticationService
2. BCrypt password verification
3. Role-based permission checking
4. Session establishment
5. Audit log creation

### Data Security
- SQLCipher encryption for database
- BCrypt password hashing
- Role-based access control
- Comprehensive audit logging

## Database Schema Design

### Core Entities Relationships
```
User ←→ Role (Many-to-One)
User ←→ AuditLog (One-to-Many)
Role ←→ Permissions (JSON field)
```

### Future Entity Relationships (Phase 2+)
```
Product ←→ Category (Many-to-One)
Sale ←→ SaleItem (One-to-Many)
Customer ←→ Sale (One-to-Many)
Supplier ←→ PurchaseOrder (One-to-Many)
```

## Configuration Management

### Project Configuration
- Target Framework: .NET 8 with Windows 10 SDK
- Platform Support: x86, x64, ARM64
- WinUI 3 integration with nullable reference types
- Publish profiles for different architectures

### Package Dependencies
- **UI Framework**: Microsoft.WindowsAppSDK
- **Database**: Microsoft.EntityFrameworkCore.Sqlite + SQLCipher
- **DI Container**: Microsoft.Extensions.DependencyInjection
- **Logging**: Serilog with file sink
- **Security**: BCrypt.Net-Next
- **MVVM**: CommunityToolkit.Mvvm

## Development Phases Structure

### Phase 1 (Complete): Foundation
- Project setup and architecture
- Database design and security
- Authentication system

### Phase 2 (Planned): Core POS
- Product management
- Sales and billing
- Basic inventory

### Phase 3+ (Future): Advanced Features
- CRM and employee management
- Reporting and analytics
- Hardware integration