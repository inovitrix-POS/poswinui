using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using POS_System.Models;

namespace POS_System.Services;

public class ActivationService : IActivationService
{
    private readonly ILicenseService _licenseService;
    private readonly ILogger<ActivationService> _logger;
    private readonly HttpClient _httpClient;
    private const string ActivationApiUrl = "https://api.inovitrix.com/pos/activate";

    public ActivationService(ILicenseService licenseService, ILogger<ActivationService> logger, HttpClient httpClient)
    {
        _licenseService = licenseService;
        _logger = logger;
        _httpClient = httpClient;
    }

    public async Task<ActivationResult> ActivateOnlineAsync(string licenseKey)
    {
        try
        {
            var hardwareId = await _licenseService.GenerateHardwareIdAsync();
            var request = new ActivationRequest
            {
                LicenseKey = licenseKey,
                HardwareId = hardwareId,
                ProductVersion = "1.0.0",
                RequestDate = DateTime.UtcNow
            };

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync(ActivationApiUrl, content);
                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<ActivationResult>(responseJson);
                    
                    if (result?.Success == true && result.License != null)
                    {
                        await SaveActivatedLicense(result.License);
                        _logger.LogInformation("Online activation successful for license {LicenseKey}", licenseKey);
                        return result;
                    }
                }
            }
            catch (HttpRequestException)
            {
                // Network error - fall back to offline activation
                _logger.LogWarning("Network error during online activation, falling back to offline");
            }

            // Fallback to local activation for demo purposes
            return await ActivateLocallyAsync(licenseKey, hardwareId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during online activation");
            return new ActivationResult
            {
                Success = false,
                Message = "Activation failed due to an error",
                ErrorCode = "ACTIVATION_ERROR"
            };
        }
    }

    public async Task<ActivationResult> ActivateOfflineAsync(string activationCode)
    {
        try
        {
            // Parse activation code (format: LICENSE-HARDWARE-SIGNATURE)
            var parts = activationCode.Split('-');
            if (parts.Length != 3)
            {
                return new ActivationResult
                {
                    Success = false,
                    Message = "Invalid activation code format",
                    ErrorCode = "INVALID_CODE"
                };
            }

            var licenseKey = parts[0];
            var expectedHardwareId = parts[1];
            var signature = parts[2];

            var currentHardwareId = await _licenseService.GenerateHardwareIdAsync();
            if (expectedHardwareId != currentHardwareId)
            {
                return new ActivationResult
                {
                    Success = false,
                    Message = "Activation code is not valid for this device",
                    ErrorCode = "HARDWARE_MISMATCH"
                };
            }

            // Validate signature (simplified for demo)
            if (!ValidateSignature(licenseKey, expectedHardwareId, signature))
            {
                return new ActivationResult
                {
                    Success = false,
                    Message = "Invalid activation code signature",
                    ErrorCode = "INVALID_SIGNATURE"
                };
            }

            return await ActivateLocallyAsync(licenseKey, currentHardwareId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during offline activation");
            return new ActivationResult
            {
                Success = false,
                Message = "Offline activation failed",
                ErrorCode = "OFFLINE_ERROR"
            };
        }
    }

    public async Task<bool> DeactivateLicenseAsync()
    {
        try
        {
            var license = await _licenseService.GetCurrentLicenseAsync();
            if (license.IsTrial)
            {
                return false; // Cannot deactivate trial
            }

            // Mark license as inactive
            license.IsActive = false;
            await SaveActivatedLicense(license);

            _logger.LogInformation("License deactivated successfully");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating license");
            return false;
        }
    }

    public async Task<bool> TransferLicenseAsync(string newHardwareId)
    {
        try
        {
            var license = await _licenseService.GetCurrentLicenseAsync();
            if (license.IsTrial)
            {
                return false; // Cannot transfer trial
            }

            // Update hardware ID
            license.HardwareId = newHardwareId;
            await SaveActivatedLicense(license);

            _logger.LogInformation("License transferred to new hardware ID");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error transferring license");
            return false;
        }
    }

    public async Task<string> GenerateActivationRequestAsync(string licenseKey)
    {
        try
        {
            var hardwareId = await _licenseService.GenerateHardwareIdAsync();
            var request = new ActivationRequest
            {
                LicenseKey = licenseKey,
                HardwareId = hardwareId,
                ProductVersion = "1.0.0",
                RequestDate = DateTime.UtcNow
            };

            var json = JsonSerializer.Serialize(request);
            var encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
            
            _logger.LogInformation("Activation request generated for license {LicenseKey}", licenseKey);
            return encoded;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating activation request");
            return string.Empty;
        }
    }

    private async Task<ActivationResult> ActivateLocallyAsync(string licenseKey, string hardwareId)
    {
        try
        {
            var success = await _licenseService.ActivateLicenseAsync(licenseKey);
            if (success)
            {
                var license = await _licenseService.GetCurrentLicenseAsync();
                return new ActivationResult
                {
                    Success = true,
                    Message = "License activated successfully",
                    License = license
                };
            }

            return new ActivationResult
            {
                Success = false,
                Message = "Invalid license key",
                ErrorCode = "INVALID_LICENSE"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in local activation");
            return new ActivationResult
            {
                Success = false,
                Message = "Local activation failed",
                ErrorCode = "LOCAL_ERROR"
            };
        }
    }

    private async Task SaveActivatedLicense(LicenseInfo license)
    {
        // This would typically save through the license service
        // For now, we'll use the existing activation method
        await _licenseService.ActivateLicenseAsync(license.LicenseKey);
    }

    private bool ValidateSignature(string licenseKey, string hardwareId, string signature)
    {
        // Simplified signature validation for demo
        var expectedSignature = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{licenseKey}{hardwareId}POS_System_2024!"))[..8];
        return signature == expectedSignature;
    }
}