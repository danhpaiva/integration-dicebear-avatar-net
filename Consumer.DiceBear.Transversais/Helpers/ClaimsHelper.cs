using System.Security.Claims;

namespace Consumer.DiceBear.Transversais.Helpers;

public static class ClaimsHelper
{
    public static string? ObterUserEmail(this ClaimsPrincipal principal)
    {
        if (principal == null)
        {
            return "";
        }

        var claim = principal.FindFirst(ClaimTypes.Email);
        return claim?.Value;
    }
}