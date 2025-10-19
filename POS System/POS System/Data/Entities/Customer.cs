using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace POS_System.Data.Entities;

/// <summary>
/// Represents a customer in the POS system
/// </summary>
public class Customer
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(15)]
    public string? Phone { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(200)]
    public string? Address { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public DateTime? Anniversary { get; set; }

    public decimal LoyaltyPoints { get; set; } = 0;

    public decimal TotalSpent { get; set; } = 0;

    public int TotalVisits { get; set; } = 0;

    public DateTime LastVisit { get; set; } = DateTime.Now;

    [StringLength(50)]
    public string CustomerGroup { get; set; } = "Regular";

    [StringLength(500)]
    public string? Notes { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    // Navigation properties
    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
}