using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.DataAccess.Repositories;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Halda.Application.APIControllers
{
   // [ChitraAuthorization]
    public class MTeamController : MApiBaseController
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IFileService _fileService;

        public MTeamController(IUnitOfWork unitOfWork, IFileService fileService)
        {
            this.unitOfWork = unitOfWork;
            _fileService = fileService;
        }

        [HttpGet]
        [Route("GetTeamMemberList")]
        public async Task<JsonResult> GetTeamMemberList(string? departmentId, string employeeId, string searchquery = "")
        {
            try
            {
                var companyId =  User.GetCompanyId();
                var userId = User.GetUserId();

                //var companyId = "d5ba21d9-e99c-46a5-8ab0-191039dc4e06";
                //var userId = "a605e7ca-e449-440f-816a-6016b9d52322";

                if (string.IsNullOrEmpty(companyId))
                {
                    return new JsonResult(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var employeeList = await unitOfWork.teamMemberRepository.GetTeamMemberListbyApp(searchquery, departmentId, employeeId, companyId, userId, CancellationToken.None);

                if (employeeList == null || !employeeList.Any())
                {
                    return new JsonResult(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                // Return the employee list and pagination info in JSON format
                return new JsonResult(new
                {
                    success = true,
                    data = employeeList.ToList()

                });

                //return Json(new { success = true, data = employeeList });
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
