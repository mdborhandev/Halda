using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO.Offboarding;
using Halda.Core.Enums;
using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Halda.Utilities.Email;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IO.Compression;
using System.Security.Claims;
using System.Text.Json;

namespace Halda.Controllers
{
   // [ChitraAuthorization]
    [Route("ResignRequestUser")]
    public class ResignRequestUserController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IEmailService _emailService;

        private readonly ILogger<ResignRequestUserController> _logger; // Add ILogger for debugging

        public ResignRequestUserController(IUnitOfWork unitOfWork, IFileService fileService, IEmailService emailService, ILogger<ResignRequestUserController> logger)
        {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _logger = logger; // Inject ILogger
            _emailService = emailService;
        }


        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            var comId = Request.Cookies["ComId"]?.Trim();

            var employee = await _unitOfWork.resignRequestRepository.GetEmployeeByIdAsync(employeeId, comId, CancellationToken.None);

            ViewBag.EmployeeId = employeeId;
            ViewBag.ComId = comId;
            return View(employee);
        }

        // Keep the GetEmployeeById method for AJAX calls if needed
        [HttpGet("GetEmployeeById")]
        public async Task<IActionResult> GetEmployeeById(string id, string comId)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    id = Request.Cookies["EmployeeId"]?.Trim();
                    if (string.IsNullOrEmpty(id))
                    {
                        return Json(new { success = false, message = "Employee ID is required." });
                    }
                }

                if (string.IsNullOrEmpty(comId))
                {
                    comId = Request.Cookies["ComId"]?.Trim();
                    if (string.IsNullOrEmpty(comId))
                    {
                        return Json(new { success = false, message = "Company ID is required." });
                    }
                }

                id = id.Trim('"');
                comId = comId.Trim('"');

                var employee = await _unitOfWork.resignRequestRepository.GetEmployeeByIdAsync(id, comId, CancellationToken.None);

                if (employee == null)
                {
                    return Json(new { success = false, message = "Employee not found." });
                }

                return Json(new
                {
                    success = true,
                    firstName = employee.FirstName,
                    lastName = employee.LastName,
                    isActive = employee.IsActive,
                    photoPath = employee.PhotoPath,
                    primaryMNo = employee.PrimaryMNo,
                    primaryEmail = employee.PrimaryEmail,
                    designation = employee.Designation,
                    department = employee.Department,
                    designationId = employee.DesignationId,
                    employeeCode = employee.EmployeeCode
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while retrieving employee data." });
            }
        }


        [HttpPost]
        [Route("SubmitResignRequest")]
        public async Task<IActionResult> SubmitResignRequest([FromForm] ResignRequestDTO dto)
        {
            var comid = User.GetCompanyId();
            if (comid == null)
                return BadRequest(new { success = false, message = "Company ID not found in claims" });

            var userId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
                return BadRequest(new { success = false, message = "User ID not found in claims" });

            try
            {
                string employeeId = dto.EmployeeId;
                if (string.IsNullOrEmpty(employeeId))
                    employeeId = await _unitOfWork.resignRequestRepository.GetEmployeeId(userId, comid, CancellationToken.None);

                if (employeeId == null)
                    return BadRequest(new { success = false, message = "Employee not found" });

                // Check if this is a resubmission (existing request)
                var existingRequest = await _unitOfWork.resignRequestRepository.GetResignRequestByEmployeeIdAsync(
                    employeeId,
                    comid,
                    CancellationToken.None
                );

                bool isResubmission = existingRequest != null &&
                                     (existingRequest.Status == Status.Rejected || existingRequest.Status == Status.Pending);

                var resignRequest = new ResignRequest
                {
                    Id = existingRequest?.Id ?? Guid.NewGuid().ToString(),
                    EmpId = employeeId,
                    CompanyId = comid,
                    ResignDate = DateTime.SpecifyKind(dto.ResignDate, DateTimeKind.Utc),
                    LastWorkDay = DateTime.SpecifyKind(dto.LastWorkDay, DateTimeKind.Utc),
                    ResignationReason = dto.ResignationReason,
                    Status = Status.Pending, // Always set to Pending initially
                    ResignLetter = existingRequest?.ResignLetter ?? "",
                    DocumentPath = existingRequest?.DocumentPath ?? "",
                    Remarks = "" // Clear remarks on resubmission
                };

                // File handling code...
                List<string> removedResignLetters = new List<string>();
                List<string> removedSupportingDocs = new List<string>();

                if (!string.IsNullOrEmpty(dto.RemovedResignLetterFiles))
                    removedResignLetters = JsonSerializer.Deserialize<List<string>>(dto.RemovedResignLetterFiles);

                if (!string.IsNullOrEmpty(dto.RemovedSupportingDocuments))
                    removedSupportingDocs = JsonSerializer.Deserialize<List<string>>(dto.RemovedSupportingDocuments);

                // Handle resign letter files
                if (dto.ResignLetterFiles != null && dto.ResignLetterFiles.Any())
                {
                    var resignLetterPaths = new List<string>();
                    foreach (var file in dto.ResignLetterFiles)
                    {
                        if (file != null && file.Length > 0)
                        {
                            string fileName = Path.GetFileName(file.FileName);
                            string directoryPath = Path.Combine(Directory.GetCurrentDirectory(), "Media", "ResignLetter");

                            if (!Directory.Exists(directoryPath))
                                Directory.CreateDirectory(directoryPath);

                            string filePath = Path.Combine(directoryPath, fileName);
                            if (System.IO.File.Exists(filePath))
                            {
                                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                                string extension = Path.GetExtension(fileName);
                                fileName = $"{fileNameWithoutExt}_{DateTime.Now:yyyyMMddHHmmss}{extension}";
                                filePath = Path.Combine(directoryPath, fileName);
                            }

                            using (var stream = new FileStream(filePath, FileMode.Create))
                                await file.CopyToAsync(stream);

                            string relativePath = Path.Combine("Media", "ResignLetter", fileName).Replace("\\", "/");
                            resignLetterPaths.Add(relativePath);
                        }
                    }
                    resignRequest.ResignLetter = string.Join(";", resignLetterPaths);
                }
                else if (!string.IsNullOrEmpty(dto.ResignLetter))
                {
                    resignRequest.ResignLetter = dto.ResignLetter;
                }

                // Handle supporting document files
                if (dto.SupportingDocumentFiles != null && dto.SupportingDocumentFiles.Any())
                {
                    var supportingDocPaths = new List<string>();
                    foreach (var file in dto.SupportingDocumentFiles)
                    {
                        if (file != null && file.Length > 0)
                        {
                            string fileName = Path.GetFileName(file.FileName);
                            string directoryPath = Path.Combine(Directory.GetCurrentDirectory(), "Media", "ResignDocs");

                            if (!Directory.Exists(directoryPath))
                                Directory.CreateDirectory(directoryPath);

                            string filePath = Path.Combine(directoryPath, fileName);
                            if (System.IO.File.Exists(filePath))
                            {
                                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                                string extension = Path.GetExtension(fileName);
                                fileName = $"{fileNameWithoutExt}_{DateTime.Now:yyyyMMddHHmmss}{extension}";
                                filePath = Path.Combine(directoryPath, fileName);
                            }

                            using (var stream = new FileStream(filePath, FileMode.Create))
                                await file.CopyToAsync(stream);

                            string relativePath = Path.Combine("Media", "ResignDocs", fileName).Replace("\\", "/");
                            supportingDocPaths.Add(relativePath);
                        }
                    }
                    resignRequest.DocumentPath = string.Join(";", supportingDocPaths);
                }
                else if (!string.IsNullOrEmpty(dto.DocumentPath))
                {
                    resignRequest.DocumentPath = dto.DocumentPath;
                }

                var (success, message) = await _unitOfWork.resignRequestRepository.UpsertResignRequestAsync(
                    resignRequest,
                    removedResignLetters,
                    removedSupportingDocs
                );

                if (success)
                {
                    // If this is a resubmission, delete old approval records first
                    if (isResubmission)
                    {
                        var oldApprovals = await _unitOfWork.approvalDataReposiotry
                            .GetApprovalsByTableValueIdAsync(resignRequest.Id, CancellationToken.None);

                        if (oldApprovals.Any())
                        {
                            foreach (var oldApproval in oldApprovals)
                            {
                                oldApproval.IsDelete = true;
                                oldApproval.DateUpdated = DateTime.UtcNow;
                            }
                            await _unitOfWork.approvalDataReposiotry.EditAllApprovalDataAsync(oldApprovals, CancellationToken.None);
                        }
                    }

                    // Check for approval levels
                    var approvalLevels = await _unitOfWork.subapprovalLevelRepository
                        .GetSubApprovalLevelsByTypeAndEmployeeId("Resign Request", resignRequest.EmpId, comid, CancellationToken.None);

                    if (approvalLevels != null && approvalLevels.Any())
                    {
                        // Update status to InApproval
                        await _unitOfWork.resignRequestRepository.UpdateResignRequestStatusAsync(
                            resignRequest.Id,
                            Status.InApproval,
                            " "
                        );

                        // Create NEW approval records (whether first submission or resubmission)
                        List<ApprovalData> approvals = new List<ApprovalData>();
                        foreach (var level in approvalLevels.Where(l => l.ApprovalType == "Resign Request"))
                        {
                            approvals.Add(new ApprovalData
                            {
                                Id = Guid.NewGuid().ToString(),
                                ApprovalType = level.ApprovalType,
                                ApprovaerID = level.ApproverId,
                                Status = Status.Pending,
                                LevelOrder = level.LevelOrder,
                                tblvalueid = resignRequest.Id,
                                CompanyId = comid,
                                CreatedByUserId = userId
                            });
                        }

                        if (approvals.Any())
                        {
                            await _unitOfWork.approvalDataReposiotry.AddRangeAsync(approvals);

                            // Send notifications to first-level approvers
                            var minLevel = approvalLevels.Min(l => l.LevelOrder);
                            var firstLevelApprovers = approvals.Where(a => a.LevelOrder == minLevel).ToList();

                            foreach (var approver in firstLevelApprovers)
                            {
                                var approverDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(approver.ApprovaerID, CancellationToken.None);
                                if (approverDetails != null)
                                {
                                    var employeeDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(resignRequest.EmpId, CancellationToken.None);
                                    var employeeDept = await _unitOfWork.departmentRepository.GetByIdAsync(employeeDetails?.DepartmentId, CancellationToken.None);
                                    var employeeDesig = await _unitOfWork.designationRepository.GetByIdAsync(employeeDetails?.DesignationId, CancellationToken.None);

                                    string subject = isResubmission ? "Resignation Resubmission - Approval Request" : "Resignation Approval Request";
                                    string link = Url.Action("ApprovingList", "Administration", new
                                    {
                                        type = "Resign Request",
                                        associateType = "Employee",
                                        associateId = resignRequest.EmpId,
                                        associateName = $"{employeeDetails?.FirstName} {employeeDetails?.LastName}"
                                    }, Request.Scheme);

                                    string resubmissionNote = isResubmission
                                        ? "<p><strong>Note:</strong> This is a resubmitted resignation request.</p>"
                                        : "";

                                    string htmlMessage = $@"
<p>Dear {approverDetails?.FirstName} {approverDetails?.LastName} ({approverDetails?.EmployeeCode}),</p>
<p>We hope this message finds you well. A {(isResubmission ? "resubmitted" : "new")} resignation request has been submitted and requires your approval.</p>
{resubmissionNote}
<h3>Request Details</h3>
<p><strong>Employee:</strong> {employeeDetails?.EmployeeCode ?? "N/A"} - {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>
<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>
<p><strong>Resignation Date:</strong> {resignRequest.ResignDate.ToString("dd MMM yyyy")}</p>
<p><strong>Last Working Day:</strong> {resignRequest.LastWorkDay.ToString("dd MMM yyyy")}</p>
<p>Please review the request and select either <strong>Approve</strong> or <strong>Reject</strong> to proceed.</p>
<p><a href='{link}' class='button'>View Request</a></p>
<p>Thank you for your attention to this matter.</p>
<p>Best regards,<br>The Halda Team</p>";

                                    try
                                    {
                                        await _emailService.SendEmailAsync(
                                            approverDetails.PrimaryEmail,
                                            subject,
                                            htmlMessage
                                        );

                                        Console.WriteLine($"✅ Email sent successfully to approver {approverDetails.PrimaryEmail}.");
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine($"❌ Failed to send email to approver {approverDetails.PrimaryEmail}: {ex.Message}");
                                        _logger.LogWarning($"Failed to send email to approver {approverDetails.PrimaryEmail}: {ex.Message}");
                                    }
                                }
                            }
                        }
                    }

                    await _unitOfWork.SaveAsync(CancellationToken.None);

                    string successMessage = isResubmission
                        ? "Resignation request resubmitted successfully and sent for approval"
                        : "Resignation request submitted successfully";

                    return Json(new { success = true, message = successMessage });
                }

                return BadRequest(new { success = false, message = message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in SubmitResignRequest: {ex.Message}");
                return BadRequest(new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }

        [HttpGet("GetExistingResignRequest")]
        public async Task<IActionResult> GetExistingResignRequest([FromQuery] string employeeId = null)
        {
            var comid = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.CompanyId)?.Value;
            if (comid == null)
            {
                return BadRequest(new { success = false, message = "Company ID not found in claims" });
            }
            var userId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return BadRequest(new { success = false, message = "User ID not found in claims" });
            }

            try
            {
                // If no employeeId is passed, try to get it from the current user
                if (string.IsNullOrEmpty(employeeId))
                {
                    employeeId = await _unitOfWork.resignRequestRepository.GetEmployeeId(userId, comid, CancellationToken.None);
                }

                if (employeeId == null)
                {
                    return BadRequest(new { success = false, message = "Employee not found" });
                }

                var existingRequest = await _unitOfWork.resignRequestRepository.GetResignRequestByEmployeeIdAsync(employeeId, comid, CancellationToken.None);
                if (existingRequest == null)
                {
                    return Json(new { success = false, message = "No existing resignation request found." });
                }

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        resignDate = existingRequest.ResignDate.ToString("yyyy-MM-dd"),
                        lastWorkDay = existingRequest.LastWorkDay.ToString("yyyy-MM-dd"),
                        resignationReason = existingRequest.ResignationReason,
                        resignLetter = existingRequest.ResignLetter,
                        documentPath = existingRequest.DocumentPath,
                        status = existingRequest.Status.ToString(),
                        remarks = existingRequest.Remarks
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }


        //HANDOVER BY ABU SAYED
        //HANDOVER BY ABU SAYED
        //HANDOVER BY ABU SAYED

        [HttpGet("GetHandoverTemplateDetails")]
        public async Task<IActionResult> GetHandoverTemplateDetails()
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID not found in claims" });
                }
                var employeeId = Request.Cookies["EmployeeId"]?.Trim();
                if (string.IsNullOrEmpty(employeeId))
                {
                    return Json(new { success = false, message = "Employee ID not found" });
                }
                var handoverTemplate = await _unitOfWork.handoverTemplateRepository
                    .GetHandoverTemplateByEmployeeIdAsync(employeeId, companyId);
                if (handoverTemplate == null || !handoverTemplate.Any())
                {
                    return Json(new { success = false, message = "No handover template found" });
                }

                // Helper function to process file paths
                string ProcessFilePaths(string paths)
                {
                    if (string.IsNullOrEmpty(paths)) return "No File";

                    var fileList = paths.Split(',')
                        .Where(p => !string.IsNullOrEmpty(p))
                        .Select(path => path.Trim())
                        .ToList();

                    if (!fileList.Any()) return "No File";

                    // Create a simple HTML string for multiple files
                    var fileLinks = string.Join("|", fileList);
                    return $"FILES:{fileLinks}";  // Adding a prefix to identify this is a file list
                }

                var tabulatorData = handoverTemplate.SelectMany(template => template.Department.Select(dept => new
                {
                    department = dept.Department,
                    deadline = dept.Deadline.ToString("yyyy-MM-dd"),
                    handoverTo = dept.HandoverTo,
                    handoverDate = dept.HandoverDate.ToString("yyyy-MM-dd"),
                    stages = dept.Stages.Select(stage => new
                    {
                        stage = stage.Stage,
                        categories = stage.Categories.Select(category => new
                        {
                            category = category.Category,
                            categoryPath = category.CategoryPath,
                            items = category.Items.Select(item => new
                            {
                                name = item.Name,
                                documents = ProcessFilePaths(item.DocPath)
                            }).ToList(),
                            documents = category.Items.Any() ? "" : ProcessFilePaths(category.CategoryPath)
                        }).ToList()
                    }).ToList()
                })).ToList();

                return Json(new { success = true, data = tabulatorData });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching handover template details" });
            }
        }


        [HttpGet("ViewHandoverFile")]
        public IActionResult ViewHandoverFile(string filePath)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID not found in claims" });
                }

                string correctedFilePath = filePath.Replace("Media/OffboardDocs", "Media/HandoverDocs");

                if (string.IsNullOrEmpty(correctedFilePath))
                {
                    return Json(new { success = false, message = "Invalid file path" });
                }

                if (!System.IO.File.Exists(correctedFilePath))
                {
                    return Json(new { success = false, message = $"File not found: {correctedFilePath}" });
                }

                string fileName = Path.GetFileName(correctedFilePath);
                string fileExtension = Path.GetExtension(fileName);
                string mimeType = GetMimeType(fileExtension);
                byte[] fileBytes = System.IO.File.ReadAllBytes(correctedFilePath);

                // Set Content-Disposition to inline for viewing
                Response.Headers.Add("Content-Disposition", $"inline; filename=\"{fileName}\"");
                return File(fileBytes, mimeType);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"An error occurred while viewing the file: {ex.Message}" });
            }
        }
        [HttpGet("DownloadHandoverFile")]
        public IActionResult DownloadHandoverFile(string filePath)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID not found in claims" });
                }

                // Check if the file path contains multiple files (comma-separated)
                string[] filePaths = filePath.Split(',');

                // If single file, handle as before
                if (filePaths.Length == 1)
                {
                    string correctedFilePath = filePaths[0].Replace("Media/OffboardDocs", "Media/HandoverDocs");

                    if (string.IsNullOrEmpty(correctedFilePath))
                    {
                        return Json(new { success = false, message = "Invalid file path" });
                    }

                    if (!System.IO.File.Exists(correctedFilePath))
                    {
                        return Json(new { success = false, message = $"File not found: {correctedFilePath}" });
                    }

                    string fileName = Path.GetFileName(correctedFilePath);
                    string fileExtension = Path.GetExtension(fileName);
                    string mimeType = GetMimeType(fileExtension);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(correctedFilePath);

                    return File(fileBytes, mimeType, fileName);
                }
                // If multiple files, create a zip archive
                else
                {
                    // Create a temporary zip file
                    string tempZipPath = Path.Combine(Path.GetTempPath(), $"handover_files_{Guid.NewGuid()}.zip");

                    using (var zipArchive = ZipFile.Open(tempZipPath, ZipArchiveMode.Create))
                    {
                        foreach (string path in filePaths)
                        {
                            string correctedFilePath = path.Trim().Replace("Media/OffboardDocs", "Media/HandoverDocs");

                            if (string.IsNullOrEmpty(correctedFilePath) || !System.IO.File.Exists(correctedFilePath))
                            {
                                // Skip files that don't exist
                                continue;
                            }

                            // Add the file to the zip archive
                            string fileName = Path.GetFileName(correctedFilePath);
                            zipArchive.CreateEntryFromFile(correctedFilePath, fileName);
                        }
                    }

                    // Check if the zip has any files
                    if (new FileInfo(tempZipPath).Length == 0)
                    {
                        System.IO.File.Delete(tempZipPath);
                        return Json(new { success = false, message = "No valid files found to download" });
                    }

                    // Read the zip file and return it
                    byte[] zipBytes = System.IO.File.ReadAllBytes(tempZipPath);

                    // Clean up the temporary file
                    System.IO.File.Delete(tempZipPath);

                    return File(zipBytes, "application/zip", "handover_files.zip");
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"An error occurred while downloading the file: {ex.Message}" });
            }
        }


        [HttpPost("DownloadHandoverFiles")]
        public async Task<IActionResult> DownloadHandoverFiles([FromBody] List<string> filePaths)
        {
            try
            {
                // Retrieve companyId from claims
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID not found in claims" });
                }

                if (filePaths == null || !filePaths.Any())
                {
                    return BadRequest("No files specified for download");
                }

                // Create a temporary directory for the zip file
                var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
                Directory.CreateDirectory(tempDir);
                var zipPath = Path.Combine(tempDir, "handover_documents.zip");

                using (var zipArchive = ZipFile.Open(zipPath, ZipArchiveMode.Create))
                {
                    foreach (var filePath in filePaths)
                    {
                        // Replace "Media/OffboardDocs" with "Media/HandoverDocs"
                        string correctedFilePath = filePath.Replace("Media/OffboardDocs", "Media/HandoverDocs");

                        if (System.IO.File.Exists(correctedFilePath))
                        {
                            // Add file to zip archive with its original name
                            string fileName = Path.GetFileName(correctedFilePath);
                            zipArchive.CreateEntryFromFile(correctedFilePath, fileName);
                        }
                    }
                }

                // Read the zip file
                var zipBytes = await System.IO.File.ReadAllBytesAsync(zipPath);

                // Clean up temporary files
                System.IO.File.Delete(zipPath);
                Directory.Delete(tempDir);

                // Return the zip file
                return File(zipBytes, "application/zip", "handover_documents.zip");
            }
            catch (Exception ex)
            {
                // Log the exception here
                return BadRequest($"Error downloading files: {ex.Message}");
            }
        }

        private string GetMimeType(string fileExtension)
        {
            return fileExtension.ToLower() switch
            {
                ".pdf" => "application/pdf",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".xls" => "application/vnd.ms-excel",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".doc" => "application/msword",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".txt" => "text/plain",
                ".csv" => "text/csv",
                _ => "application/octet-stream" // Default MIME type for unknown file types
            };
        }


        //AAAAASSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMMM

        [HttpGet("GetDesignationChecklist")]
        public async Task<IActionResult> GetDesignationChecklist(string designationId)
        {
            // Validate designationId
            if (string.IsNullOrEmpty(designationId))
            {
                return BadRequest(new { success = false, message = "Designation ID is required." });
            }

            // Retrieve companyId from claims
            var companyId = User.FindFirstValue("CompanyId");
            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest(new { success = false, message = "Company ID not found in claims." });
            }

            try
            {
                var checklist = await _unitOfWork.OffboardingChecklistRepository.GetDesignationOffboardingCheckListAsync(
                    designationId,
                    companyId,
                    CancellationToken.None
                );



                // Checklist found — return it
                return Ok(new
                {
                    success = true,
                    checklist = new
                    {
                        titles = checklist.Titles.Select(t => new
                        {
                            title = t.Title,
                            tasks = t.Tasks.Select(task => new
                            {
                                id = task.Id,
                                task = task.Task,
                                notes = task.Notes,
                                pointofContact = task.PointofContact,
                                pocEmail = task.PocEmail
                            })
                        })
                    }
                });
            }
            catch (Exception ex)
            {
                // Optional: Log the exception details here using a logger
                return StatusCode(500, new { success = false, message = "Internal server error." });
            }
        }



        [HttpPost("SaveUserOffboardingChecklist")]
        public async Task<IActionResult> SaveUserOffboardingChecklist([FromBody] SaveUserOffboardingChecklistRequest request, [FromQuery] string employeeId = null)
        {
            Console.WriteLine("SaveUserOffboardingChecklist called");
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                Console.WriteLine("Company ID not found in claims");
                return Json(new { success = false, message = "Company ID not found in claims" });
            }

            // Prioritize passed employeeId, then fall back to cookie
            if (string.IsNullOrEmpty(employeeId))
            {
                employeeId = Request.Cookies["EmployeeId"]?.Trim();
            }

            if (string.IsNullOrEmpty(employeeId))
            {
                Console.WriteLine("Employee ID not found");
                return Json(new { success = false, message = "Employee ID not found" });
            }

            Console.WriteLine($"CompanyId: {companyId}, EmployeeId: {employeeId}");
            Console.WriteLine($"Request data: DesignationId: {request.DesignationId}, Titles count: {request.Titles?.Count ?? 0}");

            try
            {
                // Fetch the employee's designation ID from the database
                var employee = await _unitOfWork.resignRequestRepository.GetEmployeeByIdAsync(employeeId, companyId, CancellationToken.None);
                if (employee == null)
                {
                    return Json(new { success = false, message = "Employee not found" });
                }

                // Handle missing DesignationId in the request
                if (string.IsNullOrEmpty(request.DesignationId))
                {
                    request.DesignationId = employee.DesignationId;
                    Console.WriteLine($"Setting missing DesignationId to: {request.DesignationId}");
                }

                Console.WriteLine($"Resolved EmployeeId: {employeeId}");
                Console.WriteLine($"Resolved DesignationId: {request.DesignationId}");

                // Validate the request before proceeding
                if (request.Titles == null || !request.Titles.Any())
                {
                    return BadRequest(new { success = false, message = "No checklist items provided." });
                }

                var result = await _unitOfWork.OffboardingChecklistRepository.SaveUserOffboardingChecklistAsync(
                    request,
                    companyId,
                    employeeId,
                    CancellationToken.None
                );

                if (result)
                {
                    return Ok(new { success = true, message = "Checklist saved successfully." });
                }
                else
                {
                    return BadRequest(new { success = false, message = "Failed to save checklist." });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in SaveUserOffboardingChecklist: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return StatusCode(500, new { success = false, message = $"Internal server error: {ex.Message}" });
            }
        }




        [HttpPost]
        [Route("/ResignRequestUser/UploadChecklistDocs")]
        public async Task<IActionResult> UploadChecklistDocs(
    List<IFormFile> files,
    [FromForm] string employeeId,
    [FromForm] string documentType,
    [FromForm] string designationId)
        {
            Console.WriteLine($"UploadChecklistDocs called: Files count: {(files?.Count ?? 0)}, EmployeeId: {employeeId}, DocumentType: {documentType}, DesignationId: {designationId}");

            if (files == null || !files.Any())
            {
                Console.WriteLine("No files were uploaded.");
                return Json(new
                {
                    success = false,
                    message = "No files were uploaded.",
                    documentType = documentType
                });
            }

            try
            {
                var comId = User.GetCompanyId();
                if (string.IsNullOrEmpty(comId))
                {
                    Console.WriteLine("Company ID not found.");
                    return Json(new { success = false, message = "Company ID not found." });
                }

                Console.WriteLine($"Company ID: {comId}");

                // Get the full physical path for the directory
                var currentDirectory = Directory.GetCurrentDirectory();
                Console.WriteLine($"Current directory: {currentDirectory}");

                var targetDirectory = Path.Combine(currentDirectory, "Media", "HandoverDocs");
                Console.WriteLine($"Target directory: {targetDirectory}");

                // Ensure the directory exists
                if (!Directory.Exists(targetDirectory))
                {
                    Console.WriteLine($"Creating directory: {targetDirectory}");
                    Directory.CreateDirectory(targetDirectory);
                }
                else
                {
                    Console.WriteLine($"Directory already exists: {targetDirectory}");
                }

                var uploadedFiles = new List<(string Path, string Name)>();

                foreach (var file in files)
                {
                    Console.WriteLine($"Processing file: {file.FileName}, Length: {file.Length}");

                    // Use the original file name
                    var fileName = file.FileName;
                    var filePath = Path.Combine(targetDirectory, fileName);
                    Console.WriteLine($"Initial file path: {filePath}");

                    // Check if the file already exists
                    if (System.IO.File.Exists(filePath))
                    {
                        // If the file exists, append a unique identifier
                        var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                        fileName = $"{Path.GetFileNameWithoutExtension(file.FileName)}_{timestamp}{Path.GetExtension(file.FileName)}";
                        filePath = Path.Combine(targetDirectory, fileName);
                        Console.WriteLine($"File already exists, new path: {filePath}");
                    }

                    try
                    {
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            Console.WriteLine($"Copying file to: {filePath}");
                            await file.CopyToAsync(stream);
                            Console.WriteLine($"File copied successfully");
                        }

                        var relativePath = Path.Combine("Media", "HandoverDocs", fileName)
                            .Replace("\\", "/");
                        Console.WriteLine($"Relative path: {relativePath}");

                        uploadedFiles.Add((relativePath, file.FileName));
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error writing file {fileName}: {ex.Message}");
                        throw;
                    }
                }

                Console.WriteLine($"All files processed successfully. Total: {uploadedFiles.Count}");

                var result = new
                {
                    success = true,
                    message = "Files uploaded successfully",
                    filePaths = uploadedFiles.Select(f => f.Path).ToList(),
                    fileNames = uploadedFiles.Select(f => f.Name).ToList(),
                    documentType = documentType,
                    employeeId = employeeId,
                    designationId = designationId
                };

                Console.WriteLine($"Returning success result with {result.filePaths.Count} file paths");
                return Json(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in UploadChecklistDocs: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return Json(new
                {
                    success = false,
                    message = $"Error uploading files: {ex.Message}",
                    documentType = documentType
                });
            }
        }

        [HttpGet("GetSavedChecklistData")]
        public async Task<IActionResult> GetSavedChecklistData([FromQuery] string employeeId = null)
        {
            Console.WriteLine("GetSavedChecklistData called");
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID not found in claims" });
            }

            // Prioritize passed employeeId, then fall back to cookie
            if (string.IsNullOrEmpty(employeeId))
            {
                employeeId = Request.Cookies["EmployeeId"]?.Trim();
            }
            if (string.IsNullOrEmpty(employeeId))
            {
                return Json(new { success = false, message = "Employee ID not found" });
            }

            try
            {
                var savedData = await _unitOfWork.OffboardingChecklistRepository.GetSavedChecklistDataAsync(
                    employeeId,
                    companyId,
                    CancellationToken.None
                );

                return Json(new
                {
                    success = true,
                    data = savedData.Select(x => new
                    {
                        title = x.Title,
                        task = x.Task,
                        notes = x.Notes,
                        pointofContact = x.PointofContact, // Now contains the employee name
                        pocEmail = x.PocEmail,
                        docPath = x.DocPath
                    }).ToList()
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in GetSavedChecklistData: {ex.Message}");
                return StatusCode(500, new { success = false, message = "Internal server error." });
            }
        }


        //[HttpGet("GetFinalSettlement")]
        //public async Task<IActionResult> GetFinalSettlement()
        //{
        //    try
        //    {
        //        var employeeId = Request.Cookies["EmployeeId"]?.Trim();
        //        var companyId = User.GetCompanyId();

        //        if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(companyId))
        //        {
        //            return Json(new { success = false, message = "Employee ID or Company ID not found" });
        //        }

        //        _logger.LogInformation($"Fetching final settlement for employee: {employeeId}, company: {companyId}");

        //        var userFinalSettlements = await _unitOfWork.finalSettlementRepository.GetUserFinalSettlementsByEmployeeIdAsync(employeeId, companyId);

        //        // Group by template name
        //        var groupedSettlements = userFinalSettlements
        //            .GroupBy(ufs => ufs.FinalSettlement?.TemplateName)
        //            .Select(group => new
        //            {
        //                TemplateName = group.Key,
        //                AdditionComponents = group
        //                    .Where(ufs => ufs.UserFinalSettlementType == Halda.Core.Enums.SettlementTemplateType.Addition)
        //                    .Select(ufs => new
        //                    {
        //                        Component = ufs.FinalSettlement?.SalaryComponent?.SalaryComponentName,
        //                        Formula = ufs.FinalSettlement?.Formula,
        //                        Amount = ufs.Amount,
        //                        ColumnName = ufs.FinalSettlement?.SalaryComponent?.ColumnName // Add ColumnName
        //                    }).ToList(),
        //                DeductionComponents = group
        //                    .Where(ufs => ufs.UserFinalSettlementType == Halda.Core.Enums.SettlementTemplateType.Deduction)
        //                    .Select(ufs => new
        //                    {
        //                        Component = ufs.FinalSettlement?.SalaryComponent?.SalaryComponentName,
        //                        Formula = ufs.FinalSettlement?.Formula,
        //                        Amount = ufs.Amount,
        //                        ColumnName = ufs.FinalSettlement?.SalaryComponent?.ColumnName // Add ColumnName
        //                    }).ToList()
        //            })
        //            .ToList();

        //        return Json(new { success = true, data = groupedSettlements });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Error in GetFinalSettlement: {ex.Message}");
        //        _logger.LogError($"Stack trace: {ex.StackTrace}");
        //        return Json(new { success = false, message = $"Error: {ex.Message}" });
        //    }
        //}
    }
}