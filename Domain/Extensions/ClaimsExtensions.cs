using System.Security.Claims;

namespace Domain.Extensions;

public static class ClaimsExtensions
{
    public static string? GetUserId(this ClaimsPrincipal principal)
    {
        if (principal == null) return null;
        
        var claim = principal.FindFirst(ClaimTypes.NameIdentifier);
        if (claim == null) return null;
        
        return claim.Value;
    }
    
    public static Guid? GetUserIdAsGuid(this ClaimsPrincipal principal)
    {
        if (principal == null) return null;
        
        var claim = principal.FindFirst(ClaimTypes.NameIdentifier);
        if (claim == null) return null;

        if (Guid.TryParse(claim.Value, out var result))
            return result;

        return null;
    }
}