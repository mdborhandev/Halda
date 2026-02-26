using Halda.Core.Const;
using System.Security.Claims;

namespace Halda.Application.Handler
{
    public static class ClaimsPrincipalExtensions
    {
        public static string? GetCompanyId(this ClaimsPrincipal user)
        {
            
            return user?.Claims.FirstOrDefault(x => x.Type == ChitraClaim.CompanyId)?.Value;
        }
        public static string? GetUserId(this ClaimsPrincipal user)
        {

            return user?.Claims.FirstOrDefault(x => x.Type == ChitraClaim.UserId)?.Value;
        }

        public static string? GetUserName(this ClaimsPrincipal user)
        {

            return user?.Claims.FirstOrDefault(x => x.Type == ChitraClaim.UserName)?.Value;
        }
        public static string? GetFullName(this ClaimsPrincipal user)
        {

            return user?.Claims.FirstOrDefault(x => x.Type == ChitraClaim.FullName)?.Value;
        }
        public static   string? GetEmployeeId(this HttpRequest request)
        {
            if (request.Cookies.TryGetValue("EmployeeId", out var value))
            {
                return value;
            }

            return null;
        }
    }
}
