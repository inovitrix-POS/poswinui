using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POS_System.Data.Entities;

public class Employee
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    
    [Required]
    [MaxLength(50)]
    public string EmployeeCode { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string Department { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string Position { get; set; } = string.Empty;
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal BaseSalary { get; set; }
    
    [Column(TypeName = "decimal(5,2)")]
    public decimal CommissionRate { get; set; }
    
    public DateTime HireDate { get; set; } = DateTime.UtcNow;
    public DateTime? TerminationDate { get; set; }
    
    [MaxLength(500)]
    public string Notes { get; set; } = string.Empty;
    
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<Shift> Shifts { get; set; } = new List<Shift>();
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}