using GTR.Halda.Models.Dto;
using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO.Attendance;
using Halda.Core.DTO.Onboarding;
using Halda.Core.Enums;
using Halda.Core.Models.Attendance;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.RawQueryHelper;
using Halda.Utilities.FileUpload;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Halda.Application.APIControllers
{
   // [ChitraAuthorization]
    public class MLeaveController : MApiBaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IRawQueryHelper _rawqueryhelper;
        public MLeaveController(IUnitOfWork unitOfWork, IFileService fileService, IRawQueryHelper rawqueryhelper)
        {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _rawqueryhelper = rawqueryhelper;
        }
        [HttpGet("LeaveList")]
        public async Task<IActionResult> GetLeaveList(CancellationToken token)
        {
            await Task.CompletedTask;
            var leaveList = await _unitOfWork.leaveRepository.GetAllAsync(token);
            return Ok(leaveList);
        }

        [HttpGet("GetTotalRecordCount")]
        public async Task<IActionResult> GetTotalRecordCount([FromQuery] string searchTerm, [FromQuery] string companyId, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return BadRequest("Search term is required.");
            }

            if (string.IsNullOrWhiteSpace(companyId))
            {
                return BadRequest("Company ID is required.");
            }

            var totalRecordCount = await _unitOfWork.leaveRepository.GetTotalRecordCountAsync(searchTerm, companyId, token);
            return Ok(totalRecordCount);
        }

        [HttpGet("GetAllLeaves")]
        public async Task<IActionResult> GetAllLeaves([FromQuery] string searchTerm, [FromQuery] string companyId, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return BadRequest("Search term is required.");
            }

            if (string.IsNullOrWhiteSpace(companyId))
            {
                return BadRequest("Company ID is required.");
            }

            var allLeaves = await _unitOfWork.leaveRepository.GetAllLeaves(searchTerm, companyId, token);
            return Ok(allLeaves);
        }

        [HttpGet("GetEmployeeLeaveYear")]
        public async Task<IActionResult> GetEmployeeLeaveYear(int year, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();
                var empId = await _unitOfWork.employeeRepository.GetEmployeeId(userId, companyId, token);

                if (string.IsNullOrEmpty(empId))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Employee not found"
                    });
                }
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new

                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                var leaveBalances = await _unitOfWork.empLeaveBalanceRepository.GetLeaveBalanceByYearAsync(empId,companyId, year, token);
                if (leaveBalances == null || !leaveBalances.Any())
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "No leave balances found for the specified year."
                    });
                }
                var leaveData = leaveBalances.Select(lb => new
                {
                    lb.LeaveType.LeaveName,
                    lb.LeaveType.Id,
                    lb.Available,
                    lb.Used,
                    lb.Balance
                }).ToList();
                return Ok(new
                {
                    success = true,
                    data = leaveData
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }
        [HttpGet("GetLeaveTypeDetails")]
        public async Task<IActionResult> GetLeaveTypeDetails(string leaveTypeId, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Ok(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                // Query the leave details based on leaveTypeId and CompanyId
                var leaveDetails = await _unitOfWork.leaveRepository.GetLeaveDetailsById(leaveTypeId, companyId, token);

                if (leaveDetails == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Leave type not found."
                    });
                }

                // Return the leave details in the response
                return Ok(leaveDetails);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }


        // [HttpGet("GetEmployeeLeaveData")]
        // public async Task<IActionResult> GetEmployeeLeaveData( CancellationToken token)
        // {
        //     try
        //     {
        //         var companyId = User.GetCompanyId();
        //         string userId = User.GetUserId();
        //         var id = await _unitOfWork.employeeRepository.GetEmployeeId(userId, companyId, token);
        //         Employee employee = await _unitOfWork.employeeRepository.GetByIdAsync(id, token);

        //         if (employee == null)
        //         {
        //             return NotFound(new { error = true, message = "Employee not found." });
        //         }

        //         string ? empType = employee?.EmployeeType;



        //         if (string.IsNullOrEmpty(companyId))
        //         {
        //             return Ok(new
        //             {
        //                 success = false,
        //                 message = "No Company ID found for the current user."
        //             });
        //         }
        //         var result = await _unitOfWork.leaveRepository.GetLeavesByEmployeeType(empType!, companyId, token);

        //         return Ok(result);
        //     }
        //     catch (Exception ex)
        //     {
        //         return StatusCode(500, new { error = true, message = ex.Message });
        //     }
        // }


        // [HttpGet("GetEmployeeLeaveBalance")]
        // public async Task<IActionResult> GetEmployeeLeaveBalance([FromQuery] string leaveType, CancellationToken token)
        // {
        //     try
        //     {
        //         // Extract company ID from user claims

        //         string companyId = User.GetCompanyId();
        //         string userId = User.GetUserId();
        //         var id = await _unitOfWork.employeeRepository.GetEmployeeId(userId, companyId, token);


        //         if (string.IsNullOrEmpty(companyId))
        //         {
        //             throw new Exception("Company ID is missing in user claims.");
        //         }

        //         // Fetch available balance
        //         var availableBalance = await _unitOfWork.empLeaveBalanceRepository.SingleOrDefaultAsync(
        //             selector: u => u.Available,
        //             token: token,
        //             predicate: u => u.EmpId == id && u.LeaveTypeId == leaveType && u.CompanyId == companyId
        //         );

        //         // Fetch maximum days
        //         var maxDays = await _unitOfWork.leaveRepository.SingleOrDefaultAsync(
        //             selector: u => u.MaximumDay,
        //             token: token,
        //             predicate: u => u.Id == leaveType && u.CompanyId == companyId
        //         );

        //         // Wrap results in an object to return them
        //         var response = new
        //         {
        //             AvailableBalance = (int?)(availableBalance) ?? 0,
        //             MaximumDays = (double?)(maxDays) ?? 0
        //         };

        //         return Ok(response);
        //     }
        //     catch (Exception ex)
        //     {
        //         // Log the exception (consider adding logging here)
        //         throw ex;
        //     }
        // }

        [HttpGet("GetEmployeeLeaveInformation")]
        public async Task<IActionResult> GetEmployeeLeaveInformation([FromQuery] string leaveTypeId = "", CancellationToken token = default)
        {
            try
            {
                var companyId = User.GetCompanyId();
                string userId = User.GetUserId();


                if (string.IsNullOrEmpty(companyId))
                {
                    return Ok(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

        var id = await _unitOfWork.employeeRepository.GetEmployeeId(userId, companyId, token);
        Employee employee = await _unitOfWork.employeeRepository.GetByIdAsync(id, token);
        var empId = employee?.Id;
                if (employee == null)
        {
            return NotFound(new { error = true, message = "Employee not found." });
        }


                string? empType = employee?.EmployeeType;
                var empstatus = employee?.EmpStatus;

                var leaveTypes = await _unitOfWork.leaveRepository.GetLeavesByEmployeeType( empType , empstatus, empId, companyId, token);   

                var leaveData = new List<object>();


                foreach (var leaveType in leaveTypes)
                {


                    var leaveBalance = await _unitOfWork.empLeaveBalanceRepository.SingleOrDefaultAsync(
                       selector: u => u.Available,
                       token: token,
                       predicate: u => u.EmpId == id && u.LeaveTypeId == leaveType.Id && u.CompanyId == companyId
                   );

                    var maxDays = await _unitOfWork.leaveRepository.SingleOrDefaultAsync(
                        selector: u => u.MaximumDay,
                        token: token,
                        predicate: u => u.Id == leaveType.Id && u.CompanyId == companyId
                    );


                    // Add the leave type and balance information to the list
                    leaveData.Add(new
                    {
                        LeaveTypeId = leaveType.Id,
                        LeaveName = leaveType.LeaveName,
                        AvailableBalance = (int?)(leaveBalance) ?? 0,
                        MaximumDays = (double?)(maxDays) ?? 0
                    });


                }


                // Return the formatted response
                return Ok(new
                {
                    success = true,
                    data = leaveData
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }


        [HttpGet("GetEmployeeLeaveDataByCom")]
        public async Task<JsonResult> GetEmployeeLeaveDataByCom(int year, CancellationToken token, int page = 1, int pageSize = 10)
        {
            try
            {
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return new JsonResult(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var emps = await _unitOfWork.employeeRepository.GetAsync(
                    token,
                    filter: u => u.CompanyId == companyId && u.IsDelete == false,
                    include: query => query.Include(u => u.Designation).Include(u => u.Department)
                );

                var totalRecords = emps.Count;
                var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                var paginatedEmps = emps
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var employeeLeaveData = new List<object>();

                foreach (var emp in paginatedEmps)
                {
                    var leaveBalances = await _unitOfWork.empLeaveBalanceRepository.GetLeaveBalanceByYearAsync(emp.Id,companyId, year, token);

                    // Always add the employee, even if leaveBalances is empty
                    var leaveData = (leaveBalances != null && leaveBalances.Count > 0)
                    ? leaveBalances.Select(lb => new
                    {
                        LeaveName = lb.LeaveType?.LeaveName ?? "Unknown",
                        Id = lb.LeaveType?.Id ?? "",
                        lb.Available,
                        lb.Used,
                        lb.Balance
                    }).ToList<object>() // Explicitly cast to List<object> to resolve CS0173
                    : new List<object>(); // Ensure both branches return the same type

                    employeeLeaveData.Add(new
                    {
                        EmployeeId = emp.Id,
                        EmployeeName = (emp.FirstName ?? "") + " " + (emp.LastName ?? ""),
                        Dept = emp.Department?.DeptName ?? "Unknown",
                        Design = emp.Designation?.DesigName ?? "Unknown",
                        Photo = emp.PhotoPath ?? "NoPhotoAvailable.jpg",
                        LeaveData = leaveData
                    });
                }

                return new JsonResult(new
                {
                    success = true,
                    data = employeeLeaveData,
                    totalRecords = totalRecords,
                    totalPages = totalPages,
                    currentPage = page,
                    pageSize = pageSize
                });
            }
            catch (Exception ex)
            {
                return new JsonResult(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        //[HttpGet("GetEditableLeaveBalance")]
        //public async Task<IActionResult> GetEditableLeaveBalance(CancellationToken token,
        //    string? searchQuery, int year,
        //    int pageNumber = 1,
        //    int pageSize = 10)
        //{
        //    try
        //    {
        //        var companyId = User.GetCompanyId(); ;
        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return BadRequest(new { success = false, message = "No Company ID found for the current user." });
        //        }

        //        // Get all leave types
        //        var leaveTypes = await _unitOfWork.leaveRepository.GetByConditionAsync(predicate: u => u.CompanyId == companyId, token);

        //        // Get paginated leave balances or all data if pageSize is 0
        //        var (leaveBalances, totalCount) = await _unitOfWork.empLeaveBalanceRepository.GetLeaveBalanceListAsync(
        //            searchQuery,
        //            year,
        //            companyId,
        //            pageNumber,
        //            pageSize,
        //            token);

        //        // Group leave balances by employee
        //        var groupedData = leaveBalances
        //            .Select(lb => new
        //            {
        //                EmpId = lb.EmpId,
        //                EmployeeCode = lb.Emp?.EmployeeCode,
        //                FirstName = lb.Emp?.FirstName,
        //                LastName = lb.Emp?.LastName,
        //                DepartmentName = lb.Emp?.Department?.DeptName,
        //                DesignationName = lb.Emp?.Designation?.DesigName,
        //                Line = lb.Emp?.Line?.LineName,
        //                Floor = lb.Emp?.Floor?.FloorName,
        //                Section = lb.Emp?.Section?.SecName,
        //                LeaveBalances = leaveTypes.ToDictionary(
        //                    lt => lt.DisplayName,
        //                    lt => lb.LeaveBalances?.FirstOrDefault(x => x.LeaveTypeId == lt.Id)?.Available ?? 0
        //                )
        //            })
        //            .OrderBy(e => e.FirstName)
        //            .ToList();

        //        // Calculate last page only if pageSize is greater than 0
        //        double lastPage = pageSize > 0 ? Math.Ceiling((double)totalCount / pageSize) : 1;

        //        var result = (new
        //        {
        //            success = true,
        //            data = groupedData,
        //            leaveTypes = leaveTypes.Select(lt => new
        //            {
        //                LeaveTypeId = lt.Id,
        //                DisplayName = lt.DisplayName
        //            })
        //            .OrderBy(e => e.DisplayName)
        //            .ToList(),
        //            totalCount = totalCount,
        //            pageNumber = pageNumber,
        //            last_page = lastPage,
        //            pageSize = pageSize
        //        });

        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}


        [HttpPost("SaveLeaveBalances")]
        public async Task<IActionResult> SaveLeaveBalances([FromBody] LeaveBalanceSaveDTO request, CancellationToken token)
        {
            if (request?.LeaveBalanceUpdates == null || !request.LeaveBalanceUpdates.Any())
            {
                return BadRequest("No leave balance updates provided.");
            }

            var comId = User.GetCompanyId();
            var userId = User.GetUserId();

            // Call the repository method to perform the bulk update
            var affectedRows = await _unitOfWork.empLeaveBalanceRepository.UpdateLeaveBalancesAsync(
                request.Year,
                request.LeaveBalanceUpdates,
                comId, userId               
            );
            await _unitOfWork.SaveAsync(token);
            if (affectedRows == "Success")
            {
                return Ok(new { success = true, message = "leave balance(s) updated successfully." });
            }
            else
            {
                return NotFound("No leave balances were updated.");
            }
        }


        [HttpPost("SaveEmployeeLeaveable")]
        public async Task<IActionResult> SaveEmployeeLeaveable([FromBody] List<LeaveModelDTO> model, CancellationToken token)
        {
            var userId = User.GetUserId();
            var ComId = User.GetCompanyId();
            var empId = await _unitOfWork.employeeRepository.GetEmployeeId(userId, ComId, token);
            model.ForEach(x => x.EmployeeId = empId);

            if (model == null || !model.Any())
            {
                return BadRequest(new { error = true, message = "Invalid leave data" });
            }

            foreach (var leaveDto in model)
            {
                leaveDto.LeaveStatus = Core.Enums.Status.Request;

                // Check for overlapping leave dates
                bool isOverlapping = await _unitOfWork.empLeaveableRepository.ExistsInDateRangeAsync(
                    leaveDto.EmployeeId, leaveDto.FromDate, leaveDto.ToDate, leaveDto.Id);

                if (isOverlapping)
                {
                    var empName = await _unitOfWork.employeeRepository.SingleOrDefaultAsync(
                        selector: u => u.FirstName + " " + u.LastName, // Combine FirstName and LastName
                        predicate: u => u.Id == leaveDto.EmployeeId && u.CompanyId == leaveDto.CompanyId,
                        token: token // Pass the cancellation token
                    );


                    return BadRequest(new
                    {
                        error = true,
                        message = $"Leave period overlaps with an existing leave for Employee: {empName}."
                    });
                }

                if (!string.IsNullOrEmpty(leaveDto.Id))
                {
                    // Update existing leave record
                    var existingLeave = await _unitOfWork.empLeaveableRepository.GetByIdAsync(leaveDto.Id, token);
                    if (existingLeave == null)
                    {
                        return NotFound(new { error = true, message = $"Leave record with Id {leaveDto.Id} not found." });
                    }

                    // Handle file attachment update
                    if (leaveDto.AttachDocument != null && leaveDto.AttachDocument.Length > 0)
                    {
                        // Delete the old file if it exists
                        if (!string.IsNullOrEmpty(existingLeave.AttachDocument))
                        {
                            _fileService.DeleteFile(existingLeave.AttachDocument);
                        }

                        // Save the new file
                        var filePath = _fileService.FileUploadProcessing(leaveDto.AttachDocument, "", "Media/LeaveDocument");
                        existingLeave.AttachDocument = filePath;
                    }

                    // Update other properties
                    existingLeave.TotalDays = leaveDto.TotalDays;
                    existingLeave.LeaveTypeId = leaveDto.LeaveTypeId;
                    existingLeave.FromDate = leaveDto.FromDate;
                    existingLeave.ToDate = leaveDto.ToDate;
                    existingLeave.Remarks = leaveDto.Remarks;
                    existingLeave.Option = leaveDto.Option;
                }
                else
                {
                    // Create new leave record
                    var newLeave = leaveDto.Adapt<EmpLeaveAvail>();
                    newLeave.Id = Guid.NewGuid().ToString();

                    if (leaveDto.AttachDocument != null && leaveDto.AttachDocument.Length > 0)
                    {
                        // Save the attached file
                        var filePath = _fileService.FileUploadProcessing(leaveDto.AttachDocument, "", "Media/LeaveDocument");
                        newLeave.AttachDocument = filePath;
                    }

                    await _unitOfWork.empLeaveableRepository.AddAsync(newLeave);
                }
            }

            // Save changes to the database
            await _unitOfWork.SaveAsync(token);

            return Ok(new
            {
                error = false,
                message = "Leave records processed successfully."
            });
        }

        [HttpPost("MSaveEmployeeLeaveable")]
        public async Task<IActionResult> MSaveEmployeeLeaveable([FromBody] List<EmpLeaveAvailDto> model, CancellationToken token)
        {

            var comId = User.GetCompanyId();
            var userId = User.GetUserId();
            var employeeId = await _unitOfWork.employeeRepository.GetEmployeeId(userId, comId, token);
            if (model == null || !model.Any())
            {
                return BadRequest(new { error = true, message = "Invalid leave data" });
            }



            foreach (var leaveDto in model)
            {
                // Fetch employee's relevant information
                leaveDto.EmployeeId = employeeId;
                leaveDto.CompanyId = comId;
                var employee = await _unitOfWork.employeeRepository.SingleOrDefaultAsync(
                    predicate: u => u.Id == leaveDto.EmployeeId && u.CompanyId == leaveDto.CompanyId,
                    selector: u => new
                    {
                        u.DepartmentId,
                        u.DesignationId,
                        u.SectionId,
                        u.LineId,
                        u.FloorId,
                        u.UnitId
                    },
                    token: token
                );

                if (employee == null)
                {
                    return NotFound(new { error = true, message = $"Employee with ID {leaveDto.EmployeeId} not found." });
                }

                // Fetch approval levels for Leave Request
                var approvalLevels = await _unitOfWork.approvalLevelRepository
                    .GetApprovalLevelsByTypeAndCompanyId("Leave Request", leaveDto.CompanyId, token);

                if (approvalLevels == null || !approvalLevels.Any())
                {
                    // If no approval levels found, set the LeaveStatus to "Request"
                    leaveDto.LeaveStatus = Core.Enums.Status.Request;
                }
                else
                {
                    // Check if there are any matching approval levels
                    var matchingApprovalLevel = approvalLevels.Any(level =>
                    {
                        var associatedType = level.AssociatedType ?? string.Empty;
                        bool isMatching = false;

                        switch (associatedType)
                        {
                            case "All":
                                isMatching = true;  // Applies to all employees
                                break;
                            case "Department":
                                isMatching = level.AssociatedId == employee.DepartmentId;
                                break;
                            case "Designation":
                                isMatching = level.AssociatedId == employee.DesignationId;
                                break;
                            case "Section":
                                isMatching = level.AssociatedId == employee.SectionId;
                                break;
                            case "Line":
                                isMatching = level.AssociatedId == employee.LineId;
                                break;
                            case "Unit":
                                isMatching = level.AssociatedId == employee.UnitId;
                                break;
                            case "Floor":
                                isMatching = level.AssociatedId == employee.FloorId;
                                break;
                            default:
                                isMatching = false;
                                break;
                        }

                        return isMatching;
                    });

                    if (!matchingApprovalLevel)
                    {
                        // If no approval level matches the employee's criteria, set the LeaveStatus to "Request"
                        leaveDto.LeaveStatus = Core.Enums.Status.Request;
                    }
                    else
                    {
                        // If a matching approval level is found, set the LeaveStatus to "NotStarted"
                        leaveDto.LeaveStatus = Core.Enums.Status.NotStarted;
                    }
                }

                // Check for overlapping leave dates
                bool isOverlapping = await _unitOfWork.empLeaveableRepository.ExistsInDateRangeAsync(
                    leaveDto.EmployeeId, leaveDto.FromDate, leaveDto.ToDate, leaveDto.Id);

                if (isOverlapping)
                {
                    var empName = await _unitOfWork.employeeRepository.SingleOrDefaultAsync(
                        selector: u => u.FirstName + " " + u.LastName,
                        predicate: u => u.Id == leaveDto.EmployeeId && u.CompanyId == leaveDto.CompanyId,
                        token: token
                    );

                    return BadRequest(new
                    {
                        error = true,
                        message = $"Leave period overlaps with an existing leave for Employee: {empName}."
                    });
                }

                string leaveRequestId;
                if (!string.IsNullOrEmpty(leaveDto.Id))
                {
                    // Update existing leave record
                    var existingLeave = await _unitOfWork.empLeaveableRepository.GetByIdAsync(leaveDto.Id, token);
                    if (existingLeave == null)
                    {
                        return NotFound(new { error = true, message = $"Leave record with Id {leaveDto.Id} not found." });
                    }

                    if (leaveDto.Attach != null && leaveDto.Attach.Length > 0)
                    {
                        if (!string.IsNullOrEmpty(existingLeave.AttachDocument))
                        {
                            _fileService.DeleteFile(existingLeave.AttachDocument);
                        }
                        var filePath = _fileService.FileUploadProcessing(leaveDto.Attach, "Media/LeaveDocument");
                        existingLeave.AttachDocument = filePath;
                    }

                    existingLeave.TotalDays = leaveDto.TotalDays;
                    existingLeave.LeaveTypeId = leaveDto.LeaveTypeId;
                    existingLeave.FromDate = leaveDto.FromDate;
                    existingLeave.ToDate = leaveDto.ToDate;
                    existingLeave.Remarks = leaveDto.Remarks;
                    existingLeave.Option = leaveDto.Option;
                    existingLeave.LeaveStatus = leaveDto.LeaveStatus;
                    leaveRequestId = existingLeave.Id;
                }
                else
                {
                    // Create new leave record
                    var newLeave = leaveDto.Adapt<EmpLeaveAvail>();
                    leaveRequestId = Guid.NewGuid().ToString();
                    newLeave.Id = leaveRequestId;
                    newLeave.IsDelete = false;
                    newLeave.LeaveStatus = leaveDto.LeaveStatus;
                    newLeave.CompanyId = comId;
                    newLeave.EmployeeId = employeeId;

                    if (leaveDto.Attach != null && leaveDto.Attach.Length > 0)
                    {
                        var filePath = _fileService.FileUploadProcessing(leaveDto.Attach, "Media/LeaveDocument");
                        newLeave.AttachDocument = filePath;
                    }

                    await _unitOfWork.empLeaveableRepository.AddAsync(newLeave);
                }

                // Process Approval Levels
                List<ApprovalData> approvalDataList = new();

                foreach (var level in approvalLevels.Where(l => l.ApprovalType == "Leave Request"))
                {
                    var associatedType = level.AssociatedType ?? string.Empty;
                    bool isMatching = false;

                    switch (associatedType)
                    {
                        case "All":
                            isMatching = true;  // Applies to all employees
                            break;
                        case "Department":
                            isMatching = level.AssociatedId == employee.DepartmentId;
                            break;
                        case "Designation":
                            isMatching = level.AssociatedId == employee.DesignationId;
                            break;
                        case "Section":
                            isMatching = level.AssociatedId == employee.SectionId;
                            break;
                        case "Line":
                            isMatching = level.AssociatedId == employee.LineId;
                            break;
                        case "Unit":
                            isMatching = level.AssociatedId == employee.UnitId;
                            break;
                        case "Floor":
                            isMatching = level.AssociatedId == employee.FloorId;
                            break;
                        default:
                            isMatching = false;
                            break;
                    }

                    if (isMatching)
                    {
                        approvalDataList.Add(new ApprovalData
                        {
                            Id = Guid.NewGuid().ToString(),
                            ApprovalType = level.ApprovalType,
                            ApprovaerID = level.ApproverId,
                            Status = Status.Pending,
                            tblvalueid = leaveRequestId,
                            CompanyId = leaveDto.CompanyId,
                            CreatedByUserId = leaveDto.UserId
                        });
                    }
                }

                // Save Approval Data if available
                if (approvalDataList.Any())
                {
                    await _unitOfWork.approvalDataReposiotry.AddRangeAsync(approvalDataList);
                }

                await _unitOfWork.SaveAsync(token);
            }

            return Ok(new
            {
                error = false,
                message = "Leave records processed successfully."
            });
        }


        [HttpGet("GetLeaveType")]
        [HttpGet]
        public async Task<IActionResult> SearchVariable(string type, string searchTerm, CancellationToken token)
        {
            try
            {
                var VariableData = await _unitOfWork.variableRepository.GetAllVariableData(type, searchTerm, token);

                // Return the search result in the response
                return Ok(VariableData);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost("SaveLeave")]
        public async Task<IActionResult> SaveLeave([FromBody] Leave model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Leave data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                string companyId = User.GetCompanyId(); ;
                string userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { error = true, message = "Invalid user or company context" });
                }

                // Validate uniqueness of LeaveName and DisplayName under the same CompanyId
                var existingLeave = await _unitOfWork.leaveRepository.SingleOrDefaultAsync(
                    l => l,
                    token,
                    predicate: l =>
                        l.CompanyId == companyId &&
                        (l.LeaveName.ToLower() == model.LeaveName.ToLower() || l.DisplayName.ToLower() == model.DisplayName.ToLower()) &&
                        l.Id != model.Id // Exclude current record when updating
                );

                if (existingLeave != null)
                {
                    return BadRequest(new
                    {
                        error = true,
                        message = "A leave with this LeaveName or DisplayName already exists under the company."
                    });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.leaveRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString();
                    await _unitOfWork.leaveRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred while saving the data." });
            }
        }

        [HttpGet("GetLeaveList")]
        public async Task<JsonResult> GetLeaveList(string searchQuery = "", int page = 1, decimal size = 100)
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

                // If size is 0 or less, fetch all records without pagination
                if (size <= 0)
                {
                    size = await _unitOfWork.leaveRepository.GetTotalRecordCountAsync(searchQuery, companyId, CancellationToken.None);
                }

                // Retrieve leave list based on the company ID and search query
                var leaveList = await _unitOfWork.leaveRepository.GetLeaveListAsync(searchQuery, companyId, CancellationToken.None, page, (int)size);

                if (leaveList == null || !leaveList.Any())
                {
                    return new JsonResult(new
                    {
                        success = true,
                        data = new List<Leave>(),
                        totalRecordCount = 0,
                        pageCount = 0
                    });
                }

                var totalRecordCount = await _unitOfWork.leaveRepository.GetTotalRecordCountAsync(searchQuery, companyId, CancellationToken.None);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the leave list and pagination info in JSON format
                return new JsonResult(new
                {
                    success = true,
                    data = leaveList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });
            }
            catch (Exception ex)
            {
                return new JsonResult(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpGet("DeleteLeave")]
        public async Task<IActionResult> DeleteLeave(string leaveId, CancellationToken token)
        {
            try
            {
                await _unitOfWork.leaveRepository.RemoveAsync(leaveId);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
