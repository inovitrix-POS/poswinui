using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace POS_System.Data.Entities;

public class Role
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;
    
    public string Permissions { get; set; } = string.Empty; // JSON string of permissions
    
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<User> Users { get; set; } = new List<User>();
}