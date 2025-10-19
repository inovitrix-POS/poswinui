using System.Threading.Tasks;
using POS_System.Models;

namespace POS_System.Services;

public interface IActivationService
{
    Task<ActivationResult> ActivateOnlineAsync(string licenseKey);
    Task<ActivationResult> ActivateOfflineAsync(string activationCode);
    Task<bool> DeactivateLicenseAsync();
    Task<bool> TransferLicenseAsync(string newHardwareId);
    Task<string> GenerateActivationRequestAsync(string licenseKey);
}