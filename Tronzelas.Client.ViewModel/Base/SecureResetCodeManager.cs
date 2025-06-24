using System;
using System.Security.Cryptography;
using System.Text;

namespace Tronzelas.Client.ViewModel.Base;

// Add to your existing class
public static class SecureResetCodeManager
{

    #region Secure Password Reset Code

    /// <summary>
    /// Generates a cryptographically secure 6-digit numeric code for password resets
    /// </summary>
    /// <returns>6-digit code as string</returns>
    /// <remarks>
    /// Security properties:
    /// - Uses cryptographic-grade RNG (RandomNumberGenerator)
    /// - Suitable for SMS transmission
    /// - Short-lived (must be combined with expiration)
    /// - Requires rate limiting on verification attempts
    /// </remarks>
    public static string GenerateNumericResetCode()
    {
        // Generate 4 random bytes (32 bits)
        byte[] randomBytes = RandomNumberGenerator.GetBytes(4);
        
        // Convert to unsigned 32-bit integer
        uint numericValue = BitConverter.ToUInt32(randomBytes);
        
        // Reduce to 6-digit range (000000-999999)
        return (numericValue % 1_000_000).ToString("D6");
    }

    /// <summary>
    /// Verifies a reset code with constant-time comparison and expiration check
    /// </summary>
    /// <param name="providedCode">User-submitted code</param>
    /// <param name="storedCode">Reference code stored in database</param>
    /// <param name="expirationTime">UTC time when code expires</param>
    /// <returns>True if valid and not expired</returns>
    #endregion

    private const string ResetCodeKeyPrefix = "reset_code_";
    private const string ExpirationKeyPrefix = "reset_exp_";

    /// <summary>
    /// Generates and stores a secure 6-digit reset code for a user
    /// </summary>
    /// <param name="userId">User identifier</param>
    /// <param name="validForMinutes">Expiration time (default 15 min)</param>
    /// <returns>6-digit reset code</returns>
    public static async Task<string> GenerateAndStoreResetCodeAsync(int validForMinutes = 15)
    {
        // Generate secure code
        string resetCode = GenerateNumericResetCode();
        
        // Calculate expiration
        DateTime expiration = DateTime.UtcNow.AddMinutes(validForMinutes);
        
        // Store securely with user-specific keys
        await SecureStorage.SetAsync($"{ResetCodeKeyPrefix}", resetCode);
        await SecureStorage.SetAsync($"{ExpirationKeyPrefix}", expiration.Ticks.ToString());
        
        return resetCode;
    }

    /// <summary>
    /// Verifies a reset code with constant-time comparison
    /// </summary>
    /// <returns>True if valid, false if invalid or expired</returns>
    public static async Task<bool> VerifyResetCodeAsync(string userId, string providedCode)
    {
        try
        {
            // Retrieve stored values
            string storedCode = await SecureStorage.GetAsync($"{ResetCodeKeyPrefix}{userId}") ?? string.Empty;
            string expirationTicks = await SecureStorage.GetAsync($"{ExpirationKeyPrefix}{userId}") ?? string.Empty;

            // Validate existence
            if (string.IsNullOrEmpty(storedCode)) return false;
            if (string.IsNullOrEmpty(expirationTicks)) return false;
            
            // Check expiration
            if (!long.TryParse(expirationTicks, out long ticks)) return false;
            if (DateTime.UtcNow > new DateTime(ticks, DateTimeKind.Utc))
            {
                await ClearUserCodes(userId);
                return false;
            }

            // Constant-time comparison
            return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(providedCode),
                Encoding.UTF8.GetBytes(storedCode)
            );
        }
        finally
        {
            // Always clear after verification attempt
            await ClearUserCodes(userId);
        }
    }

    private static Task ClearUserCodes(string userId)
    {
        SecureStorage.Remove($"{ResetCodeKeyPrefix}{userId}");
        SecureStorage.Remove($"{ExpirationKeyPrefix}{userId}");
        return Task.CompletedTask;
    }
}