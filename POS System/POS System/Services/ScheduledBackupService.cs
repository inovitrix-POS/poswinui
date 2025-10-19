using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using POS_System.Models;

namespace POS_System.Services;

/// <summary>
/// Service for scheduled backup operations with timer-based automation
/// </summary>
public class ScheduledBackupService : IScheduledBackupService, IDisposable
{
    private readonly IBackupService _backupService;
    private readonly ILogger<ScheduledBackupService> _logger;
    private readonly string _statusPath;
    private Timer? _backupTimer;
    private BackupSchedule? _currentSchedule;
    private readonly object _lockObject = new();
    private bool _isRunning = false;

    public ScheduledBackupService(IBackupService backupService, ILogger<ScheduledBackupService> logger)
    {
        _backupService = backupService;
        _logger = logger;
        _statusPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
            "POSSystem", "backup-status.json");
    }

    public async Task<bool> StartSchedulerAsync()
    {
        try
        {
            lock (_lockObject)
            {
                if (_isRunning)
                {
                    _logger.LogWarning("Backup scheduler is already running");
                    return true;
                }
            }

            _currentSchedule = await _backupService.GetBackupScheduleAsync();
            
            if (_currentSchedule == null || !_currentSchedule.IsEnabled)
            {
                _logger.LogInformation("No backup schedule configured or schedule is disabled");
                return false;
            }

            var nextBackupTime = CalculateNextBackupTime(_currentSchedule);
            var delay = nextBackupTime - DateTime.Now;
            
            if (delay.TotalMilliseconds < 0)
            {
                delay = TimeSpan.FromMinutes(1); // Start in 1 minute if time has passed
            }

            _backupTimer = new Timer(OnBackupTimerElapsed, null, delay, GetTimerInterval(_currentSchedule.Frequency));
            
            lock (_lockObject)
            {
                _isRunning = true;
            }

            _logger.LogInformation("Backup scheduler started. Next backup: {NextBackup}", nextBackupTime);
            await UpdateStatusAsync();
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start backup scheduler");
            return false;
        }
    }

    public async Task<bool> StopSchedulerAsync()
    {
        try
        {
            lock (_lockObject)
            {
                if (!_isRunning)
                {
                    _logger.LogWarning("Backup scheduler is not running");
                    return true;
                }
                
                _isRunning = false;
            }

            _backupTimer?.Dispose();
            _backupTimer = null;
            
            _logger.LogInformation("Backup scheduler stopped");
            await UpdateStatusAsync();
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to stop backup scheduler");
            return false;
        }
    }

    public async Task<bool> IsSchedulerRunningAsync()
    {
        lock (_lockObject)
        {
            return _isRunning;
        }
    }

    public async Task<BackupResult> ExecuteScheduledBackupAsync()
    {
        try
        {
            _logger.LogInformation("Executing scheduled backup");
            
            var result = await _backupService.CreateScheduledBackupAsync();
            
            if (result.Success)
            {
                _logger.LogInformation("Scheduled backup completed successfully");
                await CleanupOldBackupsAsync();
            }
            else
            {
                _logger.LogError("Scheduled backup failed: {Message}", result.Message);
            }

            await UpdateStatusAsync();
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to execute scheduled backup");
            return new BackupResult
            {
                Success = false,
                Message = "Scheduled backup failed",
                ErrorDetails = ex.Message,
                CreatedAt = DateTime.UtcNow
            };
        }
    }

    public async Task<BackupResult> ExecuteManualBackupAsync(string? customPath = null)
    {
        try
        {
            _logger.LogInformation("Executing manual backup");
            
            var backupPath = customPath ?? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "POSSystem", "Backups", $"manual_backup_{DateTime.Now:yyyyMMdd_HHmmss}.db");

            var result = await _backupService.CreateBackupAsync(backupPath, BackupType.Manual);
            
            if (result.Success)
            {
                _logger.LogInformation("Manual backup completed successfully");
            }
            else
            {
                _logger.LogError("Manual backup failed: {Message}", result.Message);
            }

            await UpdateStatusAsync();
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to execute manual backup");
            return new BackupResult
            {
                Success = false,
                Message = "Manual backup failed",
                ErrorDetails = ex.Message,
                CreatedAt = DateTime.UtcNow
            };
        }
    }

    public async Task<bool> UpdateScheduleAsync(BackupSchedule schedule)
    {
        try
        {
            var success = await _backupService.SetupScheduledBackupsAsync(schedule);
            
            if (success)
            {
                _currentSchedule = schedule;
                
                // Restart scheduler with new schedule
                if (await IsSchedulerRunningAsync())
                {
                    await StopSchedulerAsync();
                    if (schedule.IsEnabled)
                    {
                        await StartSchedulerAsync();
                    }
                }
                
                _logger.LogInformation("Backup schedule updated successfully");
            }
            
            return success;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update backup schedule");
            return false;
        }
    }

    public async Task<BackupSchedule?> GetCurrentScheduleAsync()
    {
        return _currentSchedule ?? await _backupService.GetBackupScheduleAsync();
    }

    public async Task<List<BackupInfo>> GetRecentBackupsAsync(int count = 10)
    {
        var backups = await _backupService.GetBackupHistoryAsync();
        return backups.Take(count).ToList();
    }

    public async Task<bool> CleanupOldBackupsAsync()
    {
        try
        {
            var schedule = await GetCurrentScheduleAsync();
            if (schedule == null)
                return false;

            var cutoffDate = DateTime.Now.AddDays(-schedule.RetentionDays);
            var backups = await _backupService.GetBackupHistoryAsync();
            var oldBackups = backups.Where(b => b.CreatedAt < cutoffDate).ToList();

            foreach (var backup in oldBackups)
            {
                try
                {
                    if (File.Exists(backup.BackupPath))
                    {
                        File.Delete(backup.BackupPath);
                        _logger.LogInformation("Deleted old backup: {BackupPath}", backup.BackupPath);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to delete old backup: {BackupPath}", backup.BackupPath);
                }
            }

            _logger.LogInformation("Cleanup completed. Deleted {Count} old backups", oldBackups.Count);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to cleanup old backups");
            return false;
        }
    }

    public async Task<long> GetTotalBackupSizeAsync()
    {
        try
        {
            var backups = await _backupService.GetBackupHistoryAsync();
            return backups.Sum(b => b.FileSize);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to calculate total backup size");
            return 0;
        }
    }

    public async Task<DateTime?> GetLastBackupTimeAsync()
    {
        try
        {
            var backups = await _backupService.GetBackupHistoryAsync();
            return backups.FirstOrDefault()?.CreatedAt;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get last backup time");
            return null;
        }
    }

    public async Task<DateTime?> GetNextScheduledBackupAsync()
    {
        try
        {
            var schedule = await GetCurrentScheduleAsync();
            if (schedule == null || !schedule.IsEnabled)
                return null;

            return CalculateNextBackupTime(schedule);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to calculate next backup time");
            return null;
        }
    }

    public async Task<BackupStatus> GetBackupStatusAsync()
    {
        try
        {
            var backups = await _backupService.GetBackupHistoryAsync();
            var schedule = await GetCurrentScheduleAsync();
            
            return new BackupStatus
            {
                IsSchedulerRunning = await IsSchedulerRunningAsync(),
                LastBackupTime = await GetLastBackupTimeAsync(),
                NextScheduledBackup = await GetNextScheduledBackupAsync(),
                TotalBackups = backups.Count,
                TotalBackupSize = await GetTotalBackupSizeAsync(),
                CurrentSchedule = schedule,
                Status = await IsSchedulerRunningAsync() ? "Running" : "Stopped"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get backup status");
            return new BackupStatus
            {
                Status = "Error",
                RecentErrors = new List<string> { ex.Message }
            };
        }
    }

    private async void OnBackupTimerElapsed(object? state)
    {
        try
        {
            await ExecuteScheduledBackupAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during scheduled backup execution");
        }
    }

    private DateTime CalculateNextBackupTime(BackupSchedule schedule)
    {
        var now = DateTime.Now;
        var scheduledTime = now.Date.Add(schedule.ScheduledTime);

        return schedule.Frequency switch
        {
            BackupFrequency.Daily => scheduledTime > now ? scheduledTime : scheduledTime.AddDays(1),
            BackupFrequency.Weekly => GetNextWeeklyBackup(scheduledTime, now),
            BackupFrequency.Monthly => GetNextMonthlyBackup(scheduledTime, now),
            _ => scheduledTime.AddDays(1)
        };
    }

    private DateTime GetNextWeeklyBackup(DateTime scheduledTime, DateTime now)
    {
        var daysUntilNext = ((int)DayOfWeek.Monday - (int)now.DayOfWeek + 7) % 7;
        if (daysUntilNext == 0 && scheduledTime <= now)
            daysUntilNext = 7;
        
        return scheduledTime.AddDays(daysUntilNext);
    }

    private DateTime GetNextMonthlyBackup(DateTime scheduledTime, DateTime now)
    {
        var nextMonth = scheduledTime > now ? scheduledTime : scheduledTime.AddMonths(1);
        return nextMonth;
    }

    private TimeSpan GetTimerInterval(BackupFrequency frequency)
    {
        return frequency switch
        {
            BackupFrequency.Daily => TimeSpan.FromDays(1),
            BackupFrequency.Weekly => TimeSpan.FromDays(7),
            BackupFrequency.Monthly => TimeSpan.FromDays(30),
            _ => TimeSpan.FromDays(1)
        };
    }

    private async Task UpdateStatusAsync()
    {
        try
        {
            var status = await GetBackupStatusAsync();
            var json = JsonSerializer.Serialize(status, new JsonSerializerOptions { WriteIndented = true });
            
            var directory = Path.GetDirectoryName(_statusPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            
            await File.WriteAllTextAsync(_statusPath, json);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update backup status");
        }
    }

    public void Dispose()
    {
        _backupTimer?.Dispose();
    }
}