using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace SV22T1020696.Admin.AppCodes
{
    public class WebUserData
    {
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? DisplayName { get; set; }
        public string? Email { get; set; }
        public string? Photo { get; set; }
        public List<string>? Roles { get; set; }

        private List<Claim> Claims
        {
            get
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, UserId ?? ""),
                    new Claim(ClaimTypes.Name, DisplayName ?? UserName ?? ""),
                    new Claim(nameof(UserName), UserName ?? ""),
                    new Claim(nameof(DisplayName), DisplayName ?? ""),
                    new Claim(nameof(Email), Email ?? ""),
                    new Claim(nameof(Photo), Photo ?? "")
                };

                if (Roles != null)
                    foreach (var role in Roles)
                        claims.Add(new Claim(ClaimTypes.Role, role));

                return claims;
            }
        }

        public ClaimsPrincipal CreatePrincipal()
        {
            var identity = new ClaimsIdentity(Claims, CookieAuthenticationDefaults.AuthenticationScheme);
            return new ClaimsPrincipal(identity);
        }
    }

    public static class WebUserRoles
    {
        public const string Administrator = "admin";
        public const string DataManager = "datamanager";
        public const string Sales = "sales";
        public const string Customer = "customer";
        public const string Order = "order";
        public const string Product = "product";
    }

    public static class WebUserExtensions
    {
        public static WebUserData? GetUserData(this ClaimsPrincipal principal)
        {
            if (principal == null || principal.Identity == null || !principal.Identity.IsAuthenticated)
                return null;

            return new WebUserData
            {
                UserId = principal.FindFirstValue(ClaimTypes.NameIdentifier),
                UserName = principal.FindFirstValue(nameof(WebUserData.UserName)),
                DisplayName = principal.FindFirstValue(nameof(WebUserData.DisplayName)),
                Email = principal.FindFirstValue(nameof(WebUserData.Email)),
                Photo = principal.FindFirstValue(nameof(WebUserData.Photo)),
                Roles = principal.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList()
            };
        }
    }
}