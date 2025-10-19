using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using POS_System.Data;
using POS_System.Data.Repositories;
using POS_System.Services;
using Serilog;

namespace POS_System.Core;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPOSServices(this IServiceCollection services)
    {
        // Configure Serilog
        Log.Logger = new LoggerConfiguration()
            .WriteTo.File("logs/pos-system-.txt", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        // Add logging
        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddSerilog();
        });

        // Add DbContext with SQLCipher
        services.AddDbContext<POSDbContext>(options =>
        {
            var databasePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
                "POSSystem", "pos_system.db");
            
            var connectionString = $"Data Source={databasePath};Password=POS_System_2024!;";
            
            options.UseSqlite(connectionString, sqliteOptions =>
            {
                sqliteOptions.CommandTimeout(30);
            });
        });

        // Add repositories
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Add services
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IDatabaseService, DatabaseService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ISalesService, SalesService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<IPurchaseOrderService, PurchaseOrderService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IShiftService, ShiftService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IInventoryReportService, InventoryReportService>();
        services.AddScoped<IFinancialReportService, FinancialReportService>();
        services.AddSingleton<ILicenseService, LicenseService>();
        services.AddTransient<HttpClient>();
        services.AddScoped<IActivationService, ActivationService>();
        services.AddScoped<IBackupService, BackupService>();
        services.AddScoped<IDataExportService, DataExportService>();
        services.AddSingleton<IScheduledBackupService, ScheduledBackupService>();

        // UI/UX and Accessibility Services
        services.AddSingleton<IThemeService, ThemeService>();
        services.AddSingleton<IAccessibilityService, AccessibilityService>();
        services.AddSingleton<IKeyboardShortcutService, KeyboardShortcutService>();

        return services;
    }

    public static async Task InitializeServicesAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var databaseService = scope.ServiceProvider.GetRequiredService<IDatabaseService>();
        await databaseService.InitializeDatabaseAsync();
    }
}