using DocumentFormat.OpenXml.InkML;
using Halda.Application.AuthorizationAttribute;
using Halda.Application.Email;
using Halda.Application.Handler;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Onboarding;
using Halda.Core.DTO.Onboarding;
using Halda.Core.DTO.Payroll;
using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Payroll;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.Implementation;
using Halda.DataAccess.Repositories.Interface;
using Halda.Utilities.Email;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using static Halda.DataAccess.Repositories.Implementation.LoanManagementRepository;
using JsonException = Newtonsoft.Json.JsonException;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class LoanManagementController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly ILogger<ExitInterviewController> _logger;
        private readonly IEmailService _emailService;
        private readonly AuditLogDbContext _auditContext;

        public LoanManagementController(IUnitOfWork unitOfWork, IFileService fileService, ILogger<ExitInterviewController> logger, IEmailService emailService, AuditLogDbContext auditContext, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, auditContext, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _fileService = fileService;
            _emailService = emailService;
            _auditContext = auditContext;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult SetupLoan()
        {
            return View();
        }

        
        public IActionResult LoanDetails()
        {
            return View();
        }

        //[HttpPost]
        //public async Task<IActionResult> SaveLoan([FromForm] IFormFileCollection files, [FromForm] string loanData, CancellationToken cancellationToken)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(loanData))
        //        {
        //            return BadRequest("Loan data is null.");
        //        }

        //        // Log the raw JSON for debugging
        //        _logger.LogInformation("Received loan data: {LoanData}", loanData);

        //        // Deserialize loan data
        //        var loanSetup = JsonConvert.DeserializeObject<LoanSetup>(loanData);

        //        // Log the deserialized values
        //        _logger.LogInformation("Deserialized - LoanPolicy: {LoanPolicy}, IsInterestEnabled: {IsInterestEnabled}, LoanTypes: {LoanTypes}",
        //            loanSetup.LoanPolicy,
        //            loanSetup.IsInterestEnabled,
        //            loanSetup.LoanTypes);

        //        // Handle date conversion
        //        if (loanSetup.EffectiveDate.HasValue)
        //        {
        //            loanSetup.EffectiveDate = new DateTime(
        //                loanSetup.EffectiveDate.Value.Year,
        //                loanSetup.EffectiveDate.Value.Month,
        //                loanSetup.EffectiveDate.Value.Day,
        //                0, 0, 0, DateTimeKind.Utc);
        //        }

        //        var companyId = User.GetCompanyId();
        //        var userId = User.GetUserId();

        //        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        //        {
        //            return Json(new { success = false, message = "Company ID or User ID is missing." });
        //        }

        //        loanSetup.CompanyId = companyId;
        //        loanSetup.CreatedByUserId = userId;

        //        // Handle file uploads
        //        if (files != null && files.Count > 0)
        //        {
        //            string filePaths = await _unitOfWork.loanManagementRepository.SaveFilesAsync(files, companyId, cancellationToken);
        //            loanSetup.DocPath = filePaths;
        //        }

        //        // Set MinSalary
        //        loanSetup.MinSalary = loanSetup.MinSalary ?? string.Empty;

        //        // Set PermissionForEdit
        //        loanSetup.PermissionForEdit = loanSetup.PermissionForEdit ?? false;

        //        // If PermissionForEdit is false, set PermissionEditOptions to null
        //        if (loanSetup.PermissionForEdit == false)
        //        {
        //            loanSetup.PermissionEditOptions = null;
        //        }

        //        // Handle fields based on Loan Policy
        //        if (loanSetup.LoanPolicy == Halda.Core.Enums.LoanPolicy.Manually)
        //        {
        //            // If Manually policy is selected, nullify Logically policy fields
        //            loanSetup.Amount = null;
        //            loanSetup.Installment = null;
        //            loanSetup.PayPerInstallment = null;
        //            loanSetup.Formula = null;
        //            loanSetup.CalculationType = CalculationType.Amount; // Set default or keep as is

        //            _logger.LogInformation("Manually Policy - Nullified: Amount, Installment, PayPerInstallment, Formula");
        //        }
        //        else // Logically policy (default)
        //        {
        //            // If Logically policy is selected, nullify Manually policy fields
        //            loanSetup.MinAmount = null;
        //            loanSetup.MaxAmount = null;
        //            loanSetup.MinInstallment = null;
        //            loanSetup.MaxInstallment = null;

        //            _logger.LogInformation("Logically Policy - Nullified: MinAmount, MaxAmount, MinInstallment, MaxInstallment");
        //        }

        //        // Handle interest-related fields based on IsInterestEnabled
        //        if (loanSetup.IsInterestEnabled != true)
        //        {
        //            // If interest is not enabled, ensure all interest-related fields are null
        //            loanSetup.InterestRate = null;
        //            loanSetup.InterestType = null;
        //            loanSetup.InterestCalculationType = null;
        //            loanSetup.LoanTypes = null; // IMPORTANT: Keep as null, don't set default
        //        }

        //        // Log right before saving
        //        _logger.LogInformation("About to save - LoanPolicy: {LoanPolicy}, IsInterestEnabled: {IsInterestEnabled}, InterestRate: {InterestRate}, InterestType: {InterestType}, InterestCalculationType: {InterestCalculationType}, LoanTypes: {LoanTypes}",
        //            loanSetup.LoanPolicy,
        //            loanSetup.IsInterestEnabled,
        //            loanSetup.InterestRate,
        //            loanSetup.InterestType,
        //            loanSetup.InterestCalculationType,
        //            loanSetup.LoanTypes);

        //        await _unitOfWork.loanManagementRepository.AddAsync(loanSetup, cancellationToken);
        //        await _unitOfWork.SaveAsync(cancellationToken);

        //        return Ok(new { success = true, message = "Loan saved successfully." });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error saving loan: {Message}", ex.Message);
        //        return StatusCode(500, new { success = false, message = "An error occurred while saving the loan." });
        //    }
        //}

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SaveLoan([FromForm] IFormFileCollection files, [FromForm] string loanData, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrEmpty(loanData))
                {
                    return BadRequest("Loan data is null.");
                }

                // Log the raw JSON for debugging
                _logger.LogInformation("Received loan data: {LoanData}", loanData);

                // Deserialize loan data
                var loanSetup = JsonConvert.DeserializeObject<LoanSetup>(loanData);

                // Log the deserialized values
                _logger.LogInformation("Deserialized - LoanPolicy: {LoanPolicy}, IsInterestEnabled: {IsInterestEnabled}, LoanTypes: {LoanTypes}",
                    loanSetup.LoanPolicy,
                    loanSetup.IsInterestEnabled,
                    loanSetup.LoanTypes);

                // Handle date conversion
                if (loanSetup.EffectiveDate.HasValue)
                {
                    loanSetup.EffectiveDate = new DateTime(
                        loanSetup.EffectiveDate.Value.Year,
                        loanSetup.EffectiveDate.Value.Month,
                        loanSetup.EffectiveDate.Value.Day,
                        0, 0, 0, DateTimeKind.Utc);
                }

                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();
                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return Json(new { success = false, message = "Company ID or User ID is missing." });
                }

                loanSetup.CompanyId = companyId;
                loanSetup.CreatedByUserId = userId;

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                
                var newDetached = JsonSerializer.Deserialize<LoanSetup>(
                    JsonSerializer.Serialize(loanSetup, jsonOptions), jsonOptions
                );

                // Handle file uploads
                if (files != null && files.Count > 0)
                {
                    string filePaths = await _unitOfWork.loanManagementRepository.SaveFilesAsync(files, companyId, cancellationToken);
                    loanSetup.DocPath = filePaths;
                }

                // Set MinSalary
                loanSetup.MinSalary = loanSetup.MinSalary ?? string.Empty;

                // Set PermissionForEdit
                loanSetup.PermissionForEdit = loanSetup.PermissionForEdit ?? false;

                // If PermissionForEdit is false, set PermissionEditOptions to null
                if (loanSetup.PermissionForEdit == false)
                {
                    loanSetup.PermissionEditOptions = null;
                }

                // Handle fields based on Loan Policy
                if (loanSetup.LoanPolicy == Halda.Core.Enums.LoanPolicy.Manually)
                {
                    // If Manually policy is selected, nullify Logically policy fields
                    loanSetup.Amount = null;
                    loanSetup.Installment = null;
                    loanSetup.PayPerInstallment = null;
                    loanSetup.Formula = null;
                    loanSetup.CalculationType = CalculationType.Amount; // Set default or keep as is
                    _logger.LogInformation("Manually Policy - Nullified: Amount, Installment, PayPerInstallment, Formula");
                }
                else // Logically policy (default)
                {
                    // If Logically policy is selected, nullify Manually policy fields
                    loanSetup.MinAmount = null;
                    loanSetup.MaxAmount = null;
                    loanSetup.MinInstallment = null;
                    loanSetup.MaxInstallment = null;
                    _logger.LogInformation("Logically Policy - Nullified: MinAmount, MaxAmount, MinInstallment, MaxInstallment");
                }

                // Handle interest-related fields based on IsInterestEnabled
                if (loanSetup.IsInterestEnabled != true)
                {
                    // If interest is not enabled, ensure all interest-related fields are null
                    loanSetup.InterestRate = null;
                    loanSetup.InterestType = null;
                    loanSetup.InterestCalculationType = null;
                    loanSetup.LoanTypes = null; 
                }

                // Log right before saving
                _logger.LogInformation("About to save - LoanPolicy: {LoanPolicy}, IsInterestEnabled: {IsInterestEnabled}, InterestRate: {InterestRate}, InterestType: {InterestType}, InterestCalculationType: {InterestCalculationType}, LoanTypes: {LoanTypes}",
                    loanSetup.LoanPolicy,
                    loanSetup.IsInterestEnabled,
                    loanSetup.InterestRate,
                    loanSetup.InterestType,
                    loanSetup.InterestCalculationType,
                    loanSetup.LoanTypes);

                await _unitOfWork.loanManagementRepository.AddAsync(loanSetup, cancellationToken);
                await _unitOfWork.SaveAsync(cancellationToken);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "LoanSetup",
                    action: "Create",
                    oldValues: null,
                    newValues: newDetached,
                    changedColumns: $"CompanyId: {companyId ?? "N/A"} | LoanPolicy: {loanSetup.LoanPolicy} | EffectiveDate: {loanSetup.EffectiveDate?.ToShortDateString() ?? "N/A"}"
                );

                return Ok(new { success = true, message = "Loan saved successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving loan: {Message}", ex.Message);
                return StatusCode(500, new { success = false, message = "An error occurred while saving the loan." });
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetAllLoans(CancellationToken cancellationToken, string searchTerm = "", string filters = null, int size = 0)
        {
            Console.WriteLine($"Received searchTerm: '{searchTerm}', filters: '{filters}', size: {size}");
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
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var loans = await _unitOfWork.loanManagementRepository
                    .GetAllLoansByCompanyIdAsync(companyId, cancellationToken, searchTerm, filterDictionary);
                return Json(new { success = true, data = loans });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching loans: {Message}", ex.Message);
                return StatusCode(500, new { success = false, message = "An error occurred while fetching loans." });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteLoan(string loanId, CancellationToken cancellationToken)
        {
            // Get Company ID from user claims
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new
                {
                    success = false,
                    message = "Company ID is missing."
                });
            }

            // Perform soft delete
            var result = await _unitOfWork.loanManagementRepository.SoftDeleteLoanAsync(loanId, companyId, cancellationToken);
            if (!result)
            {
                return Json(new
                {
                    success = false,
                    message = "Loan not found or could not be deleted."
                });
            }

            return Ok(new { success = true, message = "Loan soft-deleted successfully." });
        }


        [HttpPost]
        public async Task<IActionResult> UpdateLoan([FromForm] IFormFileCollection files, [FromForm] string loanData, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrEmpty(loanData))
                {
                    return BadRequest(new { success = false, message = "Loan data is null." });
                }

                _logger.LogInformation("Received loanData: {LoanData}", loanData);

                var loanSetup = JsonConvert.DeserializeObject<LoanSetup>(loanData);

                _logger.LogInformation("Deserialized LoanSetup ID: {Id}, LoanPolicy: {LoanPolicy}",
                    loanSetup?.Id, loanSetup?.LoanPolicy);

                if (loanSetup == null || string.IsNullOrEmpty(loanSetup.Id))
                {
                    return BadRequest(new { success = false, message = "Loan ID is required or deserialization failed." });
                }

                // Handle date conversion
                if (loanSetup.EffectiveDate.HasValue)
                {
                    loanSetup.EffectiveDate = new DateTime(
                        loanSetup.EffectiveDate.Value.Year,
                        loanSetup.EffectiveDate.Value.Month,
                        loanSetup.EffectiveDate.Value.Day,
                        0, 0, 0, DateTimeKind.Utc);
                }

                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return Json(new { success = false, message = "Company ID or User ID is missing." });
                }

                loanSetup.CompanyId = companyId;
                loanSetup.CreatedByUserId = userId;

                // Handle file uploads
                if (files != null && files.Count > 0)
                {
                    string filePaths = await _unitOfWork.loanManagementRepository.SaveFilesAsync(files, companyId, cancellationToken);

                    if (!string.IsNullOrEmpty(loanSetup.DocPath))
                    {
                        loanSetup.DocPath = loanSetup.DocPath + "," + filePaths;
                    }
                    else
                    {
                        loanSetup.DocPath = filePaths;
                    }
                }

                // Ensure MinSalary and other nullable fields are set properly
                loanSetup.MinSalary = loanSetup.MinSalary ?? string.Empty;
                loanSetup.PermissionForEdit = loanSetup.PermissionForEdit ?? false;

                // Handle PermissionEditOptions
                if (loanSetup.PermissionForEdit == false)
                {
                    loanSetup.PermissionEditOptions = null;
                }

                // Handle Interest-related fields based on IsInterestEnabled
                if (loanSetup.IsInterestEnabled != true)
                {
                    loanSetup.InterestRate = null;
                    loanSetup.InterestType = null;
                    loanSetup.InterestCalculationType = null;
                    loanSetup.LoanTypes = null;
                }

                // Handle fields based on LoanPolicy
                if (loanSetup.LoanPolicy == LoanPolicy.Manually)
                {
                    // Clear Logically fields
                    loanSetup.Amount = null;
                    loanSetup.Formula = null;
                    loanSetup.Installment = null;
                    loanSetup.PayPerInstallment = null;
                }
                else // Logically
                {
                    // Clear Manually fields
                    loanSetup.MinAmount = null;
                    loanSetup.MaxAmount = null;
                    loanSetup.MinInstallment = null;
                    loanSetup.MaxInstallment = null;

                    // Validate formula if CalculationType is Formula
                    if (loanSetup.CalculationType == CalculationType.Formula && string.IsNullOrEmpty(loanSetup.Formula))
                    {
                        return BadRequest(new { success = false, message = "Formula is required when CalculationType is Formula." });
                    }

                    // Clear Amount if CalculationType is Formula, clear Formula if CalculationType is Amount
                    if (loanSetup.CalculationType == CalculationType.Formula)
                    {
                        loanSetup.Amount = null;
                    }
                    else if (loanSetup.CalculationType == CalculationType.Amount)
                    {
                        loanSetup.Formula = null;
                    }
                }

                _logger.LogInformation("Before update - LoanPolicy: {LoanPolicy}, IsInterestEnabled: {IsInterestEnabled}",
                    loanSetup.LoanPolicy, loanSetup.IsInterestEnabled);

                await _unitOfWork.loanManagementRepository.UpdateAsync(loanSetup, companyId, cancellationToken);
                await _unitOfWork.SaveAsync(cancellationToken);

                return Ok(new { success = true, message = "Loan updated successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating loan: {Message}", ex.Message);
                return StatusCode(500, new { success = false, message = $"An error occurred while updating the loan: {ex.Message}" });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetLoanById(string loanId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(loanId))
            {
                return BadRequest("Loan ID is required.");
            }
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new
                {
                    success = false,
                    message = "Company ID is missing."
                });
            }
            var loanDetails = await _unitOfWork.loanManagementRepository.GetLoanByIdAsync(loanId, companyId, cancellationToken);
            if (loanDetails == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Loan not found."
                });
            }
            // Debug logging
            _logger.LogInformation("Loan ID: {LoanId}", loanDetails.Id);
            _logger.LogInformation("LoanPolicy: {LoanPolicy}", loanDetails.LoanPolicy);
            _logger.LogInformation("IsInterestEnabled: {IsInterestEnabled}", loanDetails.IsInterestEnabled);
            _logger.LogInformation("InterestType: {InterestType}", loanDetails.InterestType);
            _logger.LogInformation("InterestCalculationType: {InterestCalculationType}", loanDetails.InterestCalculationType);
            _logger.LogInformation("LoanTypes: {LoanTypes}", loanDetails.LoanTypes);

            return Ok(new
            {
                success = true,
                data = new
                {
                    loanId = loanDetails.Id,
                    loanType = loanDetails.LoanType,
                    loanPolicy = loanDetails.LoanPolicy,  // ADD THIS
                    amount = loanDetails.Amount,
                    formula = loanDetails.Formula,
                    calculatedAmount = (double?)null,
                    installment = loanDetails.Installment,
                    minAmount = loanDetails.MinAmount,  // ADD THIS
                    maxAmount = loanDetails.MaxAmount,  // ADD THIS
                    minInstallment = loanDetails.MinInstallment,  // ADD THIS
                    maxInstallment = loanDetails.MaxInstallment,  // ADD THIS
                    jobDuration = loanDetails.JobDuration,
                    minSalary = loanDetails.MinSalary,
                    interestRate = loanDetails.InterestRate,
                    interestType = loanDetails.InterestType,
                    interestCalculationType = loanDetails.InterestCalculationType,
                    payPerMonth = loanDetails.PayPerInstallment,
                    isActive = loanDetails.IsActive,
                    newLoanPermission = loanDetails.NewLoanPermission,
                    multipleTimeApproval = loanDetails.MultipleTimeApproval,
                    penaltyCost = loanDetails.PenaltyCost,
                    processingTime = loanDetails.ProcessingTime,
                    loanSecurity = loanDetails.LoanSecurity,
                    effectiveDate = loanDetails.EffectiveDate,
                    description = loanDetails.Description,
                    loanPeriod = loanDetails.LoanPeriod,
                    docPath = loanDetails.Documents,
                    loanTypes = loanDetails.LoanTypes,
                    enableOverduePenalty = loanDetails.EnableOverduePenalty,
                    permissionForEdit = loanDetails.PermissionForEdit,
                    permissionEditOptions = loanDetails.PermissionEditOptions,
                    calculationType = loanDetails.CalculationType,
                    insPaymentMethod = loanDetails.InsPaymentMethod,
                    isInterestEnabled = loanDetails.IsInterestEnabled
                }
            });
        }


        [HttpGet]
        public async Task<IActionResult> GetLoanRequests( int page = 1,
    int size = 10,
    string searchquery = "",
    string filterData = null,
    CancellationToken cancellationToken = default)
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID is missing." });
            }

            try
            {
                Console.WriteLine($"GetLoanRequests called - SearchQuery: '{searchquery}', FilterData: '{filterData}'");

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

                        // Debug logs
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
                        Console.WriteLine("Filter deserialization error: " + ex.Message);
                        // Continue without filters
                    }
                }

                var loanRequests = await _unitOfWork.loanManagementRepository.GetLoanRequestsByCompanyIdAsync(companyId, cancellationToken, searchquery, filters);

                // Process loan requests to ensure data consistency
                var processedRequests = ProcessLoanRequests(loanRequests);

                return Ok(new { success = true, data = processedRequests });
            }
            catch (Exception ex)
            {
                // Log the exception
                return Json(new { success = false, message = "An error occurred while fetching loan requests." });
            }
        }

        private List<object> ProcessLoanRequests(List<object> loanRequests)
        {
            var processed = new List<object>();

            foreach (var request in loanRequests)
            {
                if (request == null) continue;

                var type = request.GetType();
                var empProperty = type.GetProperty("Emp");

                if (empProperty != null)
                {
                    var empValue = empProperty.GetValue(request);
                    if (empValue != null)
                    {
                        var empType = empValue.GetType();
                        var photoPathProperty = empType.GetProperty("PhotoPath");

                        if (photoPathProperty != null)
                        {
                            var currentPhotoPath = photoPathProperty.GetValue(empValue) as string;
                            if (string.IsNullOrEmpty(currentPhotoPath))
                            {
                                // Create a new Emp object with updated PhotoPath
                                var newEmp = CreateEmpWithDefaultPhoto(empValue);
                                empProperty.SetValue(request, newEmp);
                            }
                        }
                    }
                }

                processed.Add(request);
            }

            return processed;
        }

        private object CreateEmpWithDefaultPhoto(object originalEmp)
        {
            var type = originalEmp.GetType();
            var properties = type.GetProperties();

            var newEmp = new Dictionary<string, object>();

            foreach (var prop in properties)
            {
                var value = prop.GetValue(originalEmp);
                if (prop.Name == "PhotoPath")
                {
                    newEmp[prop.Name] = "/Media/Photos/default-user.jpg";
                }
                else
                {
                    newEmp[prop.Name] = value;
                }
            }

            return newEmp;
        }


        [HttpPost]
        public async Task<IActionResult> UpdateLoanStatus([FromBody] UpdateLoanStatusRequestDto requestDto, CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId();

            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID is missing." });
            }

            if (string.IsNullOrEmpty(requestDto.LoanId))
            {
                return Json(new { success = false, message = "Loan ID is required." });
            }

            // Validate if the status value is valid
            if (!Enum.IsDefined(typeof(Status), requestDto.Status))
            {
                return Json(new { success = false, message = "Invalid status value." });
            }

            var result = await _unitOfWork.loanManagementRepository.UpdateLoanStatusAsync(
                requestDto.LoanId,
                companyId,
                requestDto.Status,
                requestDto.Remarks,
                cancellationToken);

            if (!result)
            {
                return Json(new { success = false, message = "Loan not found or could not update status." });
            }

            return Json(new { success = true, message = "Loan status updated successfully." });
        }


        


        [HttpPost]
        public async Task<IActionResult> CreateLoanRequest([FromBody] LoanRequest loanRequest, CancellationToken cancellationToken)
        {
            if (loanRequest == null)
            {
                return BadRequest("Loan request data is null.");
            }

            // Get Company ID and User ID from user claims
            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
            {
                return Json(new
                {
                    success = false,
                    message = "Company ID or User ID is missing."
                });
            }

            // Validate dates and convert to UTC
            if (loanRequest.StartDate.HasValue)
            {
                loanRequest.StartDate = DateTime.SpecifyKind(loanRequest.StartDate.Value, DateTimeKind.Utc);
            }
            if (loanRequest.EndDate.HasValue)
            {
                loanRequest.EndDate = DateTime.SpecifyKind(loanRequest.EndDate.Value, DateTimeKind.Utc);
            }

            // Set the CompanyId and CreatedByUserId in the loanRequest model
            loanRequest.CompanyId = companyId;
            loanRequest.CreatedByUserId = userId;

            // Audit logging setup 
            var jsonOptions = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            // নতুন values capture 
            var newDetached = JsonSerializer.Deserialize<LoanRequest>(
                JsonSerializer.Serialize(loanRequest, jsonOptions), jsonOptions
            );

            var result = await _unitOfWork.loanManagementRepository.CreateLoanRequestAsync(
                loanRequest,
                companyId,
                cancellationToken);

            if (!result)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to create loan request."
                });
            }

            await _unitOfWork.SaveAsync(cancellationToken);

            // Audit log insert 
            await InsertIntoAuditLog(
                tableName: "LoanRequest",
                action: "Create",
                oldValues: null,
                newValues: newDetached,
                changedColumns: $"EmpId: {loanRequest.EmpId ?? "N/A"} | LoanSetupId: {loanRequest.LoanSetupId ?? "N/A"} | PrincipleAmount: {loanRequest.PrincipleAmount ?? 0}"
            );

            // Send email to approvers if approval is required
            try
            {
                await SendLoanRequestEmails(loanRequest, companyId, cancellationToken);
            }
            catch (Exception ex)
            {
                // Log email error but don't fail the request
                _logger.LogError(ex, "Failed to send loan request emails for loan ID: {LoanId}", loanRequest.Id);
                Console.WriteLine($"❌ Failed to send loan request emails: {ex.Message}");
            }

            return Ok(new { success = true, message = "Loan request created successfully." });
        }

        private async Task SendLoanRequestEmails(LoanRequest loanRequest, string companyId, CancellationToken cancellationToken)
        {
            // Check if approval levels exist
            var hasApprovalLevels = await _unitOfWork.loanManagementRepository.HasLoanRequestApprovalTypeAsync(companyId, cancellationToken);

            if (!hasApprovalLevels)
            {
                Console.WriteLine("No approval levels configured, skipping email sending.");
                return;
            }

            // Get employee details
            var employeeDetails = await _unitOfWork.employeeRepository
                .GetEmployeeDataAsync(loanRequest.EmpId, cancellationToken);

            if (employeeDetails == null)
            {
                Console.WriteLine($"Employee not found for ID: {loanRequest.EmpId}");
                return;
            }

            // Get loan setup details
            var loanSetup = await _unitOfWork.loanManagementRepository
                .GetLoanSetupByIdAsync(loanRequest.LoanSetupId, companyId, cancellationToken);

            if (loanSetup == null)
            {
                Console.WriteLine($"Loan setup not found for ID: {loanRequest.LoanSetupId}");
                return;
            }

            // Get department and designation
            var department = employeeDetails.DepartmentId != null
                ? await _unitOfWork.departmentRepository.GetByIdAsync(employeeDetails.DepartmentId, cancellationToken)
                : null;
            var designation = employeeDetails.DesignationId != null
                ? await _unitOfWork.designationRepository.GetByIdAsync(employeeDetails.DesignationId, cancellationToken)
                : null;

            // Get currency symbol
            string currencySymbol = "$"; // Default to USD
            try
            {
                var company = await _unitOfWork.companyRepository.GetByIdAsync(companyId, cancellationToken);
                if (company != null && !string.IsNullOrEmpty(company.CountryId))
                {
                    var country = await _unitOfWork.countryRepository.GetByIdAsync(company.CountryId, cancellationToken);
                    if (country != null && !string.IsNullOrEmpty(country.CurrencySymbol))
                    {
                        currencySymbol = country.CurrencySymbol;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"Failed to retrieve currency symbol for company ID {companyId}. Using default '$'.");
            }

      
            string totalLoanFormatted = loanRequest.TotalLoan.HasValue
              ? $"{loanRequest.TotalLoan.Value:N2}"  // Removed currencySymbol
              : "N/A";

            // Get first-level approvers
            var approvalRecords = await _unitOfWork.approvalDataReposiotry
                .GetApprovalsByTableValueIdAsync(loanRequest.Id, cancellationToken);

            if (approvalRecords == null || !approvalRecords.Any())
            {
                Console.WriteLine($"No approval records found for loan request ID: {loanRequest.Id}");
                return;
            }

            var minLevel = approvalRecords.Min(a => a.LevelOrder);
            var firstLevelApprovers = approvalRecords.Where(a => a.LevelOrder == minLevel).ToList();

            foreach (var approval in firstLevelApprovers)
            {
                var approverDetails = await _unitOfWork.employeeRepository
                    .GetEmployeeDataAsync(approval.ApprovaerID, cancellationToken);

                if (approverDetails != null && !string.IsNullOrEmpty(approverDetails.PrimaryEmail))
                {
                    string subject = "Loan Approval Request";
                    string link = Url.Action("ApprovingList", "Administration", new
                    {
                        type = "Loan Request",
                        associateType = "Employee",
                        associateId = loanRequest.EmpId,
                        associateName = $"{employeeDetails.FirstName} {employeeDetails.LastName}"
                    }, Request.Scheme);

                    string htmlMessage = $@"
<p>Hello,</p>
<p>A new loan request requires your approval.</p>
<p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
<p><strong>Department:</strong> {department?.DeptName ?? "N/A"}</p>
<p><strong>Designation:</strong> {designation?.DesigName ?? "N/A"}</p>
<p><strong>ID:</strong> {employeeDetails?.EmployeeCode ?? "N/A"}</p>
<p><strong>Loan Type:</strong> {loanSetup.LoanType ?? "N/A"}</p>
<p><strong>Total Loan:</strong> {totalLoanFormatted}</p>
<p><strong>Start Date:</strong> {(loanRequest.StartDate.HasValue ? loanRequest.StartDate.Value.ToString("dd MMM yyyy") : "N/A")}</p>
<p><strong>End Date:</strong> {(loanRequest.EndDate.HasValue ? loanRequest.EndDate.Value.ToString("dd MMM yyyy") : "N/A")}</p>
<p><strong>Installments:</strong> {loanRequest.Installment}</p>
<p>Please choose one of the options for Approve or Reject.</p>
<p>You can view the request form <a href='{link}'>here</a>.</p>
<p>Thank you,<br/>Halda Team</p>";

                    try
                    {
                        await _emailService.SendEmailAsync(approverDetails.PrimaryEmail, subject, htmlMessage);
                        Console.WriteLine($"✅ Loan request email sent successfully to approver: {approverDetails.PrimaryEmail}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Failed to send email to approver {approverDetails.PrimaryEmail}: {ex.Message}");
                        _logger.LogWarning($"Failed to send email to approver {approverDetails.PrimaryEmail}: {ex.Message}");
                    }
                }
                else
                {
                    Console.WriteLine($"Approver details not found or email missing for approver ID: {approval.ApprovaerID}");
                }
            }
        }


        [HttpGet]
        [Route("LoanManagement/GetLoanHaltRequests")]
        public async Task<IActionResult> GetLoanHaltRequests(
    string? loanInstallmentId,
    string searchquery = "",
    string filterData = null,
    CancellationToken cancellationToken = default)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                Console.WriteLine($"GetLoanHaltRequests called - SearchQuery: '{searchquery}', FilterData: '{filterData}'");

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
                        // Debug logs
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
                        Console.WriteLine("Filter deserialization error: " + ex.Message);
                        // Continue without filters
                    }
                }

                var loanHaltRequests = await _unitOfWork.loanManagementRepository
                    .GetLoanHaltRequestsAsync(companyId, loanInstallmentId, searchquery, filters, cancellationToken);

                return Json(new { success = true, data = loanHaltRequests });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetLoanHaltRequests: {ex.Message}");
                return Json(new { success = false, message = $"Error fetching loan halt requests: {ex.Message}" });
            }
        }



        [HttpGet]
        [Route("LoanManagement/GetEmployeesWithLoans")]
        public async Task<IActionResult> GetEmployeesWithLoans(CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var employees = await _unitOfWork.loanManagementRepository.GetEmployeesWithLoansAsync(companyId, cancellationToken);

                return Json(new { success = true, data = employees });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error fetching employees with loans: {ex.Message}" });
            }
        }

        [HttpGet]
        [Route("LoanManagement/GetLoanTypesForEmployee")]
        public async Task<IActionResult> GetLoanTypesForEmployee(string employeeId, CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var loanTypes = await _unitOfWork.loanManagementRepository
                    .GetLoanTypesForEmployeeAsync(employeeId, companyId, cancellationToken);

                // Assuming all loan types for the employee have the same joining date
                var joiningDate = loanTypes.FirstOrDefault()?.JoiningDate;

                return Json(new { success = true, data = loanTypes, joiningDate });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error fetching loan types: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("LoanManagement/SaveLoanReturn")]
        public async Task<IActionResult> SaveLoanReturn([FromBody] LoanReturnDto loanReturnDto, CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                if (loanReturnDto == null)
                {
                    return Json(new { success = false, message = "Invalid loan return data." });
                }

                var loanMainId = await _unitOfWork.loanManagementRepository
                    .GetLoanMainIdByLoanRequestId(loanReturnDto.LoanRequestId, companyId, cancellationToken);

                if (string.IsNullOrEmpty(loanMainId))
                {
                    return Json(new { success = false, message = "Could not find corresponding loan main record." });
                }

                // Convert ReturnDate to UTC midnight
                var returnDateUtc = DateTime.SpecifyKind(loanReturnDto.ReturnDate.Date, DateTimeKind.Utc);

                var loanReturn = new LoanReturn
                {
                    EmpId = loanReturnDto.EmployeeId,
                    LoanMainId = loanMainId,
                    ReturnDate = returnDateUtc, // Store as UTC midnight (e.g., 2025-06-03 00:00:00Z)
                    ReturnAmount = loanReturnDto.ReturnAmount,
                    CompanyId = companyId
                };

                await _unitOfWork.loanManagementRepository.AddLoanReturnAsync(loanReturn, companyId, cancellationToken);
                await _unitOfWork.SaveAsync(cancellationToken);

                return Json(new { success = true, message = "Loan return saved successfully." });
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                Console.WriteLine($"Error saving loan return: {ex}");
                return Json(new { success = false, message = $"Error saving loan return: {ex.Message}" });
            }
        }




        [HttpGet]
        [Route("LoanManagement/GetLoanReturnData")]
        public async Task<IActionResult> GetLoanReturnData(
    int page = 1,
    int size = 10,
    string searchquery = "",
    string filterData = null,
    CancellationToken cancellationToken = default)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }
                Console.WriteLine($"GetLoanReturnData called - SearchQuery: '{searchquery}', FilterData: '{filterData}'");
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
                        // Debug logs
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
                        Console.WriteLine("Filter deserialization error: " + ex.Message);
                        // Continue without filters
                    }
                }
                var loanReturns = await _unitOfWork.loanManagementRepository.GetLoanReturnDataAsync(companyId, cancellationToken, searchquery, filters);
                return Json(new { success = true, data = loanReturns });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetLoanReturnData: {ex.Message}");
                return Json(new { success = false, message = $"Error fetching loan return data: {ex.Message}" });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetOpenedLoansFromMain(
    int page = 1,
    int size = 10,
    string searchquery = "",
    string filterData = null,
    CancellationToken cancellationToken = default)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                Console.WriteLine($"GetOpenedLoansFromMain called - SearchQuery: '{searchquery}', FilterData: '{filterData}'");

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

                        // Debug logs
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
                        Console.WriteLine("Filter deserialization error: " + ex.Message);
                        // Continue without filters
                    }
                }

                var openedLoans = await _unitOfWork.loanManagementRepository
                    .GetOpenedLoansFromMainAsync(companyId, cancellationToken, searchquery, filters);

                return Json(new
                {
                    success = true,
                    data = openedLoans
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetOpenedLoansFromMain: {ex.Message}");
                return Json(new { success = false, message = "An error occurred while fetching opened loans." });
            }
        }


        [HttpPost]
        public async Task<IActionResult> ApprovedLoanRequest([FromBody] ApproveLoanRequest request, CancellationToken token)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.LoanRequestId))
                {
                    return BadRequest(new { success = false, message = "Invalid loan request data" });
                }

                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest(new { success = false, message = "Company ID or User ID missing" });
                }

                // Get the loan request details first
                var loanRequest = await _unitOfWork.loanManagementRepository
                    .GetLoanRequestByIdAndCompanyIdAsync(request.LoanRequestId, companyId, token);
                if (loanRequest == null)
                {
                    return NotFound(new { success = false, message = "Loan request not found" });
                }

                // Update remarks if provided
                if (!string.IsNullOrEmpty(request.Remarks))
                {
                    loanRequest.Remarks = request.Remarks;
                }

                // Check if approval levels exist for Loan Request
                var hasApprovalLevels = await _unitOfWork.loanManagementRepository
                    .HasLoanRequestApprovalTypeAsync(companyId, token);

                Console.WriteLine($"Approval levels exist: {hasApprovalLevels}");

                // If no approval levels exist, approve directly
                if (!hasApprovalLevels)
                {
                    Console.WriteLine("No approval levels found - approving directly");

                    var (success, message, requiresFurtherApproval) =
                        await _unitOfWork.loanManagementRepository.ApproveLoanRequestAndCreateLoanMainAsync(
                            request.LoanRequestId, companyId, userId, token);

                    if (!success)
                    {
                        return BadRequest(new { success = false, message });
                    }

                    await _unitOfWork.SaveAsync(token);

                    return Ok(new
                    {
                        success = true,
                        message = "Loan request approved successfully without additional approvals needed."
                    });
                }

                // If approval levels exist, proceed with approval workflow
                Console.WriteLine("Approval levels found - proceeding with approval workflow");

                // Get employee details
                var employeeDetails = await _unitOfWork.employeeRepository
                    .GetEmployeeDataAsync(loanRequest.EmpId, token);
                if (employeeDetails == null)
                {
                    return NotFound(new { success = false, message = "Employee not found" });
                }

                // Fetch approval levels from SubApprovalLevel for the specific employee
                var approvalLevels = await _unitOfWork.subapprovalLevelRepository
                    .GetSubApprovalLevelsByTypeAndEmployeeId("Loan Request", loanRequest.EmpId, companyId, token);

                // If no sub-approval levels, fall back to general approval levels
                if (approvalLevels == null || !approvalLevels.Any())
                {
                    var generalApprovalLevels = await _unitOfWork.approvalLevelRepository
                        .GetApprovalLevelsByTypeAndCompanyId("Loan Request", companyId, token);

                    // Create a list to hold the converted approval levels
                    var convertedApprovalLevels = new List<SubApprovalLevelDto>();

                    if (generalApprovalLevels != null && generalApprovalLevels.Any())
                    {
                        // Convert general approval levels to SubApprovalLevelDto format
                        foreach (var al in generalApprovalLevels)
                        {
                            convertedApprovalLevels.Add(new SubApprovalLevelDto
                            {
                                ApprovalType = al.ApprovalType,
                                ApproverId = al.ApproverId,
                                LevelOrder = al.LevelOrder,
                                EmployeeId = loanRequest.EmpId, // Set the employee ID
                                CompanyId = companyId
                            });
                        }
                        approvalLevels = convertedApprovalLevels;
                    }
                }

                bool hasApprovalLevelsForEmployee = approvalLevels != null && approvalLevels.Any();

                Console.WriteLine($"Approval levels for employee: {hasApprovalLevelsForEmployee}");

                // Create approval data similar to SaveEmployeeLeaveable pattern
                Dictionary<string, List<ApprovalData>> approvalsByApprover = new Dictionary<string, List<ApprovalData>>();
                List<ApprovalData> currentLoanApprovals = new List<ApprovalData>();

                if (hasApprovalLevelsForEmployee)
                {
                    foreach (var level in approvalLevels.Where(l => l.ApprovalType == "Loan Request"))
                    {
                        var approval = new ApprovalData
                        {
                            Id = Guid.NewGuid().ToString(),
                            ApprovalType = level.ApprovalType,
                            ApprovaerID = level.ApproverId,
                            Status = Core.Enums.Status.Pending,
                            LevelOrder = level.LevelOrder,
                            tblvalueid = request.LoanRequestId,
                            CompanyId = companyId,
                            CreatedByUserId = userId
                        };

                        currentLoanApprovals.Add(approval);

                        if (!approvalsByApprover.ContainsKey(level.ApproverId))
                        {
                            approvalsByApprover[level.ApproverId] = new List<ApprovalData>();
                        }
                        approvalsByApprover[level.ApproverId].Add(approval);
                    }

                    if (currentLoanApprovals.Any())
                    {
                        await _unitOfWork.approvalDataReposiotry.AddRangeAsync(currentLoanApprovals);
                    }
                }

                // Set loan status based on whether approval data was created
                bool hasApprovalData = currentLoanApprovals.Any();
                Core.Enums.Status newStatus = hasApprovalData ? Core.Enums.Status.InApproval : Core.Enums.Status.Request;

                Console.WriteLine($"Has approval data: {hasApprovalData}, New status: {newStatus}");

                // Update loan request status
                var updateSuccess = await _unitOfWork.loanManagementRepository
                    .UpdateLoanRequestStatusAsync(request.LoanRequestId, newStatus, token);

                if (!updateSuccess)
                {
                    return BadRequest(new { success = false, message = "Failed to update loan request status" });
                }

                // If no approvals needed (even though approval levels exist, but none for this employee), approve directly
                if (!hasApprovalData)
                {
                    Console.WriteLine("No approval data created - approving directly");

                    var (success, message, requiresFurtherApproval) =
                        await _unitOfWork.loanManagementRepository.ApproveLoanRequestAndCreateLoanMainAsync(
                            request.LoanRequestId, companyId, userId, token);

                    if (!success)
                    {
                        return BadRequest(new { success = false, message });
                    }

                    await _unitOfWork.SaveAsync(token);

                    return Ok(new
                    {
                        success = true,
                        message = "Loan request approved successfully without additional approvals needed."
                    });
                }

                // Send emails to first-level approver(s) only if approval data exists
                try
                {
                    if (hasApprovalData)
                    {
                        var department = employeeDetails.DepartmentId != null
                            ? await _unitOfWork.departmentRepository.GetByIdAsync(employeeDetails.DepartmentId, token)
                            : null;
                        var designation = employeeDetails.DesignationId != null
                            ? await _unitOfWork.designationRepository.GetByIdAsync(employeeDetails.DesignationId, token)
                            : null;

                        // Get currency symbol based on company and country
                        string currencySymbol = "$"; // Default to USD
                        try
                        {
                            var company = await _unitOfWork.companyRepository.GetByIdAsync(companyId, token);
                            if (company != null && !string.IsNullOrEmpty(company.CountryId))
                            {
                                var country = await _unitOfWork.countryRepository.GetByIdAsync(company.CountryId, token);
                                if (country != null && !string.IsNullOrEmpty(country.CurrencySymbol))
                                {
                                    currencySymbol = country.CurrencySymbol;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, $"Failed to retrieve currency symbol for company ID {companyId}. Using default '$'.");
                            Console.WriteLine($"❌ Failed to retrieve currency symbol for company ID {companyId}: {ex.Message}");
                        }

                        // Get first-level approvers
                        var minLevel = currentLoanApprovals.Min(a => a.LevelOrder);
                        var firstLevelApprovers = currentLoanApprovals.Where(a => a.LevelOrder == minLevel).ToList();

                        foreach (var approval in firstLevelApprovers)
                        {
                            var approverDetails = await _unitOfWork.employeeRepository
                                .GetEmployeeDataAsync(approval.ApprovaerID, token);

                            if (approverDetails != null)
                            {
                                string subject = "Loan Approval Request";
                                string link = Url.Action("ApprovingList", "Administration", new
                                {
                                    type = "Loan Request",
                                    associateType = "Employee",
                                    associateId = loanRequest.EmpId,
                                    associateName = $"{employeeDetails.FirstName} {employeeDetails.LastName}"
                                }, Request.Scheme);

                                string totalLoanFormatted = loanRequest.TotalLoan.HasValue
                                    ? $"{loanRequest.TotalLoan.Value:N2}"
                                    : "N/A";

                                string htmlMessage = $@"
<p>Hello,</p>
<p>A new loan request requires your approval.</p>
<p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
<p><strong>Department:</strong> {department?.DeptName ?? "N/A"}</p>
<p><strong>Designation:</strong> {designation?.DesigName ?? "N/A"}</p>
<p><strong>ID:</strong> {employeeDetails?.EmployeeCode ?? "N/A"}</p>
<p><strong>Loan Type:</strong> {loanRequest.LoanSetup?.LoanType ?? "N/A"}</p>
<p><strong>Total Loan:</strong> {totalLoanFormatted}</p>
<p><strong>Start Date:</strong> {(loanRequest.StartDate.HasValue ? loanRequest.StartDate.Value.ToString("dd MMM yyyy") : "N/A")}</p>
<p><strong>End Date:</strong> {(loanRequest.EndDate.HasValue ? loanRequest.EndDate.Value.ToString("dd MMM yyyy") : "N/A")}</p>
<p>Please choose one of the options for Approve or Reject.</p>
<p>You can view the request form <a href='{link}'>here</a>.</p>
<p>Thank you,<br/>Halda Team</p>";

                                try
                                {
                                    await _emailService.SendEmailAsync(approverDetails.PrimaryEmail, subject, htmlMessage);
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
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error sending loan approval emails");
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    success = true,
                    requiresFurtherApproval = true,
                    message = "Loan request submitted for approval successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error processing loan request for ID: {request.LoanRequestId}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "An internal server error occurred. Please try again later."
                });
            }
        }

 

        [HttpGet]
        public async Task<IActionResult> CheckApprovalType(CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Company ID missing"
                    });
                }

                var hasApprovalType = await _unitOfWork.loanManagementRepository
                    .HasLoanRequestApprovalTypeAsync(companyId, cancellationToken);

                return Ok(new
                {
                    success = true,
                    hasApprovalType = hasApprovalType
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }


        //[HttpPost]
        //public async Task<IActionResult> DeleteLoan([FromBody] DeleteLoanRequest request)
        //{
        //    try
        //    {
        //        var loanId = request.LoanId;
        //        var companyId = User.GetCompanyId();
        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return Json(new { success = false, message = "Company ID is required." });
        //        }

        //        var result = await _unitOfWork.loanManagementRepository.DeleteLoanMainsAsync(loanId, companyId);

        //        if (!result)
        //        {
        //            return Json(new { success = false, message = "Loan not found or could not be deleted." });
        //        }

        //        return Json(new { success = true });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, $"Error in DeleteLoan method for LoanId: {request.LoanId}");
        //        return Json(new { success = false, message = "An error occurred while deleting the loan." });
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> DeleteLoan([FromBody] DeleteLoanRequest request, CancellationToken token)
        {
            try
            {
                var loanId = request.LoanId;
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is required." });
                }

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;

                // existing loan 
                var existingLoan = await _unitOfWork.loanManagementRepository.GetByIdAsync(loanId, token);
                if (existingLoan != null)
                {
                    // old values capture (deep copy)
                    oldDetached = JsonSerializer.Deserialize<LoanSetup>(
                        JsonSerializer.Serialize(existingLoan, jsonOptions), jsonOptions
                    );
                }

               
                var result = await _unitOfWork.loanManagementRepository.DeleteLoanMainsAsync(loanId, companyId);

                if (!result)
                {
                    return Json(new { success = false, message = "Loan not found or could not be deleted." });
                }

                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "LoanSetup",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"LoanId: {loanId} | CompanyId: {companyId ?? "N/A"}"
                );

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in DeleteLoan method for LoanId: {request.LoanId}");
                return Json(new { success = false, message = "An error occurred while deleting the loan." });
            }
        }

        [HttpPost]
        [Route("LoanManagement/CloseLoan")]
        public async Task<IActionResult> CloseLoan([FromBody] CloseLoanRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var result = await _unitOfWork.loanManagementRepository.CloseLoanAsync(
                    request.LoanReturnId,
                    companyId,
                    cancellationToken
                );

                if (result.success)
                {
                    return Json(new { success = true, message = result.message });
                }
                else
                {
                    return Json(new { success = false, message = result.message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error closing loan: {ex.Message}" });
            }
        }


        [HttpPost]
        [Route("SoftDeleteLoanReturn")]
        public async Task<IActionResult> SoftDeleteLoanReturn([FromBody] SoftDeleteLoanReturnRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { success = false, message = "Company ID is missing." });
                }

                bool result = await _unitOfWork.loanManagementRepository.SoftDeleteLoanReturnAsync(
                    request.LoanReturnId,
                    companyId,
                    cancellationToken
                );

                if (result)
                {
                    return Ok(new { success = true, message = "Loan return soft deleted successfully." });
                }
                else
                {
                    return BadRequest(new { success = false, message = "Failed to soft delete loan return." });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error soft deleting loan return: {ex.Message}" });
            }
        }

        [HttpGet]
        [Route("LoanManagement/GetLoanSummary")]
        public async Task<IActionResult> GetLoanSummary(CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var loanSummary = await _unitOfWork.loanManagementRepository.GetAdminLoanSummaryAsync(companyId, cancellationToken);

                return Json(new { success = true, data = loanSummary });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error fetching loan summary: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllClosedLoans(
    int page = 1,
    int size = 10,
    string searchquery = "",
    string filterData = null,
    CancellationToken cancellationToken = default)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                Console.WriteLine($"GetAllClosedLoans called - SearchQuery: '{searchquery}', FilterData: '{filterData}'");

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
                        // Debug logs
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
                        Console.WriteLine("Filter deserialization error: " + ex.Message);
                        // Continue without filters
                    }
                }

                var loanHistory = await _unitOfWork.loanManagementRepository
                    .GetAllClosedLoansAsync(companyId, cancellationToken, searchquery, filters);

                return Json(new
                {
                    success = true,
                    data = loanHistory
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllClosedLoans: {ex.Message}");
                return Json(new { success = false, message = "An error occurred while fetching loan history." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SoftDeleteLoanRequest(string id, CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId(); // Get the company ID of the authenticated user
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID is missing." });
            }

            if (string.IsNullOrEmpty(id))
            {
                return Json(new { success = false, message = "Loan request ID is missing." });
            }

            var loanRequest = await _unitOfWork.loanManagementRepository.GetLoanRequestByIdAndCompanyIdAsync(id, companyId, cancellationToken);
            if (loanRequest == null)
            {
                return Json(new { success = false, message = "Loan request not found or does not belong to your company." });
            }

            loanRequest.IsDelete = true; // Soft delete the record
            _unitOfWork.loanManagementRepository.UpdateLoanRequest(loanRequest);
            await _unitOfWork.SaveAsync(cancellationToken);

            return Json(new { success = true, message = "Loan request deleted successfully." });
        }


        [HttpGet]
        public async Task<IActionResult> DownloadLoanFiles(string loanId)
        {
            try
            {
                var files = await _unitOfWork.loanManagementRepository.GetLoanFiles(loanId);
                if (files == null || !files.Any())
                {
                    return NotFound("No files found for this loan.");
                }

                var memoryStream = new MemoryStream();
                using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var file in files)
                    {
                        try
                        {
                            using (var fileStream = _fileService.PrepareFileDownload(file.FilePath))
                            {
                                var zipEntry = archive.CreateEntry(file.FileName);
                                using (var entryStream = zipEntry.Open())
                                {
                                    await fileStream.CopyToAsync(entryStream);
                                }
                            }
                        }
                        catch (FileNotFoundException)
                        {
                            // Log the missing file but continue with other files
                            _logger.LogWarning($"File not found: {file.FilePath}");
                            continue;
                        }
                    }
                }

                memoryStream.Position = 0;
                return File(memoryStream.ToArray(), "application/zip", $"loan_documents_{loanId}.zip");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading loan files");
                return StatusCode(500, "An error occurred while downloading the files.");
            }
        }


        [HttpGet]
        public async Task<IActionResult> DownloadLoanRequestFiles(string loanRequestId)
        {
            try
            {
                var loanRequest = await _unitOfWork.loanManagementRepository.GetLoanRequestFilesAsync(loanRequestId);

                if (loanRequest == null || string.IsNullOrEmpty(loanRequest.DocPath))
                {
                    return NotFound("No files found for this loan request.");
                }

                // Split by semicolon instead of comma
                var filePaths = loanRequest.DocPath.Split(';')
                    .Select(p => p.Trim())
                    .Where(p => !string.IsNullOrEmpty(p))
                    .ToList();

                if (!filePaths.Any())
                {
                    return NotFound("No files found for this loan request.");
                }

                // Create a memory stream for the zip file
                using var memoryStream = new MemoryStream();
                using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var filePath in filePaths)
                    {
                        try
                        {
                            // Get the full path of the file
                            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filePath);

                            if (System.IO.File.Exists(fullPath))
                            {
                                // Extract the original file name (remove GUID prefix if present)
                                var fileName = Path.GetFileName(filePath);
                                var originalFileName = fileName.Contains("_")
                                    ? fileName.Split('_').Last()
                                    : fileName;

                                // Create zip entry with the original filename
                                var entry = archive.CreateEntry(originalFileName);

                                // Copy file content to zip entry
                                using var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
                                using var entryStream = entry.Open();
                                await fileStream.CopyToAsync(entryStream);
                            }
                            else
                            {
                                _logger.LogWarning($"File not found: {fullPath}");
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, $"Error processing file: {filePath}");
                            continue;
                        }
                    }
                }

                memoryStream.Position = 0;
                var zipContent = memoryStream.ToArray();

                // Check if the zip file is empty
                if (zipContent.Length == 0)
                {
                    return NotFound("No files could be added to the zip archive.");
                }

                return File(zipContent, "application/zip", "loan_request_documents.zip");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating zip file");
                return StatusCode(500, "An error occurred while downloading the files.");
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetLoanDetailsById(string loanMainId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(loanMainId))
            {
                return Json(new { success = false, message = "Loan Main ID is missing." });
            }

            var companyId = User.GetCompanyId(); // Get the authenticated user's company ID
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID is missing." });
            }

            try
            {
                var loanDetails = await _unitOfWork.loanManagementRepository.GetLoanDetailsByIdAsync(loanMainId, companyId, cancellationToken);

                if (loanDetails == null)
                {
                    return Json(new { success = false, message = "Loan details not found." });
                }

                return Ok(new { success = true, data = loanDetails });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }



        [HttpGet]
        public async Task<IActionResult> DownloadLoanSetupFiles(string loanSetupId)
        {
            try
            {
                var loanSetup = await _unitOfWork.loanManagementRepository.GetLoanSetupFilesAsync(loanSetupId);

                if (loanSetup == null || loanSetup.Documents == null || !loanSetup.Documents.Any())
                {
                    _logger.LogWarning($"No files found for loan setup ID: {loanSetupId}");
                    return NotFound("No files found for this loan setup.");
                }

                var wwwrootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

                var memoryStream = new MemoryStream();
                using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
                {
                    foreach (var document in loanSetup.Documents)
                    {
                        try
                        {
                            // Construct full path
                            var fullPath = Path.Combine(wwwrootPath, document.Path);
                            _logger.LogInformation($"Checking file at: {fullPath}");

                            if (System.IO.File.Exists(fullPath))
                            {
                                _logger.LogInformation($"Adding file to zip: {document.FileName}");
                                var entry = archive.CreateEntry(document.FileName, CompressionLevel.Optimal);

                                using (var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                                using (var entryStream = entry.Open())
                                {
                                    await fileStream.CopyToAsync(entryStream);
                                }
                            }
                            else
                            {
                                _logger.LogWarning($"File not found: {fullPath}");
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, $"Error processing file: {document.Path}");
                            continue;
                        }
                    }
                }

                memoryStream.Position = 0;

                if (memoryStream.Length == 0)
                {
                    return NotFound("No files could be found for download.");
                }

                return File(memoryStream, "application/zip", $"loan_setup_documents_{loanSetupId}.zip");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating zip file");
                return StatusCode(500, "An error occurred while downloading the files.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> DownloadLoanHaltFiles(string loanHaltId)
        {
            try
            {
                var loanHalt = await _unitOfWork.loanManagementRepository.GetLoanHaltFilesAsync(loanHaltId);
                if (loanHalt == null)
                {
                    _logger.LogWarning($"Loan halt not found for ID: {loanHaltId}");
                    return NotFound("Loan halt record not found.");
                }

                string docPaths = loanHalt.DocPath;
                if (string.IsNullOrEmpty(docPaths))
                {
                    _logger.LogWarning($"No document paths found for loan halt ID: {loanHaltId}");
                    return NotFound("No files found for this loan halt.");
                }

                // Split the comma-separated list of paths (each path contains filePath|originalFileName)
                string[] pathsArray = docPaths.Split(',', StringSplitOptions.RemoveEmptyEntries);
                if (pathsArray.Length == 0)
                {
                    _logger.LogWarning($"No valid document paths found for loan halt ID: {loanHaltId}");
                    return NotFound("No valid file paths found.");
                }

                // Use application root path
                var rootPath = Directory.GetCurrentDirectory();
                var memoryStream = new MemoryStream();

                using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
                {
                    foreach (var path in pathsArray)
                    {
                        try
                        {
                            var trimmedPath = path.Trim();
                            // Extract file path and original filename (split by '|')
                            var pathParts = trimmedPath.Split('|');
                            var filePath = pathParts[0].Trim();
                            var originalFileName = pathParts.Length > 1 ? pathParts[1].Trim() : Path.GetFileName(filePath);

                            // Construct full path using application root
                            var fullPath = Path.Combine(rootPath, filePath);

                            _logger.LogInformation($"Checking file at: {fullPath}");

                            if (System.IO.File.Exists(fullPath))
                            {
                                _logger.LogInformation($"Adding file to zip: {originalFileName}");

                                // Use the original filename for the ZIP entry
                                var entry = archive.CreateEntry(originalFileName, CompressionLevel.Optimal);

                                using (var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                                using (var entryStream = entry.Open())
                                {
                                    await fileStream.CopyToAsync(entryStream);
                                }
                            }
                            else
                            {
                                _logger.LogWarning($"File not found: {fullPath}");
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, $"Error processing file path: {path}");
                            continue;
                        }
                    }
                }

                memoryStream.Position = 0;

                if (memoryStream.Length == 0)
                {
                    _logger.LogWarning($"Zip file for loan halt ID: {loanHaltId} is empty - no files were found at the specified paths");
                    return NotFound("No files could be found at the stored paths. Please check file locations.");
                }

                return File(memoryStream, "application/zip", "loan_halt_documents.zip");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error creating zip file for loan halt ID: {loanHaltId}");
                return StatusCode(500, "An error occurred while downloading the files.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateLoanInstallmentStatus(
    [FromBody] UpdateInstallmentStatusRequestDto request,
    CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.LoanInstallmentId))
            {
                return BadRequest(new { success = false, message = "Loan Installment ID is required." });
            }

            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID is missing." });
            }

            try
            {
                var (success, message) = await _unitOfWork.loanManagementRepository
                    .UpdateLoanInstallmentStatusAsync(
                        request.LoanInstallmentId,
                        request.IsPaid,
                        request.PaidOn,
                        request.Amount,
                        request.BeginningBalance,
                        request.EndingBalance,
                        companyId,
                        cancellationToken);

                if (!success)
                {
                    if (message.Contains("Warning:"))
                    {
                        return Ok(new
                        {
                            success = false,
                            message = message,
                            isWarning = true
                        });
                    }

                    return NotFound(new { success = false, message = message });
                }

                return Ok(new { success = true, message = message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }



        [HttpGet]
        public async Task<IActionResult> GetLoanHaltsWithDetails(CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID is missing." });
            }

            var loanHalts = await _unitOfWork.loanManagementRepository.GetLoanHaltsWithDetailsAsync(companyId, cancellationToken);
            return Json(new { success = true, data = loanHalts });
        }


        [HttpPost]
        [Route("LoanManagement/UpdateLoanHaltStatus")]
        public async Task<IActionResult> UpdateLoanHaltStatus([FromBody] UpdateLoanHaltStatusRequest request, CancellationToken cancellationToken)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.LoanHaltId))
                {
                    return Json(new { success = false, message = "Invalid loan halt request data" });
                }

                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return Json(new { success = false, message = "Company ID or User ID missing" });
                }

                // Get the loan halt details first
                var loanHalt = await _unitOfWork.loanManagementRepository
                    .GetLoanHaltByIdAsync(request.LoanHaltId, companyId, cancellationToken);
                if (loanHalt == null)
                {
                    return Json(new { success = false, message = "Loan halt request not found" });
                }

                // Update remarks if provided
                if (!string.IsNullOrEmpty(request.Remarks))
                {
                    loanHalt.Remarks = request.Remarks;
                }

                // Check if approval levels exist for loan halt
                var hasApprovalLevels = await _unitOfWork.loanManagementRepository.HasLoanHaltApprovalTypeAsync(companyId, cancellationToken);

                // If approval levels exist and status is Approved, handle approval workflow
                if (hasApprovalLevels && request.NewStatus == (int)Status.Approved)
                {
                    // This should trigger the approval workflow instead of direct approval
                    var result = await _unitOfWork.loanManagementRepository.InitiateLoanHaltApprovalAsync(
                        request.LoanHaltId, companyId, userId, cancellationToken);

                    if (!result.success)
                    {
                        return Json(new { success = false, message = result.message });
                    }

                    // Create approval data for the approval workflow
                    var approvalResult = await _unitOfWork.loanManagementRepository.SaveApprovalDataForLoanHaltAsync(
                        request.LoanHaltId, companyId, userId, cancellationToken);

                    if (!approvalResult)
                    {
                        Console.WriteLine("Failed to create approval data for loan halt request");
                    }

                    await _unitOfWork.SaveAsync(cancellationToken);

                    // Send email to first-level approvers
                    await SendLoanHaltApprovalEmails(loanHalt, companyId, cancellationToken);

                    return Json(new
                    {
                        success = true,
                        requiresFurtherApproval = true,
                        message = "Loan halt request submitted for approval successfully."
                    });
                }

                // If no approval levels or status is not Approved, proceed with direct status update
                // Get employee details
                var employeeDetails = await _unitOfWork.employeeRepository
                    .GetEmployeeDataAsync(loanHalt.EmpId, cancellationToken);
                if (employeeDetails == null)
                {
                    return Json(new { success = false, message = "Employee not found" });
                }

                // Get currency symbol based on company and country
                string currencySymbol = "$"; // Default to USD
                try
                {
                    var company = await _unitOfWork.companyRepository.GetByIdAsync(companyId, cancellationToken);
                    if (company != null && !string.IsNullOrEmpty(company.CountryId))
                    {
                        var country = await _unitOfWork.countryRepository.GetByIdAsync(company.CountryId, cancellationToken);
                        if (country != null && !string.IsNullOrEmpty(country.CurrencySymbol))
                        {
                            currencySymbol = country.CurrencySymbol;
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"Failed to retrieve currency symbol for company ID {companyId}. Using default '$'.");
                    Console.WriteLine($"❌ Failed to retrieve currency symbol for company ID {companyId}: {ex.Message}");
                }

                // Fetch LoanMain explicitly if not loaded
                if (loanHalt.LoanMain == null && !string.IsNullOrEmpty(loanHalt.LoanMainId))
                {
                    loanHalt.LoanMain = await _unitOfWork.loanManagementRepository
                        .GetLoanMainByIdAsync(loanHalt.LoanMainId, companyId, cancellationToken);
                }

                // Format Loan Amount with dynamic currency symbol - handle nulls safely
                string totalLoanFormatted = "N/A";
                if (loanHalt.LoanMain?.TotalLoan.HasValue == true)
                {
                    totalLoanFormatted = $"{currencySymbol}{loanHalt.LoanMain.TotalLoan.Value:N2}";
                }

                // Fetch LoanInstallment explicitly if not loaded
                if (loanHalt.LoanInstallment == null && !string.IsNullOrEmpty(loanHalt.LoanInstallmentId))
                {
                    loanHalt.LoanInstallment = await _unitOfWork.loanManagementRepository
                        .GetLoanInstallmentByIdAsync(loanHalt.LoanInstallmentId, cancellationToken);
                }

                // Format Loan Halt Month - handle nulls safely
                string loanHaltMonth = "N/A";
                if (loanHalt.LoanInstallment?.LoanProcessDate != null)
                {
                    loanHaltMonth = loanHalt.LoanInstallment.LoanProcessDate.ToString("MMMM yyyy");
                }

                // Set loan halt status based on the request
                loanHalt.Status = (Status)request.NewStatus;
                _unitOfWork.loanManagementRepository.UpdateLoanHalt(loanHalt);

                // If approved and no approvals needed, process the loan halt
                if (request.NewStatus == (int)Status.Approved && !hasApprovalLevels)
                {
                    var allInstallments = await _unitOfWork.loanManagementRepository
                        .GetLoanInstallmentsByLoanMainIdAsync(loanHalt.LoanMainId, companyId, cancellationToken);

                    var haltedInstallment = await _unitOfWork.loanManagementRepository
                        .GetLoanInstallmentByIdAsync(loanHalt.LoanInstallmentId, cancellationToken);

                    if (haltedInstallment == null)
                    {
                        return Json(new { success = false, message = "Halted installment not found" });
                    }

                    double instAmountPerMonth = haltedInstallment.InstAmountPerMonth > 0
                        ? haltedInstallment.InstAmountPerMonth
                        : haltedInstallment.InstallmentAmount;

                    if (instAmountPerMonth <= 0)
                    {
                        return Json(new { success = false, message = "Invalid installment amount" });
                    }

                    var lastInstallment = allInstallments
                        .Where(i => !i.IsDelete)
                        .OrderByDescending(i => i.LoanProcessDate)
                        .FirstOrDefault();

                    if (lastInstallment == null)
                    {
                        return Json(new { success = false, message = "No active installments found" });
                    }

                    var loanMain = await _unitOfWork.loanManagementRepository
                        .GetLoanMainByIdAsync(loanHalt.LoanMainId, companyId, cancellationToken);

                    if (loanMain == null)
                    {
                        return Json(new { success = false, message = "Loan main record not found" });
                    }

                    // Calculate the next LoanProcessDate
                    DateTime baseDate = lastInstallment.LoanProcessDate.AddMonths(1);
                    int year = baseDate.Year;
                    int month = baseDate.Month;

                    var salarySetup = await _unitOfWork.loanManagementRepository
                        .GetSalarySetupAsync(companyId, cancellationToken);

                    int day = salarySetup?.IsLastDayProcess == true
                        ? DateTime.DaysInMonth(year, month)
                        : (salarySetup?.ProcessDate > 0 && salarySetup.ProcessDate <= 31
                            ? Math.Min(salarySetup.ProcessDate, DateTime.DaysInMonth(year, month))
                            : DateTime.DaysInMonth(year, month));

                    DateTime newLoanProcessDate = new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc);

                    // Determine installment period and number
                    TimeSpan duration = lastInstallment.InstallmentEndDate - lastInstallment.InstallmentStartDate;
                    bool isSamePeriod = newLoanProcessDate >= lastInstallment.InstallmentStartDate &&
                                        newLoanProcessDate <= lastInstallment.InstallmentEndDate;

                    int newInstallmentNumber = isSamePeriod ? lastInstallment.InstallmentNumber : lastInstallment.InstallmentNumber + 1;

                    // Calculate new start date - add 1 day to the last installment's end date
                    DateTime newStartDate = isSamePeriod ?
                        lastInstallment.InstallmentStartDate :
                        lastInstallment.InstallmentEndDate.AddDays(1);

                    DateTime newEndDate = newStartDate.Add(duration).AddDays(-1);

                    // Calculate final installment amount
                    double totalLoan = loanMain.TotalLoan ?? 0;
                    int totalInstallments = loanMain.InsNumber ?? 1;
                    double calculatedAmount = totalLoan / totalInstallments;

                    // Create the new installment - copy financial columns from halted installment, keep others as they were
                    var newInstallment = new LoanInstallment
                    {
                        Id = Guid.NewGuid().ToString(),
                        EmpId = loanHalt.EmpId,
                        LoanMainId = loanHalt.LoanMainId,
                        InstallmentNumber = newInstallmentNumber,
                        InstallmentStartDate = newStartDate,
                        InstallmentEndDate = newEndDate,
                        LoanProcessDate = newLoanProcessDate,
                        InstallmentAmount = calculatedAmount,
                        InstAmountPerMonth = instAmountPerMonth,
                        IsPaid = false,
                        DocPath = null,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        DateAdded = DateTime.UtcNow,
                        // COPY ONLY THE FINANCIAL COLUMNS FROM HALTED INSTALLMENT
                        BeginningBalance = haltedInstallment.BeginningBalance,
                        EndingBalance = haltedInstallment.EndingBalance,
                        Principle = haltedInstallment.Principle,
                        Interest = haltedInstallment.Interest,
                        InsPayMethod = haltedInstallment.InsPayMethod,
                        IsPenaltyApplied = false
                    };

                    await _unitOfWork.loanManagementRepository.AddLoanInstallmentAsync(newInstallment, cancellationToken);

                    // Soft-delete the halted installment
                    haltedInstallment.IsDelete = true;
                    _unitOfWork.loanManagementRepository.UpdateLoanInstallment(haltedInstallment);

                    // Send email to employee for approval - handle nulls safely
                    var employeeDept = employeeDetails.DepartmentId != null
                        ? await _unitOfWork.departmentRepository.GetByIdAsync(employeeDetails.DepartmentId, cancellationToken)
                        : null;
                    var employeeDesig = employeeDetails.DesignationId != null
                        ? await _unitOfWork.designationRepository.GetByIdAsync(employeeDetails.DesignationId, cancellationToken)
                        : null;

                    string subject = "Loan Halt Request Approved";

                    // Build the email message safely without string interpolation issues
                    var emailBuilder = new StringBuilder();
                    emailBuilder.AppendLine("<p>Hello,</p>");
                    emailBuilder.AppendLine("<p>Congratulations! Your loan halt request has been approved.</p>");
                    emailBuilder.AppendLine($"<p><strong>Employee Name:</strong> {employeeDetails?.FirstName ?? "N/A"} {employeeDetails?.LastName ?? "N/A"}</p>");
                    emailBuilder.AppendLine($"<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>");
                    emailBuilder.AppendLine($"<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>");
                    emailBuilder.AppendLine($"<p><strong>ID:</strong> {employeeDetails?.EmployeeCode ?? "N/A"}</p>");
                    emailBuilder.AppendLine($"<p><strong>Loan Amount:</strong> {totalLoanFormatted}</p>");
                    emailBuilder.AppendLine($"<p><strong>Loan Halt Month:</strong> {loanHaltMonth}</p>");
                    emailBuilder.AppendLine("<p>Thank you,<br/>Halda Team</p>");

                    string htmlMessage = emailBuilder.ToString();

                    try
                    {
                        if (!string.IsNullOrEmpty(employeeDetails.PrimaryEmail))
                        {
                            await _emailService.SendEmailAsync(employeeDetails.PrimaryEmail, subject, htmlMessage);
                            Console.WriteLine($"✅ Email sent successfully to {employeeDetails.PrimaryEmail}.");
                        }
                        else
                        {
                            Console.WriteLine($"❌ Employee email is null or empty for employee ID: {employeeDetails.Id}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Failed to send email to {employeeDetails.PrimaryEmail}: {ex.Message}");
                        _logger.LogWarning($"Failed to send email to {employeeDetails.PrimaryEmail}: {ex.Message}");
                    }

                    await _unitOfWork.SaveAsync(cancellationToken);

                    return Json(new
                    {
                        success = true,
                        message = "Loan halt request approved successfully without additional approvals needed."
                    });
                }

                // If rejected, send rejection email
                if (request.NewStatus == (int)Status.Rejected)
                {
                    var employeeDept = employeeDetails.DepartmentId != null
                        ? await _unitOfWork.departmentRepository.GetByIdAsync(employeeDetails.DepartmentId, cancellationToken)
                        : null;
                    var employeeDesig = employeeDetails.DesignationId != null
                        ? await _unitOfWork.designationRepository.GetByIdAsync(employeeDetails.DesignationId, cancellationToken)
                        : null;

                    string subject = "Loan Halt Request Rejected";

                    // Build the rejection email message safely
                    var emailBuilder = new StringBuilder();
                    emailBuilder.AppendLine("<p>Hello,</p>");
                    emailBuilder.AppendLine("<p>Sorry! Your loan halt request has been rejected.</p>");
                    emailBuilder.AppendLine($"<p><strong>Employee Name:</strong> {employeeDetails?.FirstName ?? "N/A"} {employeeDetails?.LastName ?? "N/A"}</p>");
                    emailBuilder.AppendLine($"<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>");
                    emailBuilder.AppendLine($"<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>");
                    emailBuilder.AppendLine($"<p><strong>ID:</strong> {employeeDetails?.EmployeeCode ?? "N/A"}</p>");
                    emailBuilder.AppendLine($"<p><strong>Loan Amount:</strong> {totalLoanFormatted}</p>");
                    emailBuilder.AppendLine($"<p><strong>Loan Halt Month:</strong> {loanHaltMonth}</p>");
                    emailBuilder.AppendLine("<p>Thank you,<br/>Halda Team</p>");

                    string htmlMessage = emailBuilder.ToString();

                    try
                    {
                        if (!string.IsNullOrEmpty(employeeDetails.PrimaryEmail))
                        {
                            await _emailService.SendEmailAsync(employeeDetails.PrimaryEmail, subject, htmlMessage);
                            Console.WriteLine($"✅ Rejection email sent successfully to {employeeDetails.PrimaryEmail}.");
                        }
                        else
                        {
                            Console.WriteLine($"❌ Employee email is null or empty for employee ID: {employeeDetails.Id}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Failed to send rejection email to {employeeDetails.PrimaryEmail}: {ex.Message}");
                        _logger.LogWarning($"Failed to send rejection email to {employeeDetails.PrimaryEmail}: {ex.Message}");
                    }
                }

                await _unitOfWork.SaveAsync(cancellationToken);

                return Json(new
                {
                    success = true,
                    requiresFurtherApproval = false,
                    message = request.NewStatus == (int)Status.Approved
                        ? "Loan halt request approved successfully."
                        : "Loan halt request rejected successfully."
                });
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"Operation canceled in UpdateLoanHaltStatus, LoanHaltId: {request.LoanHaltId}");
                return Json(new { success = false, message = "Operation was canceled. Please try again." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating loan halt status for ID: {request.LoanHaltId}");
                Console.WriteLine($"Error in UpdateLoanHaltStatus: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return Json(new { success = false, message = $"Error updating loan halt status: {ex.Message}" });
            }
        }
        private async Task SendLoanHaltApprovalEmails(LoanHalt loanHalt, string companyId, CancellationToken cancellationToken)
        {
            try
            {
                // Get employee details
                var employeeDetails = await _unitOfWork.employeeRepository
                    .GetEmployeeDataAsync(loanHalt.EmpId, cancellationToken);
                if (employeeDetails == null)
                {
                    Console.WriteLine($"Employee not found for ID: {loanHalt.EmpId}");
                    return;
                }

                // Get department and designation
                var department = employeeDetails.DepartmentId != null
                    ? await _unitOfWork.departmentRepository.GetByIdAsync(employeeDetails.DepartmentId, cancellationToken)
                    : null;
                var designation = employeeDetails.DesignationId != null
                    ? await _unitOfWork.designationRepository.GetByIdAsync(employeeDetails.DesignationId, cancellationToken)
                    : null;

                // Get currency symbol
                string currencySymbol = "$"; // Default to USD
                try
                {
                    var company = await _unitOfWork.companyRepository.GetByIdAsync(companyId, cancellationToken);
                    if (company != null && !string.IsNullOrEmpty(company.CountryId))
                    {
                        var country = await _unitOfWork.countryRepository.GetByIdAsync(company.CountryId, cancellationToken);
                        if (country != null && !string.IsNullOrEmpty(country.CurrencySymbol))
                        {
                            currencySymbol = country.CurrencySymbol;
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"Failed to retrieve currency symbol for company ID {companyId}. Using default '$'.");
                }

                // Format Loan Amount with dynamic currency symbol
                string totalLoanFormatted = loanHalt.LoanMain?.TotalLoan.HasValue == true
                    ? $"{loanHalt.LoanMain.TotalLoan.Value:N2}"
                    : "N/A";

                // Format Loan Halt Month
                string loanHaltMonth = loanHalt.LoanInstallment?.LoanProcessDate != null
                    ? loanHalt.LoanInstallment.LoanProcessDate.ToString("MMMM yyyy")
                    : "N/A";

                // Get first-level approvers
                var approvalRecords = await _unitOfWork.approvalDataReposiotry
                    .GetApprovalsByTableValueIdAsync(loanHalt.Id, cancellationToken);

                if (approvalRecords == null || !approvalRecords.Any())
                {
                    Console.WriteLine($"No approval records found for loan halt ID: {loanHalt.Id}");
                    return;
                }

                var minLevel = approvalRecords.Min(a => a.LevelOrder);
                var firstLevelApprovers = approvalRecords.Where(a => a.LevelOrder == minLevel).ToList();

                foreach (var approval in firstLevelApprovers)
                {
                    var approverDetails = await _unitOfWork.employeeRepository
                        .GetEmployeeDataAsync(approval.ApprovaerID, cancellationToken);

                    if (approverDetails != null && !string.IsNullOrEmpty(approverDetails.PrimaryEmail))
                    {
                        string subject = "Loan Halt Approval Request";
                        string link = Url.Action("ApprovingList", "Administration", new
                        {
                            type = "Loan Halt Request",
                            associateType = "Employee",
                            associateId = loanHalt.EmpId,
                            associateName = $"{employeeDetails.FirstName} {employeeDetails.LastName}"
                        }, Request.Scheme);

                        string htmlMessage = $@"
<p>Hello,</p>
<p>A new loan halt request requires your approval.</p>
<p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
<p><strong>Department:</strong> {department?.DeptName ?? "N/A"}</p>
<p><strong>Designation:</strong> {designation?.DesigName ?? "N/A"}</p>
<p><strong>ID:</strong> {employeeDetails?.EmployeeCode ?? "N/A"}</p>
<p><strong>Loan Amount:</strong> {totalLoanFormatted}</p>
<p><strong>Loan Halt Month:</strong> {loanHaltMonth}</p>
<p>Please choose one of the options for Approve or Reject.</p>
<p>You can view the request form <a href='{link}'>here</a>.</p>
<p>Thank you,<br/>Halda Team</p>";

                        try
                        {
                            await _emailService.SendEmailAsync(approverDetails.PrimaryEmail, subject, htmlMessage);
                            Console.WriteLine($"✅ Loan halt approval email sent successfully to approver: {approverDetails.PrimaryEmail}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"❌ Failed to send email to approver {approverDetails.PrimaryEmail}: {ex.Message}");
                            _logger.LogWarning($"Failed to send email to approver {approverDetails.PrimaryEmail}: {ex.Message}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Approver details not found or email missing for approver ID: {approval.ApprovaerID}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error sending loan halt approval emails: {ex.Message}");
                _logger.LogError(ex, "Error sending loan halt approval emails");
            }
        }


        [HttpPost]
        [Route("LoanManagement/UpdateLoanInterestRate")]
        public async Task<IActionResult> UpdateLoanInterestRate([FromBody] LoanInterestUpdateDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                if (dto == null || string.IsNullOrEmpty(dto.LoanSetupId) || !dto.NewInterestRate.HasValue || !dto.EffectiveDate.HasValue)
                {
                    return Json(new { success = false, message = "Invalid input data." });
                }

                // Use repository method to get LoanSetup
                var loanSetup = await _unitOfWork.loanManagementRepository
                    .GetLoanSetupByIdAsync(dto.LoanSetupId, companyId, cancellationToken);

                if (loanSetup == null)
                {
                    return Json(new { success = false, message = "Loan setup not found." });
                }

                if (loanSetup.LoanTypes != LoanTypes.Variable)
                {
                    return Json(new { success = false, message = "Interest rate can only be updated for variable loans." });
                }

                // Validate the new interest value based on calculation type
                bool isRateBased = loanSetup.InterestCalculationType == InterestInputType.Rate;

                if (isRateBased && dto.NewInterestRate.Value > 100)
                {
                    return Json(new { success = false, message = "Interest rate cannot exceed 100%." });
                }

                if (!isRateBased && dto.NewInterestRate.Value < 0)
                {
                    return Json(new { success = false, message = "Interest amount cannot be negative." });
                }

                var interestUpdate = new LoanInterestUpdate
                {
                    LoanSetupId = dto.LoanSetupId,
                    NewInterestRate = dto.NewInterestRate.Value,
                    EffectiveDate = DateTime.SpecifyKind(dto.EffectiveDate.Value, DateTimeKind.Utc)
                };

                var success = await _unitOfWork.loanManagementRepository.UpdateLoanInterestRateAsync(interestUpdate, companyId, cancellationToken);

                if (success)
                {
                    string message = isRateBased
                        ? $"Interest rate updated successfully to {dto.NewInterestRate.Value}%."
                        : $"Interest amount updated successfully to {dto.NewInterestRate.Value:N2}.";

                    return Json(new { success = true, message = message });
                }

                return Json(new { success = false, message = "Failed to update interest rate." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating interest rate");
                return Json(new { success = false, message = "An error occurred while updating the interest rate." });
            }
        }


        //[HttpPost]
        //[Route("LoanManagement/UpdateLoanInterestRate")]
        //public async Task<IActionResult> UpdateLoanInterestRate([FromBody] LoanInterestUpdateDto dto, CancellationToken cancellationToken)
        //{
        //    try
        //    {
        //        var companyId = User.GetCompanyId();
        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return Json(new { success = false, message = "Company ID is missing." });
        //        }

        //        if (dto == null || string.IsNullOrEmpty(dto.LoanSetupId) || !dto.NewInterestRate.HasValue || !dto.EffectiveDate.HasValue)
        //        {
        //            return Json(new { success = false, message = "Invalid input data." });
        //        }

        //        // Use repository method to get LoanSetup
        //        var loanSetup = await _unitOfWork.loanManagementRepository
        //            .GetLoanSetupByIdAsync(dto.LoanSetupId, companyId, cancellationToken);

        //        if (loanSetup == null)
        //        {
        //            return Json(new { success = false, message = "Loan setup not found." });
        //        }

        //        if (loanSetup.LoanTypes != LoanTypes.Variable)
        //        {
        //            return Json(new { success = false, message = "Interest rate can only be updated for variable loans." });
        //        }

        //        var interestUpdate = new LoanInterestUpdate
        //        {
        //            LoanSetupId = dto.LoanSetupId,
        //            NewInterestRate = dto.NewInterestRate.Value,
        //            EffectiveDate = DateTime.SpecifyKind(dto.EffectiveDate.Value, DateTimeKind.Utc)
        //        };

        //        var success = await _unitOfWork.loanManagementRepository.UpdateLoanInterestRateAsync(interestUpdate, companyId, cancellationToken);

        //        if (success)
        //        {
        //            return Json(new { success = true, message = "Interest rate updated successfully." });
        //        }

        //        return Json(new { success = false, message = "Failed to update interest rate." });
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error updating interest rate: {ex.Message}");
        //        return Json(new { success = false, message = "An error occurred while updating the interest rate." });
        //    }
        //}

        [HttpGet]
        public async Task<IActionResult> GetSpecialRateLoans(CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var specialRateLoans = await _unitOfWork.loanManagementRepository.GetSpecialRateLoansAsync(companyId, cancellationToken);
                if (specialRateLoans == null || !specialRateLoans.Any())
                {
                    return Json(new { success = false, message = "No special rate loans found for this company." });
                }

                return Json(new { success = true, data = specialRateLoans });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error fetching special rate loans: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeesByLoanSetupId(string loanSetupId, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrEmpty(loanSetupId))
                {
                    return Json(new { success = false, message = "Loan Setup ID is missing." });
                }

                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var employees = await _unitOfWork.loanManagementRepository.GetEmployeesByLoanSetupIdAsync(loanSetupId, companyId, cancellationToken);
                if (employees == null || !employees.Any())
                {
                    return Json(new { success = false, message = "No employees found for this loan type." });
                }

                return Json(new { success = true, data = employees });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error fetching employees: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateLoanRequestTotalLoan([FromBody] UpdateLoanRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrEmpty(request.LoanSetupId))
                {
                    return Json(new { success = false, message = "Loan Setup ID is missing." });
                }

                if (request.EmployeeIds == null || !request.EmployeeIds.Any())
                {
                    return Json(new { success = false, message = "At least one employee must be selected." });
                }

                if (request.TotalLoan <= 0)
                {
                    return Json(new { success = false, message = "Total loan amount must be greater than zero." });
                }

                if (request.TotalInterest < 0)
                {
                    return Json(new { success = false, message = "Total interest cannot be negative." });
                }

                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var updatedCount = await _unitOfWork.loanManagementRepository.UpdateLoanRequestTotalLoanAsync(
                    request.LoanSetupId,
                    request.EmployeeIds,
                    request.TotalLoan,
                    request.TotalInterest, 
                    companyId,
                    cancellationToken
                );

                if (updatedCount > 0)
                {
                    return Json(new { success = true, message = $"{updatedCount} loan request(s) updated successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "No matching loan requests found to update." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error updating loan requests: {ex.Message}" });
            }
        }

        public class UpdateLoanRequestDto
        {
            public string LoanSetupId { get; set; }
            public List<string> EmployeeIds { get; set; }
            public double TotalLoan { get; set; } // Changed to double to match LoanRequest
            public double TotalInterest { get; set; }
        }

        [HttpGet]
        public async Task<IActionResult> GetSalaryComponents(CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId(); // <-- Get from logged-in user

            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new
                {
                    success = false,
                    message = "Company ID is missing."
                });
            }

            var components = await _unitOfWork.loanManagementRepository
                .GetActiveSalaryComponentsAsync(companyId, cancellationToken);

            return Ok(new
            {
                success = true,
                data = components.Select(c => new
                {
                    id = c.ColumnName,
                    text = c.SalaryComponentName
                })
            });
        }

        [HttpPost]
        public async Task<IActionResult> CalculateFormulaLoanAmount([FromBody] FormulaCalculationRequest request, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrEmpty(request.EmployeeId) || string.IsNullOrEmpty(request.Formula))
                {
                    return Json(new { success = false, message = "Employee ID and formula are required." });
                }

                var companyId = User.GetCompanyId();
                var calculatedAmount = await _unitOfWork.loanManagementRepository.CalculateFormulaAmountAsync(
                    companyId, request.EmployeeId, request.Formula, cancellationToken);

                return Json(new { success = true, calculatedAmount });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating formula loan amount");
                return Json(new { success = false, message = "An error occurred while calculating the loan amount." });
            }
        }

        public class FormulaCalculationRequest
        {
            public string EmployeeId { get; set; }
            public string Formula { get; set; }
        }



        [HttpGet]
        public async Task<IActionResult> GetAllLoansForDetails(CancellationToken cancellationToken, string searchTerm = "", string filters = null, int size = 0)
        {
            Console.WriteLine($"Received searchTerm: '{searchTerm}', filters: '{filters}', size: {size}");
    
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
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var loans = await _unitOfWork.loanManagementRepository
                    .GetAllLoansWithDetailsAsync(companyId, cancellationToken, searchTerm, filterDictionary);
        
                return Json(new { success = true, data = loans });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching loan details: {Message}", ex.Message);
                return StatusCode(500, new { success = false, message = "An error occurred while fetching loan details." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetLatestInterestRateData(string loanSetupId, CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var latestUpdate = await _unitOfWork.loanManagementRepository
                    .GetLatestInterestRateUpdateAsync(loanSetupId, companyId, cancellationToken);

                // Get current loan setup for the base interest rate
                var loanSetup = await _unitOfWork.loanManagementRepository
                    .GetLoanSetupByIdAsync(loanSetupId, companyId, cancellationToken);

                if (loanSetup == null)
                {
                    return Json(new { success = false, message = "Loan setup not found." });
                }

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        // Always include current interest rate from loan setup
                        currentInterestRate = loanSetup.InterestRate,
                        latestUpdate = latestUpdate != null ? new
                        {
                            newInterestRate = latestUpdate.NewInterestRate,
                            effectiveDate = latestUpdate.EffectiveDate.ToString("yyyy-MM-dd"),
                            dateAdded = latestUpdate.DateAdded?.ToString("yyyy-MM-dd HH:mm:ss") ?? string.Empty
                        } : null
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching latest interest rate data");
                return StatusCode(500, new { success = false, message = "An error occurred while fetching interest rate data." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> BulkApproveLoanRequests([FromBody] BulkLoanActionRequest request, CancellationToken token)
        {
            try
            {
                if (request == null || request.LoanRequestIds == null || !request.LoanRequestIds.Any())
                {
                    return BadRequest(new { success = false, message = "No loan requests selected" });
                }

                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest(new { success = false, message = "Company ID or User ID missing" });
                }

                var results = new List<(string loanId, bool success, string message)>();
                int successCount = 0;
                int failedCount = 0;

                foreach (var loanRequestId in request.LoanRequestIds)
                {
                    try
                    {
                        // Get the loan request
                        var loanRequest = await _unitOfWork.loanManagementRepository
                            .GetLoanRequestByIdAndCompanyIdAsync(loanRequestId, companyId, token);

                        if (loanRequest == null)
                        {
                            results.Add((loanRequestId, false, $"Loan request {loanRequestId} not found"));
                            failedCount++;
                            continue;
                        }

                        // Update remarks if provided
                        if (!string.IsNullOrEmpty(request.Remarks))
                        {
                            loanRequest.Remarks = string.IsNullOrEmpty(loanRequest.Remarks)
                                ? request.Remarks
                                : $"{loanRequest.Remarks}; {request.Remarks}";
                        }

                        // Check if already approved or rejected
                        if (loanRequest.Status == Core.Enums.Status.Approved)
                        {
                            results.Add((loanRequestId, false, $"Loan for {loanRequest.Emp?.FirstName} {loanRequest.Emp?.LastName} is already approved"));
                            failedCount++;
                            continue;
                        }

                        if (loanRequest.Status == Core.Enums.Status.Rejected)
                        {
                            results.Add((loanRequestId, false, $"Loan for {loanRequest.Emp?.FirstName} {loanRequest.Emp?.LastName} is already rejected"));
                            failedCount++;
                            continue;
                        }

                        // Check if already in approval workflow (optional safety check)
                        if (loanRequest.Status == Core.Enums.Status.InApproval)
                        {
                            results.Add((loanRequestId, false, $"Loan for {loanRequest.Emp?.FirstName} {loanRequest.Emp?.LastName} is already in approval workflow"));
                            failedCount++;
                            continue;
                        }

                        // Get employee details for messaging
                        var employeeDetails = await _unitOfWork.employeeRepository
                            .GetEmployeeDataAsync(loanRequest.EmpId, token);

                        if (employeeDetails == null)
                        {
                            results.Add((loanRequestId, false, $"Employee details not found for loan {loanRequestId}"));
                            failedCount++;
                            continue;
                        }

                        // DIRECT APPROVAL - Since tabulator only shows pending requests without approval workflow
                        var (success, message, _) = await _unitOfWork.loanManagementRepository
                            .ApproveLoanRequestAndCreateLoanMainAsync(loanRequestId, companyId, userId, token);

                        if (success)
                        {
                            results.Add((loanRequestId, true, $"Approved loan for {employeeDetails?.FirstName} {employeeDetails?.LastName}"));
                            successCount++;
                        }
                        else
                        {
                            results.Add((loanRequestId, false, $"Failed to approve loan for {employeeDetails?.FirstName} {employeeDetails?.LastName}: {message}"));
                            failedCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error approving loan request {loanRequestId}");
                        results.Add((loanRequestId, false, $"Error processing loan {loanRequestId}: {ex.Message}"));
                        failedCount++;
                    }
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    success = true,
                    successCount = successCount,
                    failedCount = failedCount,
                    messages = results.Select(r => r.message).ToList()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in bulk loan approval");
                return StatusCode(500, new { success = false, message = "An error occurred during bulk approval" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> BulkRejectLoanRequests([FromBody] BulkLoanActionRequest request, CancellationToken token)
        {
            try
            {
                if (request == null || request.LoanRequestIds == null || !request.LoanRequestIds.Any())
                {
                    return BadRequest(new { success = false, message = "No loan requests selected" });
                }

                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest(new { success = false, message = "Company ID or User ID missing" });
                }

                var results = new List<(string loanId, bool success, string message)>();
                int successCount = 0;
                int failedCount = 0;

                foreach (var loanRequestId in request.LoanRequestIds)
                {
                    try
                    {
                        // Get the loan request
                        var loanRequest = await _unitOfWork.loanManagementRepository
                            .GetLoanRequestByIdAndCompanyIdAsync(loanRequestId, companyId, token);

                        if (loanRequest == null)
                        {
                            results.Add((loanRequestId, false, $"Loan request {loanRequestId} not found"));
                            failedCount++;
                            continue;
                        }

                        // Check if already rejected or approved
                        if (loanRequest.Status == Core.Enums.Status.Rejected)
                        {
                            results.Add((loanRequestId, false, $"Loan for {loanRequest.Emp?.FirstName} {loanRequest.Emp?.LastName} is already rejected"));
                            failedCount++;
                            continue;
                        }

                        if (loanRequest.Status == Core.Enums.Status.Approved)
                        {
                            results.Add((loanRequestId, false, $"Cannot reject approved loan for {loanRequest.Emp?.FirstName} {loanRequest.Emp?.LastName}"));
                            failedCount++;
                            continue;
                        }

                        // Update status to Rejected
                        loanRequest.Status = Core.Enums.Status.Rejected;

                        // Update remarks if provided
                        if (!string.IsNullOrEmpty(request.Remarks))
                        {
                            loanRequest.Remarks = string.IsNullOrEmpty(loanRequest.Remarks)
                                ? request.Remarks
                                : $"{loanRequest.Remarks}; {request.Remarks}";
                        }

                        var employeeDetails = await _unitOfWork.employeeRepository
                            .GetEmployeeDataAsync(loanRequest.EmpId, token);

                        results.Add((loanRequestId, true, $"Rejected loan for {employeeDetails?.FirstName} {employeeDetails?.LastName}"));
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error rejecting loan request {loanRequestId}");
                        results.Add((loanRequestId, false, $"Error processing loan {loanRequestId}: {ex.Message}"));
                        failedCount++;
                    }
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    success = true,
                    successCount = successCount,
                    failedCount = failedCount,
                    messages = results.Select(r => r.message).ToList()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in bulk loan rejection");
                return StatusCode(500, new { success = false, message = "An error occurred during bulk rejection" });
            }
        }

        // Helper method to send approval emails
        private async Task SendApprovalEmailsForLoan(
            LoanRequest loanRequest,
            List<ApprovalData> approvals,
            EmpListResponseDTO employeeDetails,
            string companyId,
            CancellationToken token)
        {
            try
            {
                var department = employeeDetails.DepartmentId != null
                    ? await _unitOfWork.departmentRepository.GetByIdAsync(employeeDetails.DepartmentId, token)
                    : null;
                var designation = employeeDetails.DesignationId != null
                    ? await _unitOfWork.designationRepository.GetByIdAsync(employeeDetails.DesignationId, token)
                    : null;

                string currencySymbol = "$";
                try
                {
                    var company = await _unitOfWork.companyRepository.GetByIdAsync(companyId, token);
                    if (company != null && !string.IsNullOrEmpty(company.CountryId))
                    {
                        var country = await _unitOfWork.countryRepository.GetByIdAsync(company.CountryId, token);
                        if (country != null && !string.IsNullOrEmpty(country.CurrencySymbol))
                        {
                            currencySymbol = country.CurrencySymbol;
                        }
                    }
                }
                catch { }

                var minLevel = approvals.Min(a => a.LevelOrder);
                var firstLevelApprovers = approvals.Where(a => a.LevelOrder == minLevel).ToList();

                foreach (var approval in firstLevelApprovers)
                {
                    var approverDetails = await _unitOfWork.employeeRepository
                        .GetEmployeeDataAsync(approval.ApprovaerID, token);

                    if (approverDetails != null)
                    {
                        string subject = "Loan Approval Request";
                        string link = Url.Action("ApprovingList", "Administration", new
                        {
                            type = "Loan Request",
                            associateType = "Employee",
                            associateId = loanRequest.EmpId,
                            associateName = $"{employeeDetails.FirstName} {employeeDetails.LastName}"
                        }, Request.Scheme);

                        string totalLoanFormatted = loanRequest.TotalLoan.HasValue
                            ? $"{currencySymbol}{loanRequest.TotalLoan.Value:N2}"
                            : "N/A";

                        string htmlMessage = $@"
<p>Hello,</p>
<p>A new loan request requires your approval.</p>
<p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
<p><strong>Department:</strong> {department?.DeptName ?? "N/A"}</p>
<p><strong>Designation:</strong> {designation?.DesigName ?? "N/A"}</p>
<p><strong>ID:</strong> {employeeDetails?.EmployeeCode ?? "N/A"}</p>
<p><strong>Loan Type:</strong> {loanRequest.LoanSetup?.LoanType ?? "N/A"}</p>
<p><strong>Total Loan:</strong> {totalLoanFormatted}</p>
<p><strong>Start Date:</strong> {(loanRequest.StartDate.HasValue ? loanRequest.StartDate.Value.ToString("dd MMM yyyy") : "N/A")}</p>
<p><strong>End Date:</strong> {(loanRequest.EndDate.HasValue ? loanRequest.EndDate.Value.ToString("dd MMM yyyy") : "N/A")}</p>
<p>Please choose one of the options for Approve or Reject.</p>
<p>You can view the request form <a href='{link}'>here</a>.</p>
<p>Thank you,<br/>Halda Team</p>";

                        try
                        {
                            await _emailService.SendEmailAsync(approverDetails.PrimaryEmail, subject, htmlMessage);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning($"Failed to send email to approver {approverDetails.PrimaryEmail}: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending loan approval emails");
            }
        }

        // Request model class (add this to your models)
        public class BulkLoanActionRequest
        {
            public List<string> LoanRequestIds { get; set; }
            public string Remarks { get; set; }
        }


        [HttpPost]
        public async Task<IActionResult> UpdateLoanRequestStatus([FromBody] UpdateLoanStatusRequest request, CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(request.LoanRequestId))
                {
                    return BadRequest(new { success = false, message = "Loan request ID is required" });
                }

                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest(new { success = false, message = "Company ID or User ID missing" });
                }

                // Get the loan request
                var loanRequest = await _unitOfWork.loanManagementRepository
                    .GetLoanRequestByIdAndCompanyIdAsync(request.LoanRequestId, companyId, token);

                if (loanRequest == null)
                {
                    return NotFound(new { success = false, message = "Loan request not found" });
                }

                // Map integer status to enum
                var newStatus = request.NewStatus switch
                {
                    5 => Core.Enums.Status.Pending,
                    4 => Core.Enums.Status.Approved,
                    3 => Core.Enums.Status.Rejected,
                    8 => Core.Enums.Status.Closed,
                    _ => throw new ArgumentException("Invalid status value")
                };

                // Update status
                loanRequest.Status = newStatus;

                // Update remarks if provided
                if (!string.IsNullOrEmpty(request.Remarks))
                {
                    loanRequest.Remarks = string.IsNullOrEmpty(loanRequest.Remarks)
                        ? request.Remarks
                        : $"{loanRequest.Remarks}; {request.Remarks}";
                }

                await _unitOfWork.SaveAsync(token);

                string message = newStatus switch
                {
                    Core.Enums.Status.Rejected => "Loan request rejected successfully",
                    Core.Enums.Status.Approved => "Loan request approved successfully",
                    Core.Enums.Status.Closed => "Loan request closed successfully",
                    _ => "Loan status updated successfully"
                };

                return Ok(new { success = true, message = message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating loan request status");
                return StatusCode(500, new { success = false, message = "An error occurred while updating the loan status" });
            }
        }

        // Add this request model class
        public class UpdateLoanStatusRequest
        {
            public string LoanRequestId { get; set; }
            public int NewStatus { get; set; }
            public string Remarks { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> PreviewLoanInstallments([FromBody] PreviewLoanRequest request, CancellationToken token)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.LoanRequestId))
                {
                    return BadRequest(new { success = false, message = "Invalid loan request data" });
                }

                var companyId = User.GetCompanyId();

                // Call repository method to generate preview
                var previewData = await _unitOfWork.loanManagementRepository
                    .GenerateLoanInstallmentPreviewAsync(request.LoanRequestId, companyId, token);

                if (previewData == null)
                {
                    return NotFound(new { success = false, message = "Unable to generate preview" });
                }

                return Ok(new { success = true, data = previewData });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error generating preview for loan request: {request.LoanRequestId}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while generating preview"
                });
            }
        }

        // Request Model
        public class PreviewLoanRequest
        {
            public string LoanRequestId { get; set; }
        }


        // Add these methods to your LoanManagementController

        [HttpPost]
        public async Task<IActionResult> BulkApproveLoanHaltRequests([FromBody] BulkLoanHaltActionRequest request, CancellationToken token)
        {
            try
            {
                if (request == null || request.LoanHaltIds == null || !request.LoanHaltIds.Any())
                {
                    return BadRequest(new { success = false, message = "No loan halt requests selected" });
                }

                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest(new { success = false, message = "Company ID or User ID missing" });
                }

                var results = new List<(string loanHaltId, bool success, string message)>();
                int successCount = 0;
                int failedCount = 0;

                foreach (var loanHaltId in request.LoanHaltIds)
                {
                    try
                    {
                        // Get the loan halt request
                        var loanHalt = await _unitOfWork.loanManagementRepository
                            .GetLoanHaltByIdAsync(loanHaltId, companyId, token);

                        if (loanHalt == null)
                        {
                            results.Add((loanHaltId, false, $"Loan halt request {loanHaltId} not found"));
                            failedCount++;
                            continue;
                        }

                        // Get employee details for messaging
                        var employeeDetails = await _unitOfWork.employeeRepository
                            .GetEmployeeDataAsync(loanHalt.EmpId, token);

                        if (employeeDetails == null)
                        {
                            results.Add((loanHaltId, false, $"Employee details not found for loan halt {loanHaltId}"));
                            failedCount++;
                            continue;
                        }

                        // Update remarks if provided
                        if (!string.IsNullOrEmpty(request.Remarks))
                        {
                            loanHalt.Remarks = string.IsNullOrEmpty(loanHalt.Remarks)
                                ? request.Remarks
                                : $"{loanHalt.Remarks}; {request.Remarks}";
                        }

                        // Check if already approved or rejected
                        if (loanHalt.Status == Core.Enums.Status.Approved)
                        {
                            results.Add((loanHaltId, false, $"Loan halt for {employeeDetails?.FirstName} {employeeDetails?.LastName} is already approved"));
                            failedCount++;
                            continue;
                        }

                        if (loanHalt.Status == Core.Enums.Status.Rejected)
                        {
                            results.Add((loanHaltId, false, $"Loan halt for {employeeDetails?.FirstName} {employeeDetails?.LastName} is already rejected"));
                            failedCount++;
                            continue;
                        }

                        // DIRECT APPROVAL - Since tabulator only shows pending requests without approval workflow
                        // Update status to Approved
                        loanHalt.Status = Core.Enums.Status.Approved;

                        // Process the loan halt (create new installment, etc.)
                        await ProcessApprovedLoanHalt(loanHalt, companyId, userId, token);

                        results.Add((loanHaltId, true, $"Approved loan halt for {employeeDetails?.FirstName} {employeeDetails?.LastName}"));
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error approving loan halt request {loanHaltId}");
                        results.Add((loanHaltId, false, $"Error processing loan halt {loanHaltId}: {ex.Message}"));
                        failedCount++;
                    }
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    success = true,
                    successCount = successCount,
                    failedCount = failedCount,
                    messages = results.Select(r => r.message).ToList()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in bulk loan halt approval");
                return StatusCode(500, new { success = false, message = "An error occurred during bulk approval" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> BulkRejectLoanHaltRequests([FromBody] BulkLoanHaltActionRequest request, CancellationToken token)
        {
            try
            {
                if (request == null || request.LoanHaltIds == null || !request.LoanHaltIds.Any())
                {
                    return BadRequest(new { success = false, message = "No loan halt requests selected" });
                }

                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest(new { success = false, message = "Company ID or User ID missing" });
                }

                var results = new List<(string loanHaltId, bool success, string message)>();
                int successCount = 0;
                int failedCount = 0;

                foreach (var loanHaltId in request.LoanHaltIds)
                {
                    try
                    {
                        // Get the loan halt request
                        var loanHalt = await _unitOfWork.loanManagementRepository
                            .GetLoanHaltByIdAsync(loanHaltId, companyId, token);

                        if (loanHalt == null)
                        {
                            results.Add((loanHaltId, false, $"Loan halt request {loanHaltId} not found"));
                            failedCount++;
                            continue;
                        }

                        var employeeDetails = await _unitOfWork.employeeRepository
                            .GetEmployeeDataAsync(loanHalt.EmpId, token);

                        // Check if already rejected or approved
                        if (loanHalt.Status == Core.Enums.Status.Rejected)
                        {
                            results.Add((loanHaltId, false, $"Loan halt for {employeeDetails?.FirstName} {employeeDetails?.LastName} is already rejected"));
                            failedCount++;
                            continue;
                        }

                        if (loanHalt.Status == Core.Enums.Status.Approved)
                        {
                            results.Add((loanHaltId, false, $"Cannot reject approved loan halt for {employeeDetails?.FirstName} {employeeDetails?.LastName}"));
                            failedCount++;
                            continue;
                        }

                        // Update status to Rejected
                        loanHalt.Status = Core.Enums.Status.Rejected;

                        // Update remarks if provided
                        if (!string.IsNullOrEmpty(request.Remarks))
                        {
                            loanHalt.Remarks = string.IsNullOrEmpty(loanHalt.Remarks)
                                ? request.Remarks
                                : $"{loanHalt.Remarks}; {request.Remarks}";
                        }

                        // Send rejection email
                        await SendLoanHaltRejectionEmail(loanHalt, employeeDetails, companyId, token);

                        results.Add((loanHaltId, true, $"Rejected loan halt for {employeeDetails?.FirstName} {employeeDetails?.LastName}"));
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error rejecting loan halt request {loanHaltId}");
                        results.Add((loanHaltId, false, $"Error processing loan halt {loanHaltId}: {ex.Message}"));
                        failedCount++;
                    }
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new
                {
                    success = true,
                    successCount = successCount,
                    failedCount = failedCount,
                    messages = results.Select(r => r.message).ToList()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in bulk loan halt rejection");
                return StatusCode(500, new { success = false, message = "An error occurred during bulk rejection" });
            }
        }

        // Helper method to process approved loan halt
        private async Task ProcessApprovedLoanHalt(LoanHalt loanHalt, string companyId, string userId, CancellationToken token)
        {
            // Fetch LoanMain if not loaded
            if (loanHalt.LoanMain == null && !string.IsNullOrEmpty(loanHalt.LoanMainId))
            {
                loanHalt.LoanMain = await _unitOfWork.loanManagementRepository
                    .GetLoanMainByIdAsync(loanHalt.LoanMainId, companyId, token);
            }

            // Fetch LoanInstallment if not loaded
            if (loanHalt.LoanInstallment == null && !string.IsNullOrEmpty(loanHalt.LoanInstallmentId))
            {
                loanHalt.LoanInstallment = await _unitOfWork.loanManagementRepository
                    .GetLoanInstallmentByIdAsync(loanHalt.LoanInstallmentId, token);
            }

            var allInstallments = await _unitOfWork.loanManagementRepository
                .GetLoanInstallmentsByLoanMainIdAsync(loanHalt.LoanMainId, companyId, token);

            var haltedInstallment = loanHalt.LoanInstallment;
            if (haltedInstallment == null)
            {
                throw new Exception("Halted installment not found");
            }

            double instAmountPerMonth = haltedInstallment.InstAmountPerMonth > 0
                ? haltedInstallment.InstAmountPerMonth
                : haltedInstallment.InstallmentAmount;

            var lastInstallment = allInstallments
                .Where(i => !i.IsDelete)
                .OrderByDescending(i => i.LoanProcessDate)
                .FirstOrDefault();

            if (lastInstallment == null)
            {
                throw new Exception("No active installments found");
            }

            var loanMain = loanHalt.LoanMain;
            if (loanMain == null)
            {
                throw new Exception("Loan main record not found");
            }

            // Calculate the next LoanProcessDate
            DateTime baseDate = lastInstallment.LoanProcessDate.AddMonths(1);
            var salarySetup = await _unitOfWork.loanManagementRepository
                .GetSalarySetupAsync(companyId, token);

            int day = salarySetup?.IsLastDayProcess == true
                ? DateTime.DaysInMonth(baseDate.Year, baseDate.Month)
                : (salarySetup?.ProcessDate > 0 && salarySetup.ProcessDate <= 31
                    ? Math.Min(salarySetup.ProcessDate, DateTime.DaysInMonth(baseDate.Year, baseDate.Month))
                    : DateTime.DaysInMonth(baseDate.Year, baseDate.Month));

            DateTime newLoanProcessDate = new DateTime(baseDate.Year, baseDate.Month, day, 0, 0, 0, DateTimeKind.Utc);

            // Determine installment period and number
            TimeSpan duration = lastInstallment.InstallmentEndDate - lastInstallment.InstallmentStartDate;
            bool isSamePeriod = newLoanProcessDate >= lastInstallment.InstallmentStartDate &&
                                newLoanProcessDate <= lastInstallment.InstallmentEndDate;

            int newInstallmentNumber = isSamePeriod ? lastInstallment.InstallmentNumber : lastInstallment.InstallmentNumber + 1;
            DateTime newStartDate = isSamePeriod ? lastInstallment.InstallmentStartDate : lastInstallment.InstallmentEndDate.AddDays(1);
            DateTime newEndDate = newStartDate.Add(duration).AddDays(-1);

            // Calculate final installment amount
            double totalLoan = loanMain.TotalLoan ?? 0;
            int totalInstallments = loanMain.InsNumber ?? 1;
            double calculatedAmount = totalLoan / totalInstallments;

            // Create the new installment
            var newInstallment = new LoanInstallment
            {
                Id = Guid.NewGuid().ToString(),
                EmpId = loanHalt.EmpId,
                LoanMainId = loanHalt.LoanMainId,
                InstallmentNumber = newInstallmentNumber,
                InstallmentStartDate = newStartDate,
                InstallmentEndDate = newEndDate,
                LoanProcessDate = newLoanProcessDate,
                InstallmentAmount = calculatedAmount,
                InstAmountPerMonth = instAmountPerMonth,
                IsPaid = false,
                DocPath = null,
                CompanyId = companyId,
                CreatedByUserId = userId,
                DateAdded = DateTime.UtcNow,
                BeginningBalance = haltedInstallment.BeginningBalance,
                EndingBalance = haltedInstallment.EndingBalance,
                Principle = haltedInstallment.Principle,
                Interest = haltedInstallment.Interest,
                InsPayMethod = haltedInstallment.InsPayMethod,
                IsPenaltyApplied = false
            };

            await _unitOfWork.loanManagementRepository.AddLoanInstallmentAsync(newInstallment, token);

            // Soft-delete the halted installment
            haltedInstallment.IsDelete = true;
            _unitOfWork.loanManagementRepository.UpdateLoanInstallment(haltedInstallment);
        }

        // Helper method to send approval emails for bulk actions
        private async Task SendLoanHaltApprovalEmailsForBulk(
            LoanHalt loanHalt,
            List<ApprovalData> approvals,
            EmpListResponseDTO employeeDetails,
            string companyId,
            CancellationToken token)
        {
            await SendLoanHaltApprovalEmails(loanHalt, companyId, token);
        }

        // Helper method to send rejection email
        private async Task SendLoanHaltRejectionEmail(
            LoanHalt loanHalt,
            EmpListResponseDTO employeeDetails,
            string companyId,
            CancellationToken token)
        {
            try
            {
                // Get currency symbol
                string currencySymbol = "$";
                try
                {
                    var company = await _unitOfWork.companyRepository.GetByIdAsync(companyId, token);
                    if (company != null && !string.IsNullOrEmpty(company.CountryId))
                    {
                        var country = await _unitOfWork.countryRepository.GetByIdAsync(company.CountryId, token);
                        if (country != null && !string.IsNullOrEmpty(country.CurrencySymbol))
                        {
                            currencySymbol = country.CurrencySymbol;
                        }
                    }
                }
                catch { }

                // Fetch related data if needed
                if (loanHalt.LoanMain == null && !string.IsNullOrEmpty(loanHalt.LoanMainId))
                {
                    loanHalt.LoanMain = await _unitOfWork.loanManagementRepository
                        .GetLoanMainByIdAsync(loanHalt.LoanMainId, companyId, token);
                }

                if (loanHalt.LoanInstallment == null && !string.IsNullOrEmpty(loanHalt.LoanInstallmentId))
                {
                    loanHalt.LoanInstallment = await _unitOfWork.loanManagementRepository
                        .GetLoanInstallmentByIdAsync(loanHalt.LoanInstallmentId, token);
                }

                string totalLoanFormatted = loanHalt.LoanMain?.TotalLoan.HasValue == true
                    ? $"{currencySymbol}{loanHalt.LoanMain.TotalLoan.Value:N2}"
                    : "N/A";

                string loanHaltMonth = loanHalt.LoanInstallment?.LoanProcessDate != null
                    ? loanHalt.LoanInstallment.LoanProcessDate.ToString("MMMM yyyy")
                    : "N/A";

                var employeeDept = employeeDetails.DepartmentId != null
                    ? await _unitOfWork.departmentRepository.GetByIdAsync(employeeDetails.DepartmentId, token)
                    : null;
                var employeeDesig = employeeDetails.DesignationId != null
                    ? await _unitOfWork.designationRepository.GetByIdAsync(employeeDetails.DesignationId, token)
                    : null;

                string subject = "Loan Halt Request Rejected";
                var emailBuilder = new StringBuilder();
                emailBuilder.AppendLine("<p>Hello,</p>");
                emailBuilder.AppendLine("<p>Sorry! Your loan halt request has been rejected.</p>");
                emailBuilder.AppendLine($"<p><strong>Employee Name:</strong> {employeeDetails?.FirstName ?? "N/A"} {employeeDetails?.LastName ?? "N/A"}</p>");
                emailBuilder.AppendLine($"<p><strong>Department:</strong> {employeeDept?.DeptName ?? "N/A"}</p>");
                emailBuilder.AppendLine($"<p><strong>Designation:</strong> {employeeDesig?.DesigName ?? "N/A"}</p>");
                emailBuilder.AppendLine($"<p><strong>ID:</strong> {employeeDetails?.EmployeeCode ?? "N/A"}</p>");
                emailBuilder.AppendLine($"<p><strong>Loan Amount:</strong> {totalLoanFormatted}</p>");
                emailBuilder.AppendLine($"<p><strong>Loan Halt Month:</strong> {loanHaltMonth}</p>");
                emailBuilder.AppendLine("<p>Thank you,<br/>Halda Team</p>");

                string htmlMessage = emailBuilder.ToString();

                if (!string.IsNullOrEmpty(employeeDetails.PrimaryEmail))
                {
                    await _emailService.SendEmailAsync(employeeDetails.PrimaryEmail, subject, htmlMessage);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"Failed to send rejection email: {ex.Message}");
            }
        }

        // Request model class
        public class BulkLoanHaltActionRequest
        {
            public List<string> LoanHaltIds { get; set; }
            public string Remarks { get; set; }
        }


        [HttpGet]
        public async Task<IActionResult> GetLoanNamesForHalt()
        {
            try
            {
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var loanNames = await _unitOfWork.loanManagementRepository.GetDistinctLoanNamesAsync(companyId);

                return Json(new { success = true, data = loanNames });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeesByLoanName(string loanName)
        {
            try
            {
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                if (string.IsNullOrEmpty(loanName))
                {
                    return Json(new { success = false, message = "Loan name is required." });
                }

                var employees = await _unitOfWork.loanManagementRepository.GetEmployeesByLoanNameAsync(companyId, loanName);

                return Json(new { success = true, data = employees });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> CreateLoanHaltRequest([FromBody] CreateLoanHaltRequestDto model)
        //{
        //    try
        //    {
        //        var companyId = User.GetCompanyId();

        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return Json(new { success = false, message = "Company ID is missing." });
        //        }

        //        if (string.IsNullOrEmpty(model.LoanName) || model.EmployeeIds == null || !model.EmployeeIds.Any())
        //        {
        //            return Json(new { success = false, message = "Loan name and at least one employee are required." });
        //        }

        //        // Validate date if provided
        //        if (!model.Date.HasValue)
        //        {
        //            return Json(new { success = false, message = "Date is required to identify the installment." });
        //        }

        //        var result = await _unitOfWork.loanManagementRepository.CreateLoanHaltRequestsAsync(
        //            companyId,
        //            model.LoanName,
        //            model.EmployeeIds,
        //            model.Date.Value // Pass the date to repository
        //        );

        //        if (result.Success)
        //        {
        //            return Json(new
        //            {
        //                success = true,
        //                message = $"Successfully created {result.CreatedCount} loan halt request(s).",
        //                createdCount = result.CreatedCount,
        //                failedCount = result.FailedCount,
        //                messages = result.Messages
        //            });
        //        }
        //        else
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = result.Message,
        //                createdCount = result.CreatedCount,
        //                failedCount = result.FailedCount,
        //                messages = result.Messages
        //            });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = $"Error creating loan halt requests: {ex.Message}" });
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> CreateLoanHaltRequest([FromBody] CreateLoanHaltRequestDto model)
        {
            try
            {
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                if (string.IsNullOrEmpty(model.LoanName) || model.EmployeeIds == null || !model.EmployeeIds.Any())
                {
                    return Json(new { success = false, message = "Loan name and at least one employee are required." });
                }

                // Validate date if provided
                if (!model.Date.HasValue)
                {
                    return Json(new { success = false, message = "Date is required to identify the installment." });
                }

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                
                var newDetached = JsonSerializer.Deserialize<CreateLoanHaltRequestDto>(
                    JsonSerializer.Serialize(model, jsonOptions), jsonOptions
                );

                var result = await _unitOfWork.loanManagementRepository.CreateLoanHaltRequestsAsync(
                    companyId,
                    model.LoanName,
                    model.EmployeeIds,
                    model.Date.Value // Pass the date to repository
                );

                if (result.Success)
                {
                    // Audit log insert 
                    await InsertIntoAuditLog(
                        tableName: "LoanHaltRequest",
                        action: "Create",
                        oldValues: null,
                        newValues: newDetached,
                        changedColumns: $"CompanyId: {companyId ?? "N/A"} | LoanName: {model.LoanName ?? "N/A"} | EmployeeIds Count: {model.EmployeeIds.Count}"
                    );

                    return Json(new
                    {
                        success = true,
                        message = $"Successfully created {result.CreatedCount} loan halt request(s).",
                        createdCount = result.CreatedCount,
                        failedCount = result.FailedCount,
                        messages = result.Messages
                    });
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = result.Message,
                        createdCount = result.CreatedCount,
                        failedCount = result.FailedCount,
                        messages = result.Messages
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error creating loan halt requests: {ex.Message}" });
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> CreateDefaultLoan(CancellationToken cancellationToken)
        //{
        //    try
        //    {
        //        var companyId = User.GetCompanyId();
        //        var userId = User.GetUserId();

        //        if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        //        {
        //            return Json(new { success = false, message = "Company ID or User ID is missing." });
        //        }

        //        // Check if a default loan already exists
        //        var existingDefaultLoan = await _unitOfWork.loanManagementRepository
        //            .CheckDefaultLoanExistsAsync(companyId, cancellationToken);

        //        if (existingDefaultLoan)
        //        {
        //            return Json(new { success = false, message = "A default loan already exists for this company." });
        //        }

        //        // Create default loan with realistic data
        //        var defaultLoan = new LoanSetup
        //        {
        //            Id = Guid.NewGuid().ToString(),
        //            CompanyId = companyId,
        //            CreatedByUserId = userId,
        //            LoanType = "Employee Welfare Loan",
        //            LoanPolicy = LoanPolicy.Logically,
        //            Amount = 50000.00,
        //            CalculationType = CalculationType.Amount,
        //            Formula = null,
        //            Installment = "12",
        //            PayPerInstallment = 4375.00, // 50000 + 5000 interest / 12
        //            JobDuration = 12, // 1 year minimum service
        //            MinSalary = "15000",
        //            IsActive = true,
        //            NewLoanPermission = true,
        //            MultipleTimeApproval = false,
        //            EnableOverduePenalty = true,
        //            PenaltyCost = 2.0, // 2% penalty
        //            ProcessingTime = 5, // 5 days
        //            LoanSecurity = "Guarantor or Collateral",
        //            EffectiveDate = DateTime.UtcNow,
        //            Description = "This is a default employee welfare loan with standard terms and conditions. " +
        //                         "Employees must have completed at least 1 year of service and earn a minimum salary of BDT 15,000. " +
        //                         "The loan amount is fixed at BDT 50,000 with a 10% interest rate, repayable over 12 monthly installments. " +
        //                         "A 2% penalty will be charged on overdue payments. Processing time is 5 working days.",

        //            // Interest Settings
        //            IsInterestEnabled = true,
        //            InterestRate = 10.0, // 10% annual interest
        //            InterestType = InterestType.FixedAmount,
        //            InterestCalculationType = InterestInputType.Rate,
        //            LoanTypes = LoanTypes.FixedType,

        //            // Payment Settings
        //            LoanPeriod = LoanPeriod.Monthly,
        //            InsPaymentMethod = InsPaymentMethod.WithSalary,

        //            // Permission Settings
        //            PermissionForEdit = true,
        //            PermissionEditOptions = Halda.Core.Enums.PermissionEditOptions.Both,

        //            // Manually Policy Fields (null for Logically)
        //            MinAmount = null,
        //            MaxAmount = null,
        //            MinInstallment = null,
        //            MaxInstallment = null,

        //            // Metadata
        //            DocPath = null,
        //            DateAdded = DateTime.UtcNow,
        //            DateUpdated = DateTime.UtcNow,
        //            IsDelete = false
        //        };

        //        await _unitOfWork.loanManagementRepository.AddAsync(defaultLoan, cancellationToken);
        //        await _unitOfWork.SaveAsync(cancellationToken);

        //        _logger.LogInformation("Default loan created successfully for company: {CompanyId}", companyId);

        //        return Ok(new
        //        {
        //            success = true,
        //            message = "Default loan created successfully!",
        //            loanId = defaultLoan.Id
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error creating default loan: {Message}", ex.Message);
        //        return StatusCode(500, new
        //        {
        //            success = false,
        //            message = "An error occurred while creating the default loan: " + ex.Message
        //        });
        //    }
        //}
        [HttpPost]
        public async Task<IActionResult> CreateDefaultLoan(CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return Json(new { success = false, message = "Company ID or User ID is missing." });
                }

                // Check if a default loan already exists
                var existingDefaultLoan = await _unitOfWork.loanManagementRepository
                    .CheckDefaultLoanExistsAsync(companyId, cancellationToken);

                if (existingDefaultLoan)
                {
                    return Json(new { success = false, message = "A default loan already exists for this company." });
                }

                // Create default loan with realistic data
                var defaultLoan = new LoanSetup
                {
                    Id = Guid.NewGuid().ToString(),
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    LoanType = "Employee Welfare Loan",
                    LoanPolicy = LoanPolicy.Logically,
                    Amount = 50000.00,
                    CalculationType = CalculationType.Amount,
                    Formula = null,
                    Installment = "12",
                    PayPerInstallment = 4375.00,
                    JobDuration = 12,
                    MinSalary = "15000",
                    IsActive = true,
                    NewLoanPermission = true,
                    MultipleTimeApproval = false,
                    EnableOverduePenalty = true,
                    PenaltyCost = 2.0,
                    ProcessingTime = 5,
                    LoanSecurity = "Guarantor or Collateral",
                    EffectiveDate = DateTime.UtcNow,
                    Description = "This is a default employee welfare loan with standard terms and conditions. " +
                                 "Employees must have completed at least 1 year of service and earn a minimum salary of BDT 15,000. " +
                                 "The loan amount is fixed at BDT 50,000 with a 10% interest rate, repayable over 12 monthly installments. " +
                                 "A 2% penalty will be charged on overdue payments. Processing time is 5 working days.",

                    IsInterestEnabled = true,
                    InterestRate = 10.0,
                    InterestType = InterestType.FixedAmount,
                    InterestCalculationType = InterestInputType.Rate,
                    LoanTypes = LoanTypes.FixedType,

                    LoanPeriod = LoanPeriod.Monthly,
                    InsPaymentMethod = InsPaymentMethod.WithSalary,

                    PermissionForEdit = true,
                    PermissionEditOptions = Halda.Core.Enums.PermissionEditOptions.Both,

                    MinAmount = null,
                    MaxAmount = null,
                    MinInstallment = null,
                    MaxInstallment = null,

                    DocPath = null,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow,
                    IsDelete = false
                };

                await _unitOfWork.loanManagementRepository.AddAsync(defaultLoan, cancellationToken);
                await _unitOfWork.SaveAsync(cancellationToken);

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                
                var newDetached = JsonSerializer.Deserialize<LoanSetup>(
                    JsonSerializer.Serialize(defaultLoan, jsonOptions), jsonOptions
                );

                // Audit log insert
                await InsertIntoAuditLog(
                    tableName: "LoanSetup",
                    action: "Create",
                    oldValues: null,
                    newValues: newDetached,
                    changedColumns: $"CompanyId: {companyId} | LoanType: {defaultLoan.LoanType} | Amount: {defaultLoan.Amount}"
                );

                _logger.LogInformation("Default loan created successfully for company: {CompanyId}", companyId);

                return Ok(new
                {
                    success = true,
                    message = "Default loan created successfully!",
                    loanId = defaultLoan.Id
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating default loan: {Message}", ex.Message);
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while creating the default loan: " + ex.Message
                });
            }
        }

    }
}