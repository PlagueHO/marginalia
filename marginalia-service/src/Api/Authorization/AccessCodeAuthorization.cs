using System.Security.Cryptography;
using System.Text;

namespace Marginalia.Api.Authorization;

internal static class AccessCodeAuthorization
{
    internal static bool IsAuthorized(HttpRequest request, string? accessCode)
    {
        if (string.IsNullOrEmpty(accessCode))
        {
            return true;
        }

        var providedCode = request.Headers["X-Access-Code"].ToString();
        return !string.IsNullOrEmpty(providedCode) &&
            CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(accessCode),
                Encoding.UTF8.GetBytes(providedCode));
    }
}
