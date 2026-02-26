using Halda.Core.DTO.Auth.UserMenusDTO;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace Halda.Application.AuthorizationAttribute
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class ChitraAuthorizationAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var httpContext = context.HttpContext;

            // Validate user authentication
            var user = httpContext.User;
            if (user == null || !user.Identity.IsAuthenticated)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            // SuperAdmin bypass
            if (user.IsInRole("SuperAdmin"))
                return;

            var userMenus = httpContext.Session.GetString("ProtectedMenus");
            if (string.IsNullOrEmpty(userMenus))
            {
                context.Result = new UnauthorizedResult();
                return;
            }
            var controllerName = context.RouteData.Values["controller"]?.ToString()?.ToLower();
            var actionName = context.RouteData.Values["action"]?.ToString()?.ToLower();  // Get the action name (e.g., "Create", "Edit")
           // var httpMethod = httpContext.Request.Method.ToString()?.ToLower(); ; // GET, POST, etc.
            // Decrypt and deserialize permissions
            var permissions = DeserializeUserPermissions(httpContext, userMenus);
            if (permissions == null)
            {
                context.Result = new ForbidResult();
                return;
            }

            // Find the matching permission
            var permission = permissions.FirstOrDefault(p =>
               p.Controller.Equals(controllerName, StringComparison.OrdinalIgnoreCase) &&
               p.Action.Equals(actionName, StringComparison.OrdinalIgnoreCase));
            // p.Method.Equals(httpMethod, StringComparison.OrdinalIgnoreCase));

          var Tag = permissions
         .Where(p => p.Controller.Equals(controllerName, StringComparison.OrdinalIgnoreCase) &&
                     p.Action.Equals(actionName, StringComparison.OrdinalIgnoreCase)).Select(p => p.Tag)
         .FirstOrDefault();
            //&& p.Method.Equals(httpMethod, StringComparison.OrdinalIgnoreCase))
            if (permission == null || !HasPermission(permission, Tag))
            {
                var accessDeniedPath = "/Account/AccessDenied"; // Match the configured path
                context.Result = new RedirectResult(accessDeniedPath);
            }
        }
        private List<UserMenusDTO> DeserializeUserPermissions(HttpContext context, string userMenusCookie)
        {
            try
            {
                var provider = context.RequestServices.GetService<IDataProtectionProvider>();
                if (provider == null) return null;

                var protector = provider.CreateProtector("UserMenuPermissionProtector");
                var decryptedMenus = protector.Unprotect(userMenusCookie);

                return JsonConvert.DeserializeObject<List<UserMenusDTO>>(decryptedMenus);
            }
            catch
            {
                return null; // Handle decryption or deserialization errors
            }
        }
        private bool HasPermission(UserMenusDTO permission, string tags)
        {
            // Ensure tag is lowercase for case-insensitive comparison
            var tag = tags.ToLower();
                      

                if (tag == "view")
                {
                    if (permission.View) return true;
                }
                else if (tag == "create")
                {
                    if (permission.Create) return true;
                }
                else if (tag == "edit")
                {
                    if (permission.Edit) return true;
                }
                else if (tag == "delete")
                {
                    if (permission.Delete) return true;
                }
                else if (tag == "view or create")
                {
                    if (permission.Create && permission.View) return true;
                }
                else if (tag == "view or delete")
                {
                    if (permission.View && permission.Delete) return true;
                }
                else if (tag == "create or edit")
                {
                    if (permission.Create && permission.Edit) return true;
                }
                else if (tag == "delete or edit")
                {
                    if (permission.Delete && permission.Edit) return true;
                }
                else if (tag == "create, edit and delete")
                {
                    if (permission.Create && permission.Edit && permission.Delete) return true;
                }
                else
                {
                return false;
                }

            return false;
        }        
                

    }
}