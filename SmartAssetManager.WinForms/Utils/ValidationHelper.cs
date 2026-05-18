using System.Net.Mail;

namespace SmartAssetManager.WinForms.Utils;

internal static class ValidationHelper
{
    public static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return true;
        }

        try
        {
            _ = new MailAddress(email);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static bool IsPositiveDecimal(decimal value) => value > 0;

    public static bool IsNonNegativeDecimal(decimal value) => value >= 0;

    public static bool HasValue(string? value) => !string.IsNullOrWhiteSpace(value);
}
