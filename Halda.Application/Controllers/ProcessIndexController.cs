using Halda.Application.AuthorizationAttribute;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class ProcessIndexController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
