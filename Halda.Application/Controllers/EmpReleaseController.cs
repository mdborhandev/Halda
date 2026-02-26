using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Offboarding;
using Halda.Core.Enums;
using Halda.Core.Models;
using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using static Halda.Core.DTO.FilterDTO.FilterDTO;

namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class EmpReleaseController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly ILogger<EmpReleaseController> _logger;
        private readonly AuditLogDbContext _auditContext;

        public EmpReleaseController(IUnitOfWork unitOfWork, IFileService fileService, ILogger<EmpReleaseController> logger, AuditLogDbContext auditContext, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, auditContext, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _logger = logger;
            _auditContext = auditContext;
        }

        [HttpGet]
        public async Task<IActionResult> EmpReleaseIndex()
        {
            return View();
        }

        public ActionResult EmployeeReleaseUpload()
        {
            ViewBag.CompanyId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.CompanyId)?.Value;
            ViewBag.UserId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.UserId)?.Value;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID not found" });
                }

                var employees = await _unitOfWork.empReleaseRepository.GetEmployeesAsync(companyId);
                return Json(new { success = true, data = employees });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Failed to fetch employees", details = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID not found" });
                }

                var employees = await _unitOfWork.empReleaseRepository.GetAllEmployeesAsync(companyId);
                return Json(new { success = true, data = employees });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Failed to fetch employees", details = ex.Message });
            }
        }

        // Updated GetReleaseList method with "All" support:

        public async Task<IActionResult> GetReleaseList(
            int page = 1,
            int size = 10,
            string searchquery = "",
            string filterData = null)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Company ID not found in claims",
                        data = new object[] { },
                        last_page = 0
                    });
                }

                // Parse filter data if provided
                Dictionary<string, FilterDTO.FilterField> filters = null;
                if (!string.IsNullOrEmpty(filterData))
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    try
                    {
                        filters = JsonSerializer.Deserialize<Dictionary<string, FilterDTO.FilterField>>(filterData, options);
                    }
                    catch (JsonException ex)
                    {
                        _logger.LogError(ex, "Error parsing filter data");
                        return BadRequest(new
                        {
                            success = false,
                            message = "Invalid filter format: " + ex.Message,
                            data = new object[] { },
                            last_page = 0
                        });
                    }
                }

                // Get all releases (filtered) and convert to list immediately
                var allReleasesList = (await _unitOfWork.empReleaseRepository
                    .GetAllReleases(companyId, searchquery, filters))
                    .ToList();

                // Get total count
                var totalCount = allReleasesList.Count;

                List<EmpReleaseDto> pagedReleases;
                int totalPages;

                // Check if "All" is selected (size = 0 or very large number like 999999)
                if (size <= 0 || size >= 999999)
                {
                    // Return all data without pagination
                    pagedReleases = allReleasesList;
                    totalPages = 1; // Only one page when showing all
                    size = totalCount; // Set size to total count for response
                }
                else
                {
                    // Calculate total pages
                    totalPages = totalCount > 0 ? (int)Math.Ceiling(totalCount / (double)size) : 0;

                    // Apply pagination
                    pagedReleases = allReleasesList
                        .Skip((page - 1) * size)
                        .Take(size)
                        .ToList();
                }

                return Ok(new
                {
                    success = true,
                    message = "Data retrieved successfully",
                    data = pagedReleases,
                    last_page = totalPages,
                    total = totalCount,
                    current_page = page,
                    per_page = size
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving release list");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to retrieve data: " + ex.Message,
                    data = new object[] { },
                    last_page = 0,
                    total = 0,
                    current_page = page,
                    per_page = size
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetReleaseById(string id)
        {
            try
            {
                string? companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Unauthorized("Company ID is required");
                }

                if (string.IsNullOrEmpty(id))
                {
                    return Json(new { success = false, message = "Release ID is required" });
                }

                var release = await _unitOfWork.empReleaseRepository.GetReleaseByIdAsync(id);

                if (release == null)
                {
                    return Json(new { success = false, message = "Release not found" });
                }

                return Json(new { success = true, data = release });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error fetching release details", details = ex.Message });
            }
        }


        //[HttpPost]
        //public async Task<IActionResult> SaveRelease([FromBody] EmpRelease model)
        //{
        //    Console.WriteLine($"Received model: {JsonSerializer.Serialize(model)}");
        //    if (model == null)
        //    {
        //        return Json(new { success = false, message = "Invalid request data." });
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        var comId = User.GetCompanyId();
        //        var userId = User.GetUserId();

        //        try
        //        {
        //            var (exists, existingReleaseId, isDeleted) = await _unitOfWork.empReleaseRepository.CheckEmployeeReleaseExistsAsync(model.EmpId);

        //            // Calculate service length and notice days served
        //            var serviceLength = await _unitOfWork.empReleaseRepository.CalculateServiceLength(
        //                model.EmpId, model.LastPresentDate, comId);
        //            var noticeDayServed = await _unitOfWork.empReleaseRepository.CalculateNoticeDayServed(
        //        model.SubmitDate, model.ReleaseDate, comId);

        //            var release = new EmpRelease
        //            {
        //                CompanyId = comId,
        //                CreatedByUserId = userId,
        //                EmpId = model.EmpId,
        //                ReleaseType = model.ReleaseType,
        //                ReleaseDate = DateTime.SpecifyKind(model.ReleaseDate, DateTimeKind.Utc),
        //                LastPresentDate = DateTime.SpecifyKind(model.LastPresentDate, DateTimeKind.Utc),
        //                SubmitDate = DateTime.SpecifyKind(model.SubmitDate, DateTimeKind.Utc),
        //                ResignLetter = model.ResignLetter,
        //                SupportingDocuments = model.SupportingDocuments,
        //                Remarks = model.Remarks,
        //                ServiceLength = serviceLength,
        //                NoticeDayServed = noticeDayServed,
        //                IsDelete = false,
        //                DateAdded = DateTime.UtcNow,
        //                DateUpdated = DateTime.UtcNow,
        //                UpdateByUserId = userId
        //            };

        //            if (exists && !isDeleted)
        //            {
        //                release.Id = existingReleaseId;
        //                await _unitOfWork.empReleaseRepository.UpdateReleaseAsync(release);
        //            }
        //            else if (!string.IsNullOrEmpty(model.Id))
        //            {
        //                release.Id = model.Id;
        //                await _unitOfWork.empReleaseRepository.UpdateReleaseAsync(release);
        //            }
        //            else
        //            {
        //                release.Id = Guid.NewGuid().ToString();
        //                await _unitOfWork.empReleaseRepository.AddReleaseAsync(release);
        //                await _unitOfWork.empReleaseRepository.SetEmployeeInactiveAsync(model.EmpId, comId);
        //            }

        //            return Json(new { success = true, message = "Release saved successfully and employee set inactive." });
        //        }
        //        catch (Exception ex)
        //        {
        //            _logger.LogError(ex, "Error saving release for employee ID: {EmpId}", model.EmpId);
        //            return Json(new { success = false, message = $"Error saving release: {ex.Message}" });
        //        }
        //    }

        //    var errors = ModelState.Values
        //        .SelectMany(v => v.Errors)
        //        .Select(e => e.ErrorMessage)
        //        .ToList();

        //    return Json(new
        //    {
        //        success = false,
        //        message = "Invalid data.",
        //        errors = errors
        //    });
        //}

        [HttpPost]
        public async Task<IActionResult> SaveRelease([FromBody] EmpRelease model, CancellationToken token = default)
        {
            Console.WriteLine($"Received model: {System.Text.Json.JsonSerializer.Serialize(model)}");

            if (model == null)
            {
                return Json(new { success = false, message = "Invalid request data." });
            }

            if (ModelState.IsValid)
            {
                var comId = User.GetCompanyId();
                var userId = User.GetUserId();

                try
                {
                    // Audit logging setup
                    var jsonOptions = new System.Text.Json.JsonSerializerOptions
                    {
                        ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                        WriteIndented = true,
                        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                    };

                    object? oldDetached = null;
                    bool isUpdate = false;

                    var (exists, existingReleaseId, isDeleted) = await _unitOfWork.empReleaseRepository.CheckEmployeeReleaseExistsAsync(model.EmpId);

                    if (exists && !isDeleted)
                    {
                        isUpdate = true;
                        var existingRelease = await _unitOfWork.empReleaseRepository.GetByIdAsync(existingReleaseId, token);
                        if (existingRelease != null)
                        {
                            oldDetached = System.Text.Json.JsonSerializer.Deserialize<EmpRelease>(
                                System.Text.Json.JsonSerializer.Serialize(existingRelease, jsonOptions), jsonOptions
                            );
                        }
                    }
                    else if (!string.IsNullOrEmpty(model.Id))
                    {
                        isUpdate = true;
                        var existingRelease = await _unitOfWork.empReleaseRepository.GetByIdAsync(model.Id, token);
                        if (existingRelease != null)
                        {
                            oldDetached = System.Text.Json.JsonSerializer.Deserialize<EmpRelease>(
                                System.Text.Json.JsonSerializer.Serialize(existingRelease, jsonOptions), jsonOptions
                            );
                        }
                    }

                    // Calculate service length and notice days served
                    var serviceLength = await _unitOfWork.empReleaseRepository.CalculateServiceLength(
                        model.EmpId, model.LastPresentDate, comId);
                    var noticeDayServed = await _unitOfWork.empReleaseRepository.CalculateNoticeDayServed(
                        model.SubmitDate, model.ReleaseDate, comId);

                    var release = new EmpRelease
                    {
                        CompanyId = comId,
                        CreatedByUserId = userId,
                        EmpId = model.EmpId,
                        ReleaseType = model.ReleaseType,
                        ReleaseDate = DateTime.SpecifyKind(model.ReleaseDate, DateTimeKind.Utc),
                        LastPresentDate = DateTime.SpecifyKind(model.LastPresentDate, DateTimeKind.Utc),
                        SubmitDate = DateTime.SpecifyKind(model.SubmitDate, DateTimeKind.Utc),
                        ResignLetter = model.ResignLetter,
                        SupportingDocuments = model.SupportingDocuments,
                        Remarks = model.Remarks,
                        ServiceLength = serviceLength,
                        NoticeDayServed = noticeDayServed,
                        IsDelete = false,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        UpdateByUserId = userId
                    };

                    if (exists && !isDeleted)
                    {
                        release.Id = existingReleaseId;
                        await _unitOfWork.empReleaseRepository.UpdateReleaseAsync(release);
                    }
                    else if (!string.IsNullOrEmpty(model.Id))
                    {
                        release.Id = model.Id;
                        await _unitOfWork.empReleaseRepository.UpdateReleaseAsync(release);
                    }
                    else
                    {
                        release.Id = Guid.NewGuid().ToString();
                        await _unitOfWork.empReleaseRepository.AddReleaseAsync(release);
                        await _unitOfWork.empReleaseRepository.SetEmployeeInactiveAsync(model.EmpId, comId);
                    }

                    await _unitOfWork.SaveAsync(token);

                    // নতুন values capture
                    var newDetached = System.Text.Json.JsonSerializer.Deserialize<EmpRelease>(
                        System.Text.Json.JsonSerializer.Serialize(release, jsonOptions), jsonOptions
                    );

                    // Audit log insert — আগের স্টাইলে
                    await InsertIntoAuditLog(
                        tableName: "EmpRelease",
                        action: isUpdate ? "Update" : "Create",
                        oldValues: oldDetached,
                        newValues: newDetached,
                        changedColumns: $"EmpId: {model.EmpId ?? "N/A"} | ReleaseType: {model.ReleaseType ?? "N/A"}"
                    );

                    return Json(new { success = true, message = "Release saved successfully and employee set inactive." });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error saving release for employee ID: {EmpId}", model.EmpId);
                    return Json(new { success = false, message = $"Error saving release: {ex.Message}" });
                }
            }

            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return Json(new
            {
                success = false,
                message = "Invalid data.",
                errors = errors
            });
        }


        //[HttpPost]
        //public async Task<IActionResult> DeleteReleaseAsync(string id)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(id))
        //        {
        //            return BadRequest(new { success = false, message = "Release ID is required" });
        //        }

        //        // Retrieve the EmpRelease record to get empId
        //        var release = await _unitOfWork.empReleaseRepository.GetReleaseByIdAsync(id);
        //        if (release == null)
        //        {
        //            return NotFound(new { success = false, message = "Release not found" });
        //        }

        //        // Store empId for ResignRequest update
        //        var empId = release.EmpId;

        //        // Delete the EmpRelease record
        //        var success = await _unitOfWork.empReleaseRepository.DeleteReleaseAsync(id);
        //        if (!success)
        //        {
        //            return NotFound(new { success = false, message = "Release not found" });
        //        }

        //        // Update ResignRequest records for the empId
        //        var resignRequestUpdated = await _unitOfWork.resignRequestRepository.UpdateResignRequestOnReleaseDeleteAsync(empId);
        //        if (!resignRequestUpdated)
        //        {
        //            // Log the fact that no ResignRequest records were updated, but don't fail the request
        //            Console.WriteLine($"No ResignRequest records found or updated for empId: {empId}");
        //        }

        //        // Save changes (assuming UnitOfWork handles all repositories)
        //        await _unitOfWork.exitInterviewRepository.SaveChangesAsync();

        //        return Ok(new { success = true, message = "Record deleted successfully" });
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception for debugging
        //        Console.WriteLine($"Error deleting release: {ex.Message}");
        //        return Ok(new { success = false, message = "Failed to delete record", details = ex.Message });
        //    }
        //}


        // Method to handle file download


        [HttpPost]
        public async Task<IActionResult> DeleteReleaseAsync(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return BadRequest(new { success = false, message = "Release ID is required" });
                }

                // Retrieve the EmpRelease record to get empId
                var release = await _unitOfWork.empReleaseRepository.GetReleaseByIdAsync(id);
                if (release == null)
                {
                    return NotFound(new { success = false, message = "Release not found" });
                }

                // Audit logging setup 
                var jsonOptions = new System.Text.Json.JsonSerializerOptions
                {
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                };

                // old values capture (deep copy)
                var oldDetached = System.Text.Json.JsonSerializer.Deserialize<EmpRelease>(
                    System.Text.Json.JsonSerializer.Serialize(release, jsonOptions), jsonOptions
                );

                // Store empId for ResignRequest update
                var empId = release.EmpId;

                // Delete the EmpRelease record
                var success = await _unitOfWork.empReleaseRepository.DeleteReleaseAsync(id);
                if (!success)
                {
                    return NotFound(new { success = false, message = "Release not found" });
                }

                // Update ResignRequest records for the empId
                var resignRequestUpdated = await _unitOfWork.resignRequestRepository.UpdateResignRequestOnReleaseDeleteAsync(empId);
                if (!resignRequestUpdated)
                {
                    // Log the fact that no ResignRequest records were updated, but don't fail the request
                    Console.WriteLine($"No ResignRequest records found or updated for empId: {empId}");
                }

                // Save changes (assuming UnitOfWork handles all repositories)
                await _unitOfWork.exitInterviewRepository.SaveChangesAsync();

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "EmpRelease",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"ReleaseId: {id} | EmpId: {empId ?? "N/A"} | ReleaseType: {release.ReleaseType ?? "N/A"}"
                );

                return Ok(new { success = true, message = "Record deleted successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                Console.WriteLine($"Error deleting release: {ex.Message}");
                return Ok(new { success = false, message = "Failed to delete record", details = ex.Message });
            }
        }

        [HttpGet]
        [Route("EmpreleaseDocs/DownloadFile")]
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

        // Add this to your EmpReleaseController.cs file

        [HttpGet]
        [Route("EmpRelease/CheckEmployeeReleaseExists")]
        public async Task<IActionResult> CheckEmployeeReleaseExists(string empId)
        {
            if (string.IsNullOrEmpty(empId))
            {
                return Json(new { exists = false, message = "Employee ID is required" });
            }

            try
            {
                var (exists, releaseId, isDeleted) = await _unitOfWork.empReleaseRepository.CheckEmployeeReleaseExistsAsync(empId);

                if (exists)
                {
                    return Json(new { exists = true, releaseId = releaseId, isDeleted = isDeleted });
                }
                else
                {
                    return Json(new { exists = false });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if employee release exists for empId: {EmpId}", empId);
                return Json(new { exists = false, message = "Error checking employee release status" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveReleaseUpload([FromBody] List<EmpReleaseUploadDto> releases, CancellationToken token)
        {
            if (releases == null || !releases.Any())
            {
                return BadRequest("The release list is empty. Please check the Excel data again.");
            }

            try
            {
                var companyId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.CompanyId)?.Value;
                var userId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.UserId)?.Value;

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest("Company ID or User ID not found in claims.");
                }

                var processedReleases = new List<(EmpRelease Release, bool IsUpdate)>();
                var errorMessages = new List<string>();

                foreach (var release in releases)
                {
                    try
                    {
                        if (string.IsNullOrEmpty(release.EmployeeCode))
                        {
                            errorMessages.Add("Employee Code is required for all release entries.");
                            continue;
                        }

                        var employeeId = await _unitOfWork.empReleaseRepository.GetEmployeeIdByCodeAndCompany(release.EmployeeCode, companyId, token);

                        if (string.IsNullOrEmpty(employeeId))
                        {
                            errorMessages.Add($"Employee not found: {release.EmployeeCode}");
                            continue;
                        }

                        // Calculate service length and notice days served
                        var serviceLength = await _unitOfWork.empReleaseRepository.CalculateServiceLength(
                            employeeId, release.SubmitDate, companyId);
                        var noticeDayServed = await _unitOfWork.empReleaseRepository.CalculateNoticeDayServed(
                            release.LastPresentDate, release.ReleaseDate, companyId);

                        var (exists, releaseId, isDeleted) = await _unitOfWork.empReleaseRepository.CheckEmployeeReleaseExistsAsync(employeeId);

                        var utcNow = DateTime.UtcNow;
                        EmpRelease releaseEntity;

                        bool isUpdate = exists && !isDeleted;

                        if (isUpdate)
                        {
                            releaseEntity = await _unitOfWork.empReleaseRepository.GetReleaseByIdAsync(releaseId);
                            if (releaseEntity == null)
                            {
                                errorMessages.Add($"Failed to retrieve existing release for employee {release.EmployeeCode}");
                                continue;
                            }
                        }
                        else
                        {
                            releaseEntity = new EmpRelease
                            {
                                Id = Guid.NewGuid().ToString(),
                                DateAdded = utcNow
                            };
                        }

                        // Update fields including service length and notice days served
                        releaseEntity.EmpId = employeeId;
                        releaseEntity.CompanyId = companyId;
                        releaseEntity.ReleaseDate = DateTime.SpecifyKind(release.ReleaseDate, DateTimeKind.Utc);
                        releaseEntity.SubmitDate = DateTime.SpecifyKind(release.SubmitDate, DateTimeKind.Utc);
                        releaseEntity.LastPresentDate = DateTime.SpecifyKind(release.LastPresentDate, DateTimeKind.Utc);
                        releaseEntity.ReleaseType = release.ReleaseType;
                        releaseEntity.Remarks = release.Remarks;
                        releaseEntity.ServiceLength = serviceLength;
                        releaseEntity.NoticeDayServed = noticeDayServed;
                        releaseEntity.DateUpdated = utcNow;
                        releaseEntity.UpdateByUserId = userId;
                        releaseEntity.IsDelete = false;

                        if (isUpdate)
                        {
                            _unitOfWork.empReleaseRepository.UpdateRelease(releaseEntity);
                        }
                        else
                        {
                            _unitOfWork.empReleaseRepository.AddRelease(releaseEntity);
                            await _unitOfWork.empReleaseRepository.SetEmployeeInactiveAsync(employeeId, companyId);
                        }

                        processedReleases.Add((releaseEntity, isUpdate));
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error processing employee {release?.EmployeeCode}");
                        errorMessages.Add($"Error processing {release?.EmployeeCode}: {ex.Message}");
                    }
                }

                if (errorMessages.Any())
                {
                    return BadRequest(new
                    {
                        Message = "Some entries had errors",
                        Errors = errorMessages,
                        ProcessedCount = processedReleases.Count
                    });
                }

                await _unitOfWork.SaveAsync(token);

                int updatedCount = processedReleases.Count(r => r.IsUpdate);
                int newCount = processedReleases.Count(r => !r.IsUpdate);

                return Ok(new
                {
                    Message = "Release list processed successfully",
                    ProcessedCount = processedReleases.Count,
                    UpdatedCount = updatedCount,
                    NewCount = newCount
                });
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error saving release list");
                return StatusCode(500, new
                {
                    Message = "Database error saving release list",
                    Error = dbEx.InnerException?.Message ?? dbEx.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error processing release list");
                return StatusCode(500, new
                {
                    Message = "Unexpected error processing release list",
                    Error = ex.Message
                });
            }
        }


        [HttpPost]
        public async Task<IActionResult> SaveReleaseType([FromBody] VariableData model, CancellationToken token)
        {
            if (model == null || string.IsNullOrEmpty(model.Value))
            {
                return BadRequest(new { error = true, message = "Invalid Release Type data" });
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

                // Set type to "Release Type" as per requirement
                model.Type = "Release Type";

                // Check if this release type value already exists
                var existingType = await _unitOfWork.variableRepository.SingleOrDefaultAsync(
                    g => g,
                    token,
                    predicate: g =>
                        g.CompanyId == companyId &&
                        g.Type.ToLower() == model.Type.ToLower() &&
                        g.Value.ToLower() == model.Value.ToLower()
                );

                if (existingType != null)
                {
                    return BadRequest(new { error = true, message = "This Release Type already exists in the company" });
                }

                // Set CompanyId
                model.CompanyId = companyId;
                model.Id = Guid.NewGuid().ToString();

                // Save to database
                await _unitOfWork.variableRepository.AddAsync(model);
                await _unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    error = false,
                    message = "Release Type saved successfully",
                    value = model.Value,
                    id = model.Id
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving Release Type");
                return StatusCode(500, new { error = true, message = "An error occurred while processing your request." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> CheckResignRequest(string empId)
        {
            if (string.IsNullOrEmpty(empId))
            {
                return Json(new { exists = false });
            }

            try
            {
                var resignRequestExists = await _unitOfWork.empReleaseRepository.CheckResignRequestWithStatusAsync(empId, Status.Pending);
                return Json(new { exists = resignRequestExists });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking resign request for employee ID: {EmpId}", empId);
                return Json(new { exists = false, error = ex.Message });
            }
        }
    }
}