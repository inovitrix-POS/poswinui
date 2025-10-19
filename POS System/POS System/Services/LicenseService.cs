using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using POS_System.Models;

namespace POS_System.Services;

public class LicenseService : ILicenseService
{
    private readonly ILogger<LicenseService> _logger;
    private readonly string _licenseFilePath;
    private LicenseInfo? _cachedLicense;

    public LicenseService(ILogger<LicenseService> logger)
    {
        _logger = logger;
        _licenseFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "POSSystem", "license.dat");
    }

    public async Task<string> GenerateHardwareIdAsync()
    {
        try
        {
            var components = new StringBuilder();
            components.Append(Environment.MachineName);
            components.Append(Environment.UserName);
            components.Append(Environment.ProcessorCount);
            
            using (var sha256 = SHA256.Create())
            {
                var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(components.ToString()));
                return Convert.ToBase64String(hash)[..16];
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating hardware ID");
            return Environment.MachineName.GetHashCode().ToString("X8");
        }
    }

    public async Task<LicenseInfo> GetCurrentLicenseAsync()
    {
        if (_cachedLicense != null) return _cachedLicense;

        try
        {
            if (!File.Exists(_licenseFilePath))
            {
                return CreateTrialLicense();
            }

            var encryptedData = await File.ReadAllTextAsync(_licenseFilePath);
            var decryptedData = DecryptLicense(encryptedData);
            _cachedLicense = JsonSerializer.Deserialize<LicenseInfo>(decryptedData) ?? CreateTrialLicense();
            
            return _cachedLicense;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading license file");
            return CreateTrialLicense();
        }
    }

    public async Task<bool> ValidateLicenseAsync()
    {
        try
        {
            var license = await GetCurrentLicenseAsync();
            var hardwareId = await GenerateHardwareIdAsync();

            if (license.HardwareId != hardwareId)
            {
                _logger.LogWarning("Hardware ID mismatch");
                return false;
            }

            if (DateTime.UtcNow > license.ExpiryDate)
            {
                _logger.LogWarning("License expired");
                return false;
            }

            return license.IsActive;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating license");
            return false;
        }
    }

    public async Task<bool> ActivateLicenseAsync(string licenseKey)
    {
        try
        {
            var hardwareId = await GenerateHardwareIdAsync();
            var plan = ParseLicenseKey(licenseKey);
            
            var license = new LicenseInfo
            {
                LicenseKey = licenseKey,
                HardwareId = hardwareId,
                Plan = plan,
                ActivationDate = DateTime.UtcNow,
                ExpiryDate = GetExpiryDate(plan),
                IsActive = true,
                IsTrial = false
            };

            await SaveLicenseAsync(license);
            _cachedLicense = license;
            
            _logger.LogInformation("License activated successfully for plan {Plan}", plan);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating license");
            return false;
        }
    }

    public async Task<SubscriptionStatus> GetSubscriptionStatusAsync()
    {
        var license = await GetCurrentLicenseAsync();
        var now = DateTime.UtcNow;
        var daysRemaining = Math.Max(0, (int)(license.ExpiryDate - now).TotalDays);
        var isExpired = now > license.ExpiryDate;
        var isInGracePeriod = isExpired && (now - license.ExpiryDate).TotalDays <= 7;

        return new SubscriptionStatus
        {
            Plan = license.Plan,
            IsActive = license.IsActive && !isExpired,
            IsTrial = license.IsTrial,
            ExpiryDate = license.ExpiryDate,
            DaysRemaining = daysRemaining,
            IsExpired = isExpired,
            IsInGracePeriod = isInGracePeriod
        };
    }

    public async Task<bool> IsFeatureEnabledAsync(string featureName)
    {
        var status = await GetSubscriptionStatusAsync();
        
        if (!status.IsActive && !status.IsInGracePeriod) return false;

        return status.Plan switch
        {
            SubscriptionPlan.Trial => featureName == FeatureFlags.CorePOS || featureName == FeatureFlags.Inventory,
            SubscriptionPlan.Basic => featureName != FeatureFlags.AdvancedReports && featureName != FeatureFlags.MultiUser,
            SubscriptionPlan.Standard => featureName != FeatureFlags.MultiUser,
            SubscriptionPlan.Premium => true,
            _ => false
        };
    }

    public async Task<int> GetRemainingTrialDaysAsync()
    {
        var license = await GetCurrentLicenseAsync();
        if (!license.IsTrial) return 0;
        
        return Math.Max(0, (int)(license.ExpiryDate - DateTime.UtcNow).TotalDays);
    }

    private LicenseInfo CreateTrialLicense()
    {
        return new LicenseInfo
        {
            LicenseKey = "TRIAL",
            HardwareId = GenerateHardwareIdAsync().Result,
            Plan = SubscriptionPlan.Trial,
            ActivationDate = DateTime.UtcNow,
            ExpiryDate = DateTime.UtcNow.AddDays(14),
            IsActive = true,
            IsTrial = true
        };
    }

    private async Task SaveLicenseAsync(LicenseInfo license)
    {
        var directory = Path.GetDirectoryName(_licenseFilePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(license);
        var encrypted = EncryptLicense(json);
        await File.WriteAllTextAsync(_licenseFilePath, encrypted);
    }

    private string EncryptLicense(string data)
    {
        var key = Encoding.UTF8.GetBytes("POS_System_2024!");
        using (var aes = Aes.Create())
        {
            aes.Key = key.Length == 32 ? key : SHA256.HashData(key)[..32];
            aes.GenerateIV();
            
            using (var encryptor = aes.CreateEncryptor())
            {
                var dataBytes = Encoding.UTF8.GetBytes(data);
                var encrypted = encryptor.TransformFinalBlock(dataBytes, 0, dataBytes.Length);
                var result = new byte[aes.IV.Length + encrypted.Length];
                Array.Copy(aes.IV, 0, result, 0, aes.IV.Length);
                Array.Copy(encrypted, 0, result, aes.IV.Length, encrypted.Length);
                return Convert.ToBase64String(result);
            }
        }
    }

    private string DecryptLicense(string encryptedData)
    {
        var key = Encoding.UTF8.GetBytes("POS_System_2024!");
        var data = Convert.FromBase64String(encryptedData);
        
        using (var aes = Aes.Create())
        {
            aes.Key = key.Length == 32 ? key : SHA256.HashData(key)[..32];
            aes.IV = data[..16];
            
            using (var decryptor = aes.CreateDecryptor())
            {
                var decrypted = decryptor.TransformFinalBlock(data, 16, data.Length - 16);
                return Encoding.UTF8.GetString(decrypted);
            }
        }
    }

    private SubscriptionPlan ParseLicenseKey(string licenseKey)
    {
        return licenseKey.ToUpper() switch
        {
            var key when key.StartsWith("BASIC") => SubscriptionPlan.Basic,
            var key when key.StartsWith("STANDARD") => SubscriptionPlan.Standard,
            var key when key.StartsWith("PREMIUM") => SubscriptionPlan.Premium,
            _ => SubscriptionPlan.Trial
        };
    }

    private DateTime GetExpiryDate(SubscriptionPlan plan)
    {
        return plan switch
        {
            SubscriptionPlan.Basic => DateTime.UtcNow.AddMonths(1),
            SubscriptionPlan.Standard => DateTime.UtcNow.AddMonths(3),
            SubscriptionPlan.Premium => DateTime.UtcNow.AddYears(1),
            _ => DateTime.UtcNow.AddDays(14)
        };
    }
}