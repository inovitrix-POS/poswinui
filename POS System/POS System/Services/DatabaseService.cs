using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using POS_System.Data;
using POS_System.Data.Entities;
using POS_System.Data.Repositories;

namespace POS_System.Services;

public class DatabaseService : IDatabaseService
{
    private readonly POSDbContext _context;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DatabaseService> _logger;
    private readonly string _databasePath;

    public DatabaseService(POSDbContext context, IUnitOfWork unitOfWork, ILogger<DatabaseService> logger)
    {
        _context = context;
        _unitOfWork = unitOfWork;
        _logger = logger;
        _databasePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
            "POSSystem", "pos_system.db");
    }

    public async Task InitializeDatabaseAsync()
    {
        try
        {
            _logger.LogInformation("Initializing database...");
            
            // Ensure database directory exists
            var directory = Path.GetDirectoryName(_databasePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Create database and apply migrations
            await _context.Database.EnsureCreatedAsync();
            
            // Create default admin user if no users exist
            await CreateDefaultAdminUserAsync();
            
            _logger.LogInformation("Database initialized successfully at {DatabasePath}", _databasePath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize database");
            throw;
        }
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            return await _context.Database.CanConnectAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database connection test failed");
            return false;
        }
    }

    public async Task BackupDatabaseAsync(string backupPath)
    {
        try
        {
            if (File.Exists(_databasePath))
            {
                // Ensure backup directory exists
                var backupDirectory = Path.GetDirectoryName(backupPath);
                if (!string.IsNullOrEmpty(backupDirectory) && !Directory.Exists(backupDirectory))
                {
                    Directory.CreateDirectory(backupDirectory);
                }

                await Task.Run(() => File.Copy(_databasePath, backupPath, true));
                _logger.LogInformation("Database backed up to {BackupPath}", backupPath);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to backup database to {BackupPath}", backupPath);
            throw;
        }
    }

    public async Task RestoreDatabaseAsync(string backupPath)
    {
        try
        {
            if (File.Exists(backupPath))
            {
                await Task.Run(() => File.Copy(backupPath, _databasePath, true));
                _logger.LogInformation("Database restored from {BackupPath}", backupPath);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to restore database from {BackupPath}", backupPath);
            throw;
        }
    }

    public Task<string> GetDatabasePathAsync()
    {
        return Task.FromResult(_databasePath);
    }

    private async Task CreateDefaultAdminUserAsync()
    {
        var userCount = await _unitOfWork.Users.CountAsync();
        if (userCount == 0)
        {
            var adminRole = await _unitOfWork.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
            if (adminRole != null)
            {
                var adminUser = new User
                {
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    FirstName = "System",
                    LastName = "Administrator",
                    Email = "admin@possystem.com",
                    RoleId = adminRole.Id,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.Users.AddAsync(adminUser);
                
                // Create default cashier user
                var cashierRole = await _unitOfWork.Roles.FirstOrDefaultAsync(r => r.Name == "Cashier");
                if (cashierRole != null)
                {
                    var cashierUser = new User
                    {
                        Username = "cashier",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("cashier123"),
                        FirstName = "Store",
                        LastName = "Cashier",
                        Email = "cashier@possystem.com",
                        RoleId = cashierRole.Id,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _unitOfWork.Users.AddAsync(cashierUser);
                }
                
                await _unitOfWork.SaveChangesAsync();
                
                _logger.LogInformation("Default admin and cashier users created");
            }
        }
    }
}