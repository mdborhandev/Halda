using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class Permission : BaseController
    {
        public Permission(IUnitOfWork uow, IHttpContextAccessor httpContextAccessor) : base(uow, httpContextAccessor)
        {
        }

        public IActionResult Index()
        {
            var userId = Request.Cookies["userId"];
            var comId =  User.GetCompanyId();

            // Pass userId and companyId to the view
            ViewBag.UserId = userId;
            ViewBag.CompanyId = comId;
            return View();
        }
    }
}
