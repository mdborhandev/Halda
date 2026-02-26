using Halda.Application.AuthorizationAttribute;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class ProcessSetupController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.CompanyId = User?.FindFirst("CompanyId")?.Value ?? "defaultCompanyId";
            return View();
        }
    }
}
