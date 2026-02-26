using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class EmpSkillController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public EmpSkillController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> SearchSkill(string searchTerm, string selectedvalue, CancellationToken token)
        {
            try
            {
                var companyId =  User.GetCompanyId();;

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                var designations = await _unitOfWork.empSkillRepository.GetAllSkill(searchTerm, companyId, selectedvalue, token);

                // Return the search result in the response
                return Ok(designations);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }
    }
}
