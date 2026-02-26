using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Offboarding;
using Halda.Core.DTOs.Offboarding;
using Halda.Core.Enums;
using Halda.Core.Models.Offboarding;
using Halda.DataAccess.Repositories;
using Halda.Utilities.Email;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO.Compression;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class ResignRequestDocsController : BaseController

    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IEmailService _emailService;

        public ResignRequestDocsController(
            IUnitOfWork unitOfWork,
            IFileService fileService,
            IEmailService emailService, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _emailService = emailService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [Route("ResignRequestDocs/EmployeeProfileResign/{id}")]
        public IActionResult EmployeeProfileResign(string id)
        {
            ViewBag.ResignRequestID = id;
            return View();
        }

        [HttpGet]
        [Route("ResignRequestDocs/GetEmployeeResignProfile/{resignRequestId}")]
        public async Task<IActionResult> GetEmployeeResignProfile(string resignRequestId)
        {
            var comid = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.CompanyId)?.Value;
            if (string.IsNullOrEmpty(comid))
            {
                return Json(new { success = false, message = "Company ID not found in claims" });
            }

            try
            {
                var resignRequests = await _unitOfWork.resignRequestRepository.GetResignRequestsDetailsEmployee(resignRequestId, comid);
                var resignRequest = resignRequests.FirstOrDefault();

                if (resignRequest == null)
                {
                    return Json(new { success = false, message = "Resign request not found" });
                }

                // Split concatenated file paths into lists
                var resignLetters = !string.IsNullOrEmpty(resignRequest.ResignLetter)
                    ? resignRequest.ResignLetter.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).ToList()
                    : new List<string>();

                var supportingDocuments = !string.IsNullOrEmpty(resignRequest.DocumentPath)
                    ? resignRequest.DocumentPath.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).ToList()
                    : new List<string>();

                var response = new
                {
                    success = true,
                    employee = new
                    {
                        id = resignRequest.EmpId,
                        firstName = resignRequest.EmployeeName.Split(' ').FirstOrDefault(),
                        lastName = string.Join(" ", resignRequest.EmployeeName.Split(' ').Skip(1)),
                        employeeCode = resignRequest.EmployeeCode,
                        photoPath = resignRequest.PhotoPath,
                        primaryMNo = resignRequest.PrimaryMNo,
                        primaryEmail = resignRequest.Email,
                        designation = resignRequest.Designation,
                        designationId = resignRequest.DesignationId,
                        department = resignRequest.Department,
                        isActive = true
                    },
                    resignRequest = new
                    {
                        resignDate = resignRequest.ResignDate,
                        lastWorkDay = resignRequest.LastWorkDay,
                        resignationReason = resignRequest.ResignationReason,
                        status = resignRequest.Status,
                        resignLetter = resignLetters, // Return list of resign letter file paths
                        documentPath = supportingDocuments // Return list of supporting document file paths
                    }
                };

                return Json(response);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching resign request data" });
            }
        }

        [HttpPost]
        [Route("ResignRequestDocs/UploadDocument")]
        public IActionResult UploadDocument(IFormFile file, [FromForm] string employeeId, [FromForm] string documentType)
        {
            if (file == null || file.Length == 0)
                return Json(new { success = false, message = "No file was uploaded." });

            string filePath = null;
            try
            {
                var comId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.CompanyId)?.Value;
                if (string.IsNullOrEmpty(comId))
                    return Json(new { success = false, message = "Company ID not found." });

                // Define the target directory for uploaded files
                var targetDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Media", "OffboardDocs");

                // Ensure the directory exists
                if (!Directory.Exists(targetDirectory))
                {
                    Directory.CreateDirectory(targetDirectory);
                }

                // Generate a unique filename
                var fileName = $"{Path.GetFileNameWithoutExtension(file.FileName)}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

                // Combine target directory with file name
                filePath = Path.Combine(targetDirectory, fileName);

                // Save the file to the target directory
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                // Return only the file path for temporary storage
                var relativePath = Path.Combine("Media", "OffboardDocs", fileName);

                return Json(new
                {
                    success = true,
                    message = "File uploaded successfully",
                    filePath = relativePath,
                    documentType = documentType
                });
            }
            catch (Exception ex)
            {
                // Cleanup if there was an error
                if (!string.IsNullOrEmpty(filePath))
                {
                    try
                    {
                        System.IO.File.Delete(filePath);
                    }
                    catch { /* Ignore cleanup errors */ }
                }
                return Json(new { success = false, message = $"Error uploading file: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("ResignRequestDocs/SaveDocuments")]
        public async Task<IActionResult> SaveDocuments([FromBody] JsonElement requestBody)
        {
            try
            {
                string employeeId = requestBody.GetProperty("employeeId").GetString();
                var documentsArray = requestBody.GetProperty("documents").EnumerateArray();

                var documents = documentsArray.Select(doc => new OffboardingDocumentUploadDTO
                {
                    EmployeeId = employeeId,
                    DocumentType = doc.GetProperty("documentType").GetString(),
                    FilePath = doc.GetProperty("filePath").GetString(),
                    PayDate = ParsePayDate(doc)
                }).ToList();

                var comId = User.GetCompanyId();
                if (string.IsNullOrEmpty(comId))
                    return Json(new { success = false, message = "Company ID not found." });

                if (!documents.Any())
                    return Json(new { success = false, message = "Invalid documents provided." });

                // Save documents to database
                var result = await _unitOfWork.resignRequestRepository.SaveEmployeeDocumentsAsync(documents, comId);

                if (result)
                {
                    try
                    {
                        // Get employee details for email
                        var employee = await _unitOfWork.employeeRepository.GetEmployeeByIdAsync(employeeId, CancellationToken.None);
                        if (employee == null)
                            return Json(new { success = false, message = "Employee not found." });

                        // Check if employee is active
                        if (!(employee.IsActive ?? false))
                        {
                            return Json(new { success = true, message = "Documents saved successfully, but no email sent as employee is inactive." });
                        }

                        // Generate document types string for email
                        var documentTypes = string.Join(", ", documents.Select(d => d.DocumentType));

                        // Generate email message
                        var emailMessage = GenerateEmailMessage(employee.FirstName, documentTypes);

                        // Send email with ALL attachments as zip
                        await SendEmailWithAllAttachments(
                            employee.PrimaryEmail,
                            "Documents Upload Confirmation",
                            emailMessage,
                            documents
                        );

                        return Json(new { success = true, message = "Documents saved and confirmation email sent successfully" });
                    }
                    catch (Exception emailEx)
                    {
                        // Log the email error but consider the operation successful since documents were saved
                        Console.WriteLine($"Email sending failed: {emailEx.Message}");
                        return Json(new
                        {
                            success = true,
                            message = "Documents saved successfully but confirmation email failed",
                            warning = emailEx.Message
                        });
                    }
                }

                return Json(new { success = false, message = "Failed to save documents." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in SaveDocuments: {ex.Message}");
                return Json(new { success = false, message = $"Error saving documents: {ex.Message}" });
            }
        }

        private async Task SendEmailWithAllAttachments(string email, string subject, string body, List<OffboardingDocumentUploadDTO> documents)
        {
            var attachments = new List<(Stream FileStream, string FileName)>();

            foreach (var doc in documents)
            {
                try
                {
                    var fileStream = _fileService.PrepareFileDownload(doc.FilePath);
                    if (fileStream != null && fileStream.Length > 0)
                    {
                        var fileName = $"{doc.DocumentType}_{Path.GetFileName(doc.FilePath)}";
                        attachments.Add((fileStream, fileName));
                    }
                }
                catch (Exception fileEx)
                {
                    Console.WriteLine($"Could not attach file {doc.FilePath}: {fileEx.Message}");
                }
            }

            if (attachments.Any())
            {
                if (attachments.Count == 1)
                {
                    // Single file - send directly
                    var singleAttachment = attachments.First();
                    await _emailService.SendEmailAsync(
                        email,
                        subject,
                        body,
                        singleAttachment.FileStream,
                        singleAttachment.FileName
                    );
                }
                else
                {
                    // Multiple files - create zip
                    using (var zipStream = new MemoryStream())
                    {
                        using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, true))
                        {
                            foreach (var attachment in attachments)
                            {
                                var entry = archive.CreateEntry(attachment.FileName);
                                using (var entryStream = entry.Open())
                                {
                                    attachment.FileStream.Position = 0;
                                    await attachment.FileStream.CopyToAsync(entryStream);
                                }
                            }
                        }

                        zipStream.Position = 0;
                        var zipFileName = $"Documents_{DateTime.Now:yyyyMMdd_HHmmss}.zip";

                        await _emailService.SendEmailAsync(
                            email,
                            subject,
                            body,
                            zipStream,
                            zipFileName
                        );
                    }
                }

                // Dispose all streams
                foreach (var attachment in attachments)
                {
                    attachment.FileStream.Dispose();
                }
            }
            else
            {
                // No attachments, send plain email
                await _emailService.SendEmailAsync(email, subject, body);
            }
        }
        private DateTime ParsePayDate(JsonElement doc)
        {
            try
            {
                // Check if payDate exists and is not empty
                if (doc.TryGetProperty("payDate", out JsonElement payDateElement) &&
                    payDateElement.ValueKind != JsonValueKind.Null &&
                    !string.IsNullOrWhiteSpace(payDateElement.GetString()))
                {
                    // Try parsing the date directly
                    DateTime parsedDate = DateTime.Parse(payDateElement.GetString());

                    // Convert to UTC if it's not already
                    return parsedDate.Kind == DateTimeKind.Utc
                        ? parsedDate
                        : parsedDate.ToUniversalTime();
                }

                // Fallback to current UTC time if no date provided
                return DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                // Log the parsing error
                Console.WriteLine($"Error parsing pay date: {ex.Message}");
                return DateTime.UtcNow;
            }
        }

        private async Task SendEmailWithAttachments(string email, string subject, string body, List<OffboardingDocumentUploadDTO> documents)
        {
            var attachments = new List<(Stream FileStream, string FileName)>();
            foreach (var doc in documents)
            {
                try
                {
                    var fileStream = _fileService.PrepareFileDownload(doc.FilePath);
                    attachments.Add((fileStream, $"{doc.DocumentType}.pdf"));
                }
                catch (Exception fileEx)
                {
                    Console.WriteLine($"Could not attach file{fileEx} {doc.FilePath}");
                }
            }

            if (attachments.Any())
            {
                var firstAttachment = attachments.First();
                await _emailService.SendEmailAsync(
                    email,
                    subject,
                    body,
                    firstAttachment.FileStream,
                    firstAttachment.FileName
                );
            }
            else
            {
                await _emailService.SendEmailAsync(email, subject, body);
            }
        }

        // Email message generation method remains the same
        private string GenerateEmailMessage(string employeeName, string documentTypes)
        {
            return $@"
<html>
<body>
    <h2>Documents Upload Confirmation</h2>
    <p>Dear {employeeName},</p>
    <p>Your documents have been successfully uploaded to our system:</p>
    <p><strong>Document Types:</strong> {documentTypes}</p>
    <p>You can find all the documents attached to this email for your records.</p>
    <br/>
    <p>Best regards,<br/>HR Department</p>
</body>
</html>";
        }



        [HttpGet]
        [Route("ResignRequestDocs/DownloadDocument/{documentId}")]
        public IActionResult DownloadDocument(string documentId)
        {
            try
            {
                var comId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.CompanyId)?.Value;
                if (string.IsNullOrEmpty(comId))
                    return BadRequest("Company ID not found.");

                var documents = _unitOfWork.resignRequestRepository.GetEmployeeDocumentsAsync(documentId, comId).Result;
                var document = documents.FirstOrDefault();

                if (document == null)
                    return NotFound("Document not found.");

                var fileStream = _fileService.PrepareFileDownload(document.FilePath);
                if (fileStream == null)
                    return NotFound("File not found.");

                var fileName = Path.GetFileName(document.FilePath);
                return File(fileStream, "application/octet-stream", fileName);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error downloading document: {ex.Message}");
            }
        }

        //private async Task SendDocumentUploadNotificationAsync(string employeeId, string documentType)
        //{
        //    var employee = await _unitOfWork.resignRequestRepository.GetEmployeeByIdAsync(employeeId, CancellationToken.None);
        //    if (employee != null && !string.IsNullOrEmpty(employee.PrimaryEmail))
        //    {
        //        var emailBody = $"A new document ({documentType}) has been uploaded to your profile.";
        //        await _emailService.SendEmailAsync(
        //            employee.PrimaryEmail,
        //            "New Document Upload Notification",
        //            emailBody
        //
        //        
        //    }
        //}

        [HttpGet]
        public async Task<IActionResult> GetResignationFiles([FromQuery] string employeeId = null)
        {
            try
            {
                var userId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
                var companyId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.CompanyId)?.Value;
                if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "User or Company ID not found in claims." });
                }

                // If no employeeId is passed, try to get it from the current user
                if (string.IsNullOrEmpty(employeeId))
                {
                    employeeId = await _unitOfWork.resignRequestRepository.GetEmployeeId(userId, companyId, CancellationToken.None);
                }

                if (string.IsNullOrEmpty(employeeId))
                {
                    return Json(new { success = false, message = "Employee ID not found." });
                }

                var files = await _unitOfWork.resignRequestRepository.GetResignationFilesByEmployeeIdAsync(employeeId, companyId);
                if (files == null || !files.Any())
                {
                    return Json(new { success = false, message = "No files found for the employee." });
                }

                var fileResponse = files.Select(f => new
                {
                    fileName = f.DocumentType,
                    fileType = Path.GetExtension(f.FilePath).TrimStart('.'),
                    uploadedDate = f.PayDate,
                    filePath = Path.GetFileName(f.FilePath)
                }).ToList();

                return Json(new { success = true, data = fileResponse });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return Json(new { success = false, message = "An error occurred while retrieving files." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDocDownload(string filePath)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(filePath))
                {
                    return BadRequest(new { error = true, message = "Document path is required." });
                }

                // Prepare the file stream using the helper function
                using var fileStream = _fileService.PrepareFileDownload(Path.Combine("Media", "OffboardDocs", filePath));

                // Get file details
                var fileName = Path.GetFileName(filePath);
                var fileExtension = Path.GetExtension(filePath);
                var mimeType = GetMimeType(fileExtension);

                // Stream the file to memory
                var memory = new MemoryStream();
                await fileStream.CopyToAsync(memory);
                memory.Position = 0;

                // Return the file as a downloadable response
                return File(memory, mimeType, fileName);
            }
            catch (ArgumentException ex)
            {
                // Handle invalid arguments (e.g., missing or invalid file paths)
                Console.Error.WriteLine($"Invalid input: {ex.Message}");
                return BadRequest(new { error = true, message = ex.Message });
            }
            catch (FileNotFoundException ex)
            {
                // Handle missing files
                Console.Error.WriteLine($"File not found: {ex.Message}");
                return NotFound(new { error = true, message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                // Handle unauthorized file access
                Console.Error.WriteLine($"Unauthorized access: {ex.Message}");
                return Forbid();
            }
            catch (Exception ex)
            {
                // Handle general exceptions
                Console.Error.WriteLine($"Unexpected error: {ex}");
                return StatusCode(500, new { error = true, message = $"An unexpected error occurred: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ViewDoc(string filePath)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(filePath))
                {
                    return BadRequest(new { error = true, message = "Document path is required." });
                }

                // Prepare the file stream using the helper function
                using var fileStream = _fileService.PrepareFileDownload(Path.Combine("Media", "offboarddocs", filePath));

                // Get file details
                var fileName = Path.GetFileName(filePath);
                var fileExtension = Path.GetExtension(filePath);
                var mimeType = GetMimeType(fileExtension);

                // Stream the file to memory
                var memory = new MemoryStream();
                await fileStream.CopyToAsync(memory);
                memory.Position = 0;

                // Return the file with inline content disposition
                Response.Headers.Add("Content-Disposition", $"inline; filename=\"{fileName}\"");
                return File(memory, mimeType);
            }
            catch (Exception ex)
            {
                // Same error handling as GetDocDownload
                Console.Error.WriteLine($"Error viewing file: {ex}");
                return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
            }
        }


        // Helper method to get the MIME type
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






        //EXIT INTERVIEW LOAD TEMPLATE BY DESIGNATION ID
        //EXIT INTERVIEW LOAD TEMPLATE BY DESIGNATION ID
        //EXIT INTERVIEW LOAD TEMPLATE BY DESIGNATION ID

        [HttpGet]
        [Route("ResignRequestDocs/GetExitInterviewTemplate/{designationId}")]
        public async Task<IActionResult> GetExitInterviewTemplate(string designationId)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Unauthorized("Company ID is required");
                }

                var templates = await _unitOfWork.exitInterviewRepository.GetTemplateByCompanyAndDesignationAsync(companyId, designationId);

                if (templates == null || !templates.Any())
                {
                    return Json(new { success = false, message = "No Exit Interview templates found for this designation" });
                }

                var templateData = templates.Select(t => new ExitInterviewTemplateDTO
                {
                    Id = t.Id,
                    Question = t.Question,
                    DesignationId = t.DesignationId,
                    QuestionType = t.QuestionType,
                    Options = t.Options ?? new List<string>()
                });

                return Json(new { success = true, templates = templateData });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error fetching templates: {ex.Message}" });
            }
        }


        [HttpGet]
        [Route("ResignRequestDocs/GetExitInterviewAnswers/{employeeId}")]
        public async Task<IActionResult> GetExitInterviewAnswers(string employeeId)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Unauthorized("Company ID is required");
                }

                var answers = await _unitOfWork.exitInterviewRepository.GetAnswersByEmployeeId(companyId, employeeId);

                if (answers == null || !answers.Any())
                {
                    return Json(new { success = true, message = "No saved answers found", answers = new List<object>() });
                }

                var answerData = answers.Select(a => new
                {
                    id = a.Id,
                    employeeId = a.EmployeeId,
                    exitInterviewTemplateId = a.ExitInterviewTemplateId,
                    question = a.Question,
                    textAnswer = a.TextAnswer,
                    selectedOptions = a.SelectedOptions ?? new List<string>(),
                    dateAdded = a.DateAdded,
                    dateUpdated = a.DateUpdated,
                    exitInterviewTemplate = a.ExitInterviewTemplate != null ? new
                    {
                        id = a.ExitInterviewTemplate.Id,
                        question = a.ExitInterviewTemplate.Question,
                        questionType = (int)a.ExitInterviewTemplate.QuestionType,
                        options = a.ExitInterviewTemplate.Options
                    } : null
                }).ToList();

                return Json(new
                {
                    success = true,
                    message = $"Found {answerData.Count} saved answers",
                    answers = answerData
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error fetching saved answers: {ex.Message}" });
            }
        }



        [HttpPost]
        [Route("ResignRequestDocs/SaveExitInterview")]
        public async Task<IActionResult> SaveExitInterview([FromBody] List<ExitInterviewAnswerDTO> answers)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Unauthorized("Company ID is required");
                }

                string? userId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.UserId)?.Value;
                string? examinerIdClaim = Request.Cookies["EmployeeId"]?.Trim();

                if (string.IsNullOrEmpty(examinerIdClaim))
                {
                    return Json(new { success = false, message = "Examiner ID not found" });
                }

                var savedAnswers = new List<ExitInterview>();

                foreach (var answer in answers)
                {
                    ExitInterview? existingAnswer = null;

                    if (!string.IsNullOrEmpty(answer.ExitInterviewTemplateId))
                    {
                        existingAnswer = await _unitOfWork.exitInterviewRepository
                            .GetAnswerByEmployeeAndTemplate(companyId, answer.EmployeeId, answer.ExitInterviewTemplateId);
                    }

                    if (existingAnswer == null)
                    {
                        existingAnswer = await _unitOfWork.exitInterviewRepository
                            .GetAnswerByEmployeeAndQuestion(companyId, answer.EmployeeId, answer.Question);
                    }

                    if (existingAnswer != null)
                    {
                        if (answer.QuestionType == ExitInterviewQuestionType.Text)
                        {
                            existingAnswer.TextAnswer = answer.TextAnswer;
                            existingAnswer.SelectedOptions = null;
                        }
                        else if (answer.QuestionType == ExitInterviewQuestionType.SingleChoice ||
                                 answer.QuestionType == ExitInterviewQuestionType.MultipleChoice)
                        {
                            existingAnswer.SelectedOptions = answer.SelectedOptions;
                            existingAnswer.TextAnswer = null;
                        }

                        if (string.IsNullOrEmpty(existingAnswer.ExitInterviewTemplateId) &&
                            !string.IsNullOrEmpty(answer.ExitInterviewTemplateId))
                        {
                            existingAnswer.ExitInterviewTemplateId = answer.ExitInterviewTemplateId;
                        }

                        existingAnswer.DateUpdated = DateTime.UtcNow;
                        await _unitOfWork.exitInterviewRepository.UpdateInterviewAsync(existingAnswer);
                        savedAnswers.Add(existingAnswer);
                    }
                    else
                    {
                        var interview = new ExitInterview
                        {
                            Id = Guid.NewGuid().ToString(),
                            CompanyId = companyId,
                            CreatedByUserId = userId,
                            EmployeeId = answer.EmployeeId,
                            Question = answer.Question,
                            ExitInterviewTemplateId = answer.ExitInterviewTemplateId,
                            TextAnswer = answer.QuestionType == ExitInterviewQuestionType.Text ? answer.TextAnswer : null,
                            SelectedOptions = answer.QuestionType != ExitInterviewQuestionType.Text ? answer.SelectedOptions : null,
                            ExaminerId = examinerIdClaim,
                            DateAdded = DateTime.UtcNow,
                            IsDelete = false
                        };
                        await _unitOfWork.exitInterviewRepository.CreateInterviewAsync(interview);
                        savedAnswers.Add(interview);
                    }
                }

                var responseData = savedAnswers.Select(a => new
                {
                    templateId = a.ExitInterviewTemplateId,
                    question = a.Question,
                    textAnswer = a.TextAnswer,
                    selectedOptions = a.SelectedOptions,
                    dateAdded = a.DateAdded,
                    dateUpdated = a.DateUpdated
                });

                return Json(new
                {
                    success = true,
                    message = "Exit interview answers saved successfully",
                    answers = responseData
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error saving answers: {ex.Message}" });
            }
        }


        //HANDOVER TEMPLATE PART BY ABU SAYED
        //HANDOVER TEMPLATE PART BY ABU SAYED
        //HANDOVER TEMPLATE PART BY ABU SAYED

        [HttpGet]
        [Route("ResignRequestDocs/GetHandoverTemplates/{designationId}")]
        public async Task<IActionResult> GetHandoverTemplates(string designationId)
        {
            try
            {
                // Retrieve Company ID from claims
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID not found in claims" });
                }

                var templates = await _unitOfWork.handoverTemplateRepository.GetTemplatesByDesignationAsync(designationId, companyId);
                if (templates == null || !templates.Any())
                {
                    return Json(new { success = false, message = "No handover templates found for this designation." });
                }
                return Json(new { success = true, templates });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error fetching handover templates: {ex.Message}" });
            }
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

                var employees = await _unitOfWork.handoverTemplateRepository.GetAllEmployeesAsync(companyId);
                return Json(new { success = true, data = employees });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Failed to fetch employees", details = ex.Message });
            }
        }

        //Save Handover Employee wise 
        [HttpPost]
        [Route("ResignRequestDocs/SaveHandoverTemplates")]
        public async Task<IActionResult> SaveHandoverTemplates([FromBody] HandoverTemplateRequest request)
        {
            if (request?.JsonData == null || string.IsNullOrEmpty(request.EmployeeId))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request data: Employee ID is required."
                });
            }

            // Get company ID from user claims
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "No Company ID found for the current user."
                });
            }

            try
            {
                // Deserialize the JSON data into the correct DTO
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var templateData = JsonSerializer.Deserialize<UserHandoverTemplateDTO>(
                    JsonSerializer.Serialize(request.JsonData),
                    options
                );

                if (templateData == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Failed to parse template data. Please check the input format."
                    });
                }

                // Ensure EmployeeId is set from the request
                templateData.EmployeeId = request.EmployeeId;

                // Save the handover template
                var template = await _unitOfWork.handoverTemplateRepository.SaveHandoverTemplateAsync(templateData, companyId);

                return Ok(new
                {
                    success = true,
                    message = "Handover template saved successfully.",
                    data = new { TemplateId = template.Id }
                });
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Validation error.",
                    error = argEx.Message
                });
            }
            catch (InvalidOperationException invalidOpEx)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Resource not found.",
                    error = invalidOpEx.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while saving the handover template.",
                    error = ex.Message
                });
            }
        }
        public class HandoverDocumentSaveRequest
        {
            public string EmployeeId { get; set; }
            public string DesignationId { get; set; }
            public string DocumentType { get; set; }
            public string FilePath { get; set; }
            public string FileName { get; set; }
        }

        [HttpPost]
        [Route("ResignRequestDocs/UploadHandoverDocuments")]
        public async Task<IActionResult> UploadHandoverDocument(
    List<IFormFile> files,
    [FromForm] string employeeId,
    [FromForm] string documentType,
    [FromForm] string designationId)
        {
            if (files == null || !files.Any())
                return Json(new
                {
                    success = false,
                    message = "No files were uploaded.",
                    documentType = documentType
                });
            try
            {
                var comId = User.GetCompanyId();
                if (string.IsNullOrEmpty(comId))
                    return Json(new { success = false, message = "Company ID not found." });

                var targetDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Media", "HandoverDocs");
                Directory.CreateDirectory(targetDirectory);

                var uploadedFiles = new List<(string Path, string Name)>();
                foreach (var file in files)
                {
                    // We still need the GUID in the stored filename to prevent collisions
                    var storedFileName = $"{documentType}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var filePath = Path.Combine(targetDirectory, storedFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var relativePath = Path.Combine("Media", "HandoverDocs", storedFileName)
                        .Replace("\\", "/");

                    // Store both the system path and the original filename
                    uploadedFiles.Add((relativePath, file.FileName));
                }

                return Json(new
                {
                    success = true,
                    message = "Files uploaded successfully",
                    filePaths = uploadedFiles.Select(f => f.Path).ToList(),
                    fileNames = uploadedFiles.Select(f => f.Name).ToList(), // Original filenames
                    documentType = documentType,
                    employeeId = employeeId,
                    designationId = designationId
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Error uploading files: {ex.Message}",
                    documentType = documentType
                });
            }
        }




        [HttpPost("DownloadHandoverFiles")]
        public async Task<IActionResult> DownloadHandoverFiles([FromBody] List<string> filePaths)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID not found in claims" });
                }

                if (filePaths == null || !filePaths.Any())
                {
                    return BadRequest(new { success = false, message = "No files specified for download" });
                }

                // Create a temporary directory for the zip file
                var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
                Directory.CreateDirectory(tempDir);
                var zipPath = Path.Combine(tempDir, "handover_documents.zip");

                try
                {
                    // Track if any files were actually added to the zip
                    bool filesAdded = false;

                    using (var zipArchive = new ZipArchive(new FileStream(zipPath, FileMode.Create), ZipArchiveMode.Create))
                    {
                        var baseDirectory = Directory.GetCurrentDirectory();
                        var processedNames = new HashSet<string>();

                        foreach (var relativePath in filePaths)
                        {
                            if (string.IsNullOrWhiteSpace(relativePath)) continue;

                            var fullPath = Path.Combine(baseDirectory, relativePath.TrimStart('/'));

                            if (System.IO.File.Exists(fullPath))
                            {
                                var originalFileName = Path.GetFileName(fullPath);
                                var entryName = originalFileName;
                                var counter = 1;

                                // Handle duplicate filenames
                                while (processedNames.Contains(entryName.ToLower()))
                                {
                                    var fileNameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
                                    var extension = Path.GetExtension(originalFileName);
                                    entryName = $"{fileNameWithoutExt}_{counter++}{extension}";
                                }

                                processedNames.Add(entryName.ToLower());

                                // Create the entry and copy the file content
                                var entry = zipArchive.CreateEntry(entryName, CompressionLevel.Optimal);
                                using (var entryStream = entry.Open())
                                using (var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                                {
                                    await fileStream.CopyToAsync(entryStream);
                                }

                                filesAdded = true;
                            }
                        }
                    }

                    if (!filesAdded)
                    {
                        throw new Exception("No valid files found to download");
                    }

                    // Read the zip file and return it
                    var zipBytes = await System.IO.File.ReadAllBytesAsync(zipPath);

                    // Clean up
                    System.IO.File.Delete(zipPath);
                    Directory.Delete(tempDir);

                    return File(zipBytes, "application/zip", "handover_documents.zip");
                }
                finally
                {
                    // Ensure cleanup in case of errors
                    if (Directory.Exists(tempDir))
                    {
                        Directory.Delete(tempDir, true);
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = $"Error downloading files: {ex.Message}" });
            }
        }


        [HttpPost]
        public async Task<IActionResult> SendHandoverDocuments([FromBody] SendHandoverEmailRequest request)
        {
            try
            {
                // Validate Company ID
                var comId = User.GetCompanyId();
                if (string.IsNullOrEmpty(comId))
                {
                    return Json(new { success = false, message = "Company ID not found." });
                }

                var company = await _unitOfWork.companyRepository.GetCompanyByIdAsync(comId, CancellationToken.None);
                string companyName = company?.CompanyName ?? "Your Company"; // Fallback if company name is null


                // Fetch Email Configuration
                var emailConfig = await _unitOfWork.emailConfigRepository.GetEmailConfigAsync(comId, CancellationToken.None);
                if (emailConfig == null || string.IsNullOrEmpty(emailConfig.SenderAddress) || string.IsNullOrEmpty(emailConfig.UserName) ||
                    string.IsNullOrEmpty(emailConfig.Password) || string.IsNullOrEmpty(emailConfig.Host) || emailConfig.Port == 0)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Email configuration is incomplete.",
                        redirectUrl = "/Administration/emailconfiguration"
                    });
                }

                // Fetch Employee Details
                var employee = await _unitOfWork.handoverTemplateRepository.GetEmployeeByIdAsync(request.EmployeeId, comId, CancellationToken.None);
                if (employee == null || string.IsNullOrEmpty(employee.PrimaryEmail))
                {
                    return BadRequest(new { success = false, message = "Employee email not found" });
                }

                string subject = "Handover Documents";
                string emailBody = GenerateEmailBody(employee.FirstName, employee.LastName, request.Documents, companyName);

                // Prepare attachments
                var attachments = new List<(Stream FileStream, string FileName)>();
                foreach (var doc in request.Documents)
                {
                    foreach (var filePath in doc.FilePaths)
                    {
                        try
                        {
                            if (string.IsNullOrEmpty(filePath) || !System.IO.File.Exists(filePath))
                            {
                                Console.WriteLine($"File not found: {filePath}");
                                continue; // Skip invalid file
                            }

                            var stream = _fileService.PrepareFileDownload(filePath);
                            if (stream == null || stream.Length == 0)
                            {
                                Console.WriteLine($"File invalid or empty: {filePath}");
                                continue;
                            }

                            var fileName = GetFileName(doc, filePath);
                            attachments.Add((stream, fileName));
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error processing file {filePath}: {ex.Message}");
                        }
                    }
                }

                try
                {
                    if (attachments.Any())
                    {
                        if (attachments.Count == 1)
                        {
                            // If only one file, send it directly
                            var singleAttachment = attachments.First();
                            await _emailService.SendEmailAsync(
                                employee.PrimaryEmail,
                                subject,
                                emailBody,
                                singleAttachment.FileStream,
                                singleAttachment.FileName
                            );
                        }
                        else
                        {
                            // Create a zip file containing all attachments
                            using (var zipStream = new MemoryStream())
                            {
                                using (var archive = new System.IO.Compression.ZipArchive(zipStream, System.IO.Compression.ZipArchiveMode.Create, true))
                                {
                                    foreach (var attachment in attachments)
                                    {
                                        var entry = archive.CreateEntry(attachment.FileName);
                                        using (var entryStream = entry.Open())
                                        {
                                            attachment.FileStream.Position = 0;
                                            attachment.FileStream.CopyTo(entryStream);
                                        }
                                    }
                                }

                                // Reset stream position to beginning for reading
                                zipStream.Position = 0;

                                // Generate timestamp for unique zip filename
                                var zipFileName = "HandoverDocuments.zip";

                                // Send email with zip attachment
                                await _emailService.SendEmailAsync(
                                    employee.PrimaryEmail,
                                    subject,
                                    emailBody,
                                    zipStream,
                                    zipFileName
                                );
                            }

                            // Dispose all attachment streams after zipping
                            foreach (var attachment in attachments)
                            {
                                attachment.FileStream.Dispose();
                            }
                        }

                        return Ok(new { success = true, message = "Email with handover documents sent successfully" });
                    }
                    else
                    {
                        // No attachments, send plain email
                        await _emailService.SendEmailAsync(employee.PrimaryEmail, subject, emailBody);
                        return Ok(new { success = true, message = "Email sent without attachments (no valid files found)" });
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Email sending failed: {ex.Message}");
                    return StatusCode(500, new { success = false, message = $"Error sending email: {ex.Message}" });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
                return StatusCode(500, new { success = false, message = $"Server error: {ex.Message}" });
            }
        }

        // Modified GetFileName method to preserve original file extension
        private string GetFileName(HandoverDocumentDTO doc, string filePath)
        {
            // Extract the original extension
            string extension = Path.GetExtension(filePath);

            // Create a clean name without the GUID
            string baseName = !string.IsNullOrEmpty(doc.DocType)
                ? $"{doc.CategoryType}_{doc.DocType}"
                : doc.CategoryType;

            // Sanitize the base name to remove invalid characters
            string sanitizedBaseName = string.Join("", baseName.Split(Path.GetInvalidFileNameChars()));

            // Return the cleaned up filename with original extension
            return $"{sanitizedBaseName}{extension}";
        }
        private string GenerateEmailBody(string firstName, string lastName, List<HandoverDocumentDTO> documents, string companyName)
        {
            var fullName = $"{firstName} {lastName}".Trim();

            var bodyBuilder = new StringBuilder();
            bodyBuilder.AppendLine($"<p>Dear {fullName},</p>");
            bodyBuilder.AppendLine("<p>Please find the handover documents below:</p>");
            bodyBuilder.AppendLine("<ul>");

            foreach (var doc in documents)
            {
                string documentName = !string.IsNullOrEmpty(doc.DocType)
                    ? $"{doc.CategoryType} - {doc.DocType}"
                    : doc.CategoryType;

                bodyBuilder.AppendLine($"<li>{documentName}</li>");
            }

            bodyBuilder.AppendLine("</ul>");
            bodyBuilder.AppendLine($"<p>Regards,<br/>{companyName}</p>");

            return bodyBuilder.ToString();
        }



        ////////////////////////////////////////////

        [HttpGet]
        [Route("ResignRequestDocs/GetEmployeeHandoverTemplates/{employeeId}/{designationId}")]
        public async Task<IActionResult> GetEmployeeHandoverTemplates(string employeeId, string designationId)
        {
            try
            {
                // Retrieve Company ID from claims
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID not found in claims" });
                }

                var templates = await _unitOfWork.handoverTemplateRepository.GetEmployeeHandoverTemplatesAsync(employeeId, designationId, companyId);
                if (templates == null || !templates.Any())
                {
                    return Json(new { success = false, message = "No handover templates found for this employee." });
                }
                return Json(new { success = true, templates });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error fetching employee handover templates: {ex.Message}" });
            }
        }



        //CCCCCCCCCCCCCCCCCCHEEEEEEEEEEEEEEEEEEEECKKKKKKKKKKKKKKKKKKKLISSSSSSSSSSSSSSSSSSSSSSTTTTTTTTTTTTTTTTTTTT

        [HttpGet]
        [Route("ResignRequestDocs/GetUserOffboardingChecklist/{employeeId}")]
        public async Task<IActionResult> GetUserOffboardingChecklist(string employeeId, int page = 1, int size = 10, string searchquery = "", string filterData = null)
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new
                {
                    success = false,
                    message = "Company ID not found in claims",
                    data = new object[] { },
                    last_page = 0,
                    current_page = page,
                    total = 0
                });
            }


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

            try
            {
                // Get all checklist items first
                var allChecklistItems = await _unitOfWork.OffboardingChecklistRepository.GetUserOffboardingChecklistAsync(
                    employeeId,
                    companyId,
                    CancellationToken.None,
                    filters
                );

                if (allChecklistItems == null || !allChecklistItems.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No checklist items found for this employee",
                        data = new object[] { },
                        last_page = 0,
                        current_page = page,
                        total = 0
                    });
                }

                // Group checklist items by title
                var groupedChecklist = allChecklistItems
                    .GroupBy(c => c.Title)
                    .Select(g => new
                    {
                        Title = g.Key,
                        Tasks = g.Select(t => new
                        {
                            // No need for Id here as the DTO doesn't have it
                            Task = t.Task,
                            Notes = t.Notes,
                            PointofContact = t.PointofContact, // Now contains employee name
                            PocEmail = t.PocEmail,
                            DocPath = t.DocPath,
                            IsSelected = true // These items were already selected and saved
                        }).ToList()
                    }).ToList();

                // Calculate pagination values
                var flattenedItems = new List<object>();
                foreach (var section in groupedChecklist)
                {
                    // Flatten the data structure for accurate pagination counting
                    foreach (var task in section.Tasks)
                    {
                        flattenedItems.Add(new
                        {
                            Title = section.Title,
                            Task = task.Task,
                            Notes = task.Notes,
                            pointOfContact = task.PointofContact, // Match the case with your frontend field
                            PocEmail = task.PocEmail,
                            DocPath = task.DocPath
                        });
                    }
                }

                // Rest of your pagination code remains the same
                var totalItems = flattenedItems.Count;
                var totalPages = (int)Math.Ceiling(totalItems / (double)size);

                // Apply pagination to the flattened data
                var paginatedItems = flattenedItems
                    .Skip((page - 1) * size)
                    .Take(size)
                    .ToList();

                // Return data in the format expected by Tabulator
                return Json(new
                {
                    success = true,
                    checklistItems = groupedChecklist,  // Keep the original grouped format for backward compatibility
                    data = paginatedItems,              // Flattened data for the table
                    last_page = totalPages,
                    current_page = page,
                    total = totalItems
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving checklist data: " + ex.ToString());
                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal server error.",
                    data = new object[] { },
                    last_page = 0,
                    current_page = page,
                    total = 0
                });
            }
        }

        [HttpGet]
        [Route("ResignRequestDocs/DownloadChecklistFile")]
        public IActionResult DownloadChecklistFile(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    return BadRequest("File path is required.");
                }

                // Clean the path to prevent directory traversal attacks
                filePath = filePath.Replace("../", "").Replace("..\\", "");

                // Log the incoming path
                Console.WriteLine($"Requested file path: {filePath}");

                // Calculate the full path using the correct base directory
                // Remove wwwroot from the path calculation
                var rootPath = Directory.GetCurrentDirectory();
                var fullPath = Path.Combine(rootPath, filePath);

                Console.WriteLine($"Full path being accessed: {fullPath}");

                // Check if the file exists directly
                if (!System.IO.File.Exists(fullPath))
                {
                    Console.WriteLine($"FILE DOES NOT EXIST at: {fullPath}");
                    return NotFound($"File not found: {Path.GetFileName(filePath)}");
                }

                // Use your existing service to prepare the file
                Console.WriteLine("About to call PrepareFileDownload");
                FileStream fileStream = _fileService.PrepareFileDownload(filePath);
                Console.WriteLine("PrepareFileDownload completed successfully");

                // Rest of your code remains the same...
                string fileName = Path.GetFileName(filePath);
                string contentType = "application/octet-stream";
                string extension = Path.GetExtension(fileName).ToLowerInvariant();

                switch (extension)
                {
                    case ".pdf":
                        contentType = "application/pdf";
                        break;
                    case ".jpg":
                    case ".jpeg":
                        contentType = "image/jpeg";
                        break;
                    case ".png":
                        contentType = "image/png";
                        break;
                    case ".doc":
                    case ".docx":
                        contentType = "application/msword";
                        break;
                    case ".xls":
                    case ".xlsx":
                        contentType = "application/vnd.ms-excel";
                        break;
                    case ".zip":
                        contentType = "application/zip";
                        break;
                        // Add other content types as needed
                }

                // Return the file with proper content type and suggested filename
                return File(fileStream, contentType, fileName);
                return File(fileStream, contentType, fileName);
            }
            catch (Exception ex)
            {
                // Enhanced error logging
                Console.WriteLine($"Exception type: {ex.GetType().Name}");
                Console.WriteLine($"Error downloading file: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }

                return StatusCode(500, $"Error downloading file: {ex.Message}");
            }
        }

        public class DownloadMultipleFilesRequest
        {
            public List<string> FilePaths { get; set; }
        }

        public class DownloadMultipleFilesResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public string ZipFilePath { get; set; }
        }
        [HttpPost]
        [Route("ResignRequestDocs/DownloadMultipleFiles")]
        public async Task<IActionResult> DownloadMultipleFiles([FromBody] DownloadMultipleFilesRequest request)
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new DownloadMultipleFilesResponse
                {
                    Success = false,
                    Message = "Company ID not found in claims"
                });
            }

            if (request == null || request.FilePaths == null || !request.FilePaths.Any())
            {
                return BadRequest(new DownloadMultipleFilesResponse
                {
                    Success = false,
                    Message = "No file paths provided"
                });
            }

            try
            {
                // Create a temporary directory to store the zip file
                var tempDir = Path.Combine(Path.GetTempPath(), "OffboardingDownloads", Guid.NewGuid().ToString());
                Directory.CreateDirectory(tempDir);

                // Create a unique zip file name
                var zipFileName = $"OffboardingDocuments_{DateTime.Now:yyyyMMdd_HHmmss}.zip";
                var zipFilePath = Path.Combine(tempDir, zipFileName);

                // Track processed files to avoid duplicates
                var processedFileNames = new HashSet<string>();

                // Create the zip file
                using (var zipArchive = ZipFile.Open(zipFilePath, ZipArchiveMode.Create))
                {
                    foreach (var filePath in request.FilePaths)
                    {
                        // Clean the path to prevent directory traversal
                        var cleanFilePath = filePath.Replace("../", "").Replace("..\\", "");

                        // Get the full path
                        var rootPath = Directory.GetCurrentDirectory();
                        var fullPath = Path.Combine(rootPath, cleanFilePath);

                        if (System.IO.File.Exists(fullPath))
                        {
                            // Get a unique name for the file in the zip
                            var originalFileName = Path.GetFileName(cleanFilePath);
                            var fileName = originalFileName;

                            // Handle duplicate file names
                            int counter = 1;
                            while (processedFileNames.Contains(fileName))
                            {
                                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
                                string extension = Path.GetExtension(originalFileName);
                                fileName = $"{fileNameWithoutExt}_{counter}{extension}";
                                counter++;
                            }

                            processedFileNames.Add(fileName);

                            // Add the file to the zip
                            zipArchive.CreateEntryFromFile(fullPath, fileName);
                            Console.WriteLine($"Added file to zip: {fileName}");
                        }
                        else
                        {
                            Console.WriteLine($"File not found: {fullPath}");
                            // Continue with other files even if one is missing
                        }
                    }
                }

                // Store the relative path to be used by the download endpoint
                var relativeZipPath = Path.Combine("temp", "downloads", Guid.NewGuid().ToString(), zipFileName);

                // Create the directory structure for the relative path
                var finalZipDir = Path.Combine(Directory.GetCurrentDirectory(), Path.GetDirectoryName(relativeZipPath));
                Directory.CreateDirectory(finalZipDir);

                // Move the zip to the final location
                var finalZipPath = Path.Combine(Directory.GetCurrentDirectory(), relativeZipPath);
                System.IO.File.Move(zipFilePath, finalZipPath);

                // Clean up the temp directory
                Directory.Delete(tempDir, true);

                // Return the relative path for the download endpoint
                return Json(new DownloadMultipleFilesResponse
                {
                    Success = true,
                    ZipFilePath = relativeZipPath
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating zip file: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");

                return StatusCode(500, new DownloadMultipleFilesResponse
                {
                    Success = false,
                    Message = $"Error creating zip file: {ex.Message}"
                });
            }
        }

        [HttpGet]
        [Route("ResignRequestDocs/DownloadGeneratedZip")]
        public IActionResult DownloadGeneratedZip(string zipPath)
        {
            try
            {
                if (string.IsNullOrEmpty(zipPath))
                {
                    return BadRequest("Zip file path is required.");
                }

                // Clean the path to prevent directory traversal attacks
                zipPath = zipPath.Replace("../", "").Replace("..\\", "");

                // Get the full path
                var rootPath = Directory.GetCurrentDirectory();
                var fullPath = Path.Combine(rootPath, zipPath);

                if (!System.IO.File.Exists(fullPath))
                {
                    return NotFound($"Zip file not found");
                }

                // Read the file into a memory stream
                var memoryStream = new MemoryStream();
                using (var fileStream = new System.IO.FileStream(fullPath, FileMode.Open, FileAccess.Read))
                {
                    fileStream.CopyTo(memoryStream);
                }
                memoryStream.Position = 0;

                // Clean up the file after sending
                // Note: Consider implementing a background job to clean up old zip files
                try
                {
                    System.IO.File.Delete(fullPath);
                }
                catch
                {
                    // Silently ignore cleanup failures
                }

                // Return the file using the FileResult constructor
                return new FileContentResult(memoryStream.ToArray(), "application/zip")
                {
                    FileDownloadName = Path.GetFileName(fullPath)
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error downloading zip file: {ex.Message}");
                return StatusCode(500, $"Error downloading zip file: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("ResignRequestDocs/ViewChecklistFile")]
        public IActionResult ViewChecklistFile(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    return BadRequest("File path is required.");
                }

                // Prevent directory traversal attacks
                filePath = filePath.Replace("../", "").Replace("..\\", "");
                Console.WriteLine($"Requested file path: {filePath}");

                var rootPath = Directory.GetCurrentDirectory();
                var fullPath = Path.Combine(rootPath, filePath);
                Console.WriteLine($"Full path being accessed: {fullPath}");

                if (!System.IO.File.Exists(fullPath))
                {
                    Console.WriteLine($"FILE DOES NOT EXIST at: {fullPath}");
                    return NotFound($"File not found: {Path.GetFileName(filePath)}");
                }

                FileStream fileStream = _fileService.PrepareFileDownload(filePath);
                string fileName = Path.GetFileName(filePath);
                string contentType = "application/octet-stream"; // Default fallback
                string extension = Path.GetExtension(fileName).ToLowerInvariant();

                // Map file extensions to appropriate MIME types
                switch (extension)
                {
                    // Documents
                    case ".pdf": contentType = "application/pdf"; break;
                    case ".doc": contentType = "application/msword"; break;
                    case ".docx": contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"; break;
                    case ".txt": contentType = "text/plain"; break;
                    case ".rtf": contentType = "application/rtf"; break;
                    case ".csv": contentType = "text/csv"; break;
                    case ".json": contentType = "application/json"; break;
                    case ".xml": contentType = "application/xml"; break;

                    // Images
                    case ".png": contentType = "image/png"; break;
                    case ".jpg":
                    case ".jpeg": contentType = "image/jpeg"; break;
                    case ".gif": contentType = "image/gif"; break;
                    case ".svg": contentType = "image/svg+xml"; break;
                    case ".bmp": contentType = "image/bmp"; break;
                    case ".ico": contentType = "image/x-icon"; break;
                    case ".webp": contentType = "image/webp"; break;

                    // Archives
                    case ".zip": contentType = "application/zip"; break;
                    case ".rar": contentType = "application/x-rar-compressed"; break;
                    case ".7z": contentType = "application/x-7z-compressed"; break;

                    // Spreadsheets
                    case ".xls": contentType = "application/vnd.ms-excel"; break;
                    case ".xlsx": contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"; break;

                    // Presentations
                    case ".ppt": contentType = "application/vnd.ms-powerpoint"; break;
                    case ".pptx": contentType = "application/vnd.openxmlformats-officedocument.presentationml.presentation"; break;

                    // Audio
                    case ".mp3": contentType = "audio/mpeg"; break;
                    case ".wav": contentType = "audio/wav"; break;

                    // Video
                    case ".mp4": contentType = "video/mp4"; break;
                    case ".mov": contentType = "video/quicktime"; break;
                    case ".avi": contentType = "video/x-msvideo"; break;
                }

                // Always set to inline - let browser decide based on content type
                Response.Headers.Add("Content-Disposition", $"inline; filename=\"{fileName}\"");

                return File(fileStream, contentType);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception type: {ex.GetType().Name}");
                Console.WriteLine($"Error downloading file: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
                return StatusCode(500, $"Error processing file: {ex.Message}");
            }
        }


        //[HttpGet("ResignRequestDocs/GetFinalSettlement/{employeeId}")]
        //public async Task<IActionResult> GetFinalSettlement(string employeeId)
        //{
        //    try
        //    {
        //        var companyId = User.GetCompanyId();
        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return BadRequest(new { success = false, message = "Company ID is missing." });
        //        }

        //        if (string.IsNullOrEmpty(employeeId))
        //        {
        //            return BadRequest(new { success = false, message = "Employee ID is required" });
        //        }

        //        var settlements = await _unitOfWork.finalSettlementRepository.GetUserFinalSettlementsByEmployeeIdAsyncAdmin(employeeId, companyId);

        //        if (settlements == null || !settlements.Any())
        //        {
        //            return Ok(new { success = true, data = new List<object>(), message = "No settlement data found" });
        //        }

        //        // Transform data to match what the frontend expects
        //        var transformedData = settlements.Select(s => new
        //        {
        //            id = s.Id,
        //            employeeId = s.EmployeeId,
        //            amount = s.Amount,
        //            finalSettlementId = s.FinalSettlementId,
        //            type = (int)s.Type, // Convert enum to int
        //            componentName = s.ComponentName, // SalaryComponentName
        //            templateName = s.TemplateName,
        //            formula = s.Formula, // Formula from FinalSettlement
        //            columnName = s.ColumnName // Use ColumnName from DTO
        //        }).ToList();

        //        return Ok(new { success = true, data = transformedData });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { success = false, message = $"Error fetching settlement data: {ex.Message}" });
        //    }
        //}



        // Request model remains the same
        public class HandoverTemplateRequest
        {
            public string EmployeeId { get; set; }
            public object JsonData { get; set; }
        }

        public class DeleteHandoverDocumentRequest
        {
            public string FilePath { get; set; } = string.Empty;
            public string EmployeeId { get; set; } = string.Empty;
        }
        public class HandoverDocumentDTO
        {
            public List<string> FilePaths { get; set; } = new();
            public string CategoryType { get; set; } = string.Empty;
            public string? DocType { get; set; }
        }

        public class SendHandoverEmailRequest
        {
            public string EmployeeId { get; set; } = string.Empty;
            public List<HandoverDocumentDTO> Documents { get; set; } = new();
        }
    }
}


