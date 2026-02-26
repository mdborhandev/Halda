using GTR.Halda.Models.Dto;
using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO.Administration;
using Halda.Core.Enums;
using Halda.Core.Models.Attendance;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Halda.Application.APIControllers
{
   // [ChitraAuthorization]
    public class ApprovalController : MApiBaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;

        public ApprovalController(IUnitOfWork unitOfWork, IFileService fileService)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _fileService = fileService ?? throw new ArgumentNullException(nameof(fileService));
        }

        [HttpGet("SearchApproval")]
public async Task<IActionResult> SearchApproval(
    string? approvalType = null, 
    string? associatedType = null, 
    CancellationToken token = default)
{
    try
    {
        string companyId = User.GetCompanyId();
        string userId = User.GetUserId();
        var employeeid = await _unitOfWork.employeeRepository.GetEmployeeId(userId, companyId, token);
        var approverId = employeeid;

        if (string.IsNullOrEmpty(approverId))
        {
            return NotFound(new
            {
                error = true,
                message = "No Approver ID found for the current request."
            });
        }

        if (string.IsNullOrEmpty(approvalType))
        {
            var approvalTypes = await _unitOfWork.approvalLevelRepository.GetAllApprovalTypes("", approverId, token);
            return Ok(approvalTypes);
        }
        
        if (string.IsNullOrEmpty(associatedType))
        {
            var associatedTypes = await _unitOfWork.approvalLevelRepository.GetAllAssociatedTypesByApprovalType("", approverId, approvalType, token);
            return Ok(associatedTypes);
        }
        
        var associatedNames = await _unitOfWork.approvalLevelRepository.GetAllAssociatedNamesByApprovalAndAssociatedType("", approverId, approvalType, associatedType, token);
        return Ok(associatedNames);
    }
    catch (Exception ex)
    {
        return StatusCode(500, new { error = true, message = ex.Message });
    }
}

        [HttpGet("SearchApprovalType")]
        public async Task<IActionResult> SearchApprovalType(CancellationToken token)
        {
            try
            {

                string companyId = User.GetCompanyId();
                string userId = User.GetUserId();
                var employeeid = await _unitOfWork.employeeRepository.GetEmployeeId(userId, companyId, token);
                var approverId = employeeid;

                if (string.IsNullOrEmpty(approverId))
                {
                    return NotFound(new
                    {
                         error = true, 
                        message = "No Approver ID found for the current request."
                    });
                }

                var approvalTypes = await _unitOfWork.approvalLevelRepository.GetAllApprovalTypes("", approverId, token);

                // Return the search result in the response
                return Ok(approvalTypes);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

         [HttpGet("SearchAssociatedType")]
        public async Task<IActionResult> SearchAssociatedType(string approvalType, CancellationToken token)
        {
            try
            {
                 string companyId = User.GetCompanyId();
                string userId = User.GetUserId();
                var employeeid = await _unitOfWork.employeeRepository.GetEmployeeId(userId, companyId, token);
                var approverId = employeeid;

                if (string.IsNullOrEmpty(approverId))
                {
                    return NotFound(new
                    {
                        error = true, 
                        message = "No Approver ID found for the current request."
                    });
                }

                if (string.IsNullOrEmpty(approvalType))
                {
                    return NotFound(new
                    {
                         error = true, 
                        message = "Approval Type is required."
                    });
                }

                var associatedTypes = await _unitOfWork.approvalLevelRepository.GetAllAssociatedTypesByApprovalType("", approverId, approvalType, token);

                return Ok(associatedTypes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }


        [HttpGet("SearchAssociatedName")]
        public async Task<IActionResult> SearchAssociatedName(string approvalType, string associatedType, CancellationToken token)
        {
            try
            {
                 string companyId = User.GetCompanyId();
                string userId = User.GetUserId();
                var employeeid = await _unitOfWork.employeeRepository.GetEmployeeId(userId, companyId, token);
                var approverId = employeeid;

                if (string.IsNullOrEmpty(approverId))
                {
                    return  NotFound(new
                    {
                        error = true, 
                        message = "No Approver ID found for the current request."
                    });
                }

                if (string.IsNullOrEmpty(approvalType))
                {
                    return Ok(new
                    {
                        success = false,
                        message = "Approval Type is required."
                    });
                }

                if (string.IsNullOrEmpty(associatedType))
                {
                    return NotFound(new
                    {
                         error = true, 
                        message = "Associated Type is required."
                    });
                }

                var associatedNames = await _unitOfWork.approvalLevelRepository.GetAllAssociatedNamesByApprovalAndAssociatedType("", approverId, approvalType, associatedType, token);

                return Ok(associatedNames);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }


        [HttpPost("SaveApprovalLevel")]
        public async Task<IActionResult> SaveApprovalLevel([FromBody] List<ApprovalLevelDTO> models, CancellationToken token)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { error = true, message = "Invalid model state", errors = ModelState });
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                // Check for duplicate levels in a single query
                var existingLevels = await _unitOfWork.approvalLevelRepository.SingleOrDefaultAsync(
                    al => al,
                    token,
                    al => al.CompanyId == companyId &&
                          models.Select(m => m.LevelOrder).Contains(al.LevelOrder) &&
                          !models.Select(m => m.Id).Contains(al.Id)
                );

                if (existingLevels != null)
                {
                    var duplicateOrder = existingLevels.LevelOrder;
                    return NotFound(new { error = true, message = $"An approval level with order {duplicateOrder} already exists" });
                }

                var currentTime = DateTime.UtcNow;
                var approvalLevels = models.Select(model => new ApprovalLevel
                {
                    Id = string.IsNullOrEmpty(model.Id) ? Guid.NewGuid().ToString() : model.Id,
                    LevelOrder = model.LevelOrder,
                    Description = model.Description,
                    ApproverId = model.ApproverId,
                    ApprovalType = model.ApprovalType,
                    AssociatedId = model.AssociatedId,
                    AssociatedType = model.AssociatedType,
                    AssociatedName = model.AssociatedName,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = string.IsNullOrEmpty(model.Id) ? currentTime : null,
                    DateUpdated = !string.IsNullOrEmpty(model.Id) ? currentTime : null
                }).ToList();

                var itemsToAdd = approvalLevels.Where(al => !string.IsNullOrEmpty(al.Id)).ToList();

                if (itemsToAdd.Any())
                {
                    await _unitOfWork.approvalLevelRepository.AddRangeAsync(itemsToAdd);
                    await _unitOfWork.SaveAsync(token);
                }

                return Ok(new { error = false, message = "Approval levels saved successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = true, message = "An error occurred while saving approval levels", details = ex.Message });
            }
        }


        [HttpPost("ApproveOrReject")]
        public async Task<IActionResult> ApproveOrReject([FromBody] ApprovalActionRequest request, CancellationToken token)
        {
            try
            {
                var (companyId, userId) = (User.GetCompanyId(), User.GetUserId());
                var approverId = await _unitOfWork.employeeRepository.GetEmployeeId(userId, companyId, token);

                if (string.IsNullOrEmpty(approverId))
                {
                    return NotFound(new { error = true,  message = "Approver not found" });
                }

                if (request.Status != 2 && request.Status != 3)
                {
                    return NotFound(new {  error = true,  message = "Invalid status value" });
                }

                var approvalRecords = await _unitOfWork.approvalDataReposiotry
                    .GetApprovalsByTableValueIdAsync(request.TableValueId, token);

                if (!approvalRecords?.Any() ?? true)
                {
                    return NotFound(new {  error = true,  message = "Approval records not found" });
                }

                var currentApproval = approvalRecords.FirstOrDefault(a => a.ApprovaerID == approverId);
                if (currentApproval == null)
                {
                    return Unauthorized(new { error = true,  message = "Not authorized to approve/reject this request" });
                }

                await HandleApprovalStatus(request, currentApproval, approvalRecords, token);

                return Ok(new { success = true, message = "Approval status updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { success = false, message = $"{ex.Message}" });
            }
        }
        [HttpGet("ApprovalStatus")]
        public async Task<IActionResult> GetEmployeeLeaveAvailList(
            CancellationToken token,
            string searchTerm = "",
            string startDate = "",
            string endDate = "",
            int page = 1,
            int size = 10)
        {
            var userId = User.GetUserId();
            var companyId = User.GetCompanyId();

            var employeeId = await _unitOfWork.employeeRepository.GetEmployeeId(userId, companyId, token);
            if (string.IsNullOrEmpty(employeeId))
            {
                return NotFound(new {  error = true,  message = "Employee ID is required." });
            }

            if (string.IsNullOrEmpty(companyId))
            {
                return NotFound(new {  error = true,  message = "No Company ID found for the current user." });
            }

            searchTerm = searchTerm?.Trim() ?? string.Empty;
            startDate = startDate?.Trim() ?? string.Empty;
            endDate = endDate?.Trim() ?? string.Empty;
            page = Math.Max(1, page);
            size = Math.Clamp(size, 1, 100);

            try
            {
                var leaveAvailList = await _unitOfWork.empLeaveableRepository.GetEmployeeLeaveAvailListAsync(
                    employeeId,
                    searchTerm,
                    startDate,
                    endDate,
                    companyId,
                    token,
                    page,
                    size);

                var totalRecordCount = await _unitOfWork.empLeaveableRepository.GetTotalRecordCountForEmployeeAsync(
                    employeeId,
                    searchTerm,
                    startDate,
                    endDate,
                    companyId,
                    token);

                if (leaveAvailList?.Any() != true)
                {
                    return NotFound(new
                    {
                         error = true, 
                        message = "No leave records found for the specified criteria.",
                        data = Array.Empty<object>(),
                        totalRecordCount = 0,
                        pageCount = 0
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = leaveAvailList,
                    totalRecordCount,
                    pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size),
                    currentPage = page,
                    pageSize = size
                });
            }
            catch (Exception ex)
            {
                return NotFound(new
                {
                     error = true, 
                    message = "An error occurred while fetching leave records.",
                   // error = ex.Message,
                    data = Array.Empty<object>(),
                    totalRecordCount = 0,
                    pageCount = 0
                });
            }
        }

        [HttpGet("ApprovalLevelList")]
          public async Task<IActionResult> GetApprovalLevelList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "", string associatedType = "")
        {
            try
            {
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return NotFound(new
                    {
                         error = true, 
                        message = "No Company ID found for the current user."
                    });
                }

                var approvalLevelList = await _unitOfWork.approvalLevelRepository
                    .GetApprovalLevelListAsync(searchquery, companyId, associatedType, token, page, (int)size);

                if (approvalLevelList == null || !approvalLevelList.Any())
                {
                    return NotFound(new
                    {
                        error = true, 
                        message = "No approval levels found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.approvalLevelRepository
                    .GetTotalApprovalLevelCountAsync(searchquery, companyId, associatedType, token);

                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Ok(new
                {
                    success = true,
                    data = approvalLevelList,
                    totalRecordCount,
                    pageCount
                });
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


        private async Task HandleApprovalStatus(
            ApprovalActionRequest request,
            ApprovalData currentApproval,
            IEnumerable<ApprovalData> approvalRecords,
            CancellationToken token)
        {
            if (request.Status == 3) //! Reject
            {
                await HandleRejection(approvalRecords, request.TableValueId, token);
            }
            else if (request.Status == 2) //! Approve
            {
                await HandleApproval(currentApproval, request.TableValueId, token);
            }
        }

        private async Task HandleRejection(
            IEnumerable<ApprovalData> approvalRecords,
            string tableValueId,
            CancellationToken token)
        {
            foreach (var record in approvalRecords)
            {
                record.Status = Status.Rejected;
            }

            await _unitOfWork.approvalDataReposiotry.EditAllApprovalDataAsync(approvalRecords, token);

            var mainTableRecord = await _unitOfWork.empLeaveableRepository.GetByTableValueIdAsync(tableValueId, token);
            if (mainTableRecord != null)
            {
                mainTableRecord.LeaveStatus = Status.Rejected;
                await _unitOfWork.empLeaveableRepository.EditAsync(mainTableRecord);
                await _unitOfWork.SaveAsync(token);
            }
        }

        private async Task HandleApproval(
            ApprovalData currentApproval,
            string tableValueId,
            CancellationToken token)
        {
            currentApproval.Status = Status.Completed;
            await _unitOfWork.approvalDataReposiotry.EditApprovalDataAsync(currentApproval, token);
            await _unitOfWork.SaveAsync(token);

            var updatedApprovalRecords = await _unitOfWork.approvalDataReposiotry
                .GetApprovalsByTableValueIdAsync(tableValueId, token);

            if (updatedApprovalRecords.All(a => a.Status == Status.Completed))
            {
                await UpdateMainTableAndLeaveBalance(tableValueId, token);
            }
        }

        private async Task UpdateMainTableAndLeaveBalance(string tableValueId, CancellationToken token)
        {
            var mainTableRecord = await _unitOfWork.empLeaveableRepository.GetByTableValueIdAsync(tableValueId, token);
            if (mainTableRecord != null)
            {
                mainTableRecord.LeaveStatus = Status.Approved;
                await _unitOfWork.empLeaveableRepository.EditAsync(mainTableRecord);

                var leaveBalance = _unitOfWork.empLeaveBalanceRepository.FindWhere(
                    u => u.EmpId == mainTableRecord.EmployeeId &&
                         u.LeaveTypeId == mainTableRecord.LeaveTypeId &&
                         u.CompanyId == mainTableRecord.CompanyId);

                if (leaveBalance != null)
                {
                    if (mainTableRecord.TotalDays > leaveBalance.Available)
                    {
                        throw new InvalidOperationException("Not enough available balance.");
                    }

                    leaveBalance.Available -= mainTableRecord.TotalDays;
                    leaveBalance.Used += mainTableRecord.TotalDays;
                    await _unitOfWork.empLeaveBalanceRepository.EditAsync(leaveBalance);
                }

                await _unitOfWork.SaveAsync(token);
            }
        }


        [HttpGet("ApprovalList")]
        public async Task<IActionResult> GetApproverDataList(CancellationToken token, string approvalType = "", string associatedType = "", string associatedId = "", string searchquery = "")
        {
            try
            {
             
                string companyId = User.GetCompanyId();
                string userId = User.GetUserId();
                var employeeid = await _unitOfWork.employeeRepository.GetEmployeeId(userId, companyId, token);
                var approverId = employeeid;

                if (string.IsNullOrEmpty(companyId))
                {
                    return NotFound(new
                    {
                         error = true, 
                        message = "No Company ID found for the current user."
                    });
                }
                
                   

                // Get approver level order with associatedId
                    var approverLevelOrder = await _unitOfWork.approvalLevelRepository.GetApprovalLevelOrderAsync(
                    approverId, approvalType, associatedId, token);

                if (!approverLevelOrder.HasValue)
                {
                    return BadRequest(new
                    {
                       
                         error = true,
                        message = "Approver level order not found."
                    });
                }

                // Get approval list
                var approvalList = await _unitOfWork.approvalDataReposiotry.GetApprovallistAsync(
                    searchquery, companyId, approverId, approvalType, token);

                if (approvalList == null || !approvalList.Any())
                {
                    return BadRequest(new
                    {
                      
                         error = true,
                        message = "No pending approval data found for the specified criteria."
                    });
                }

                // Process approvals based on approval type
                if (approvalType == "Leave Request")
                {
                    var leaveRequests = new List<EmpLeaveAvailDto>();

                    foreach (var approval in approvalList)
                    {
                        // Fetch leave data once
                        var leaveAvail = await _unitOfWork.empLeaveableRepository.GetEmployeeLeaveAvailByIdAsync(approval.tblvalueid, token);
                        if (leaveAvail == null)
                        {
                            continue; // Skip if leave details are not found
                        }

                        // Only check associated IDs if associatedType is not "All"
                        bool isAssociatedIdValid = true;
                        if (associatedType != "All")
                        {
                            // Check associated IDs (department, designation, unit, line, floor)
                            var associatedIds = new List<string?>
                    {
                        leaveAvail.DepartmentId,
                        leaveAvail.DesignationId,
                        leaveAvail.UnitId,
                        leaveAvail.LineId,
                        leaveAvail.FloorId
                    }.Where(id => !string.IsNullOrEmpty(id)).ToList();

                            // Skip if the provided associatedId doesn't match
                            isAssociatedIdValid = associatedIds.Any() && associatedIds.Contains(associatedId);
                        }

                        if (!isAssociatedIdValid)
                        {
                            continue;
                        }

                        // Inside the "Leave Request" block
                        bool isPreviousLevelsCompleted = await _unitOfWork.approvalLevelRepository.IsPreviousLevelCompletedAsync(
                            approval.tblvalueid,
                            approverLevelOrder.Value,
                            approvalType,
                            approverId,
                            companyId,
                            associatedType != "All" ? associatedId : null, // Pass associatedId only if associatedType is not "All"
                            token);

                        if (isPreviousLevelsCompleted)
                        {
                            leaveRequests.Add(leaveAvail);
                        }
                    }

                    if (!leaveRequests.Any())
                    {
                        return BadRequest(new
                        {
                           
                         error = true,
                            message = "No approvals available as all previous levels are not completed or no matching associated IDs."
                        });
                    }

                    return Ok(new
                    {
                        success = true,
                        data = leaveRequests
                    });
                }

               

             
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid approval type."

                }
                );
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