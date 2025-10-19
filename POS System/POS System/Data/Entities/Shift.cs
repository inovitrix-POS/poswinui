using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POS_System.Data.Entities;

public class Shift
{
    public int Id { get; set; }
    
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    
    public DateTime ShiftDate { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    
    [Column(TypeName = "decimal(4,2)")]
    public decimal PlannedHours { get; set; }
    
    [Column(TypeName = "decimal(4,2)")]
    public decimal? ActualHours { get; set; }
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal? TotalSales { get; set; }
    
    public int? TransactionCount { get; set; }
    
    [MaxLength(20)]
    public string Status { get; set; } = "Scheduled"; // Scheduled, InProgress, Completed, Cancelled
    
    [MaxLength(500)]
    public string Notes { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}