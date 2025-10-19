using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS_System.Models;

namespace POS_System.Services;

/// <summary>
/// Interface for scheduled backup operations
/// </summary>
public interface IScheduledBackupService
{
    // Scheduler Management
    Task<bool> StartSchedulerAsync();
    Task<bool> StopSchedulerAsync();
    Task<bool> IsSchedulerRunningAsync();
    
    // Backup Execution
    Task<BackupResult> ExecuteScheduledBackupAsync();
    Task<BackupResult> ExecuteManualBackupAsync(string? customPath = null);
    
    // Schedule Configuration
    Task<bool> UpdateScheduleAsync(BackupSchedule schedule);
    Task<BackupSchedule?> GetCurrentScheduleAsync();
    
    // Backup Management
    Task<List<BackupInfo>> GetRecentBackupsAsync(int count = 10);
    Task<bool> CleanupOldBackupsAsync();
    Task<long> GetTotalBackupSizeAsync();
    
    // Status and Monitoring
    Task<DateTime?> GetLastBackupTimeAsync();
    Task<DateTime?> GetNextScheduledBackupAsync();
    Task<BackupStatus> GetBackupStatusAsync();
}

/// <summary>
/// Backup system status
/// </summary>
public class BackupStatus
{
    public bool IsSchedulerRunning { get; set; }
    public DateTime? LastBackupTime { get; set; }
    public DateTime? NextScheduledBackup { get; set; }
    public int TotalBackups { get; set; }
    public long TotalBackupSize { get; set; }
    public BackupSchedule? CurrentSchedule { get; set; }
    public string Status { get; set; } = "Unknown";
    public List<string> RecentErrors { get; set; } = new();
}