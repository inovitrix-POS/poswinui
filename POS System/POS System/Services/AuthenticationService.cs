using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using POS_System.Data.Entities;
using POS_System.Data.Repositories;

namespace POS_System.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AuthenticationService> _logger;
    private User? _currentUser;

    public AuthenticationService(IUnitOfWork unitOfWork, ILogger<AuthenticationService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public bool IsAuthenticated => _currentUser != null;
    public User? CurrentUser => _currentUser;

    public async Task<User?> AuthenticateAsync(string username, string password)
    {
        try
        {
            var user = await _unitOfWork.Users.FirstOrDefaultAsync(u => 
                u.Username == username && u.IsActive);

            if (user == null)
            {
                _logger.LogWarning("Authentication failed: User {Username} not found", username);
                return null;
            }

            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                _logger.LogWarning("Authentication failed: Invalid password for user {Username}", username);
                return null;
            }

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            _currentUser = user;
            _logger.LogInformation("User {Username} authenticated successfully", username);

            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during authentication for user {Username}", username);
            return null;
        }
    }

    public async Task<User?> GetCurrentUserAsync()
    {
        if (_currentUser == null) return null;

        // Refresh user data from database
        _currentUser = await _unitOfWork.Users.GetByIdAsync(_currentUser.Id);
        return _currentUser;
    }

    public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        try
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return false;

            if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
                return false;

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Password changed for user {UserId}", userId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error changing password for user {UserId}", userId);
            return false;
        }
    }

    public Task LogoutAsync()
    {
        if (_currentUser != null)
        {
            _logger.LogInformation("User {Username} logged out", _currentUser.Username);
            _currentUser = null;
        }
        return Task.CompletedTask;
    }

    public async Task<bool> HasPermissionAsync(string permission)
    {
        if (_currentUser?.Role == null) return false;

        try
        {
            var permissions = JsonSerializer.Deserialize<Dictionary<string, bool>>(_currentUser.Role.Permissions);
            return permissions?.GetValueOrDefault(permission, false) ?? false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking permission {Permission} for user {UserId}", permission, _currentUser.Id);
            return false;
        }
    }
}