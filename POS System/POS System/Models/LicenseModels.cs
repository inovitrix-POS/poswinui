using System;

namespace POS_System.Models;

public class LicenseInfo
{
    public string LicenseKey { get; set; } = string.Empty;
    public string HardwareId { get; set; } = string.Empty;
    public SubscriptionPlan Plan { get; set; }
    public DateTime ActivationDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public bool IsActive { get; set; }
    public bool IsTrial { get; set; }
}

public class SubscriptionStatus
{
    public SubscriptionPlan Plan { get; set; }
    public bool IsActive { get; set; }
    public bool IsTrial { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int DaysRemaining { get; set; }
    public bool IsExpired { get; set; }
    public bool IsInGracePeriod { get; set; }
}

public enum SubscriptionPlan
{
    Trial = 0,
    Basic = 1,
    Standard = 2,
    Premium = 3
}

public static class FeatureFlags
{
    public const string CorePOS = "CorePOS";
    public const string Inventory = "Inventory";
    public const string Reports = "Reports";
    public const string CRM = "CRM";
    public const string EmployeeManagement = "EmployeeManagement";
    public const string PurchaseManagement = "PurchaseManagement";
    public const string AdvancedReports = "AdvancedReports";
    public const string MultiUser = "MultiUser";
}

public class ActivationResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public LicenseInfo? License { get; set; }
    public string? ErrorCode { get; set; }
}

public class ActivationRequest
{
    public string LicenseKey { get; set; } = string.Empty;
    public string HardwareId { get; set; } = string.Empty;
    public string ProductVersion { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; }
}