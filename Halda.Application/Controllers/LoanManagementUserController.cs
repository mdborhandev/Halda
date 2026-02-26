using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Payroll;
using Halda.Core.Enums;
using Halda.Core.Models.Payroll;
using Halda.DataAccess.Repositories;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Halda.Utilities.Email;

namespace Halda.Application.Controllers
{
    //  [ChitraAuthorization]
    public class LoanManagementUserController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IEmailService _emailService;
        public LoanManagementUserController(IUnitOfWork unitOfWork, IFileService fileService, IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _emailService = emailService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken token, string? employeeId = null)
        {
            if (string.IsNullOrEmpty(employeeId))
            {
                employeeId = Request.GetEmployeeId();
            }
            var comId = User.GetCompanyId();

            var employee = await _unitOfWork.resignRequestRepository.GetEmployeeByIdAsync(employeeId, comId, token);

            ViewBag.EmployeeId = employeeId;
            ViewBag.ComId = comId;
            return View(employee);
        }

        [HttpGet]
        public async Task<IActionResult> LoanRequest(CancellationToken token)
        {
            var employeeId = Request.GetEmployeeId();
            var comId = User.GetCompanyId();

            var employee = await _unitOfWork.resignRequestRepository.GetEmployeeByIdAsync(employeeId, comId, token);

            ViewBag.EmployeeId = employeeId;
            ViewBag.ComId = comId;
            return View(employee);
        }



        [HttpGet]
        public async Task<IActionResult> GetActiveLoans(CancellationToken cancellationToken, string searchTerm = "", string filters = null, int size = 0)
        {
            Console.WriteLine($"Received searchTerm: '{searchTerm}', filters: '{filters}', size: {size}");

            var companyId = User.GetCompanyId();
            var employeeId = Request.GetEmployeeId();

            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID is missing." });
            }

            if (string.IsNullOrEmpty(employeeId))
            {
                return Json(new { success = false, message = "Employee ID is missing." });
            }

