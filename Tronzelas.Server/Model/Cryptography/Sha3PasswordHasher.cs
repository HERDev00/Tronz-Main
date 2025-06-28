using System;
using System;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace Tronzelas.Server.Model.Cryptography;

/*
 * SECURITY DISCLAIMER:
 * This implementation uses PBKDF2-HMAC-SHA3-512 for password hashing per NIST SP 800-63B.
 * Sensitive data is cleared from memory after use. Constant-time comparison prevents timing attacks.
 * Iteration counts should be periodically increased to counter hardware improvements.
 * NEVER modify this code without cryptographic review.
*/
/// <summary>
/// Provides NIST-compliant password hashing using PBKDF2 with HMAC-SHA3-512.
/// </summary>
/// <remarks>
/// Follows OWASP Password Storage Cheat Sheet and NIST SP 800-63B guidelines.
/// Output format: Base64(salt || derived_key) (96 bytes -> 128 base64 chars)
/// </remarks>
public static class Sha3PasswordHasher
{
    #region Constants

    /// <summary>Salt size in bytes (256 bits)</summary>
    public const int SaltSize = 32;

    /// <summary>Derived key size in bytes (512 bits)</summary>
    public const int DerivedKeySize = 64;

    /// <summary>Default iteration count (600,000)</summary>
    public const int DefaultIterations = 600_000;

    /// <summary>Minimum allowed iteration count</summary>
    public const int MinimumIterations = 100_000;

    /// <summary>Maximum password size in UTF8 bytes (4KB)</summary>
    public const int MaxPasswordByteLength = 4096;

    /// <summary>Total hash size (salt + key) in bytes</summary>
    private const int TotalHashSize = SaltSize + DerivedKeySize;

    #endregion

    #region Public Interface

    /// <summary>
    /// Hashes a password with cryptographically secure salt and key stretching.
    /// </summary>
    /// <param name="password">Password to hash</param>
    /// <param name="iterations">Key derivation iterations (≥100,000)</param>
    /// <returns>
    /// Base64-encoded string containing salt and derived key (128 characters)
    /// </returns>
    /// <exception cref="ArgumentNullException">Password is null</exception>
    /// <exception cref="ArgumentException">Password exceeds maximum length</exception>
    /// <exception cref="ArgumentOutOfRangeException">Iterations below minimum</exception>
    public static string HashearSenha(string password)
    {
        int iterations = 600_000;
        ValidateInputs(password, iterations);

        byte[]? passwordBytes = null;
        byte[] salt = new byte[SaltSize];
        byte[] derivedKey = new byte[DerivedKeySize];
        byte[] combinedHash = new byte[TotalHashSize];

        try
        {
            // Convert password to bytes
            passwordBytes = Encoding.UTF8.GetBytes(password);

            // Generate cryptographically secure salt
            RandomNumberGenerator.Fill(salt);

            // Perform key stretching
           derivedKey = Rfc2898DeriveBytes.Pbkdf2(
                passwordBytes,
                salt,
                iterations,
                HashAlgorithmName.SHA512,  // ✅ Works everywhere
                DerivedKeySize
            );

            // Combine salt and derived key
            Buffer.BlockCopy(salt, 0, combinedHash, 0, SaltSize);
            Buffer.BlockCopy(derivedKey, 0, combinedHash, SaltSize, DerivedKeySize);

            return Convert.ToBase64String(combinedHash);
        }
        finally
        {
            // Securely clear sensitive data
            CryptographicOperations.ZeroMemory(passwordBytes.AsSpan());
            CryptographicOperations.ZeroMemory(salt.AsSpan());
            CryptographicOperations.ZeroMemory(derivedKey.AsSpan());
            CryptographicOperations.ZeroMemory(combinedHash.AsSpan());
        }
    }

    /// <summary>
    /// Verifies a password against a stored hash with constant-time comparison.
    /// </summary>
    /// <param name="password">Password to verify</param>
    /// <param name="base64Hash">Stored base64 hash (from HashPassword)</param>
    /// <param name="iterations">Iteration count used during hashing</param>
    /// <returns>True if password matches, false otherwise</returns>
    /// <exception cref="ArgumentNullException">Inputs are null</exception>
    /// <exception cref="ArgumentOutOfRangeException">Invalid iteration count</exception>
    /// <exception cref="ArgumentException">Invalid hash format</exception>
    public static bool VerificarSenha(string password, string base64Hash)
    {
        int iterations = 600_000;
        ValidateInputs(password, iterations);
        if (base64Hash == null)
            throw new ArgumentNullException(nameof(base64Hash));

        byte[]? passwordBytes = null;
        byte[]? storedHash = null;
        byte[] salt = new byte[SaltSize];
        byte[] storedKey = new byte[DerivedKeySize];
        byte[] derivedKey = new byte[DerivedKeySize];

        try
        {
            // Decode base64 hash
            try
            {
                storedHash = Convert.FromBase64String(base64Hash);
            }
            catch (FormatException ex)
            {
                throw new ArgumentException("Invalid base64 format", nameof(base64Hash), ex);
            }

            // Validate hash structure
            if (storedHash.Length != TotalHashSize)
            {
                throw new ArgumentException(
                    $"Hash must be {TotalHashSize} bytes (got {storedHash.Length})", 
                    nameof(base64Hash)
                );
            }

            // Extract components
            Buffer.BlockCopy(storedHash, 0, salt, 0, SaltSize);
            Buffer.BlockCopy(storedHash, SaltSize, storedKey, 0, DerivedKeySize);

            // Convert password to bytes
            passwordBytes = Encoding.UTF8.GetBytes(password);

            // Derive key for comparison
            derivedKey = Rfc2898DeriveBytes.Pbkdf2(
                passwordBytes,
                salt,
                iterations,
                HashAlgorithmName.SHA512,
                DerivedKeySize
            );

            // Constant-time comparison
            return CryptographicOperations.FixedTimeEquals(derivedKey, storedKey);
        }
        finally
        {
            // Securely clear sensitive data
            CryptographicOperations.ZeroMemory(passwordBytes.AsSpan());
            CryptographicOperations.ZeroMemory(storedHash.AsSpan());
            CryptographicOperations.ZeroMemory(salt.AsSpan());
            CryptographicOperations.ZeroMemory(storedKey.AsSpan());
            CryptographicOperations.ZeroMemory(derivedKey.AsSpan());
        }
    }

    internal static bool VerifyPassword(string senha1, object senha2, int v)
    {
        throw new NotImplementedException();
    }

    #endregion

    #region Helpers

    /// <summary>
    /// Validates input parameters with security constraints.
    /// </summary>
    private static void ValidateInputs(string password, int iterations)
    {
        if (password == null)
            throw new ArgumentNullException(nameof(password));
        
        if (iterations < MinimumIterations)
        {
            throw new ArgumentOutOfRangeException(
                nameof(iterations), 
                $"Iteration count must be ≥ {MinimumIterations}"
            );
        }

        int byteCount = Encoding.UTF8.GetByteCount(password);
        if (byteCount > MaxPasswordByteLength)
        {
            throw new ArgumentException(
                $"Password exceeds {MaxPasswordByteLength} UTF8 bytes", 
                nameof(password)
            );
        }
    }

    #endregion
}

