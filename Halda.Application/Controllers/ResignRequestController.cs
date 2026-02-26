using Halda.Application.AuthorizationAttribute;
using Halda.Application.Controllers;
using Halda.Application.Email;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Offboarding;
using Halda.Core.Enums;
using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Halda.Utilities.Email;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using static Halda.Core.DTO.FilterDTO.FilterDTO;

//[ChitraAuthorization]
public class ResignRequestController : BaseController
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileService _fileService;
    private readonly IEmailService _emailService;
    //private readonly IEmailComService _emailComService;
    private readonly ILogger<ResignRequestController> _logger;

    public ResignRequestController(IUnitOfWork unitOfWork, IFileService fileService, IEmailService emailService, ILogger<ResignRequestController> logger, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
    {
        _unitOfWork = unitOfWork;
        _fileService = fileService;
        _emailService = emailService;
        //_emailComService = emailComService;
        _logger = logger;
    }



    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public IActionResult ResignRequest(string id)
    {
        ViewBag.id = id;
        return View();
    }

    public ActionResult EmployeeResignationUpload()
    {
        ViewBag.CompanyId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.CompanyId)?.Value;
        ViewBag.UserId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.UserId)?.Value;

        return View();
    }

    [HttpGet]
    [Route("GetResignRequests")]
    public async Task<IActionResult> GetResignRequests(int page = 1, int size = 10, string searchquery = "", string filterData = null)
    {
        var comId = User.GetCompanyId();
        if (comId == null)
        {
            return BadRequest(new
            {
                success = false,
                message = "Company ID not found"
            });
        }

        try
        {
            // Parse filter data if provided
            Dictionary<string, FilterDTO.FilterField> filters = null;
            if (!string.IsNullOrEmpty(filterData) && filterData.ToLower() != "null")
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                try
                {
                    filters = JsonSerializer.Deserialize<Dictionary<string, FilterDTO.FilterField>>(filterData, options);
                    // Optional logging for debugging
                    Console.WriteLine("Deserialized filters count: " + (filters?.Count ?? 0));
                    if (filters != null)
                    {
                        foreach (var filter in filters)
                        {
                            Console.WriteLine($"Field: {filter.Key}, Values count: {filter.Value.Values?.Count ?? 0}");
                        }
                    }
                }
                catch (JsonException ex)
                {
                    // Just log the error instead of returning BadRequest
                    Console.WriteLine("Filter deserialization error: " + ex.Message);
                    // Continue with null filters
                }
            }

            // Get all resign requests first for total count
            var allResignRequests = await _unitOfWork.resignRequestRepository.GetResignRequestsWithDetailsAsync(
                comId,
                searchquery,
                filters
            );

            // Calculate pagination values
            var totalItems = allResignRequests.Count();
            var totalPages = (int)Math.Ceiling(totalItems / (double)size);

            // Apply pagination to the data
            var paginatedData = allResignRequests
                .Skip((page - 1) * size)
                .Take(size)
                .ToList();

            return Ok(new
            {
                success = true,
                message = "Data retrieved successfully",
                data = paginatedData,
                last_page = totalPages,
                current_page = page,
                total = totalItems
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error processing request: " + ex.Message);
            return StatusCode(500, new
            {
                success = false,
                message = "Failed to retrieve data: " + ex.Message,
                data = new object[] { },
                last_page = 0,
                current_page = page,
                total = 0
            });
        }
    }

    [HttpPost]
    [Route("UpdateResignRequestStatus")]
    public async Task<IActionResult> UpdateResignRequestStatus(string id, string status, string remarks, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(status))
            return BadRequest(new { success = false, message = "Invalid input parameters" });

        var comId = User.GetCompanyId();
        var userId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.UserId)?.Value;
        if (comId == null || userId == null)
            return Unauthorized(new { success = false, message = "Company ID or User ID not found" });

        try
        {
            if (!Enum.TryParse<Halda.Core.Enums.Status>(status, true, out var statusEnum))
                return BadRequest(new { success = false, message = "Invalid status" });

            var resignRequest = await _unitOfWork.resignRequestRepository.GetByIdAsync(id, cancellationToken);
            if (resignRequest == null)
                return NotFound(new { success = false, message = "Resign request not found" });

            // Check if request is in approval flow
            if (resignRequest.Status == Status.InApproval)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "This request is in approval flow and cannot be modified by admin"
                });
            }

            // Handle admin approval (no approval levels)
            if (statusEnum == Halda.Core.Enums.Status.Approved)
            {
                // Calculate service length and notice days
                var serviceLength = await _unitOfWork.empReleaseRepository.CalculateServiceLength(
                    resignRequest.EmpId,
                    resignRequest.LastWorkDay,
                    comId);

                var noticeDayServed = await _unitOfWork.empReleaseRepository.CalculateNoticeDayServed(
                    resignRequest.SubmitDate,
                    resignRequest.ResignDate,
                    comId);

                // Check if EmpRelease exists
                var (exists, releaseId, isDeleted) = await _unitOfWork.empReleaseRepository
                    .CheckEmployeeReleaseExistsAsync(resignRequest.EmpId);

                if (exists && !isDeleted)
                {
                    // Update existing release
                    await _unitOfWork.empReleaseRepository.UpdateReleaseFromResignRequestAsync(
                        releaseId,
                        resignRequest.EmpId,
                        resignRequest.ResignDate,
                        resignRequest.ResignationReason ?? "Resignation",
                        resignRequest.LastWorkDay,
                        resignRequest.SubmitDate,
                        remarks ?? string.Empty,
                        resignRequest.ResignLetter,
                        resignRequest.DocumentPath,
                        comId,
                        userId,
                        serviceLength,
                        noticeDayServed
                    );
                }
                else
                {
                    // Create new release record
                    var empRelease = new EmpRelease
                    {
                        Id = Guid.NewGuid().ToString(),
                        EmpId = resignRequest.EmpId,
                        ReleaseDate = resignRequest.ResignDate,
                        ReleaseType = resignRequest.ResignationReason ?? "Resignation",
                        LastPresentDate = resignRequest.LastWorkDay,
                        SubmitDate = resignRequest.SubmitDate,
                        Remarks = remarks ?? string.Empty,
                        ResignLetter = resignRequest.ResignLetter ?? string.Empty,
                        SupportingDocuments = resignRequest.DocumentPath ?? string.Empty,
                        CompanyId = comId,
                        CreatedByUserId = userId,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        UpdateByUserId = userId,
                        IsDelete = false,
                        ServiceLength = serviceLength,
                        NoticeDayServed = noticeDayServed
                    };

                    _unitOfWork.empReleaseRepository.AddRelease(empRelease);
                    await _unitOfWork.SaveAsync(cancellationToken);

                    // Set employee inactive
                    await _unitOfWork.empReleaseRepository.SetEmployeeInactiveAsync(resignRequest.EmpId, comId);
                }

                // Update status to Approved
                await _unitOfWork.resignRequestRepository.UpdateResignRequestStatusAsync(
                    id,
                    Status.Approved,
                    remarks
                );
            }
            else if (statusEnum == Status.Rejected)
            {
                // Update status to Rejected
                await _unitOfWork.resignRequestRepository.UpdateResignRequestStatusAsync(
                    id,
                    Status.Rejected,
                    remarks
                );
            }

            return Ok(new { success = true, message = "Status updated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error updating resign request status for ID: {id}");
            return StatusCode(500, new
            {
                success = false,
                message = "An internal server error occurred. Please try again later.",
                details = ex.Message
            });
        }
    }

    [HttpGet]
    [Route("GetResignRequestById")]
    public async Task<IActionResult> GetResignRequestById(string resignRequestId)
    {
        var comId = User.GetCompanyId();
        if (comId == null)
        {
            return BadRequest(new { success = false, message = "Company ID not found" });
        }

        try
        {
            var resignRequest = await _unitOfWork.resignRequestRepository.GetResignRequestsDetailsEmployee(resignRequestId, comId);

            if (resignRequest == null || !resignRequest.Any())
            {
                return NotFound(new { success = false, message = "Resign request not found" });
            }

            return Ok(new { success = true, data = resignRequest.FirstOrDefault() });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving resign request: {ex.Message}");
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }


    // Method to handle file download
    [HttpGet]
    [Route("ResignRequestDocs/DownloadFile")]
    public IActionResult DownloadFile(string filePath)
    {
        if (string.IsNullOrEmpty(filePath))
        {
            return BadRequest(new { success = false, message = "File path is missing" });
        }

        try
        {
            // Prepare file stream using your provided method
            var fileStream = _fileService.PrepareFileDownload(filePath);

            if (fileStream == null)
            {
                return NotFound(new { success = false, message = "File not found" });
            }

            // Get file name from the file path (if required, you can extract it from the file name)
            var fileName = Path.GetFileName(filePath);

            // Return file as download
            return File(fileStream, "application/octet-stream", fileName);
        }
        catch (FileNotFoundException ex)
        {
            // Log full file path for debugging
            Console.WriteLine("File Not Found: " + ex.Message);
            return NotFound(new { success = false, message = "File not found" });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = "Error downloading file: " + ex.Message });
        }
    }


    [HttpGet]
    [Route("ResignRequestDocs/ViewFile")]
    public IActionResult ViewFile(string filePath)
    {
        if (string.IsNullOrEmpty(filePath))
        {
            return BadRequest(new { success = false, message = "File path is missing" });
        }

        try
        {
            var fileStream = _fileService.PrepareFileDownload(filePath);
            if (fileStream == null)
            {
                return NotFound(new { success = false, message = "File not found" });
            }

            var fileName = Path.GetFileName(filePath);
            var fileExtension = Path.GetExtension(filePath).ToLower();
            var mimeType = GetMimeType(fileExtension);

            // Set inline content disposition for viewing
            Response.Headers.Add("Content-Disposition", $"inline; filename=\"{fileName}\"");
            return File(fileStream, mimeType);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = "Error viewing file: " + ex.Message });
        }
    }

    private string GetMimeType(string fileExtension)
    {
        return fileExtension switch
        {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".xls" => "application/vnd.ms-excel",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".txt" => "text/plain",
            ".csv" => "text/csv",
            _ => "application/octet-stream"
        };
    }

    [HttpPost]
    public async Task<IActionResult> SaveResignationUpload([FromBody] List<ResignRequestUploadDto> resignRequests, CancellationToken token)
    {
        if (resignRequests == null || !resignRequests.Any())
        {
            return BadRequest("The resignation list is empty. Please check the Excel data again.");
        }

        try
        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.CompanyId)?.Value;
            var userId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.UserId)?.Value;

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
            {
                return BadRequest("Company ID or User ID not found in claims.");
            }

            var processedRequests = new List<ResignRequest>();

            foreach (var request in resignRequests)
            {
                // Validate Employee Code
                if (string.IsNullOrEmpty(request.EmployeeCode))
                {
                    return BadRequest($"Employee Code is required for all resignation requests.");
                }

                // Validate and Convert Dates to UTC
                var resignDate = request.ResignDate.HasValue
                    ? DateTime.SpecifyKind(request.ResignDate.Value, DateTimeKind.Utc)
                    : throw new ArgumentException($"Resign Date is required for employee {request.EmployeeCode}.");

                var lastWorkDay = request.LastWorkDay.HasValue
                    ? DateTime.SpecifyKind(request.LastWorkDay.Value, DateTimeKind.Utc)
                    : throw new ArgumentException($"Last Work Day is required for employee {request.EmployeeCode}.");

                var submitDate = request.SubmitDate.HasValue
                    ? DateTime.SpecifyKind(request.SubmitDate.Value, DateTimeKind.Utc)
                    : throw new ArgumentException($"Submit Date is required for employee {request.EmployeeCode}.");



                // Get Employee ID
                var employeeId = await _unitOfWork.resignRequestRepository.GetEmployeeIdByCodeAndCompany(request.EmployeeCode, companyId, token);

                if (string.IsNullOrEmpty(employeeId))
                {
                    // Log detailed information about the failed employee lookup
                    _logger.LogWarning($"Employee not found - Code: {request.EmployeeCode}, Company ID: {companyId}");
                    return BadRequest($"Employee with code {request.EmployeeCode} not found in the company.");
                }

                var resignRequest = new ResignRequest
                {
                    Id = Guid.NewGuid().ToString(),
                    EmpId = employeeId,
                    CompanyId = companyId,
                    ResignDate = resignDate,
                    LastWorkDay = lastWorkDay,
                    SubmitDate = submitDate,
                    ResignationReason = request.ResignationReason ?? "Bulk Upload",
                    Status = Status.Pending,
                    DateUpdated = DateTime.UtcNow,
                    UpdateByUserId = userId
                };

                processedRequests.Add(resignRequest);
            }

            // Bulk insert
            _unitOfWork.resignRequestRepository.AddRange(processedRequests);
            await _unitOfWork.SaveAsync(token);

            return Ok(new
            {
                Message = "Resignation list saved successfully.",
                ProcessedCount = processedRequests.Count
            });
        }
        catch (DbUpdateException dbEx)
        {
            // More detailed logging for database update exceptions
            _logger.LogError(dbEx, "Database update error during resignation save");
            return StatusCode(500, new
            {
                Message = "Database error saving resignation list",
                Error = dbEx.InnerException?.Message ?? dbEx.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error saving resignation list");
            return StatusCode(500, new
            {
                Message = "Unexpected error saving resignation list",
                Error = ex.Message
            });
        }
    }

    // Add this new method to your ResignRequestController class

    // Add these new methods to your ResignRequestController class

    [HttpGet]
    [Route("GetNoticePeriod")]
    public async Task<IActionResult> GetNoticePeriod()
    {
        var comId = User.GetCompanyId();
        if (comId == null)
        {
            return BadRequest(new { success = false, message = "Company ID not found" });
        }

        try
        {
            var noticePeriod = await _unitOfWork.resignRequestRepository.GetNoticePeriodAsync(comId);

            return Ok(new
            {
                success = true,
                data = new { noticePeriod = noticePeriod ?? 0 }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving notice period");
            return StatusCode(500, new
            {
                success = false,
                message = "Error retrieving notice period: " + ex.Message
            });
        }
    }

    [HttpPost]
    [Route("UpdateNoticePeriod")]
    public async Task<IActionResult> UpdateNoticePeriod([FromBody] UpdateNoticePeriodDto request)
    {
        var comId = User.GetCompanyId();
        var userId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.UserId)?.Value;

        if (comId == null || userId == null)
        {
            return BadRequest(new { success = false, message = "Company ID or User ID not found" });
        }

        if (request.NoticePeriod < 0)
        {
            return BadRequest(new { success = false, message = "Notice period cannot be negative" });
        }

        try
        {
            var result = await _unitOfWork.resignRequestRepository.UpdateNoticePeriodAsync(
                comId, userId, request.NoticePeriod);

            if (result)
            {
                return Ok(new { success = true, message = "Notice period updated successfully" });
            }
            else
            {
                return BadRequest(new { success = false, message = "Failed to update notice period" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating notice period");
            return StatusCode(500, new
            {
                success = false,
                message = "Error updating notice period: " + ex.Message
            });
        }
    }


}

