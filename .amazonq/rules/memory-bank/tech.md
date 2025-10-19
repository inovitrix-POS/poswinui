# POS System - Technology Stack

## Programming Languages & Frameworks

### Primary Language
- **C# 12.0** - Main application language with .NET 8
- **XAML** - User interface markup for WinUI 3
- **SQL** - Database queries and schema definition

### Framework Versions
- **.NET 8.0** - Latest LTS version for Windows applications
- **WinUI 3** - Modern Windows UI framework (Microsoft.WindowsAppSDK 1.8.251003001)
- **Entity Framework Core 8.0** - Object-relational mapping

## Core Dependencies

### UI Framework
```xml
<PackageReference Include="Microsoft.WindowsAppSDK" Version="1.8.251003001" />
<PackageReference Include="Microsoft.Windows.SDK.BuildTools" Version="10.0.26100.6584" />
<PackageReference Include="CommunityToolkit.Mvvm" Version="8.2.2" />
```

### Database & ORM
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.0" />
<PackageReference Include="SQLitePCLRaw.bundle_e_sqlcipher" Version="2.1.8" />
```

### Dependency Injection & Hosting
```xml
<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="8.0.0" />
<PackageReference Include="Microsoft.Extensions.Hosting" Version="8.0.0" />
<PackageReference Include="Microsoft.Extensions.Logging" Version="8.0.0" />
```

### Logging & Security
```xml
<PackageReference Include="Serilog" Version="3.1.1" />
<PackageReference Include="Serilog.Extensions.Hosting" Version="8.0.0" />
<PackageReference Include="Serilog.Sinks.File" Version="5.0.0" />
<PackageReference Include="BCrypt.Net-Next" Version="4.0.3" />
```

## Build System & Configuration

### Project Configuration
```xml
<PropertyGroup>
  <OutputType>WinExe</OutputType>
  <TargetFramework>net8.0-windows10.0.19041.0</TargetFramework>
  <TargetPlatformMinVersion>10.0.17763.0</TargetPlatformMinVersion>
  <RootNamespace>POS_System</RootNamespace>
  <UseWinUI>true</UseWinUI>
  <Nullable>enable</Nullable>
  <Platforms>x86;x64;ARM64</Platforms>
</PropertyGroup>
```

### Platform Support
- **Windows 10** version 1903 (build 18362) or later
- **Windows 11** full compatibility
- **Architecture**: x86, x64, ARM64 support
- **Minimum Version**: Windows 10 version 1809 (build 17763)

## Development Commands

### Build Commands
```bash
# Clean solution
dotnet clean

# Restore packages
dotnet restore

# Build project
dotnet build

# Build for specific platform
dotnet build --configuration Release --runtime win-x64

# Publish application
dotnet publish --configuration Release --runtime win-x64 --self-contained
```

### Database Commands
```bash
# Add migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update

# Generate SQL script
dotnet ef migrations script
```

### Package Management
```bash
# Add package
dotnet add package PackageName

# Remove package
dotnet remove package PackageName

# List packages
dotnet list package
```

## Database Technology

### SQLite with Encryption
- **SQLite**: Embedded database engine
- **SQLCipher**: AES-256 encryption for database files
- **Entity Framework Core**: ORM with Code-First approach
- **Connection String**: Encrypted with password protection

### Database Features
- **ACID Compliance**: Full transaction support
- **Concurrent Access**: Multiple reader support
- **Backup Support**: File-based backup and restore
- **Performance**: Optimized for desktop applications

## Security Technologies

### Authentication & Authorization
- **BCrypt**: Password hashing with salt
- **Role-Based Access Control**: Custom implementation
- **Session Management**: In-memory session tracking
- **Audit Logging**: Comprehensive activity tracking

### Data Protection
- **Database Encryption**: SQLCipher AES-256
- **Password Security**: BCrypt with configurable rounds
- **Secure Storage**: Encrypted local database files
- **Access Control**: Role-based permissions system

## Logging & Monitoring

### Serilog Configuration
- **File Sink**: Rolling log files by day
- **Structured Logging**: JSON-formatted log entries
- **Log Levels**: Debug, Information, Warning, Error, Fatal
- **Performance**: Asynchronous logging for high throughput

### Audit Trail
- **User Actions**: Login, logout, data modifications
- **System Events**: Database operations, errors
- **Compliance**: Timestamped and immutable logs
- **Export**: Searchable and exportable audit reports

## Development Environment

### IDE Requirements
- **Visual Studio 2022** (17.8 or later) with WinUI workload
- **Visual Studio Code** with C# extension (alternative)
- **Windows SDK**: Version 10.0.19041.0 or later

### Runtime Requirements
- **.NET 8 Runtime**: Windows Desktop Runtime
- **Windows App Runtime**: Included with WindowsAppSDK
- **Visual C++ Redistributable**: For SQLCipher native libraries

## Performance Considerations

### Application Performance
- **Startup Time**: Target under 3 seconds
- **Transaction Processing**: Under 2 seconds per transaction
- **Memory Usage**: Optimized for desktop applications
- **Database Queries**: Entity Framework query optimization

### Scalability Features
- **Modular Architecture**: Easy feature addition
- **Repository Pattern**: Testable data access
- **Dependency Injection**: Loose coupling
- **Async Operations**: Non-blocking UI operations

## Future Technology Roadmap

### Planned Integrations
- **Hardware APIs**: Barcode scanners, receipt printers
- **Payment Processing**: Card reader integration
- **Cloud Sync**: Azure/AWS backup services
- **Mobile Apps**: Companion mobile applications

### Technology Upgrades
- **.NET Updates**: Regular framework updates
- **WinUI Evolution**: Latest UI framework features
- **Security Enhancements**: Advanced encryption methods
- **Performance Optimization**: Continuous improvements