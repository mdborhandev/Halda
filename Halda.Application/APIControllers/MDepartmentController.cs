using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO.Administration;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Halda.Application.APIControllers
{
   // [ChitraAuthorization]
    public class MDepartmentController : MApiBaseController
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IFileService _fileService;

        public MDepartmentController(IUnitOfWork unitOfWork, IFileService fileService)
        {
            this.unitOfWork = unitOfWork;
            _fileService = fileService;
        }

        [HttpPost("SaveDepartmentApi")]
        public async Task<IActionResult> SaveDepartmentApi([FromBody] DepartmentDTO model, CancellationToken token)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { error = true, message = "Invalid model state", errors = ModelState });
                }

                var companyId =  User.GetCompanyId();
                var userId = User.GetUserId();

                // Check for duplicate department name within the same company
                var existingDepartment = await unitOfWork.departmentRepository.SingleOrDefaultAsync(
                    d => d,
                    token,
                    predicate: d =>
                        d.CompanyId == companyId &&
                        d.DeptName.ToLower() == model.DeptName.ToLower() &&
                        d.Id != model.Id // Exclude the current department when updating
                );

                if (existingDepartment != null)
                {
                    return BadRequest(new { error = true, message = "A department with this name already exists in the company" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.UserId = userId;

                // Map DepartmentDTO to Department entity
                var department = new Department
                {
                    Id = string.IsNullOrEmpty(model.Id) ? Guid.NewGuid().ToString() : model.Id,
                    DeptName = model.DeptName,
                    DeptCode = model.DeptCode,
                    LocalName = model.LocalName,
                    Description = model.Description,
                    Email = model.Email,
                    DeptHodId = model.DeptHodId,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = string.IsNullOrEmpty(model.Id) ? DateTime.UtcNow : null,
                    DateUpdated = !string.IsNullOrEmpty(model.Id) ? DateTime.UtcNow : null
                };

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await unitOfWork.departmentRepository.EditAsync(department);
                    await unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await unitOfWork.departmentRepository.AddAsync(department);
                    await unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetDetailDepartmentList")]
        public async Task<JsonResult> GetDetailDepartmentList(string? comId, CancellationToken token)
        {
            try
            {
                var companyId =  comId != null ? comId : User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return new JsonResult(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var departmentList = await unitOfWork.departmentRepository.GetDetailDepartmentListMobileAsync(companyId, token);

                if (departmentList == null || !departmentList.Any())
                {
                    return new JsonResult(new
                    {
                        success = false,
                        message = "No departments found for the specified Company ID."
                    });
                }

                //var totalRecordCount = await unitOfWork.departmentRepository.GetTotalRecordCountAsync(searchquery, companyId, token);
                //var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return new JsonResult(new
                {
                    success = true,
                    data = departmentList,
                });

                //return Json(new { success = true, data = employeeList });
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpGet("GetDepartments")]   
        public async Task<IActionResult> GetDepartments(CancellationToken token)
        {
            try
            {
                var companyId =  User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return NotFound("No Company ID found for the current user.");
                }
                var departmentList = await unitOfWork.departmentRepository.GetDepartmentListMobileAsync(companyId, token);

                if (departmentList == null || !departmentList.Any())
                {
                    return Ok(new List<Department>());
                }
                var newDepartmentList = departmentList.Select(x => new
                {
                    Text = x.DeptName,
                    Value = x.Id,
                }).ToList();

                return Ok(newDepartmentList);
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }




    }
}
