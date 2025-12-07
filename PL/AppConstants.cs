namespace PL;

/// <summary>
/// Application-wide constants and configuration values
/// Stage 5 - Temporary hardcoded values until authentication is implemented in Stage 6
/// </summary>
public static class AppConstants
{
    /// <summary>
    /// Temporary hardcoded admin ID for Stage 5 development
    /// TODO: Replace with actual authentication system in Stage 6
    /// Note: This is a valid Israeli ID that passes checksum validation
    /// </summary>
    public const int TEMP_ADMIN_ID = 123456782;

    /// <summary>
    /// Minimum password length requirement
    /// </summary>
    public const int MIN_PASSWORD_LENGTH = 6;

    /// <summary>
    /// Israeli ID number length
    /// </summary>
    public const int ISRAELI_ID_LENGTH = 9;

    /// <summary>
    /// Israeli mobile phone number length (without dashes)
    /// </summary>
    public const int ISRAELI_PHONE_LENGTH = 10;
}
