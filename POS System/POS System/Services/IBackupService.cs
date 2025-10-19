using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS_System.Models;

namespace POS_System.Services;

/// <summary>
/// Interface for backup and data management operations
/// </summary>
public interface IBackupService
{
    // Backup Operations
    Task<BackupResult> CreateBackupAsync(string backupPath, BackupType backupType = BackupType.Full);
    Task<BackupResult> RestoreBackupAsync(string backupPath);
    Task<BackupResult> CreateScheduledBackupAsync();
    Task<List<BackupInfo>> GetBackupHistoryAsync();
    
    // Data Export Operations
    Task<ExportResult> ExportDataAsync(ExportRequest request);
    Task<ImportResult> ImportDataAsync(ImportRequest request);
    
    // Database Maintenance
    Task<MaintenanceResult> OptimizeDatabaseAsync();
    Task<MaintenanceResult> CheckDatabaseIntegrityAsync();
    Task<MaintenanceResult> CleanupOldDataAsync(DateTime cutoffDate);
    
    // Backup Configuration
    Task<bool> SetupScheduledBackupsAsync(BackupSchedule schedule);
    Task<BackupSchedule?> GetBackupScheduleAsync();
    Task<bool> DisableScheduledBackupsAsync();
}