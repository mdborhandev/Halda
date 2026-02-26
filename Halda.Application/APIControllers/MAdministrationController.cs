using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Models;
using Halda.Core.Models.Attendance;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Halda.Application.APIControllers
{
    //[ChitraAuthorization]
    public class MAdministrationController : MApiBaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public MAdministrationController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost("SaveCommonData")]
        public async Task<IActionResult> SaveCommonData([FromBody] VariableData model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Common data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                // Check if the Type is not "Overtime Range"
                if (model.Type.ToLower() != "overtime range")
                {
                    var existingGrade = await _unitOfWork.variableRepository.SingleOrDefaultAsync(
                        g => g,
                        token,
                        predicate: g =>
                            g.CompanyId == companyId &&
                            g.Type.ToLower() == model.Type.ToLower() &&  // Check for the same Type
                            g.Value.ToLower() == model.Value.ToLower() && // Check for the same Value
                            g.Id != model.Id // Exclude the current grade when updating
                    );

                    if (existingGrade != null)
                    {
                        return BadRequest(new { error = true, message = "A Value with this Type already exists in the company" });
                    }
                }


                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.variableRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully", value = model.Value, id = model.Id });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.variableRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully", value = model.Value, id = model.Id });
                }
            }
            catch (Exception ex)
            {
                // Log the exception and handle it as necessary
                return StatusCode(500, new { error = true, message = "An error occurred while processing your request." });
            }
        }

        [HttpGet("GetCommonData")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCommonData(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
        {
            try
            {
                var companyId = User.GetCompanyId(); ;

                if (string.IsNullOrEmpty(companyId))
                {
                    return new JsonResult(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var gradeList = await _unitOfWork.variableRepository.GetCommonDataListAsync(searchquery, companyId, token, page, (int)size);

                if (gradeList == null || !gradeList.Any())
                {
                    return new JsonResult(new
                    {
                        success = true,
                        data = new List<VariableData>(),
                        totalRecordCount = 0,
                        pageCount = 0
                    });
                }

                var totalRecordCount = await _unitOfWork.variableRepository.GetTotalRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return new JsonResult(new
                {
                    success = true,
                    data = gradeList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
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

        [HttpGet("DeleteCommonData")]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteCommonData(string id, CancellationToken token)
        {
            try
            {
                await _unitOfWork.variableRepository.RemoveAsync(id);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpGet("GetOverTimeById")]
        public async Task<IActionResult> GetOvertimeSettingsSetupByCompanyId(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                var setupList = await _unitOfWork.overtimeSettingsRepository.GetByConditionAsync(s => s.CompanyId == companyId, token);

                if (setupList == null || !setupList.Any())
                {
                    return NotFound(new { error = true, message = "Attendance setup not found" });
                }

                return Ok(new { error = false, data = setupList.FirstOrDefault() });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An unexpected error occurred", errorDetails = ex.Message });
            }
        }

        [HttpPost("SaveOvertimeSettings")]
        public async Task<IActionResult> SaveOvertimeSettings([FromBody] OvertimeSettings model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid attendance setup data" });
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }



                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    model.DateUpdated = DateTime.UtcNow;
                    await _unitOfWork.overtimeSettingsRepository.EditAsync(model);
                }
                else
                {
                    model.Id = Guid.NewGuid().ToString();
                    model.DateAdded = DateTime.UtcNow;
                    await _unitOfWork.overtimeSettingsRepository.AddAsync(model);
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new { error = false, message = "Over time setup saved successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An unexpected error occurred." });
            }
        }

        [HttpGet]
        [Route("Salary/GetSalaryComponents")]
        public async Task<IActionResult> GetSalaryComponents(string? componentType = null)
        {
            var companyId = User.GetCompanyId(); ;

            var components = await _unitOfWork.salaryComponentRepository
        .GetActiveSalaryComponentsByCompanyAsync(companyId, componentType);

            return Ok(new { success = true, data = components });
        }

        [HttpGet("GetVariableDataTypes")]
        public IActionResult GetVariableDataTypes()
        {
            var types = _unitOfWork.variableRepository.GetAllCommonDataType();
            return Ok(types);
        }



    }
}
