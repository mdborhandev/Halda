using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.Models.Attendance;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Halda.Application.APIControllers
{
    //[ChitraAuthorization]
    public class MLevController : MApiBaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public MLevController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost("save")]
        public async Task<ActionResult<ApiResponse>> SaveLeave([FromBody] Leave model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new ApiResponse(false, "Invalid leave data"));
            }

            try
            {
                string companyId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.CompanyId).Value;
                string userId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.UserId).Value;

                // Unique display name validation
                var existingLeave = await _unitOfWork.leaveRepository
                    .GetByDisplayNameAndCompanyIdAsync(model.DisplayName, companyId);

                if (existingLeave != null && existingLeave.Id != model.Id)
                {
                    return BadRequest(new ApiResponse(false, "Display name must be unique"));
                }

                // Determine if this is an update or new entry
                if (!string.IsNullOrEmpty(model.Id))
                {
                    await _unitOfWork.leaveRepository.EditAsync(model);
                }
                else
                {
                    model.Id = Guid.NewGuid().ToString();
                    await _unitOfWork.leaveRepository.AddAsync(model);
                }

                await _unitOfWork.SaveAsync(token);
                return Ok(new ApiResponse(true, "Leave saved successfully"));
            }
            catch (Exception)
            {
                return StatusCode(500, new ApiResponse(false, "Error saving leave"));
            }
        }

        [HttpDelete("delete/{leaveId}")]
        public async Task<ActionResult<ApiResponse>> DeleteLeave(string leaveId, CancellationToken token)
        {
            try
            {
                await _unitOfWork.leaveRepository.RemoveAsync(leaveId);
                await _unitOfWork.SaveAsync(token);
                return Ok(new ApiResponse(true, "Leave deleted successfully"));
            }
            catch (Exception)
            {
                return StatusCode(500, new ApiResponse(false, "Error deleting leave"));
            }
        }

        [HttpGet("list")]
        public async Task<ActionResult<PaginatedResponse<LeaveDTO>>> GetLeaveList(
            [FromQuery] string searchQuery = "",
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                string companyId =  User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Unauthorized(new ApiResponse(false, "Company ID not found"));
                }

                // Adjust page size if needed
                pageSize = pageSize <= 0 ? 10 : pageSize;

                var leaveList = await _unitOfWork.leaveRepository.GetLeaveListAsync(
                    searchQuery, companyId, CancellationToken.None, page, pageSize);

                var totalRecordCount = await _unitOfWork.leaveRepository.GetTotalRecordCountAsync(
                    searchQuery, companyId, CancellationToken.None);

                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / pageSize);

                return Ok(new PaginatedResponse<LeaveDTO>
                {
                    Data = (IEnumerable<LeaveDTO>)leaveList,
                    TotalRecords = totalRecordCount,
                    PageCount = pageCount,
                    CurrentPage = page
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse(false, "Error retrieving leave list"));
            }
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<LeaveDTO>>> SearchLeave(
            [FromQuery] string searchTerm,
            CancellationToken token)
        {
            try
            {
                string companyId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.CompanyId).Value;

                if (string.IsNullOrEmpty(companyId))
                {
                    return Unauthorized(new ApiResponse(false, "Company ID not found"));
                }

                var leaves = await _unitOfWork.leaveRepository.GetAllLeaves(searchTerm, companyId, token);
                return Ok(leaves);
            }
            catch (Exception)
            {
                return StatusCode(500, new ApiResponse(false, "Error searching leaves"));
            }
        }
    }
}


// Standardized Response DTOs
public class ApiResponse
{
    public bool Success { get; set; }
    public string Message { get; set; }

    public ApiResponse(bool success, string message)
    {
        Success = success;
        Message = message;
    }
}

public class PaginatedResponse<T>
{
    public IEnumerable<T> Data { get; set; }
    public int TotalRecords { get; set; }
    public int PageCount { get; set; }
    public int CurrentPage { get; set; }
}

// Data Transfer Object for Leave
public class LeaveDTO
{
    public DateTime StartingTime { get; set; }
    public DateTime EndingTime { get; set; }
    public string? LeaveTypeID { get; set; }
    public string Reason { get; set; }
    public string? ReplaceID { get; set; }
    // Add other necessary properties
}

