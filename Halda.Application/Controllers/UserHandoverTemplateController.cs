using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class UserHandoverTemplateController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserHandoverTemplateController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index(CancellationToken cancellationToken)
        {
            try
            {
                var companyId =  User.GetCompanyId();;
                if (string.IsNullOrEmpty(companyId))
                {
                    return View("Error", "No Company ID found for the current user.");
                }

                return View();
            }
            catch (Exception ex)
            {
                return View("Error", ex.Message);
            }
        }



        //[HttpPost]
        //public async Task<IActionResult> CreateHandoverTemplate([FromBody] HandoverTemplateRequest request)
        //{
        //    if (request?.JsonData == null)
        //    {
        //        return BadRequest(new { success = false, message = "Invalid request data" });
        //    }
        //    try
        //    {
        //        // Get company ID from user claims
        //        var companyId =  User.GetCompanyId();;
        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "No Company ID found for the current user."
        //            });
        //        }
        //        // Get employee ID from cookies
        //        var employeeId = Request.Cookies["EmployeeId"]?.Trim();
        //        if (string.IsNullOrEmpty(employeeId))
        //        {
        //            return BadRequest(new
        //            {
        //                success = false,
        //                message = "Employee ID not found in cookies"
        //            });
        //        }
        //        // Deserialize the JSON data into the DTO
        //        var templateDto = JsonSerializer.Deserialize<HandoverTemplateDTO>(
        //            JsonSerializer.Serialize(request.JsonData),
        //            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        //        );
        //        // Pass the companyId along with the employeeId to the repository method
        //        var template = await _unitOfWork.userHandoverTemplateRepository.CreateHandoverTemplateAsync(templateDto, employeeId, companyId);
        //        return Ok(new
        //        {
        //            success = true,
        //            message = "Template created successfully",
        //            data = template.Id
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception
        //        return StatusCode(500, new
        //        {
        //            success = false,
        //            message = "An error occurred while creating the template",
        //            error = ex.Message
        //        });
        //    }
        //}
    }
}
