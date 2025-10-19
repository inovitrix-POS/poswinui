using System;
using System.Threading.Tasks;
using POS_System.Models;

namespace POS_System.Services;

public interface ILicenseService
{
    Task<string> GenerateHardwareIdAsync();
    Task<LicenseInfo> GetCurrentLicenseAsync();
    Task<bool> ValidateLicenseAsync();
    Task<bool> ActivateLicenseAsync(string licenseKey);
    Task<SubscriptionStatus> GetSubscriptionStatusAsync();
    Task<bool> IsFeatureEnabledAsync(string featureName);
    Task<int> GetRemainingTrialDaysAsync();
}