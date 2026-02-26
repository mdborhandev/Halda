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
    //[ChitraAuthorization]
    public class MDesignationController : MApiBaseController
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IFileService _fileService;

        public MDesignationController(IUnitOfWork unitOfWork, IFileService fileService)
        {
            this.unitOfWork = unitOfWork;
            _fileService = fileService;
        }

        [HttpPost("SaveDesignationApi")]
        public async Task<IActionResult> SaveDesignationApi([FromBody] DesignationDTO model, CancellationToken token)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { error = true, message = "Invalid model state", errors = ModelState });
            }

            try
            {
                var companyId =  User.GetCompanyId();
                var userId = User.GetUserId();

                // Check for duplicate department name within the same company
                var existingDesignation = await unitOfWork.designationRepository.SingleOrDefaultAsync(
                    d => d,
                    token,
                    predicate: d =>
                        d.CompanyId == companyId &&
                        d.DepartmentId == model.DepartmentId &&
                        d.DesigName.ToLower() == model.DesigName.ToLower()
                );

                if (existingDesignation != null)
                {
                    return BadRequest(new { error = true, message = "A designation with this name already exists in the company" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.UserId = userId;

                // Map DepartmentDTO to Department entity
                var designation = new Designation
                {
                    //Id = string.IsNullOrEmpty(model.Id) ? Guid.NewGuid().ToString() : model.Id,
                    DesigName = model.DesigName,
                    DesigCode = model.DesigCode,
                    LocalName = model.LocalName,
                    DepartmentId = model.DepartmentId,
                    GradeId = model.GradeId,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = string.IsNullOrEmpty(model.Id) ? DateTime.UtcNow : null,
                    DateUpdated = !string.IsNullOrEmpty(model.Id) ? DateTime.UtcNow : null
                };

                await unitOfWork.designationRepository.AddAsync(designation);
                await unitOfWork.SaveAsync(token);
                return Ok(new { error = false, message = "Saved successfully" });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred while saving the designation" });
            }
        }

        [HttpGet]
        [Route("GetDesignationList")]

        public async Task<JsonResult> GetDesignationListM(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
        {
            try
            {
                var companyId =  User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return new JsonResult(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var desgList = await unitOfWork.designationRepository.GetDesignationListAsync(searchquery, companyId, token, page, (int)size);

                if (desgList == null || !desgList.Any())
                {
                    return new JsonResult(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                var totalRecordCount = await unitOfWork.designationRepository.GetTotalRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling(totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return new JsonResult(new
                {
                    success = true,
                    data = desgList,
                    totalRecordCount,
                    pageCount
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

        [HttpGet]
        [Route("GetDepartmentWithDesignations")]
        public async Task<IActionResult> GetDepartmentWithDesignationsM(CancellationToken token)
        {
            try
            {
                var companyId =  User.GetCompanyId();


                // if (string.IsNullOrEmpty(companyId))
                // {
                //     return BadRequest(new { success = false, message = "No Company ID found for the current user." });
                // }


                var departments = await unitOfWork.departmentRepository.GetDepartmentsByCompanyIdAsync(companyId!);

                if (departments == null || !departments.Any())
                {
                    return NotFound(new { success = false, message = "No departments found for the specified Company ID." });
                }


                var result = new List<object>();


                foreach (var dept in departments)
                {

                    var designations = await unitOfWork.designationRepository.GetDesignationsByDepartmentAsync(dept.Id, companyId!, token);


                    var deptWithDesignations = new
                    {
                        departmentId = dept.Id,
                        departmentName = dept.DeptName,
                        departmentCode = dept.DeptCode,
                        localName = dept.LocalName,
                        description = dept.Description,
                        email = dept.Email,
                        deptHodId = dept.DeptHodId,
                        designations = designations.Select(d => new
                        {
                            designationId = d.Id,
                            designationName = d.DesigName,
                            designationCode = d.DesigCode,
                            localName = d.LocalName,
                            gradeId = d.GradeId,
                        }).ToList()
                    };

                    result.Add(deptWithDesignations);
                }

                return Ok(new
                {
                    success = true,
                    data = result
                });
            }
            catch (OperationCanceledException ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while processing your request." });
            }
        }

        [HttpPost]
        [Route("DeleteDepartmen")]
        public async Task<IActionResult> DeleteDepartmentM([FromBody] string departmentId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(departmentId))
            {
                return BadRequest(new { success = false, message = "Department ID is required" });
            }

            try
            {
                var companyId =  User.GetCompanyId();

                // First check if department exists
                var department = await unitOfWork.departmentRepository.SingleOrDefaultAsync(
                    d => d,
                    token,
                    predicate: d => d.Id == departmentId && d.CompanyId == companyId
                );

                if (department == null)
                {
                    return NotFound(new { success = false, message = "Department not found" });
                }

                // Get all designations for this department
                var designations = await unitOfWork.designationRepository.GetDesignationsByDepartmentAsync(
                    departmentId,
                    companyId!,
                    token
                );

                // Delete all designations first
                if (designations.Any())
                {
                    foreach (var designation in designations)
                    {
                        await unitOfWork.designationRepository.RemoveAsync(designation);
                    }
                }

                // Then delete the department
                await unitOfWork.departmentRepository.RemoveAsync(department);

                // Save all changes
                await unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    success = true,
                    message = "Department and associated designations deleted successfully"
                });
            }
            catch (OperationCanceledException ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
           
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.InnerException });
            }
        }
        [HttpGet("GetSimpleDesignationList")]
        public async Task<JsonResult> GetSimpleDesignationListM(string? comId, CancellationToken token, string searchquery = "")
        {
            try
            {
                //var companyId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.CompanyId)?.Value;
                //var userId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.CreatedByUserId)?.Value;

                var companyId = comId != null ? comId : User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return new JsonResult(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var desgList = await unitOfWork.designationRepository.GetSimpleDesignationListAsync(searchquery, companyId, token);

                if (desgList == null || !desgList.Any())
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
                    data = desgList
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


        [HttpPost]
        [Route("UpdateDesignationApi")]
        public async Task<IActionResult> UpdateDesignationApi([FromBody] DesignationDTO model, CancellationToken token)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { error = true, message = "Invalid model state", errors = ModelState });
            }

            if (string.IsNullOrEmpty(model.Id))
            {
                return BadRequest(new { error = true, message = "Designation ID is required for update" });
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                // Find existing designation
                var existingDesignation = await unitOfWork.designationRepository.SingleOrDefaultAsync(
                    d => d,
                    token,
                    predicate: d => d.Id == model.Id && d.CompanyId == companyId
                );

                if (existingDesignation == null)
                {
                    return NotFound(new { error = true, message = "Designation not found" });
                }

                // Check for duplicate designation name within the same department
                var duplicateDesignation = await unitOfWork.designationRepository.SingleOrDefaultAsync(
                    d => d,
                    token,
                    predicate: d =>
                        d.CompanyId == companyId &&
                        d.DepartmentId == model.DepartmentId &&
                        d.DesigName.ToLower() == model.DesigName.ToLower() &&
                        d.Id != model.Id
                );

                if (duplicateDesignation != null)
                {
                    return BadRequest(new { error = true, message = "A designation with this name already exists in the company" });
                }

                // Update existing designation
                existingDesignation.DesigName = model.DesigName;
                existingDesignation.DesigCode = model.DesigCode;
                existingDesignation.LocalName = model.LocalName;
                existingDesignation.DepartmentId = model.DepartmentId;
                existingDesignation.GradeId = model.GradeId;
                existingDesignation.DateUpdated = DateTime.UtcNow;

                await unitOfWork.designationRepository.EditAsync(existingDesignation);
                await unitOfWork.SaveAsync(token);

                return Ok(new { error = false, message = "Designation updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred while updating the designation" });
            }
        }

        [HttpPost("DeleteDesignation")]
        public async Task<IActionResult> DeleteDesignationM([FromBody] string designationId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(designationId))
            {
                return BadRequest(new { success = false, message = "Designation ID is required" });
            }

            try
            {
                var companyId = User.GetCompanyId();

                // First check if designation exists
                var designation = await unitOfWork.designationRepository.SingleOrDefaultAsync(
                    d => d,
                    token,
                    predicate: d => d.Id == designationId && d.CompanyId == companyId
                );

                if (designation == null)
                {
                    return NotFound(new { success = false, message = "Designation not found" });
                }

                var employeesWithDesignation = await unitOfWork.employeeRepository.GetAsync(token,filter: e => e.DesignationId == designationId);
                
                if (employeesWithDesignation != null && employeesWithDesignation.Any())
                {
                    return BadRequest(new { 
                        success = false, 
                        message = $"{employeesWithDesignation} employee are currently assigned to this designation. Cannot delete." 
                    });
                }

                // Delete the designation
                await unitOfWork.designationRepository.RemoveAsync(designation);
                await unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    success = true,
                    message = "Designation deleted successfully"
                });
            }
            catch (OperationCanceledException ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while processing your request"
                });
            }
        }

        [HttpPost("UpdateDepartment")]
        public async Task<IActionResult> UpdateDepartmentM([FromBody] DepartmentDTO model, CancellationToken token)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Invalid model state", errors = ModelState });
            }

            if (string.IsNullOrEmpty(model.Id))
            {
                return BadRequest(new { success = false, message = "Department ID is required for update" });
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                // Find existing department
                var existingDepartment = await unitOfWork.departmentRepository.SingleOrDefaultAsync(
                    d => d,
                    token,
                    predicate: d => d.Id == model.Id && d.CompanyId == companyId
                );

                if (existingDepartment == null)
                {
                    return NotFound(new { success = false, message = "Department not found" });
                }

                // Check for duplicate department name within the same company
                var duplicateDepartment = await unitOfWork.departmentRepository.SingleOrDefaultAsync(
                    d => d,
                    token,
                    predicate: d =>
                        d.CompanyId == companyId &&
                        d.DeptName.ToLower() == model.DeptName.ToLower() &&
                        d.Id != model.Id
                );

                if (duplicateDepartment != null)
                {
                    return BadRequest(new { success = false, message = "A department with this name already exists in the company" });
                }

                // Update existing department
                existingDepartment.DeptName = model.DeptName;
                existingDepartment.DeptCode = model.DeptCode;
                existingDepartment.LocalName = model.LocalName;
                existingDepartment.Description = model.Description;
                existingDepartment.Email = model.Email;
                existingDepartment.DeptHodId = model.DeptHodId;
                existingDepartment.DateUpdated = DateTime.UtcNow;

                await unitOfWork.departmentRepository.EditAsync(existingDepartment);
                await unitOfWork.SaveAsync(token);

                return Ok(new { 
                    success = true, 
                    message = "Department updated successfully",
                    data = new {
                        existingDepartment.Id,
                        existingDepartment.DeptName,
                        existingDepartment.DeptCode,
                        existingDepartment.LocalName
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while updating the department" });
            }
        }
   
   
    }
}