            // Parse filter data
            Dictionary<string, FilterDTO.FilterField> filterDictionary = null;
            if (!string.IsNullOrEmpty(filters) && filters.ToLower() != "null")
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                try
                {
                    // Decode filters to handle URL-encoded characters
                    string decodedFilters = System.Net.WebUtility.UrlDecode(filters);
                    Console.WriteLine($"Decoded filters: {decodedFilters}");
                    filterDictionary = JsonSerializer.Deserialize<Dictionary<string, FilterDTO.FilterField>>(decodedFilters, options);
                    Console.WriteLine($"Deserialized filters count: {filterDictionary?.Count ?? 0}");
                    if (filterDictionary != null)
                    {
                        foreach (var filter in filterDictionary)
                        {
                            Console.WriteLine($"Field: {filter.Key}, Values: {string.Join(", ", filter.Value.Values)}, Operator: {filter.Value.Operator}");
                        }
                    }
                }
                catch (JsonException ex)
                {
                    Console.WriteLine($"Filter deserialization error: {ex.Message}");
                    return Json(new { success = false, message = "Invalid filter data format: " + ex.Message });
                }
            }

            try
            {
                var loans = await _unitOfWork.loanManagementRepository.GetActiveLoansByCompanyIdAsync(
                    companyId, employeeId, cancellationToken, searchTerm, filterDictionary);

                return Ok(new { success = true, data = loans });
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error fetching active loans: {Message}", ex.Message);
                return StatusCode(500, new { success = false, message = "An error occurred while fetching active loans." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetLoanById(string loanId, CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId();
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();

            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID is missing." });
            }

            if (string.IsNullOrEmpty(employeeId))
            {
                return Json(new { success = false, message = "Employee ID is missing." });
            }

            var loan = await _unitOfWork.loanManagementRepository.GetLoanByIdReq(loanId, companyId, employeeId, cancellationToken);
            if (loan == null)
            {
                return Json(new { success = false, message = "Loan not found." });
            }

            return Json(new { success = true, data = loan });
        }


        [HttpGet]
        public async Task<IActionResult> DownloadFile(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    return BadRequest("File path is required.");
                }

                // Validate that the file exists
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("File not found.");
                }

                // Get file name and content type
                var fileName = Path.GetFileName(filePath);
                var contentType = GetContentType(fileName);

                // Read file bytes
                var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);

                // Return file
                return File(fileBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while downloading the file." });
            }
        }

        private string GetContentType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return extension switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".txt" => "text/plain",
                ".csv" => "text/csv",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                _ => "application/octet-stream"
            };
        }

        [HttpPost]
        public async Task<IActionResult> UploadFiles(List<IFormFile> files)
        {
            try
            {
                var filePaths = new List<string>();
                var companyId = User.GetCompanyId();

                foreach (var file in files)
                {
                    if (file.Length > 0)
                    {
                        // Generate a unique filename
                        var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
                        var relativePath = Path.Combine("Media", "Payroll", companyId, fileName);
                        var absolutePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath);

                        // Ensure directory exists
                        var directory = Path.GetDirectoryName(absolutePath);
                        if (!Directory.Exists(directory))
                        {
                            Directory.CreateDirectory(directory);
                        }

                        // Save the file
                        using (var stream = new FileStream(absolutePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        filePaths.Add(relativePath);
                    }
                }

                return Json(new { success = true, filePaths });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Failed to upload files." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SubmitLoanRequest([FromBody] LoanRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var employeeId = Request.GetEmployeeId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(employeeId))
                {
                    return Json(new { success = false, message = "Invalid company or employee information." });
                }

                // Get the loan setup to retrieve the InsPaymentMethod
                var loanSetup = await _unitOfWork.loanManagementRepository.GetLoanSetupByIdAsync(request.LoanSetupId, companyId, cancellationToken);
                if (loanSetup == null)
                {
                    return Json(new { success = false, message = "Loan setup not found." });
                }

                request.InsPaymentMethod = loanSetup.InsPaymentMethod;

                // Check pending loan
                var hasPendingLoan = await _unitOfWork.loanManagementRepository.HasPendingLoanAsync(
                    employeeId, request.LoanSetupId, companyId, cancellationToken);
                if (hasPendingLoan)
                {
                    return Json(new { success = false, message = "You already requested for this loan. Please wait." });
                }

                // Check active loan restriction
                var canTakeNewLoan = await _unitOfWork.loanManagementRepository.CanTakeNewLoanAsync(
                    employeeId, companyId, cancellationToken);
                if (!canTakeNewLoan.canTake)
                {
                    return Json(new { success = false, message = $"You cannot take a new loan while your {canTakeNewLoan.restrictingLoanType} loan is active." });
                }

                // Check loan type eligibility
                var canTakeLoan = await _unitOfWork.loanManagementRepository.CanTakeLoanAgainAsync(
                    employeeId, request.LoanSetupId, companyId, cancellationToken);
                if (!canTakeLoan)
                {
                    return Json(new { success = false, message = "You are not eligible to take this loan type again." });
                }

                // Convert dates to UTC
                if (request.StartDate.HasValue)
                    request.StartDate = DateTime.SpecifyKind(request.StartDate.Value, DateTimeKind.Utc);
                if (request.EndDate.HasValue)
                    request.EndDate = DateTime.SpecifyKind(request.EndDate.Value, DateTimeKind.Utc);

                request.CompanyId = companyId;
                request.EmpId = employeeId;
                request.CreatedByUserId = userId;

                // ✅ PrincipleAmount is already set from the request body, no additional action needed
                // Just ensure it's being passed from frontend

                // Check approval levels using SubApprovalLevel
                var approvalLevels = await _unitOfWork.subapprovalLevelRepository
                    .GetSubApprovalLevelsByTypeAndEmployeeId("Loan Request", employeeId, companyId, CancellationToken.None);

                bool hasApprovalLevels = approvalLevels != null && approvalLevels.Any();

                // Set status based on approval levels
                request.Status = hasApprovalLevels ? Status.InApproval : Status.Pending;

                // Create the loan request
                var result = await _unitOfWork.loanManagementRepository.CreateLoanRequestAsync(request, companyId, cancellationToken);
                if (!result)
                {
                    return Json(new { success = false, message = "Failed to submit loan request." });
                }

                // If approval levels exist, create approval records and send notifications
                if (hasApprovalLevels)
                {
                    // Create approval records
                    List<ApprovalData> approvals = new List<ApprovalData>();
                    foreach (var level in approvalLevels.Where(l => l.ApprovalType == "Loan Request"))
                    {
                        approvals.Add(new ApprovalData
                        {
                            Id = Guid.NewGuid().ToString(),
                            ApprovalType = level.ApprovalType,
                            ApprovaerID = level.ApproverId,
                            Status = Status.Pending,
                            LevelOrder = level.LevelOrder,
                            tblvalueid = request.Id,
                            CompanyId = companyId,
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
                                var employeeDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(employeeId, CancellationToken.None);
                                var employeeDept = await _unitOfWork.departmentRepository.GetByIdAsync(employeeDetails?.DepartmentId, CancellationToken.None);
                                var employeeDesig = await _unitOfWork.designationRepository.GetByIdAsync(employeeDetails?.DesignationId, CancellationToken.None);

                                string subject = "Loan Approval Request";
                                string link = Url.Action("ApprovingList", "Administration", new
                                {
                                    type = "Loan Request",
                                    associateType = "Employee",
                                    associateId = employeeId,
                                    associateName = $"{employeeDetails?.FirstName} {employeeDetails?.LastName}"
                                }, Request.Scheme);

                                string htmlMessage = $@"
<p>Dear {approverDetails?.FirstName} {approverDetails?.LastName},</p>
<p>We hope this message finds you well. A new loan request has been submitted and requires your approval.</p>

<h3>Request Details</h3>
<p><strong>Employee:</strong> {employeeDetails?.EmployeeCode ?? "N/A"} - {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>
<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>
<p><strong>Loan Type:</strong> {loanSetup?.LoanType ?? "N/A"}</p>
<p><strong>Installment Payment Method:</strong> {(loanSetup?.InsPaymentMethod == InsPaymentMethod.WithSalary ? "With Salary" : "Without Salary")}</p>
<p><strong>Principle Amount:</strong> {request.PrincipleAmount?.ToString("N2") ?? "N/A"}</p>
<p><strong>Total Loan Amount:</strong> {request.TotalLoan?.ToString("N2") ?? "N/A"}</p>
<p><strong>Start Date:</strong> {request.StartDate?.ToString("dd MMM yyyy") ?? "N/A"}</p>
<p><strong>End Date:</strong> {request.EndDate?.ToString("dd MMM yyyy") ?? "N/A"}</p>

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
                                }
                            }
                        }
                    }
                }

                await _unitOfWork.SaveAsync(cancellationToken);

                string message = hasApprovalLevels
                    ? "Loan request submitted successfully and sent for approval."
                    : "Loan request submitted successfully. It is now pending admin approval.";

                return Json(new { success = true, message = message, requiresApproval = hasApprovalLevels });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while processing your request." });
            }
        }


        //        [HttpPost]
        //        public async Task<IActionResult> SubmitLoanRequest([FromBody] LoanRequest request, CancellationToken cancellationToken)
        //        {
        //            try
        //            {
        //                var companyId = User.GetCompanyId();
        //                var employeeId = Request.GetEmployeeId();
        //                var userId = User.GetUserId();

        //                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(employeeId))
        //                {
        //                    return Json(new { success = false, message = "Invalid company or employee information." });
        //                }

        //                // Get the loan setup to retrieve the InsPaymentMethod
        //                var loanSetup = await _unitOfWork.loanManagementRepository.GetLoanSetupByIdAsync(request.LoanSetupId, companyId, cancellationToken);
        //                if (loanSetup == null)
        //                {
        //                    return Json(new { success = false, message = "Loan setup not found." });
        //                }

        //                request.InsPaymentMethod = loanSetup.InsPaymentMethod;

        //                // Check pending loan
        //                var hasPendingLoan = await _unitOfWork.loanManagementRepository.HasPendingLoanAsync(
        //                    employeeId, request.LoanSetupId, companyId, cancellationToken);
        //                if (hasPendingLoan)
        //                {
        //                    return Json(new { success = false, message = "You already requested for this loan. Please wait." });
        //                }

        //                // Check active loan restriction
        //                var canTakeNewLoan = await _unitOfWork.loanManagementRepository.CanTakeNewLoanAsync(
        //                    employeeId, companyId, cancellationToken);
        //                if (!canTakeNewLoan.canTake)
        //                {
        //                    return Json(new { success = false, message = $"You cannot take a new loan while your {canTakeNewLoan.restrictingLoanType} loan is active." });
        //                }

        //                // Check loan type eligibility
        //                var canTakeLoan = await _unitOfWork.loanManagementRepository.CanTakeLoanAgainAsync(
        //                    employeeId, request.LoanSetupId, companyId, cancellationToken);
        //                if (!canTakeLoan)
        //                {
        //                    return Json(new { success = false, message = "You are not eligible to take this loan type again." });
        //                }

        //                // Convert dates to UTC
        //                if (request.StartDate.HasValue)
        //                    request.StartDate = DateTime.SpecifyKind(request.StartDate.Value, DateTimeKind.Utc);
        //                if (request.EndDate.HasValue)
        //                    request.EndDate = DateTime.SpecifyKind(request.EndDate.Value, DateTimeKind.Utc);

        //                request.CompanyId = companyId;
        //                request.EmpId = employeeId;
        //                request.CreatedByUserId = userId;

        //                // Check approval levels using SubApprovalLevel
        //                var approvalLevels = await _unitOfWork.subapprovalLevelRepository
        //                    .GetSubApprovalLevelsByTypeAndEmployeeId("Loan Request", employeeId, companyId, CancellationToken.None);

        //                bool hasApprovalLevels = approvalLevels != null && approvalLevels.Any();

        //                // Set status based on approval levels
        //                request.Status = hasApprovalLevels ? Status.InApproval : Status.Pending;

        //                // Create the loan request
        //                var result = await _unitOfWork.loanManagementRepository.CreateLoanRequestAsync(request, companyId, cancellationToken);
        //                if (!result)
        //                {
        //                    return Json(new { success = false, message = "Failed to submit loan request." });
        //                }

        //                // If approval levels exist, create approval records and send notifications
        //                if (hasApprovalLevels)
        //                {
        //                    // Create approval records
        //                    List<ApprovalData> approvals = new List<ApprovalData>();
        //                    foreach (var level in approvalLevels.Where(l => l.ApprovalType == "Loan Request"))
        //                    {
        //                        approvals.Add(new ApprovalData
        //                        {
        //                            Id = Guid.NewGuid().ToString(),
        //                            ApprovalType = level.ApprovalType,
        //                            ApprovaerID = level.ApproverId,
        //                            Status = Status.Pending,
        //                            LevelOrder = level.LevelOrder,
        //                            tblvalueid = request.Id,
        //                            CompanyId = companyId,
        //                            CreatedByUserId = userId
        //                        });
        //                    }

        //                    if (approvals.Any())
        //                    {
        //                        await _unitOfWork.approvalDataReposiotry.AddRangeAsync(approvals);

        //                        // Send notifications to first-level approvers
        //                        var minLevel = approvalLevels.Min(l => l.LevelOrder);
        //                        var firstLevelApprovers = approvals.Where(a => a.LevelOrder == minLevel).ToList();

        //                        foreach (var approver in firstLevelApprovers)
        //                        {
        //                            var approverDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(approver.ApprovaerID, CancellationToken.None);
        //                            if (approverDetails != null)
        //                            {
        //                                var employeeDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(employeeId, CancellationToken.None);
        //                                var employeeDept = await _unitOfWork.departmentRepository.GetByIdAsync(employeeDetails?.DepartmentId, CancellationToken.None);
        //                                var employeeDesig = await _unitOfWork.designationRepository.GetByIdAsync(employeeDetails?.DesignationId, CancellationToken.None);

        //                                string subject = "Loan Approval Request";
        //                                string link = Url.Action("ApprovingList", "Administration", new
        //                                {
        //                                    type = "Loan Request",
        //                                    associateType = "Employee",
        //                                    associateId = employeeId,
        //                                    associateName = $"{employeeDetails?.FirstName} {employeeDetails?.LastName}"
        //                                }, Request.Scheme);

        //                                string htmlMessage = $@"
        //<p>Dear {approverDetails?.FirstName} {approverDetails?.LastName},</p>
        //<p>We hope this message finds you well. A new loan request has been submitted and requires your approval.</p>

        //<h3>Request Details</h3>
        //<p><strong>Employee:</strong> {employeeDetails?.EmployeeCode ?? "N/A"} - {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
        //<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>
        //<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>
        //<p><strong>Loan Type:</strong> {loanSetup?.LoanType ?? "N/A"}</p>
        //<p><strong>Installment Payment Method:</strong> {(loanSetup?.InsPaymentMethod == InsPaymentMethod.WithSalary ? "With Salary" : "Without Salary")}</p>
        //<p><strong>Total Loan Amount:</strong> {request.TotalLoan?.ToString("N2") ?? "N/A"}</p>
        //<p><strong>Start Date:</strong> {request.StartDate?.ToString("dd MMM yyyy") ?? "N/A"}</p>
        //<p><strong>End Date:</strong> {request.EndDate?.ToString("dd MMM yyyy") ?? "N/A"}</p>

        //<p>Please review the request and select either <strong>Approve</strong> or <strong>Reject</strong> to proceed.</p>
        //<p><a href='{link}' class='button'>View Request</a></p>
        //<p>Thank you for your attention to this matter.</p>
        //<p>Best regards,<br>The Halda Team</p>";

        //                                try
        //                                {
        //                                    await _emailService.SendEmailAsync(
        //                                        approverDetails.PrimaryEmail,
        //                                        subject,
        //                                        htmlMessage
        //                                    );
        //                                    Console.WriteLine($"✅ Email sent successfully to approver {approverDetails.PrimaryEmail}.");
        //                                }
        //                                catch (Exception ex)
        //                                {
        //                                    Console.WriteLine($"❌ Failed to send email to approver {approverDetails.PrimaryEmail}: {ex.Message}");
        //                                }
        //                            }
        //                        }
        //                    }
        //                }

        //                await _unitOfWork.SaveAsync(cancellationToken);

        //                string message = hasApprovalLevels
        //                    ? "Loan request submitted successfully and sent for approval."
        //                    : "Loan request submitted successfully. It is now pending admin approval.";

        //                return Json(new { success = true, message = message, requiresApproval = hasApprovalLevels });
        //            }
        //            catch (Exception ex)
        //            {
        //                return Json(new { success = false, message = "An error occurred while processing your request." });
        //            }
        //        }


        [HttpGet]
        public async Task<IActionResult> GetLoansByEmployeeId(CancellationToken cancellationToken)
        {
            var employeeId = Request.GetEmployeeId();
            var companyId = User.GetCompanyId();

            if (string.IsNullOrEmpty(employeeId))
            {
                return Json(new { success = false, message = "Employee ID is missing." });
            }

            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID is missing." });
            }

            var loans = await _unitOfWork.loanManagementRepository.GetLoansByEmployeeIdAsync(
                employeeId,
                companyId,
                cancellationToken);

            var mappedLoans = new List<object>();

            foreach (var loan in loans)
            {
                var status = await _unitOfWork.loanManagementRepository.GetLoanHaltStatusAsync(loan.Id, cancellationToken);
                var installments = await _unitOfWork.loanManagementRepository.GetLoanInstallmentsAsync(loan.Id, cancellationToken);

                foreach (var installment in installments)
                {
                    mappedLoans.Add(new
                    {
                        id = loan.Id,
                        loanName = loan.LoanRequest?.LoanSetup?.LoanType,
                        loanAmount = loan.TotalLoan,
                        installmentNumber = installment.InstallmentNumber,
                        installmentStartDate = installment.InstallmentStartDate,
                        installmentEndDate = installment.InstallmentEndDate,
                        status = status.ToString()
                    });
                }
            }

            return Json(new { success = true, data = mappedLoans });
        }



        [HttpPost]
        [Route("LoanManagementUser/UploadDocuments")]
        public IActionResult UploadDocument(IFormFile file, [FromForm] string employeeId, [FromForm] string documentType)
        {
            if (file == null || file.Length == 0)
                return Json(new { success = false, message = "No file was uploaded." });

            string filePath = null;
            try
            {
                var comId = User.GetCompanyId();
                if (string.IsNullOrEmpty(comId))
                    return Json(new { success = false, message = "Company ID not found." });

                // Define the target directory for uploaded files
                var targetDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Media", "Payroll");

                // Ensure the directory exists
                if (!Directory.Exists(targetDirectory))
                {
                    Directory.CreateDirectory(targetDirectory);
                }

                // Store the original filename
                var originalFileName = Path.GetFileName(file.FileName);

                // Generate a unique filename
                var uniqueFileName = $"{Path.GetFileNameWithoutExtension(file.FileName)}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

                // Combine target directory with unique filename
                filePath = Path.Combine(targetDirectory, uniqueFileName);

                // Save the file to the target directory
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                // Return the relative file path and original filename
                var relativePath = Path.Combine("Media", "Payroll", uniqueFileName);

                // Store both file path and original filename in the database
                // Assuming loanHalt.DocPath can store a JSON or delimited string like "path|originalName"
                var storedPath = $"{relativePath}|{originalFileName}";

                // Update the database with storedPath (implementation depends on your data model)
                // For example, update the loanHalt record's DocPath field
                // This is a placeholder; adjust according to your repository pattern
                // await _unitOfWork.loanManagementRepository.UpdateLoanHaltDocPath(employeeId, documentType, storedPath);

                return Json(new
                {
                    success = true,
                    message = "File uploaded successfully",
                    filePath = relativePath,
                    originalFileName = originalFileName, // Return original filename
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

        [HttpGet]
        public async Task<IActionResult> GetLoanHistory(CancellationToken cancellationToken)
        {
            try
            {
                var employeeId = Request.GetEmployeeId();
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Employee ID or Company ID is missing."
                    });
                }

                var loanHistory = await _unitOfWork.loanManagementRepository
                    .GetLoanHistoryByEmployeeIdAsync(employeeId, companyId, cancellationToken);

                return Json(new
                {
                    success = true,
                    data = loanHistory.Select(loan => new {
                        loanId = loan.LoanId,
                        loanName = loan.LoanName,
                        loanAmount = loan.LoanAmount,
                        // FIXED: This now contains the correct installment value from LoanRequest
                        installments = loan.Installments,
                        startDate = loan.StartDate?.ToString("dd/MM/yyyy"),
                        closedDate = loan.ClosedDate?.ToString("dd/MM/yyyy"),
                        status = loan.Status,
                        statusCode = loan.StatusCode
                    })
                });
            }
            catch (Exception ex)
            {
                // Log the exception here
                return Json(new
                {
                    success = false,
                    message = "An error occurred while fetching loan history."
                });
            }
        }



        [HttpGet]
        [Route("LoanManagementUser/GetLoanInstallments/{loanId}")]
        public async Task<IActionResult> GetLoanInstallments(string loanId, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrEmpty(loanId))
                {
                    return Json(new { success = false, message = "Loan ID is missing." });
                }

                var employeeId = Request.GetEmployeeId();
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Employee ID or Company ID is missing." });
                }

                var installments = await _unitOfWork.loanManagementRepository
                    .GetLoanInstallmentsAsync(loanId, employeeId, companyId, cancellationToken);

                return Json(new
                {
                    success = true,
                    data = installments
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching loan installments." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetLoanReturnsByEmployeeId(CancellationToken cancellationToken)
        {
            var employeeId = Request.GetEmployeeId();
            var companyId = User.GetCompanyId();

            if (string.IsNullOrEmpty(employeeId))
            {
                return Json(new { success = false, message = "Employee ID is missing." });
            }

            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID is missing." });
            }

            var loans = await _unitOfWork.loanManagementRepository.GetLoansByEmployeeIdAsync(
                employeeId,
                companyId,
                cancellationToken);

            var mappedLoans = new List<object>();

            foreach (var loan in loans)
            {
                var status = await _unitOfWork.loanManagementRepository.GetLoanHaltStatusAsync(loan.Id, cancellationToken);
                mappedLoans.Add(new
                {
                    id = loan.Id,
                    loanName = loan.LoanRequest?.LoanSetup?.LoanType,
                    loanAmount = loan.TotalLoan,
                    status = status.ToString()
                });
            }

            return Json(new { success = true, data = mappedLoans });
        }

        [HttpGet]
        public async Task<IActionResult> GetOpenLoans(CancellationToken cancellationToken)
        {
            try
            {
                var employeeId = Request.GetEmployeeId();
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Employee ID or Company ID is missing." });
                }

                var loans = await _unitOfWork.loanManagementRepository
                    .GetOpenLoansAsync(employeeId, companyId, cancellationToken);

                return Json(new { success = true, data = loans });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching open loans." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetLoanSummary(CancellationToken cancellationToken)
        {
            try
            {
                var employeeId = Request.GetEmployeeId();
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Employee ID or Company ID is missing." });
                }

                var summary = await _unitOfWork.loanManagementRepository
                    .GetLoanSummaryAsync(employeeId, companyId, cancellationToken);

                return Json(new { success = true, data = summary });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching loan summary." });
            }
        }

        [HttpGet]
        [Route("LoanManagementUser/GetLoanDetails/{loanMainId}")]
        public async Task<IActionResult> GetLoanDetails(string loanMainId, CancellationToken cancellationToken)
        {
            try
            {
                var employeeId = Request.GetEmployeeId();
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Employee ID or Company ID is missing." });
                }

                var loanDetails = await _unitOfWork.loanManagementRepository
                    .GetLoanDetailsAsync(loanMainId, employeeId, companyId, cancellationToken);

                if (loanDetails == null)
                {
                    return Json(new { success = false, message = "Loan details not found." });
                }

                return Json(new { success = true, data = loanDetails });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching loan details." });
            }
        }


        [HttpPost]
        [Route("LoanManagementUser/SaveLoanReturn")]
        public async Task<IActionResult> SaveLoanReturn([FromBody] LoanReturnDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var employeeId = Request.GetEmployeeId();
                if (string.IsNullOrEmpty(employeeId))
                {
                    return Json(new { success = false, message = "Employee ID is missing." });
                }

                // Get the loan main record to validate the amount
                var loanMain = await _unitOfWork.loanManagementRepository.GetLoanMainByIdAsync(dto.LoanRequestId, companyId, cancellationToken);
                if (loanMain == null)
                {
                    return Json(new { success = false, message = "Loan not found." });
                }

                // Check if return amount is valid
                if (dto.ReturnAmount <= 0)
                {
                    return Json(new { success = false, message = "Return amount must be greater than 0." });
                }

                // Validate that the return amount doesn't exceed remaining amount
                if (dto.ReturnAmount > loanMain.RemainingAmount)
                {
                    return Json(new { success = false, message = $"Return amount cannot exceed remaining loan amount of {loanMain.RemainingAmount}" });
                }

                // Check if there's already a pending or approved return request for this loan
                var existingReturn = await _unitOfWork.loanManagementRepository.HasExistingLoanReturnAsync(dto.LoanRequestId, employeeId, companyId, cancellationToken);
                if (existingReturn)
                {
                    return Json(new { success = false, message = "A loan return request already exists for this loan." });
                }

                var returnDateUtc = DateTime.SpecifyKind(dto.ReturnDate, DateTimeKind.Utc);

                var loanReturn = new LoanReturn
                {
                    Id = Guid.NewGuid().ToString(),
                    EmpId = employeeId,
                    LoanMainId = dto.LoanRequestId,
                    ReturnDate = returnDateUtc,
                    ReturnAmount = dto.ReturnAmount,  // This will be the edited amount from frontend
                    CompanyId = companyId,
                    DateAdded = DateTime.UtcNow
                };

                var success = await _unitOfWork.loanManagementRepository.SaveLoanReturnAsync(loanReturn, companyId, cancellationToken);

                return Json(new { success, message = success ? "Loan return request submitted successfully." : "Failed to submit loan return request." });
            }
            catch (Exception ex)
            {
                // Log exception (consider using a logger)
                Console.WriteLine($"Error saving loan return: {ex.Message}");
                return Json(new { success = false, message = "An error occurred while submitting the loan return request." });
            }
        }


        ////
        ///

        [HttpGet]
        public async Task<IActionResult> GetLoanInstallmentsByEmployeeId(CancellationToken cancellationToken)
        {
            // Get company ID from the user context
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID is missing." });
            }

            // Get employee ID from cookies
            var empId = Request.GetEmployeeId();
            if (string.IsNullOrEmpty(empId))
            {
                return BadRequest("Employee ID not found in cookies.");
            }

            // Fetch loan installment data by employee and company ID
            var loanInstallments = await _unitOfWork.loanManagementRepository.GetLoanInstallmentsByEmployeeIdAsync(empId, companyId, cancellationToken);

            // Fetch loan halt requests for this employee
            var loanHalts = await _unitOfWork.loanManagementRepository.GetLoanHaltsByEmployeeIdAsync(empId, companyId, cancellationToken);

            // Format data for Tabulator with loan halt status information
            var result = loanInstallments.Select(l =>
            {
                var matchingHalt = loanHalts.FirstOrDefault(h => h.LoanInstallmentId == l.Id);
                // Log for debugging
                Console.WriteLine($"Loan Installment ID: {l.Id}, Status: {matchingHalt?.Status}, StatusCode: {(int?)(matchingHalt?.Status) ?? 0}, IsPaid: {l.IsPaid}");
                return new
                {
                    Id = l.Id,
                    LoanName = l.LoanMain?.LoanRequest?.LoanSetup?.LoanType ?? "N/A",
                    LoanAmount = l.LoanMain?.TotalLoan ?? 0,
                    InstallmentNumber = l.InstallmentNumber,
                    ProcessDate = l.LoanProcessDate,
                    InstAmountPerMonth = l.InstAmountPerMonth,
                    InstallmentStartDate = l.InstallmentStartDate,
                    InstallmentEndDate = l.InstallmentEndDate,
                    LoanMainId = l.LoanMain?.Id,
                    LoanInstallmentId = l.Id,
                    Status = matchingHalt?.Status.ToString() ?? "None",
                    StatusCode = (int?)(matchingHalt?.Status) ?? 0,
                    DocPath = matchingHalt?.DocPath ?? "",
                    IsPaid = l.IsPaid,
                    Remarks = matchingHalt?.Remarks ?? ""
                };
            }).ToList();

            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> RequestLoanHalt([FromBody] LoanHaltRequestModel model, CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID is missing." });
            }

            // Validate the model
            if (!ModelState.IsValid)
            {
                Console.WriteLine("Model validation failed.");
                return BadRequest("Invalid data.");
            }

            // Get employee ID from cookies
            var empId = Request.GetEmployeeId();
            if (string.IsNullOrEmpty(empId))
            {
                Console.WriteLine("Employee ID not found in cookies.");
                return BadRequest("Employee ID not found in cookies.");
            }

            // ✅ SIMPLIFIED: Check approval levels using SubApprovalLevel (same as resign request)
            var approvalLevels = await _unitOfWork.subapprovalLevelRepository
                .GetSubApprovalLevelsByTypeAndEmployeeId("Loan Halt Request", empId, companyId, CancellationToken.None);

            bool hasApprovalLevels = approvalLevels != null && approvalLevels.Any();

            // Create a new LoanHalt entity
            var loanHalt = new LoanHalt
            {
                Id = Guid.NewGuid().ToString(),
                EmpId = empId,
                LoanMainId = model.LoanMainId,
                LoanInstallmentId = model.LoanInstallmentId,
                DocPath = model.DocPath,
                Status = hasApprovalLevels ? Status.InApproval : Status.Pending, // Set status based on approval levels
                CompanyId = companyId,
                CreatedByUserId = userId,
                DateAdded = DateTime.UtcNow
            };

            try
            {
                // Save the entity to the database
                await _unitOfWork.loanManagementRepository.AddLoanHaltAsync(loanHalt, companyId, cancellationToken);

                // If approval levels exist, create approval records and send notifications
                if (hasApprovalLevels)
                {
                    // Create approval records
                    List<ApprovalData> approvals = new List<ApprovalData>();
                    foreach (var level in approvalLevels.Where(l => l.ApprovalType == "Loan Halt Request"))
                    {
                        approvals.Add(new ApprovalData
                        {
                            Id = Guid.NewGuid().ToString(),
                            ApprovalType = level.ApprovalType,
                            ApprovaerID = level.ApproverId,
                            Status = Status.Pending,
                            LevelOrder = level.LevelOrder,
                            tblvalueid = loanHalt.Id,
                            CompanyId = companyId,
                            CreatedByUserId = userId
                        });
                    }

                    if (approvals.Any())
                    {
                        await _unitOfWork.approvalDataReposiotry.AddRangeAsync(approvals);

                        // Send notifications to first-level approvers (same pattern)
                        var minLevel = approvalLevels.Min(l => l.LevelOrder);
                        var firstLevelApprovers = approvals.Where(a => a.LevelOrder == minLevel).ToList();

                        foreach (var approver in firstLevelApprovers)
                        {
                            var approverDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(approver.ApprovaerID, CancellationToken.None);
                            if (approverDetails != null)
                            {
                                var employeeDetails = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(empId, CancellationToken.None);
                                var employeeDept = await _unitOfWork.departmentRepository.GetByIdAsync(employeeDetails?.DepartmentId, CancellationToken.None);
                                var employeeDesig = await _unitOfWork.designationRepository.GetByIdAsync(employeeDetails?.DesignationId, CancellationToken.None);

                                // Get loan details
                                var loanMain = await _unitOfWork.loanManagementRepository.GetLoanMainByIdAsync(model.LoanMainId, companyId, cancellationToken);
                                var loanRequest = await _unitOfWork.loanManagementRepository.GetByIdAsync(loanMain?.LoanRequestId, companyId, cancellationToken);
                                var loanSetup = await _unitOfWork.loanManagementRepository.GetLoanSetupByIdAsync(loanRequest?.LoanSetupId, companyId, cancellationToken);

                                string subject = "Loan Halt Approval Request";
                                string link = Url.Action("ApprovingList", "Administration", new
                                {
                                    type = "Loan Halt Request",
                                    associateType = "Employee",
                                    associateId = empId,
                                    associateName = $"{employeeDetails?.FirstName} {employeeDetails?.LastName}"
                                }, Request.Scheme);

                                string htmlMessage = $@"
<p>Dear {approverDetails?.FirstName} {approverDetails?.LastName},</p>
<p>We hope this message finds you well. A new loan halt request has been submitted and requires your approval.</p>

<h3>Request Details</h3>
<p><strong>Employee:</strong> {employeeDetails?.EmployeeCode ?? "N/A"} - {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>
<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>
<p><strong>Loan Type:</strong> {loanSetup?.LoanType ?? "N/A"}</p>
<p><strong>Loan Amount:</strong> {loanMain?.TotalLoan?.ToString("N2") ?? "N/A"}</p>
<p><strong>Remaining Amount:</strong> {loanMain?.RemainingAmount?.ToString("N2") ?? "N/A"}</p>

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
                                    Console.WriteLine($"✅ Loan halt email sent successfully to approver {approverDetails.PrimaryEmail}.");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"❌ Failed to send loan halt email to approver {approverDetails.PrimaryEmail}: {ex.Message}");
                                }
                            }
                        }
                    }
                }

                await _unitOfWork.SaveAsync(cancellationToken);
                Console.WriteLine("Loan halt request saved successfully.");

                string message = hasApprovalLevels
                    ? "Loan halt request submitted successfully and sent for approval."
                    : "Loan halt request submitted successfully. It is now pending admin approval.";

                return Json(new { success = true, message = message, requiresApproval = hasApprovalLevels });
            }
            catch (InvalidOperationException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }



        public async Task<IActionResult> GetEmployeePayrollInfo(string employeeId, string type, int year, CancellationToken token)
        {
            try
            {
                var comId = User.GetCompanyId();
                //comId = "e9f5604f-9829-4399-9b0d-fec74950b328";
                // employeeId = "3f3e630e-5188-49be-a23d-69120c8a738b";

                DateOnly from, to;

                if (type == "monthly")
                {
                    from = new DateOnly(year, 1, 1);
                    to = new DateOnly(year, 12, 1);
                }
                else if (type == "quarterly")
                {
                    from = new DateOnly(year, 1, 1);
                    to = new DateOnly(year, 12, 1);
                }
                else if (type == "annually")
                {
                    from = new DateOnly(year - 4, 1, 1);
                    to = new DateOnly(year, 12, 1);
                }
                else
                {
                    throw new Exception("Invalid type. Must be monthly, quarterly, or annually.");
                }

                if (string.IsNullOrEmpty(employeeId))
                    throw new Exception("Employee ID is required.");
                if (to < from)
                    throw new Exception("The 'to' date cannot be earlier than the 'from' date.");

                var payrollData = await _unitOfWork.salaryProcessedDataRepository
                    .GetByConditionAsync(
                        predicate: u => u.CompanyId == comId
                            && u.EmpId == employeeId
                            && (u.Year > from.Year || (u.Year == from.Year && u.Month >= from.Month))
                            && (u.Year < to.Year || (u.Year == to.Year && u.Month <= to.Month)),
                        token: token);

                if (!payrollData.Any())
                {
                    return Ok(new
                    {
                        summary = new { earnings = 0, additions = 0, deductions = 0 },
                        months = new string[0],
                        earning = new decimal[0],
                        additions = new decimal[0],
                        deductions = new decimal[0]
                    });
                }

                var summary = new
                {
                    earnings = Convert.ToDecimal(payrollData.Sum(x =>
                        new[] { x.Earn1 ?? 0, x.Earn2 ?? 0, x.Earn3 ?? 0, x.Earn4 ?? 0, x.Earn5 ?? 0,
                        x.Earn6 ?? 0, x.Earn7 ?? 0, x.Earn8 ?? 0, x.Earn9 ?? 0, x.Earn10 ?? 0,
                        x.Earn11 ?? 0, x.Earn12 ?? 0, x.Earn13 ?? 0, x.Earn14 ?? 0, x.Earn15 ?? 0,
                        x.Earn16 ?? 0, x.Earn17 ?? 0, x.Earn18 ?? 0, x.Earn19 ?? 0, x.Earn20 ?? 0,
                        x.Earn21 ?? 0, x.Earn22 ?? 0, x.Earn23 ?? 0, x.Earn24 ?? 0, x.Earn25 ?? 0 }.Max())),
                    netPayable = payrollData.Sum(x => x.NetPayable ?? 0),
                    additions = payrollData.Sum(x => x.TotalAddition ?? 0),
                    deductions = payrollData.Sum(x => x.TotalDeduction ?? 0)
                };

                var monthsList = new List<string>();
                var earningList = new List<decimal>();
                var additionsList = new List<decimal>();
                var deductionsList = new List<decimal>();
                var monthNames = new[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

                if (type == "monthly")
                {
                    for (int m = 1; m <= 12; m++)
                    {
                        monthsList.Add(monthNames[m - 1]);
                        var data = payrollData.FirstOrDefault(x => x.Year == year && x.Month == m);
                        earningList.Add(Convert.ToDecimal(new[]
                        {
                    data?.Earn1 ?? 0, data?.Earn2 ?? 0, data?.Earn3 ?? 0, data?.Earn4 ?? 0, data?.Earn5 ?? 0,
                    data?.Earn6 ?? 0, data?.Earn7 ?? 0, data?.Earn8 ?? 0, data?.Earn9 ?? 0, data?.Earn10 ?? 0,
                    data?.Earn11 ?? 0, data?.Earn12 ?? 0, data?.Earn13 ?? 0, data?.Earn14 ?? 0, data?.Earn15 ?? 0,
                    data?.Earn16 ?? 0, data?.Earn17 ?? 0, data?.Earn18 ?? 0, data?.Earn19 ?? 0, data?.Earn20 ?? 0,
                    data?.Earn21 ?? 0, data?.Earn22 ?? 0, data?.Earn23 ?? 0, data?.Earn24 ?? 0, data?.Earn25 ?? 0
                }.Max()));
                        additionsList.Add(Convert.ToDecimal(data?.TotalAddition ?? 0));
                        deductionsList.Add(Convert.ToDecimal(data?.TotalDeduction ?? 0));
                    }
                }
                else if (type == "quarterly")
                {
                    for (int q = 0; q < 4; q++)
                    {
                        var quarterMonths = Enumerable.Range(1 + q * 3, 3).ToList();
                        var quarterName = $"Q{q + 1}";
                        monthsList.Add(quarterName);
                        var quarterData = payrollData.Where(x => x.Year == year && quarterMonths.Contains(x.Month)).ToList();
                        var earningMax = quarterData.Select(x => new[]
                        {
                    x.Earn1 ?? 0, x.Earn2 ?? 0, x.Earn3 ?? 0, x.Earn4 ?? 0, x.Earn5 ?? 0,
                    x.Earn6 ?? 0, x.Earn7 ?? 0, x.Earn8 ?? 0, x.Earn9 ?? 0, x.Earn10 ?? 0,
                    x.Earn11 ?? 0, x.Earn12 ?? 0, x.Earn13 ?? 0, x.Earn14 ?? 0, x.Earn15 ?? 0,
                    x.Earn16 ?? 0, x.Earn17 ?? 0, x.Earn18 ?? 0, x.Earn19 ?? 0, x.Earn20 ?? 0,
                    x.Earn21 ?? 0, x.Earn22 ?? 0, x.Earn23 ?? 0, x.Earn24 ?? 0, x.Earn25 ?? 0
                }.Max()).Sum();
                        earningList.Add(Convert.ToDecimal(earningMax));
                        additionsList.Add(Convert.ToDecimal(quarterData.Sum(x => x.TotalAddition ?? 0)));
                        deductionsList.Add(Convert.ToDecimal(quarterData.Sum(x => x.TotalDeduction ?? 0)));
                    }
                }
                else if (type == "annually")
                {
                    for (int y = year - 4; y <= year; y++)
                    {
                        monthsList.Add(y.ToString());
                        var yearData = payrollData.Where(x => x.Year == y).ToList();
                        var earningMax = yearData.Select(x => new[]
                        {
                    x.Earn1 ?? 0, x.Earn2 ?? 0, x.Earn3 ?? 0, x.Earn4 ?? 0, x.Earn5 ?? 0,
                    x.Earn6 ?? 0, x.Earn7 ?? 0, x.Earn8 ?? 0, x.Earn9 ?? 0, x.Earn10 ?? 0,
                    x.Earn11 ?? 0, x.Earn12 ?? 0, x.Earn13 ?? 0, x.Earn14 ?? 0, x.Earn15 ?? 0,
                    x.Earn16 ?? 0, x.Earn17 ?? 0, x.Earn18 ?? 0, x.Earn19 ?? 0, x.Earn20 ?? 0,
                    x.Earn21 ?? 0, x.Earn22 ?? 0, x.Earn23 ?? 0, x.Earn24 ?? 0, x.Earn25 ?? 0
                }.Max()).Sum();
                        earningList.Add(Convert.ToDecimal(earningMax));
                        additionsList.Add(Convert.ToDecimal(yearData.Sum(x => x.TotalAddition ?? 0)));
                        deductionsList.Add(Convert.ToDecimal(yearData.Sum(x => x.TotalDeduction ?? 0)));
                    }
                }

                return Ok(new
                {
                    summary,
                    months = monthsList.ToArray(),
                    earning = earningList.ToArray(),
                    additions = additionsList.ToArray(),
                    deductions = deductionsList.ToArray()
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IActionResult> GetEmployeePayrollSummary(string employeeId, DateOnly from, DateOnly to, CancellationToken token)
        {
            try
            {
                var comId = User.GetCompanyId();
                //comId = "e9f5604f-9829-4399-9b0d-fec74950b328";
                // employeeId = "3f3e630e-5188-49be-a23d-69120c8a738b";
                if (string.IsNullOrEmpty(employeeId))
                    throw new Exception("Employee ID is required.");
                if (to < from)
                    throw new Exception("The 'to' date cannot be earlier than the 'from' date.");

                var payrollData = await _unitOfWork.salaryProcessedDataRepository
                    .GetByConditionAsync(
                        predicate: u => u.CompanyId == comId
                            && u.EmpId == employeeId
                            && (u.Year > from.Year || (u.Year == from.Year && u.Month >= from.Month))
                            && (u.Year < to.Year || (u.Year == to.Year && u.Month <= to.Month)),
                        token: token);

                if (!payrollData.Any())
                {
                    return Ok(new
                    {
                        earnings = 0m,
                        netPayable = 0m,
                        additions = 0m,
                        deductions = 0m
                    });
                }

                var summary = new
                {
                    earnings = Convert.ToDecimal(payrollData.Sum(x =>
                        new[] { x.Earn1 ?? 0, x.Earn2 ?? 0, x.Earn3 ?? 0, x.Earn4 ?? 0, x.Earn5 ?? 0,
                    x.Earn6 ?? 0, x.Earn7 ?? 0, x.Earn8 ?? 0, x.Earn9 ?? 0, x.Earn10 ?? 0,
                    x.Earn11 ?? 0, x.Earn12 ?? 0, x.Earn13 ?? 0, x.Earn14 ?? 0, x.Earn15 ?? 0,
                    x.Earn16 ?? 0, x.Earn17 ?? 0, x.Earn18 ?? 0, x.Earn19 ?? 0, x.Earn20 ?? 0,
                    x.Earn21 ?? 0, x.Earn22 ?? 0, x.Earn23 ?? 0, x.Earn24 ?? 0, x.Earn25 ?? 0
                        }.Max())),
                    netPayable = payrollData.Sum(x => x.NetPayable ?? 0),
                    additions = payrollData.Sum(x => x.TotalAddition ?? 0),
                    deductions = payrollData.Sum(x => x.TotalDeduction ?? 0)
                };

                return Ok(summary);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> CheckExistingLoanReturn(string loanMainId, CancellationToken cancellationToken)
        {
            try
            {
                var employeeId = Request.GetEmployeeId();
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Employee ID or Company ID is missing." });
                }

                var hasExistingReturn = await _unitOfWork.loanManagementRepository
                    .HasExistingLoanReturnAsync(loanMainId, employeeId, companyId, cancellationToken);

                return Json(new { success = true, hasExistingReturn });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error checking existing loan return." });
            }
        }

        [HttpGet]
        [Route("LoanManagementUser/GetLoanHistoryDetails/{loanId}")]
        public async Task<IActionResult> GetLoanHistoryDetails(string loanId, CancellationToken cancellationToken)
        {
            try
            {
                var employeeId = Request.GetEmployeeId();
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Employee ID or Company ID is missing." });
                }

                // Get loan main ID from loan request ID
                var loanMainId = await _unitOfWork.loanManagementRepository.GetLoanMainIdByLoanRequestId(loanId, companyId, cancellationToken);

                if (string.IsNullOrEmpty(loanMainId))
                {
                    return Json(new { success = false, message = "Loan main record not found." });
                }

                // Use the existing method to get loan details
                var loanDetails = await _unitOfWork.loanManagementRepository.GetLoanDetailsByIdAsync(loanMainId, companyId, cancellationToken);

                if (loanDetails == null)
                {
                    return Json(new { success = false, message = "Loan details not found." });
                }

                return Json(new { success = true, data = loanDetails });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching loan details." });
            }
        }




    }
}