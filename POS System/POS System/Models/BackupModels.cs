using System;
using System.Collections.Generic;

namespace POS_System.Models;

/// <summary>
/// Types of backup operations
/// </summary>
public enum BackupType
{
    Full,
    Incremental,
    Manual
}

/// <summary>
/// Backup operation result
/// </summary>
public class BackupResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? BackupPath { get; set; }
    public long BackupSize { get; set; }
    public DateTime CreatedAt { get; set; }
    public TimeSpan Duration { get; set; }
    public string? ErrorDetails { get; set; }
}

/// <summary>
/// Backup information record
/// </summary>
public class BackupInfo
{
    public string BackupPath { get; set; } = string.Empty;
    public BackupType BackupType { get; set; }
    public long FileSize { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsEncrypted { get; set; }
    public bool IsCompressed { get; set; }
    public string Description { get; set; } = string.Empty;
}

/// <summary>
/// Backup schedule configuration
/// </summary>
public class BackupSchedule
{
    public bool IsEnabled { get; set; }
    public BackupFrequency Frequency { get; set; }
    public TimeSpan ScheduledTime { get; set; }
    public string BackupDirectory { get; set; } = string.Empty;
    public int RetentionDays { get; set; } = 30;
    public bool CompressBackups { get; set; } = true;
    public bool EncryptBackups { get; set; } = true;
}

/// <summary>
/// Backup frequency options
/// </summary>
public enum BackupFrequency
{
    Daily,
    Weekly,
    Monthly
}

/// <summary>
/// Data export request
/// </summary>
public class ExportRequest
{
    public ExportType ExportType { get; set; }
    public ExportFormat Format { get; set; }
    public string OutputPath { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public List<string> IncludeFields { get; set; } = new();
    public Dictionary<string, object> Filters { get; set; } = new();
}

/// <summary>
/// Data export types
/// </summary>
public enum ExportType
{
    Sales,
    Products,
    Customers,
    Inventory,
    Financial,
    All
}

/// <summary>
/// Export file formats
/// </summary>
public enum ExportFormat
{
    CSV,
    Excel,
    JSON,
    PDF
}

/// <summary>
/// Export operation result
/// </summary>
public class ExportResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? OutputPath { get; set; }
    public int RecordCount { get; set; }
    public long FileSize { get; set; }
    public string? ErrorDetails { get; set; }
}

/// <summary>
/// Data import request
/// </summary>
public class ImportRequest
{
    public ImportType ImportType { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public bool ValidateData { get; set; } = true;
    public bool SkipDuplicates { get; set; } = true;
    public Dictionary<string, string> FieldMapping { get; set; } = new();
}

/// <summary>
/// Data import types
/// </summary>
public enum ImportType
{
    Products,
    Customers,
    Suppliers,
    Categories
}

/// <summary>
/// Import operation result
/// </summary>
public class ImportResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int ProcessedRecords { get; set; }
    public int ImportedRecords { get; set; }
    public int SkippedRecords { get; set; }
    public int ErrorRecords { get; set; }
    public List<string> ValidationErrors { get; set; } = new();
    public string? ErrorDetails { get; set; }
}

/// <summary>
/// Database maintenance result
/// </summary>
public class MaintenanceResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public Dictionary<string, object> Statistics { get; set; } = new();
    public TimeSpan Duration { get; set; }
    public string? ErrorDetails { get; set; }
}