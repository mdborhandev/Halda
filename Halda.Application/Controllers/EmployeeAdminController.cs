using Halda.Application.Handler;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Onboarding;
using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.System;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.RawQueryHelper;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.XPath;

namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class EmployeeAdminController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IRawQueryHelper _rawQueryHelper;
        private readonly AuditLogDbContext _auditContext;

        public EmployeeAdminController(IUnitOfWork unitOfWork, IFileService fileService,IRawQueryHelper rawQueryHelper, AuditLogDbContext auditContext, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, auditContext, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _rawQueryHelper = rawQueryHelper;
            _auditContext = auditContext;
        }

        private void SetCompanyAndUserId()
        {
            ViewBag.CompanyId = User.GetCompanyId();
            ViewBag.UserId = User.GetUserId();
        }


        public ActionResult AddEmployeeInformation(string? employeeId, string activeTab = "personal")
        {
            SetCompanyAndUserId();
            if (employeeId == null)
            {
                ViewBag.ActionType = "Create";
            }
            else
            {
                ViewBag.ActionType = "Edit";
            }

            ViewBag.employeeId = employeeId;
            ViewBag.ActiveTab = activeTab;
            return View();
        }

        public ActionResult EmployeeInformationUpload()
        {
            SetCompanyAndUserId();
            return View();
        }

        public ActionResult EmployeeQuickInformationUpload()
        {
            SetCompanyAndUserId();
            return View();
        }

        public ActionResult EmployeeBankDetails(string? employeeId)
        {
            SetCompanyAndUserId();
            ViewBag.employeeId = employeeId;
            return View();
        }

        public ActionResult Resources(string? employeeId)
        {
            SetCompanyAndUserId();
            if (employeeId == null)
            {
                ViewBag.ActionType = "Create";
            }
            else
            {
                ViewBag.ActionType = "Edit";
            }
            ViewBag.employeeId = employeeId;

            return View();
        }

        public ActionResult Family(string? employeeId)
        {
            SetCompanyAndUserId();
            if (employeeId == null)
            {
                ViewBag.ActionType = "Create";
            }
            else
            {
                ViewBag.ActionType = "Edit";
            }
            ViewBag.employeeId = employeeId;

            return View();
        }

        public ActionResult TaxInformation(string? employeeId)
        {
            SetCompanyAndUserId();
            if (employeeId == null)
            {
                ViewBag.ActionType = "Create";
            }
            else
            {
                ViewBag.ActionType = "Edit";
            }
            ViewBag.employeeId = employeeId;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeCounts()
        {
            var companyId = User.GetCompanyId();

            var totalEmpCount = await _unitOfWork.employeeRepository.GetEmployeeCountAsync(companyId);
            var activeEmpCount = await _unitOfWork.employeeRepository.GetActiveEmployeeCountAsync(companyId);
            var releaseEmpCount = await _unitOfWork.employeeRepository.GetReleaseEmployeeCountAsync(companyId);
            var newJoiningCount = await _unitOfWork.employeeRepository.GetNewJoiningsCurrentMonthCountAsync(companyId);
            var onProcessCount = await _unitOfWork.applicantApplicationRepository.GetOnProcessCountAsync(companyId);
            var releasedThisMonth = await _unitOfWork.employeeRepository.GetReleasedThisMonthCountAsync(companyId);

            return Json(new
            {
                total = totalEmpCount,
                active = activeEmpCount,
                release = releaseEmpCount,
                newJoining = newJoiningCount,
                onProcess = onProcessCount,
                releasedThisMonth = releasedThisMonth
            });
        }



        public ActionResult AdminEmployeeList()
        {
            var companyId = User.GetCompanyId();
            ViewBag.CompanyId = companyId;
            ViewBag.UserId = User.GetUserId();


            return View();
        }

        public ActionResult EmployeeList()
        {
            var companyId = User.GetCompanyId();
            ViewBag.CompanyId = companyId;
            ViewBag.UserId = User.GetUserId();

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 0, string searchquery = "", string filterData = null, string isActive = "")
        {
            try
            {
                var companyId = User.GetCompanyId();
                ViewBag.CompanyId = companyId;
                ViewBag.UserId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Ok(new
                    {
                        success = false,
                        message = "No Company ID found for the current user.",
                        data = new List<object>(),
                        last_page = 0,
                        totalRecordCount = 0,
                        pageCount = 0
                    });
                }

                // Parse filter data if provided
                Dictionary<string, FilterDTO.FilterField> filters = null;
                if (!string.IsNullOrEmpty(filterData))
                {
                    var options = new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    try
                    {
                        filters = (Dictionary<string, FilterDTO.FilterField>)System.Text.Json.JsonSerializer.Deserialize(filterData, typeof(Dictionary<string, FilterDTO.FilterField>), options);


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
                        return BadRequest(new
                        {
                            success = false,
                            message = "Invalid filter format: " + ex.Message
                        });
                    }
                }

                // Fetch filtered data
                var employeeList = await _unitOfWork.employeeRepository.GetEmployeeListAsync(
                    searchquery,
                    companyId,
                    token,
                    page,
                    (int)size,
                    filters,
                    isActive);  // Pass filters to repository

                employeeList ??= new List<EmpListResponseDTO>(); // Ensure it's never null

                // Calculate total record count with filters applied
                var totalRecordCount = await _unitOfWork.employeeRepository.GetTotalRecordCountAsync(
                    searchquery,
                    companyId,
                    token,
                    filters,
                    isActive);  // Pass filters to count method as well

                int pageCount = size == 0? 1 : (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Ok(new
                {
                    success = true,
                    data = employeeList,
                    last_page = pageCount,
                    totalRecordCount,
                    pageCount
                });
            }
            catch (Exception ex)
            {
                // Log the exception here
                Console.WriteLine("Error processing employee list: " + ex.Message);
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while fetching employee data.",
                    data = new List<object>(),
                    last_page = 0,
                    totalRecordCount = 0,
                    pageCount = 0
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> IsAssignedAlready(string empuserid)
        {
            try
            {
                if (string.IsNullOrEmpty(empuserid))
                {
                    return BadRequest(new { error = true, message = "User ID is required" });
                }

                var comid = User.GetCompanyId();
                var IsUserAlreadyExists = await _unitOfWork.employeeRepository.IsUserAssignedAlready(empuserid, comid);

                if (IsUserAlreadyExists)
                {
                    return Ok(new { error = true, message = "This User is Already Assigned!!", isAssigned = true });
                }
                else
                {
                    return Ok(new { error = false, message = "User is available for assignment", isAssigned = false });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "Internal server error: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var comid = User.GetCompanyId();
            var users = await _unitOfWork.employeeRepository.GetAllUsers(comid);
            return Ok(users);
        }

        //[HttpPost]
        //[AllowAnonymous]
        //public async Task<IActionResult> SaveEmployee([FromBody] Employee model, string updateId, CancellationToken token)
        //{
        //    try
        //    {
        //        var comid = User.GetCompanyId();
        //        var userid = User.GetUserId();

        //        // Set default values for null DateTime fields with UTC Kind
        //        model.JoiningDate ??= DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc);
        //        model.DOB ??= DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc);
        //        model.PassportIssueDate ??= DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc);
        //        model.IncrementDate ??= DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc);
        //        model.ConfirmationDate ??= DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc);
        //        model.PromotionDate ??= DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc);

        //        // ✅ If ProbationEndDate is null, calculate from Company.ProbationMonth
        //        if (model.ProbationEndDate == null && model.JoiningDate != null)
        //        {
        //            var company = await _unitOfWork.companyRepository.GetByIdAsync(model.CompanyId, token);

        //            if (company != null && int.TryParse(company.ProbationMonth, out int probationMonths) && probationMonths > 0)
        //            {
        //                var calculatedEndDate = model.JoiningDate.Value.AddMonths(probationMonths);
        //                model.ProbationEndDate = DateTime.SpecifyKind(calculatedEndDate, DateTimeKind.Utc);
        //            }
        //            else
        //            {
        //                model.ProbationEndDate = DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc); // fallback default
        //            }
        //        }
        //        else
        //        {
        //            model.ProbationEndDate = model.ProbationEndDate ?? DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc);
        //        }


        //        // ✅ Validate PrimaryMNo uniqueness within the company
        //        if (!string.IsNullOrWhiteSpace(model.PrimaryMNo))
        //        {
        //            var primaryMNoExists = await _unitOfWork.employeeRepository.AnyAsync(
        //                e => e.CompanyId == comid
        //                     && !e.IsDelete
        //                     && e.IsActive
        //                     && e.PrimaryMNo == model.PrimaryMNo
        //                     && e.Id != model.Id,
        //                token);

        //            if (primaryMNoExists)
        //                return Ok(new { error = true, message = "Primary mobile number already exists for another employee in this company." });
        //        }

        //        // ✅ Validate PrimaryEmail uniqueness within the company
        //        if (!string.IsNullOrWhiteSpace(model.PrimaryEmail))
        //        {
        //            var primaryEmailExists = await _unitOfWork.employeeRepository.AnyAsync(
        //                e => e.CompanyId == comid
        //                     && !e.IsDelete
        //                     && e.IsActive
        //                     && e.PrimaryEmail == model.PrimaryEmail
        //                     && e.Id != model.Id,
        //                token);

        //            if (primaryEmailExists)
        //                return Ok(new { error = true, message = "Primary email already exists for another employee in this company." });
        //        }


        //        // Check for document prefix if employee code is null, empty, or N/A
        //        if (string.IsNullOrWhiteSpace(model.EmployeeCode) || model.EmployeeCode == "N/A")
        //        {
        //            var doctypeId = _unitOfWork.docTypeRepository.GetAll()
        //                .Where(x => x.DocType == "Employee")
        //                .Select(x => x.Id)
        //                .FirstOrDefault();

        //            if (doctypeId == null)
        //                return Ok(new { error = true, message = "Document type for Employee not configured. Employee code is required." });

        //            var docPrefix = _unitOfWork.documentPrefixRepository.GetAll()
        //                .Where(x => x.CompanyId == comid && x.DocTypeId == doctypeId)
        //                .FirstOrDefault();

        //            if (docPrefix == null)
        //                return Ok(new { error = true, message = "Document prefix not configured. Employee code is required." });

        //            string uniqueNumber = GetDocprefixCode(doctypeId);
        //            model.EmployeeCode = uniqueNumber;
        //        }
        //        else
        //        {
        //            var isEmployeeCodeExists = await _unitOfWork.employeeRepository.IsEmployeeCodeExistsForOtherEmployeeAsync(
        //                model.EmployeeCode, model.CompanyId, model.Id);

        //            if (isEmployeeCodeExists)
        //                return Ok(new { error = true, message = "Employee Code must be unique." });
        //        }
        //        var confirmationday = model.ConfirmationDate.Value.ToLocalTime().Day;
        //        var joinday = model.JoiningDate.Value.ToLocalTime().Day;
        //        var today = DateTime.Now.Day;


        //        var prcdate = DateTime.Today.AddMonths(-1);
        //        var needtoprocess = new NeedToProcess
        //        {
        //            CompanyId = comid,
        //            CreatedByUserId = userid,
        //            //DateAdded=DateTime.UtcNow,
        //            DateUpdated = DateTime.UtcNow,
        //            Flag = "PrcLeave",
        //            EmpId = model.Id,
        //            DtDate = today < joinday ? new DateTime(prcdate.Year, prcdate.Month, joinday).ToUniversalTime() : new DateTime(DateTime.Now.Year, DateTime.Now.Month, joinday).ToUniversalTime(),

        //        };


        //        if (model.Id == updateId)
        //        {
        //            // Fetch existing employee to preserve CreatedByUserId
        //            var existing = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(model.Id, token);
        //            if (existing == null)
        //                return NotFound(new { error = true, message = "Employee not found." });

        //            // Preserve original CreatedByUserId (created by)
        //            model.EmpUserId = existing.EmpUserId;

        //            // Update meta
        //            model.CompanyId = comid;
        //            model.DateUpdated = DateTime.UtcNow;
        //            model.UpdateByUserId = userid;

        //            // === NEW: Check if any hierarchy field changed (affects approval flow) ===
        //            bool hierarchyChanged = existing.DepartmentId != model.DepartmentId ||
        //                                    existing.DesignationId != model.DesignationId ||
        //                                    existing.UnitId != model.UnitId ||
        //                                    existing.FloorId != model.FloorId ||
        //                                    existing.LineId != model.LineId;

        //            await _unitOfWork.employeeRepository.EditAsync(model);

        //            // === Your original logic - UNTOUCHED ===
        //            if (Convert.ToDateTime(existing.JoiningDate) != model.JoiningDate ||
        //                Convert.ToDateTime(existing.ConfirmationDate) != model.ConfirmationDate)
        //            {
        //                await _unitOfWork.NeedToProcessRepository.AddAsync(needtoprocess);
        //            }

        //            await _unitOfWork.SaveAsync(token);

        //            // === NEW: Regenerate approval flow only if hierarchy changed ===
        //            if (hierarchyChanged)
        //            {
        //                await GenerateApprovalFlowInternalAsync(model.Id); // Only employeeId
        //            }

        //            var sql = $"CALL public.prc_leavebalancaupdate('{comid}','{model.Id}','{needtoprocess.DtDate.ToLocalTime().ToShortDateString()}','{needtoprocess.DtDate.ToLocalTime().ToShortDateString()}');";
        //            await _rawQueryHelper.ExecuteAsync(sql);

        //            return Ok(new { error = false, id = model.Id, message = "Updated successfully" });
        //        }
        //        else
        //        {
        //            // Create new employee
        //            model.CompanyId = comid;
        //            model.DateAdded = DateTime.UtcNow;
        //            model.CreatedByUserId = userid;

        //            await _unitOfWork.employeeRepository.AddAsync(model);
        //            await _unitOfWork.NeedToProcessRepository.AddAsync(needtoprocess);
        //            await _unitOfWork.SaveAsync(token);
        //            var newEmployeeId = model.Id;
        //            await GenerateApprovalFlowInternalAsync(newEmployeeId);
        //            await GenerateEmployeeWeekdaysInternalAsync(newEmployeeId);
        //            var sql = $"CALL public.prc_leavebalancaupdate('{comid}','{model.Id}','{needtoprocess.DtDate}','{needtoprocess.DtDate.ToLocalTime().ToShortDateString()}');";
        //            await _rawQueryHelper.ExecuteAsync(sql);
        //            return Ok(new { error = false, id = model.Id, message = "Saved successfully" });

        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
        //    }
        //}

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SaveEmployee([FromBody] Employee model, string updateId, CancellationToken token)
        {
            try
            {
                var comid = User.GetCompanyId();
                var userid = User.GetUserId();

                // Set default values for null DateTime fields with UTC Kind
                model.JoiningDate ??= DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc);
                model.DOB ??= DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc);
                model.PassportIssueDate ??= DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc);
                model.IncrementDate ??= DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc);
                model.ConfirmationDate ??= DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc);
                model.PromotionDate ??= DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc);

                // ProbationEndDate calculation
                if (model.ProbationEndDate == null && model.JoiningDate != null)
                {
                    var company = await _unitOfWork.companyRepository.GetByIdAsync(model.CompanyId, token);
                    if (company != null && int.TryParse(company.ProbationMonth, out int probationMonths) && probationMonths > 0)
                    {
                        var calculatedEndDate = model.JoiningDate.Value.AddMonths(probationMonths);
                        model.ProbationEndDate = DateTime.SpecifyKind(calculatedEndDate, DateTimeKind.Utc);
                    }
                    else
                    {
                        model.ProbationEndDate = DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc);
                    }
                }
                else
                {
                    model.ProbationEndDate = model.ProbationEndDate ?? DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc);
                }

                // Validate PrimaryMNo uniqueness
                if (!string.IsNullOrWhiteSpace(model.PrimaryMNo))
                {
                    var primaryMNoExists = await _unitOfWork.employeeRepository.AnyAsync(
                        e => e.CompanyId == comid
                             && !e.IsDelete
                             && e.IsActive
                             && e.PrimaryMNo == model.PrimaryMNo
                             && e.Id != model.Id,
                        token);
                    if (primaryMNoExists)
                        return Ok(new { error = true, message = "Primary mobile number already exists for another employee in this company." });
                }

                // Validate PrimaryEmail uniqueness
                if (!string.IsNullOrWhiteSpace(model.PrimaryEmail))
                {
                    var primaryEmailExists = await _unitOfWork.employeeRepository.AnyAsync(
                        e => e.CompanyId == comid
                             && !e.IsDelete
                             && e.IsActive
                             && e.PrimaryEmail == model.PrimaryEmail
                             && e.Id != model.Id,
                        token);
                    if (primaryEmailExists)
                        return Ok(new { error = true, message = "Primary email already exists for another employee in this company." });
                }

                // Employee Code logic
                if (string.IsNullOrWhiteSpace(model.EmployeeCode) || model.EmployeeCode == "N/A")
                {
                    var doctypeId = _unitOfWork.docTypeRepository.GetAll()
                        .Where(x => x.DocType == "Employee")
                        .Select(x => x.Id)
                        .FirstOrDefault();
                    if (doctypeId == null)
                        return Ok(new { error = true, message = "Document type for Employee not configured. Employee code is required." });

                    var docPrefix = _unitOfWork.documentPrefixRepository.GetAll()
                        .Where(x => x.CompanyId == comid && x.DocTypeId == doctypeId)
                        .FirstOrDefault();
                    if (docPrefix == null)
                        return Ok(new { error = true, message = "Document prefix not configured. Employee code is required." });

                    string uniqueNumber = GetDocprefixCode(doctypeId);
                    model.EmployeeCode = uniqueNumber;
                }
                else
                {
                    var isEmployeeCodeExists = await _unitOfWork.employeeRepository.IsEmployeeCodeExistsForOtherEmployeeAsync(
                        model.EmployeeCode, model.CompanyId, model.Id);
                    if (isEmployeeCodeExists)
                        return Ok(new { error = true, message = "Employee Code must be unique." });
                }

                var confirmationday = model.ConfirmationDate.Value.ToLocalTime().Day;
                var joinday = model.JoiningDate.Value.ToLocalTime().Day;
                var today = DateTime.Now.Day;
                var prcdate = DateTime.Today.AddMonths(-1);
                var needtoprocess = new NeedToProcess
                {
                    CompanyId = comid,
                    CreatedByUserId = userid,
                    DateUpdated = DateTime.UtcNow,
                    Flag = "PrcLeave",
                    EmpId = model.Id,
                    DtDate = today < joinday ? new DateTime(prcdate.Year, prcdate.Month, joinday).ToUniversalTime() : new DateTime(DateTime.Now.Year, DateTime.Now.Month, joinday).ToUniversalTime(),
                };

                // Audit logging setup
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;
                bool isUpdate = model.Id == updateId && !string.IsNullOrEmpty(model.Id);

                if (isUpdate)
                {
                    var existing = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(model.Id, token);
                    if (existing == null)
                        return NotFound(new { error = true, message = "Employee not found." });

                    model.EmpUserId = existing.EmpUserId;

                    
                    oldDetached = existing;

                    model.CompanyId = comid;
                    model.DateUpdated = DateTime.UtcNow;
                    model.UpdateByUserId = userid;

                    bool hierarchyChanged = existing.DepartmentId != model.DepartmentId ||
                                            existing.DesignationId != model.DesignationId ||
                                            existing.UnitId != model.UnitId ||
                                            existing.FloorId != model.FloorId ||
                                            existing.LineId != model.LineId;

                    await _unitOfWork.employeeRepository.EditAsync(model);

                    if (Convert.ToDateTime(existing.JoiningDate) != model.JoiningDate ||
                        Convert.ToDateTime(existing.ConfirmationDate) != model.ConfirmationDate)
                    {
                        await _unitOfWork.NeedToProcessRepository.AddAsync(needtoprocess);
                    }

                    await _unitOfWork.SaveAsync(token);

                    if (hierarchyChanged)
                    {
                        await GenerateApprovalFlowInternalAsync(model.Id);
                    }

                    var sql = $"CALL public.prc_leavebalancaupdate('{comid}','{model.Id}','{needtoprocess.DtDate.ToLocalTime().ToShortDateString()}','{needtoprocess.DtDate.ToLocalTime().ToShortDateString()}');";
                    await _rawQueryHelper.ExecuteAsync(sql);

                    
                    var savedDto = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(model.Id, token);

                    
                    object newDetached = savedDto ?? (object)model;

                    await InsertIntoAuditLog(
                        tableName: "Employee",
                        action: "Update",
                        oldValues: existing,         
                        newValues: newDetached,
                        changedColumns: $"EmployeeCode: {model.EmployeeCode} | Name: {model.FirstName} {model.LastName}"
                    );

                    return Ok(new { error = false, id = model.Id, message = "Updated successfully" });
                }
                else
                {
                    
                    model.CompanyId = comid;
                    model.DateAdded = DateTime.UtcNow;
                    model.CreatedByUserId = userid;

                    await _unitOfWork.employeeRepository.AddAsync(model);
                    await _unitOfWork.NeedToProcessRepository.AddAsync(needtoprocess);
                    await _unitOfWork.SaveAsync(token);

                    var newEmployeeId = model.Id;

                    await GenerateApprovalFlowInternalAsync(newEmployeeId);
                    await GenerateEmployeeWeekdaysInternalAsync(newEmployeeId);

                    var sql = $"CALL public.prc_leavebalancaupdate('{comid}','{model.Id}','{needtoprocess.DtDate}','{needtoprocess.DtDate.ToLocalTime().ToShortDateString()}');";
                    await _rawQueryHelper.ExecuteAsync(sql);

                    var newDetached = model;  

                    await InsertIntoAuditLog(
                        tableName: "Employee",
                        action: "Create",
                        oldValues: null,
                        newValues: newDetached,
                        changedColumns: $"EmployeeCode: {model.EmployeeCode} | Name: {model.FirstName} {model.LastName}"
                    );

                    return Ok(new { error = false, id = model.Id, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = $"An error occurred: {ex.Message}" });
            }
        }

        //Doc Prefix function 
        public string GetDocprefixCode(string doctypeId)
        {
            var companyId = User.GetCompanyId();
            ViewBag.CompanyId = companyId;

            var docPrefix = _unitOfWork.documentPrefixRepository.GetAll().Where(x => x.CompanyId == companyId && x.DocTypeId == doctypeId).FirstOrDefault();

            if (docPrefix.MonthSuffix == false && docPrefix.YearSuffix == false && docPrefix.DateSuffix == false)
            {
                var docNo = docPrefix.LastDocNo + 1;
                var code = docPrefix.DocPrefix + "_" + docNo.ToString();

                docPrefix.LastDocNo += 1;
                docPrefix.LastGeneratedCode = code;
                _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                return code;
            }
            else if (docPrefix.YearSuffix == true)
            {
                string yearFormat = docPrefix.Format.Contains("yyyy") ? "yyyy" : "yy";

                DateTime currentDate = DateTime.Now;

                int currentYear = int.Parse(currentDate.ToString(yearFormat));

                if (docPrefix.LastGeneratedCode == null)
                {
                    var docNo = docPrefix.LastDocNo + 1;
                    var code = docPrefix.DocPrefix + "_" + currentYear.ToString() + "_" + docNo.ToString();

                    docPrefix.LastDocNo += 1;
                    docPrefix.LastGeneratedCode = code;
                    _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                    return code;
                }
                else
                {
                    int firstUnderscoreIndex = docPrefix.LastGeneratedCode.IndexOf('_');

                    int secondUnderscoreIndex = docPrefix.LastGeneratedCode.IndexOf('_', firstUnderscoreIndex + 1);

                    int yearSubstring = int.Parse(docPrefix.LastGeneratedCode.Substring(firstUnderscoreIndex + 1, secondUnderscoreIndex - firstUnderscoreIndex - 1));

                    if (yearFormat == "yy" && yearSubstring > 100)
                    {
                        yearSubstring = yearSubstring % 100;
                    }

                    if (yearSubstring < currentYear)
                    {
                        var docNo = docPrefix.FirstDocNo + 1;
                        var code = docPrefix.DocPrefix + "_" + currentYear.ToString() + "_" + docNo.ToString();

                        docPrefix.LastDocNo = docPrefix.FirstDocNo;
                        docPrefix.LastDocNo += 1;
                        docPrefix.LastGeneratedCode = code;
                        _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                        return code;
                    }
                    else
                    {
                        var docNo = docPrefix.LastDocNo + 1;
                        var code = docPrefix.DocPrefix + "_" + currentYear.ToString() + "_" + docNo.ToString();

                        docPrefix.LastDocNo += 1;
                        docPrefix.LastGeneratedCode = code;
                        _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                        return code;
                    }
                }
            }
            else if (docPrefix.MonthSuffix == true)
            {
                DateTime currentDate = DateTime.Now;

                string[] formatparts = docPrefix.Format.Split('/');

                int currentYear = int.Parse(currentDate.ToString(formatparts[1]));
                int currentMonth = int.Parse(currentDate.ToString(formatparts[0]));

                if (docPrefix.LastGeneratedCode == null)
                {
                    var docNo = docPrefix.LastDocNo + 1;
                    var code = docPrefix.DocPrefix + "_" + currentMonth.ToString() + "/" + currentYear.ToString() + "_" + docNo.ToString();

                    docPrefix.LastDocNo += 1;
                    docPrefix.LastGeneratedCode = code;
                    _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                    return code;
                }
                else
                {
                    string[] parts = docPrefix.LastGeneratedCode.Split('_');
                    string[] parts2 = parts[1].Split('/');

                    int month = int.Parse(parts2[0]);
                    int year = int.Parse(parts2[1]);

                    if (month < currentMonth && year <= currentYear)
                    {
                        var docNo = docPrefix.FirstDocNo + 1;
                        var code = docPrefix.DocPrefix + "_" + currentMonth.ToString() + "/" + currentYear.ToString() + "_" + docNo.ToString();

                        docPrefix.LastDocNo = docPrefix.FirstDocNo;
                        docPrefix.LastDocNo += 1;
                        docPrefix.LastGeneratedCode = code;
                        _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                        return code;
                    }
                    else
                    {
                        var docNo = docPrefix.LastDocNo + 1;
                        var code = docPrefix.DocPrefix + "_" + currentMonth.ToString() + "/" + currentYear.ToString() + "_" + docNo.ToString();

                        docPrefix.LastDocNo += 1;
                        docPrefix.LastGeneratedCode = code;
                        _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                        return code;
                    }
                }
            }
            else if (docPrefix.DateSuffix == true)
            {
                DateTimeOffset currentDate = DateTimeOffset.Now;

                var dateFormat = docPrefix.Format;
                string formattedDate = $"{currentDate.ToString(dateFormat)}";

                if (docPrefix.LastGeneratedCode == null)
                {
                    var docNo = docPrefix.LastDocNo + 1;
                    var code = docPrefix.DocPrefix + "_" + formattedDate + "_" + docNo.ToString();

                    docPrefix.LastDocNo += 1;
                    docPrefix.LastGeneratedCode = code;
                    _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                    return code;
                }
                else
                {
                    string inputString = docPrefix.LastGeneratedCode;
                    string[] parts = inputString.Split('_');

                    string dateString = parts[1];

                    DateTime date = DateTime.Parse(dateString);

                    if (date.Date < currentDate.Date)
                    {
                        var docNo = docPrefix.FirstDocNo + 1;
                        var code = docPrefix.DocPrefix + "_" + formattedDate + "_" + docNo.ToString();

                        docPrefix.LastDocNo = docPrefix.FirstDocNo;
                        docPrefix.LastDocNo += 1;
                        docPrefix.LastGeneratedCode = code;
                        _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                        return code;
                    }
                    else
                    {
                        var docNo = docPrefix.LastDocNo + 1;
                        var code = docPrefix.DocPrefix + "_" + formattedDate + "_" + docNo.ToString();

                        docPrefix.LastDocNo += 1;
                        docPrefix.LastGeneratedCode = code;
                        _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                        return code;
                    }
                }
            }

            return "";
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SaveEmployeeOrg([FromBody] Employee model, string updateId, CancellationToken token)
        {
            try
            {
                var comid = User.GetCompanyId();
                var userid = User.GetUserId();
                var existingEmployee = await _unitOfWork.employeeRepository.Single(x => x.Id == updateId);

                if (model.Id == updateId)
                {
                    existingEmployee.IsActive = model.IsActive;
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    return Ok(new { error = false, message = "Updated successfully" });
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SaveExpat([FromBody] Employee model, string updateId, CancellationToken token)
        {
            try
            {
                var comid = User.GetCompanyId();
                var userid = User.GetUserId();
                var existingEmployee = await _unitOfWork.employeeRepository.Single(x => x.Id == updateId);

                if (model.Id == updateId)
                {
                    existingEmployee.IsExpat = model.IsExpat;
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    return Ok(new { error = false, message = "Updated successfully" });
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        //[HttpGet]
        //[AllowAnonymous]
        //public async Task<IActionResult> DeleteAdminEmp(string employeeId, CancellationToken token)
        //{
        //    try
        //    {
        //        var existingEmployee = await _unitOfWork.employeeRepository.Single(x => x.Id == employeeId);

        //        existingEmployee.IsDelete = true;
        //        existingEmployee.IsActive = false;
        //        await _unitOfWork.SaveAsync(token);
        //        return Ok(new { success = "1", msg = "Deleted Successfully" });
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteAdminEmp(string employeeId, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                return BadRequest(new { success = "0", msg = "Employee ID is required" });
            }

            try
            {
               
                var employees = _unitOfWork.employeeRepository.GetAll();

                var existingEmployee = employees.FirstOrDefault(x => x.Id == employeeId);

                if (existingEmployee == null)
                {
                    return NotFound(new { success = "0", msg = "Employee not found" });
                }

                
                var oldEmployee = JsonSerializer.Deserialize<Employee>(
                    JsonSerializer.Serialize(existingEmployee),
                    new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve }
                );

                // Soft delete
                existingEmployee.IsDelete = true;
                existingEmployee.IsActive = false;
                existingEmployee.DateUpdated = DateTime.UtcNow;
               

                // Save changes
                await _unitOfWork.SaveAsync(token);

                // Audit log insert
                await InsertIntoAuditLog(
                    tableName: "Employee",
                    action: "Delete",
                    oldValues: oldEmployee,
                    newValues: null
                );

                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception ex)
            {
                
                Console.WriteLine($"DeleteAdminEmp Error: {ex.Message}\n{ex.StackTrace}");

                return StatusCode(500, new
                {
                    success = "0",
                    msg = "An error occurred while deleting employee"
                });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteContract(string contractid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.empOrganizationRepository.SoftDeleteAsync(contractid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetContractPeriodData(string employeeId, CancellationToken token)
        {
            try
            {
                var employeeData = await _unitOfWork.empOrganizationRepository.GetContractPeriodAsync(employeeId, token);

                return Ok(employeeData);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeData(string employeeId, CancellationToken token)
        {
            try
            {
                var employeeData = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(employeeId, token);

                return Ok(employeeData);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ActionResult EmployeeOrganization(string? employeeId)
        {
            ViewBag.CompanyId = User.GetCompanyId();
            ViewBag.UserId = User.GetUserId();

            ViewBag.employeeId = employeeId;
            //ViewBag.EmpName = EmpName;
            //ViewBag.EmpNumber = EmpNumber;
            //ViewBag.EmpMail = EmpMail;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SaveEmpOrganization([FromForm] EmpContractPeriodDto model, string updateId, CancellationToken token)
        {
            try
            {
                var comid = User.GetCompanyId();
                var userid = User.GetUserId();

                // Fetch all existing contracts for the employee
                var existingContracts = await _unitOfWork.empOrganizationRepository
                    .Where(x => x.EmployeeId == updateId && !x.IsDelete) // Get contracts by EmployeeId
                    .ConfigureAwait(false);

                var contractsList = await existingContracts.ToListAsync(token); // Convert IQueryable to List

                // File upload logic using FileService
                string attachmentUrl = null;

                // Check if a new attachment is provided
                if (model.Attachments != null)
                {
                    string folder = "Media/EmpContractDocuments"; // Folder path for uploaded files
                    attachmentUrl = _fileService.FileUploadProcessing(model.Attachments, folder);

                    // Find the active contract
                    var activeContract = contractsList
                        .FirstOrDefault(x => x.ContractEndDate.HasValue && x.ContractEndDate.Value >= DateTime.UtcNow);

                    // If an active contract exists and has an old attachment, delete it
                    if (activeContract != null &&
                        !string.IsNullOrEmpty(activeContract.Attachments) &&
                        !string.Equals(activeContract.Attachments, attachmentUrl, StringComparison.OrdinalIgnoreCase))
                    {
                        _fileService.DeleteFile(activeContract.Attachments);
                    }
                }
                else if (contractsList.Any())
                {
                    // Retain the existing attachment if no new attachment is provided
                    attachmentUrl = contractsList.FirstOrDefault()?.Attachments;
                }
                else
                {
                    // Set to "N/A" for new records without attachments
                    attachmentUrl = "N/A";
                }

                // Check for any active contract (non-expired)
                var activeContractToUpdate = contractsList
                    .FirstOrDefault(x => x.ContractEndDate.HasValue && x.ContractEndDate.Value >= DateTime.UtcNow);

                if (activeContractToUpdate != null)
                {
                    // Update the active contract with new data
                    activeContractToUpdate.ContractPeriod = model.ContractPeriod;
                    activeContractToUpdate.Status = model.Status;
                    activeContractToUpdate.ContractStartDate = model.ContractStartDate;
                    activeContractToUpdate.ContractEndDate = model.ContractEndDate;
                    activeContractToUpdate.Attachments = attachmentUrl;

                    await _unitOfWork.empOrganizationRepository.EditAsync(activeContractToUpdate);
                    await _unitOfWork.SaveAsync(token);

                    return Ok(new { error = false, message = "Active contract updated successfully" });
                }
                else
                {
                    // Create a new contract if no active contract exists
                    model.EmployeeId = updateId;

                    var newContract = new EmpContractPeriod
                    {
                        CompanyId = comid,
                        CreatedByUserId = userid,
                        EmployeeId = model.EmployeeId,
                        ContractPeriod = model.ContractPeriod,
                        Status = model.Status,
                        ContractStartDate = model.ContractStartDate,
                        ContractEndDate = model.ContractEndDate,
                        Attachments = attachmentUrl
                    };

                    await _unitOfWork.empOrganizationRepository.AddAsync(newContract);
                    await _unitOfWork.SaveAsync(token);

                    return Ok(new { error = false, message = "New contract saved successfully" });
                }
            }
            catch (Exception ex)
            {
                // Log the exception for debugging purposes
                return StatusCode(500, new
                {
                    error = true,
                    message = "An error occurred while saving the contract period",
                    details = ex.Message
                });
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetContractList(string employeeId)
        {
            try
            {
                var companyId = User.GetCompanyId();
                ViewBag.CompanyId = companyId;
                ViewBag.UserId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var employeeList = await _unitOfWork.empOrganizationRepository.GetContractPeriodListAsync(companyId, employeeId, CancellationToken.None);

                if (employeeList == null || !employeeList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                // Return the employee list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = employeeList.ToList()
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetExpiredContractList(string employeeId)
        {
            try
            {
                var companyId = User.GetCompanyId(); // Get Company ID from the current user
                ViewBag.CompanyId = companyId;
                ViewBag.UserId = User.GetUserId(); // Get User ID if necessary

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                // Fetch expired contract list
                var expiredEmployeeList = await _unitOfWork.empOrganizationRepository.GetExpiredContractPeriodListAsync(companyId, employeeId, CancellationToken.None);

                // Check if expired contracts exist
                if (expiredEmployeeList == null || !expiredEmployeeList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No expired contracts found for the specified Company ID."
                    });
                }

                // Return the expired employee list in JSON format
                return Json(new
                {
                    success = true,
                    data = expiredEmployeeList.ToList()
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "An error occurred while fetching expired contracts.",
                    error = ex.Message
                });
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetTeamMemberList(
    string searchquery = "",
    string filterData = null,
    int page = 1,
    int size = 5)
        {
            try
            {
                var companyId = User.GetCompanyId();
                ViewBag.CompanyId = companyId;
                ViewBag.UserId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user.",
                        data = new List<object>(),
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
                        return Json(new
                        {
                            success = false,
                            message = "Invalid filter format: " + ex.Message,
                            last_page = 0
                        });
                    }
                }

                // Get paginated results
                var result = await _unitOfWork.teamMemberRepository.GetTeamMemberListAsync(
                    searchquery,
                    companyId,
                    CancellationToken.None,
                    page,
                    size,
                    filters);

                var employeeList = result.Employees;
                int totalCount = result.TotalCount;

                if (employeeList == null || !employeeList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID.",
                        data = new List<object>(),
                        last_page = 0
                    });
                }

                // Calculate total pages
                int lastPage = (int)Math.Ceiling((double)totalCount / size);

                // Return the employee list in JSON format with pagination data
                return Json(new
                {
                    success = true,
                    data = employeeList.ToList(),
                    total = totalCount,
                    last_page = lastPage
                });
            }
            catch (Exception ex)
            {
                // Log the exception here
                Console.WriteLine("Error processing team member list: " + ex.Message);
                return Json(new
                {
                    success = false,
                    message = "An error occurred while fetching team member data.",
                    data = new List<object>(),
                    last_page = 0
                });
            }
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SaveTeamMember([FromBody] EmployeeTeam model, CancellationToken token)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new { error = true, message = "Invalid model data." });
                }

                var comid = User.GetCompanyId();
                var userid = User.GetUserId();

                // Set company ID from current user
                model.CompanyId = comid;

                // Validate required fields (check for non-empty strings)
                if (string.IsNullOrWhiteSpace(model.EmployeeId) || string.IsNullOrWhiteSpace(model.MemberId))
                {
                    return BadRequest(new { error = true, message = "EmployeeId and MemberId are required." });
                }

                // Check if the team member already exists in the team using AnyAsync
                bool existingMember = await _unitOfWork.teamMemberRepository.AnyAsync(
                    x => x.EmployeeId == model.EmployeeId &&
                         x.MemberId == model.MemberId &&
                         x.CompanyId == comid,
                    token
                );

                if (existingMember)
                {
                    return BadRequest(new { error = true, message = "This team member already exists in the team." });
                }

                // Add the team member
                await _unitOfWork.teamMemberRepository.AddAsync(model);

                // Attempt to save the changes
                await _unitOfWork.SaveAsync(token);

                return Ok(new { error = false, message = "Saved successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception if logging is available
                return StatusCode(500, new { error = true, message = "An error occurred while processing the request." });
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> ValidateTeamMemberList(string employeeId, string searchquery = "")
        {
            try
            {
                var companyId = User.GetCompanyId();
                ViewBag.UserId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var employeeList = await _unitOfWork.teamMemberRepository.GetValidateTeamMember(searchquery, employeeId, companyId, CancellationToken.None);

                if (employeeList == null || !employeeList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                // Return the employee list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = employeeList.ToList()
                });

                //return Json(new { success = true, data = employeeList });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SaveBankDetails([FromBody] EmployeeBank model, string updateId, CancellationToken token)
        {
            try
            {
                var comid = User.GetCompanyId();
                var userid = User.GetUserId();

                var existingBank = await _unitOfWork.bankDetailsRepository.Single(x => x.EmployeeId == updateId);
                if (existingBank == null)
                {
                    await _unitOfWork.bankDetailsRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
                else
                {
                    //var existingBank = await _unitOfWork.bankDetailsRepository.Single(x => x.EmployeeId == updateId);

                    existingBank.CompanyId = model.CompanyId;
                    existingBank.CreatedByUserId = model.CreatedByUserId;
                    existingBank.AccHolderName = model.AccHolderName;
                    existingBank.AccNumber = model.AccNumber;
                    existingBank.AccType = model.AccType;

                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        //public ActionResult BankAccountType()
        //{
        //    var accountTypes = Enum.GetValues(typeof(AccountType))
        //                           .Cast<AccountType>()
        //                           .Select(at => new SelectListItem
        //                           {
        //                               Value = at.ToString(),
        //                               Text = at.ToString()
        //                           }).ToList();

        //    ViewBag.AccountTypes = accountTypes;
        //    return View();
        //}

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SaveTaxDetails([FromBody] EmployeeTax model, string updateId, CancellationToken token)
        {
            try
            {
                var comid = User.GetCompanyId();
                var userid = User.GetUserId();

                var existingTax = await _unitOfWork.taxDetailsRepository.Single(x => x.EmployeeId == updateId);

                if (existingTax == null)
                {
                    await _unitOfWork.taxDetailsRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
                else
                {
                    existingTax.CompanyId = model.CompanyId;
                    existingTax.CreatedByUserId = model.CreatedByUserId;
                    existingTax.TaxYear = model.TaxYear;
                    existingTax.Name = model.Name;
                    existingTax.TaxCertificateReceive = model.TaxCertificateReceive;
                    existingTax.TaxExtension = model.TaxExtension;
                    existingTax.ReturnSubmit = model.ReturnSubmit;
                    existingTax.ReturnSubmitDate = model.ReturnSubmitDate;
                    existingTax.AcknowledgmentSlipRecDate = model.AcknowledgmentSlipRecDate;

                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SaveJobInformation([FromBody] EmployeeJobInfoDTO model, string updateId, CancellationToken token)
        {
            try
            {
                var comid = User.GetCompanyId();
                var userid = User.GetUserId();

                var existingEmployee = await _unitOfWork.employeeRepository.Single(x => x.Id == updateId);

                // Update only the fields from the DTO
                existingEmployee.CompanyId = model.CompanyId;
                existingEmployee.CreatedByUserId = model.UserId;
                existingEmployee.EmployeeCode = model.EmployeeCode;
                existingEmployee.EmployeeType = model.EmployeeType;
                existingEmployee.JoiningDate = model.JoiningDate;
                existingEmployee.Location = model.Location;
                existingEmployee.DesignationId = model.DesignationId;
                existingEmployee.DepartmentId = model.DepartmentId;
                existingEmployee.Gender = model.Gender;

                //await _unitOfWork.employeeRepository.EditAsync(model);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { error = false, message = "Updated successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetBankDetailData(string employeeId, CancellationToken token)
        {
            try
            {
                var employeeData = await _unitOfWork.bankDetailsRepository.GetBankDetailData(employeeId, token);

                return Ok(employeeData);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetBankDetailDataOnChange(string employeeId, int accType, CancellationToken token)
        {
            try
            {
                var employeeData = await _unitOfWork.bankDetailsRepository.GetBankDetailDataOnChange(employeeId, accType, token);

                return Ok(employeeData);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTaxDetailData(string employeeId, CancellationToken token)
        {
            try
            {
                var employeeData = await _unitOfWork.taxDetailsRepository.GetTaxDetailData(employeeId, token);

                return Ok(employeeData);
            }
            catch (Exception)
            {
                throw;
            }
        }

        //[HttpPost]
        //[AllowAnonymous]
        //public async Task<IActionResult> SaveDocuments(string updateId, CancellationToken token)
        //{
        //    try
        //    {
        //        var comid =  User.GetCompanyId();;
        //        var userid = User.GetUserId();

        //        // Check if files were uploaded
        //        var files = Request.Form.Files;
        //        //if (files.Count == 0)
        //        //{
        //        //    return BadRequest(new { error = true, message = "No files were uploaded." });
        //        //}

        //        // Get the file types array from the form data
        //        var types = Request.Form["types"].ToArray();
        //        if (files.Count != types.Length)
        //        {
        //            return BadRequest(new { error = true, message = "Number of files and types do not match." });
        //        }

        //        // Define the folder path where the files will be stored
        //        string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Media", "EmployeeDocFile");

        //        // Ensure the directory exists, if not, create it
        //        if (!Directory.Exists(folderPath))
        //        {
        //            Directory.CreateDirectory(folderPath);
        //        }

        //        // Save each file with its corresponding type
        //        List<EmployeeDocument> documentList = new List<EmployeeDocument>();
        //        for (int i = 0; i < files.Count; i++)
        //        {
        //            var file = files[i];
        //            var docType = types[i];

        //            // Generate a unique file name to avoid overwriting
        //            string fileName = Path.GetFileNameWithoutExtension(file.FileName);
        //            string extension = Path.GetExtension(file.FileName);
        //            string uniqueFileName = $"{fileName}_{Guid.NewGuid()}{extension}";

        //            string filePath = Path.Combine(folderPath, uniqueFileName);

        //            // Save the file to the specified path
        //            using (var stream = new FileStream(filePath, FileMode.Create))
        //            {
        //                await file.CopyToAsync(stream);
        //            }

        //            var relativeFilePath = Path.Combine("Media", "EmployeeDocFile", Path.GetFileName(filePath));

        //            var document = new EmployeeDocument
        //            {
        //                CompanyId = comid,
        //                CreatedByUserId = userid,
        //                EmployeeId = updateId,
        //                Type = docType,
        //                DocPath = relativeFilePath
        //            };

        //            documentList.Add(document);
        //        }

        //        foreach (var document in documentList)
        //        {
        //            if (document.Id != null)
        //            {
        //                await _unitOfWork.documentRepository.AddAsync(document);
        //            }
        //            else
        //            {
        //                var existingDocument = await _unitOfWork.documentRepository.Single(x => x.EmployeeId == updateId);
        //                existingDocument.CompanyId = document.CompanyId;
        //                existingDocument.CreatedByUserId = document.CreatedByUserId;
        //                existingDocument.Type = document.Type;
        //                existingDocument.DocPath = document.DocPath;
        //                existingDocument.EmployeeId = document.EmployeeId;
        //                existingDocument.Declaration = document.Declaration;
        //            }
        //        }

        //        await _unitOfWork.Save(token);

        //        return Ok(new { error = false, message = "Documents saved successfully." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { error = true, message = "An error occurred: " + ex.Message });
        //    }
        //}

        //[HttpPost]
        //[AllowAnonymous]
        //public async Task<IActionResult> SaveDocumentsOld([FromForm] EmployeeDocumentViewModel model, CancellationToken token)
        //{
        //    try
        //    {
        //        var comid =  User.GetCompanyId();;
        //        var userid = User.GetUserId();

        //        // Check if files were uploaded
        //        var files = model.Files;

        //        // Handle single declaration if no files are uploaded
        //        if (files == null || files.Count == 0)
        //        {
        //            if (!string.IsNullOrEmpty(model.Declaration))
        //            {
        //                // Save the single declaration (if files not exist)
        //                var document = new EmployeeDocument
        //                {
        //                    CompanyId = comid,
        //                    CreatedByUserId = userid,
        //                    EmployeeId = model.UpdateId,
        //                    Declaration = model.Declaration,
        //                    DocumentDate = string.IsNullOrEmpty(model.DocumentDate)
        //                        ? (DateTime?)null
        //                        : DateTime.SpecifyKind(DateTime.Parse(model.DocumentDate), DateTimeKind.Utc)
        //                };

        //                await _unitOfWork.documentRepository.AddAsync(document);
        //                await _unitOfWork.Save(token);

        //                return Ok(new { error = false, message = "Document saved successfully with declaration." });
        //            }

        //            return BadRequest(new { error = true, message = "No files or declaration provided." });
        //        }

        //        // Otherwise handle files, types, and multiple declarations
        //        var types = model.Types?.ToArray();
        //        // Define the folder path where the files will be stored
        //        string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Media", "EmployeeDocFile");

        //        // Ensure the directory exists
        //        if (!Directory.Exists(folderPath))
        //        {
        //            Directory.CreateDirectory(folderPath);
        //        }

        //        List<EmployeeDocument> documentList = new List<EmployeeDocument>();
        //        for (int i = 0; i < files.Count; i++)
        //        {
        //            var file = files[i];
        //            var docType = types[i];
        //            var declaration = model.Declaration;

        //            string fileName = Path.GetFileNameWithoutExtension(file.FileName);
        //            string extension = Path.GetExtension(file.FileName);
        //            string uniqueFileName = $"{fileName}_{Guid.NewGuid()}{extension}";

        //            string filePath = Path.Combine(folderPath, uniqueFileName);

        //            using (var stream = new FileStream(filePath, FileMode.Create))
        //            {
        //                await file.CopyToAsync(stream);
        //            }

        //            var relativeFilePath = Path.Combine("Media", "EmployeeDocFile", Path.GetFileName(filePath));

        //            var document = new EmployeeDocument
        //            {
        //                CompanyId = comid,
        //                CreatedByUserId = userid,
        //                EmployeeId = model.UpdateId,
        //                Type = docType,
        //                DocPath = relativeFilePath,
        //                Declaration = declaration, // Save multiple declarations if provided
        //                DocumentDate = string.IsNullOrEmpty(model.DocumentDate)
        //                        ? (DateTime?)null
        //                        : DateTime.SpecifyKind(DateTime.Parse(model.DocumentDate), DateTimeKind.Utc)
        //            };

        //            await _unitOfWork.documentRepository.AddAsync(document);
        //        }

        //        await _unitOfWork.Save(token);

        //        return Ok(new { error = false, message = "Documents saved successfully." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { error = true, message = "An error occurred: " + ex.Message });
        //    }
        //}

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SaveDocuments([FromForm] EmployeeDocumentViewModel model, CancellationToken token)
        {
            try
            {
                var comid = User.GetCompanyId();
                var userid = User.GetUserId();

                var files = model.Files;

                if (files == null || files.Count == 0)
                {
                    if (!string.IsNullOrEmpty(model.Declaration))
                    {
                        var existingDocument = await _unitOfWork.documentRepository.SingleOrDefaultAsync(
                            x => x.EmployeeId == model.UpdateId && x.Type == model.Types.FirstOrDefault()
                        );

                        if (existingDocument != null)
                        {
                            // Update only the specific fields
                            existingDocument.Declaration = model.Declaration;
                            await _unitOfWork.SaveAsync(token);
                            return Ok(new { error = false, message = "Document updated successfully with declaration." });
                        }

                        // Create a new document if not found
                        var document = new EmployeeDocument
                        {
                            CompanyId = comid,
                            CreatedByUserId = userid,
                            EmployeeId = model.UpdateId,
                            Declaration = model.Declaration
                        };

                        await _unitOfWork.documentRepository.AddAsync(document);
                        await _unitOfWork.SaveAsync(token);

                        return Ok(new { error = false, message = "Document saved successfully with declaration." });
                    }

                    return BadRequest(new { error = true, message = "No files or declaration provided." });
                }

                var types = model.Types?.ToArray();
                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Media", "EmployeeDocFile");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    var docType = types[i];
                    var declaration = model.Declaration;

                    string fileName = Path.GetFileNameWithoutExtension(file.FileName);
                    string extension = Path.GetExtension(file.FileName);
                    string uniqueFileName = $"{fileName}_{Guid.NewGuid()}{extension}";
                    string filePath = Path.Combine(folderPath, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var relativeFilePath = Path.Combine("Media", "EmployeeDocFile", Path.GetFileName(filePath));

                    var existingDocument = await _unitOfWork.documentRepository.SingleOrDefaultAsync(
                        x => x.EmployeeId == model.UpdateId && x.Type == docType
                    );

                    if (existingDocument != null)
                    {
                        // Update the specific fields if document exists
                        existingDocument.DocPath = relativeFilePath;
                        existingDocument.Declaration = declaration;
                    }
                    else
                    {
                        // Add new document if not found
                        var document = new EmployeeDocument
                        {
                            CompanyId = comid,
                            CreatedByUserId = userid,
                            EmployeeId = model.UpdateId,
                            Type = docType,
                            DocPath = relativeFilePath,
                            Declaration = declaration
                        };

                        await _unitOfWork.documentRepository.AddAsync(document);
                    }
                }

                await _unitOfWork.SaveAsync(token);

                return Ok(new { error = false, message = "Documents saved or updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred: " + ex.Message });
            }
        }



        [HttpGet]
        public async Task<IActionResult> SearchEmployee(string searchTerm, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                var employees = await _unitOfWork.employeeRepository.GetAllEmployees(searchTerm, companyId, token);

                // Return the search result in the response
                return Ok(employees);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchEmployeeList(string searchTerm, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                var employees = await _unitOfWork.employeeRepository.GetAllEmployeeslist(searchTerm, companyId, token);

                // Return the search result in the response
                return Ok(employees);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchEmployeeCodeList(string searchTerm, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                var employeesCode = await _unitOfWork.employeeRepository.GetAllEmployeesCodelist(searchTerm, companyId, token);

                // Return the search result in the response
                return Ok(employeesCode);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmpDocumentData(string employeeId, CancellationToken token)
        {
            try
            {
                var employeeData = await _unitOfWork.documentRepository.GetDocumentsData(employeeId, token);

                return Ok(employeeData);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetEmpDocumentList(string employeeId)
        {
            try
            {
                var companyId = User.GetCompanyId();
                ViewBag.CompanyId = companyId;
                ViewBag.UserId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                //var employeeList = await _unitOfWork.documentRepository.GetEmpDocuments(companyId, CancellationToken.None);
                var employeeDocumentsQuery = await _unitOfWork.documentRepository
                                            .Where(x => x.EmployeeId == employeeId && x.CompanyId == companyId);

                var employeeList = employeeDocumentsQuery.ToList();

                if (employeeList == null || !employeeList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                // Return the employee list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = employeeList.ToList()
                });

                //return Json(new { success = true, data = employeeList });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [AllowAnonymous]
        public async Task<IActionResult> GetDocDownload(string docPath)
        {
            try
            {
                if (string.IsNullOrEmpty(docPath))
                {
                    return BadRequest(new { error = true, message = "Document path is required." });
                }

                // Construct the full file path on the server
                string fullPath = Path.Combine(Directory.GetCurrentDirectory(), docPath);

                if (!System.IO.File.Exists(fullPath))
                {
                    return NotFound(new { error = true, message = "File not found." });
                }

                // Get the file's MIME type based on its extension
                var fileExtension = Path.GetExtension(fullPath);
                var mimeType = GetMimeType(fileExtension);

                // Return the file as a download
                var fileBytes = await System.IO.File.ReadAllBytesAsync(fullPath);
                return File(fileBytes, mimeType, Path.GetFileName(fullPath));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred: " + ex.Message });
            }
        }

        // Helper method to get the MIME type
        private string GetMimeType(string fileExtension)
        {
            return fileExtension.ToLower() switch
            {
                ".pdf" => "application/pdf",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                _ => "application/octet-stream", // Default MIME type for unknown file types
            };
        }

        [HttpGet]
        public async Task<IActionResult> GetDocumentImage(string employeeId)
        {
            var comid = User.GetCompanyId();
            var userid = User.GetUserId();

            // Fetch the document where Type is 'Signature' for the current user
            var documents = await _unitOfWork.documentRepository
                                 .Find(d => d.Type == "Signature" && d.EmployeeId == employeeId && d.CompanyId == comid);

            var document = documents.FirstOrDefault();

            if (document != null)
            {
                // Construct the full path of the image file
                string imagePath = Path.Combine(Directory.GetCurrentDirectory(), document.DocPath);

                if (System.IO.File.Exists(imagePath))
                {
                    // Read the image file and convert it to a base64 string
                    byte[] imageBytes = System.IO.File.ReadAllBytes(imagePath);
                    string base64Image = Convert.ToBase64String(imageBytes);
                    return Ok(base64Image); // Return the base64 string of the image
                }
                else
                {
                    // Return a placeholder image if the file does not exist
                    string placeholderPath = Path.Combine(Directory.GetCurrentDirectory(), "Media", "EmployeeDocFile", "placeholder.png");
                    byte[] placeholderBytes = System.IO.File.ReadAllBytes(placeholderPath);
                    string base64Placeholder = Convert.ToBase64String(placeholderBytes);
                    return Ok(base64Placeholder); // Return base64 string of the placeholder image
                }
            }

            // Return a 404 Not Found if no signature document is found
            return NotFound(new { error = true, message = "Signature image not found." });
        }

        public ActionResult EmployeeChecklist(string? employeeId)
        {
            ViewBag.CompanyId = User.GetCompanyId();
            ViewBag.UserId = User.GetUserId();

            if (employeeId == null)
            {
                ViewBag.ActionType = "Create";
            }
            else
            {
                ViewBag.ActionType = "Edit";
            }

            ViewBag.employeeId = employeeId;
            //ViewBag.EmpName = EmpName;
            //ViewBag.EmpNumber = EmpNumber;
            //ViewBag.EmpMail = EmpMail;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetChecklistsData(string employeeId, CancellationToken token)
        {
            try
            {
                var comid = User.GetCompanyId();
                var userid = User.GetUserId();

                // Fetch checklist data
                var checklistData = await _unitOfWork.empChecklistRepository
                    .GetEmployeeChecklistAsync(employeeId, comid, userid, token);

                // Check if any non-deleted checklists exist for the employee
                var anyChecklistsExist = await _unitOfWork.empChecklistRepository
                    .AnyAsync(x => x.EmployeeId == employeeId && x.CompanyId == comid && x.IsDelete == false, token);

                if (!anyChecklistsExist)
                {
                    return Ok(new
                    {
                        checklistData = checklistData ?? new EmployeeChecklistGroupedViewModel(),
                        onboardingComplete = false,
                        message = "No checklists found for this employee."
                    });
                }

                // Check if all non-deleted checklists for the employee are completed
                var allChecklistsCompleted = await _unitOfWork.empChecklistRepository
                    .AnyAsync(x => x.EmployeeId == employeeId && x.CompanyId == comid && x.Status != Status.Completed && x.IsDelete == false, token);

                return Ok(new
                {
                    checklistData,
                    onboardingComplete = !allChecklistsCompleted, // True if no incomplete, non-deleted checklists remain
                    message = !allChecklistsCompleted ? "All checklists completed." : "Some checklists are still in progress."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }


        [HttpGet]
        public async Task<IActionResult> ReassignChecklist(string employeeId, string newDesignationId, CancellationToken token)
        {
            try
            {
                var comid = User.GetCompanyId();
                var userid = User.GetUserId();

                var result = await _unitOfWork.empChecklistRepository.ReassignEmployeeChecklistAsync(employeeId, newDesignationId, comid, userid, token);

                return Ok(result); // Returns the list of updated checklists
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SaveChecklists(string Id, Status newStatus, string employeeId, CancellationToken token)
        {
            try
            {
                var comid = User.GetCompanyId();
                var userid = User.GetUserId();

                // Fetch the existing checklist entry by Id and EmployeeId
                var existingChecklist = await _unitOfWork.empChecklistRepository
                    .Single(x => x.Id == Id && x.EmployeeId == employeeId);

                if (existingChecklist == null)
                {
                    return NotFound(new { error = true, message = "Checklist not found" });
                }

                // Update the status of the found checklist item
                existingChecklist.Status = newStatus;

                // If status is "Started", save the StartDate as now (only if it's null to avoid overwriting existing value)
                if (newStatus == Status.Started && existingChecklist.StartDate == null)
                {
                    existingChecklist.StartDate = DateTime.UtcNow;
                }

                // If status is "Completed", save the EndDate as now
                if (newStatus == Status.Completed)
                {
                    existingChecklist.EndDate = DateTime.UtcNow;
                }

                // Save the changes to the database
                await _unitOfWork.SaveAsync(token);

                // Check if all checklists for the employee are completed
                var allChecklistsCompleted = await _unitOfWork.empChecklistRepository
                    .AnyAsync(x => x.EmployeeId == employeeId && x.Status != Status.Completed && x.IsDelete == false, token);

                var response = new
                {
                    error = false,
                    message = "Status updated successfully",
                    onboardingComplete = !allChecklistsCompleted // True if no incomplete checklists remain
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDesignationData(string departmentId, CancellationToken token)
        {
            try
            {
                var designations = await _unitOfWork.employeeRepository.GetDesignationlistAsync(departmentId, token);

                if (designations == null || !designations.Any())
                {
                    return NotFound("No designations found.");
                }

                return Ok(designations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        public async Task<ActionResult> AdminEmpDocuments(string? employeeId)
        {
            ViewBag.CompanyId = User.GetCompanyId();
            ViewBag.UserId = User.GetUserId();

            if (employeeId == null)
            {
                ViewBag.ActionType = "Create";
            }
            else
            {
                ViewBag.ActionType = "Edit";
            }
            ViewBag.employeeId = employeeId;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetChecklistInfo(string departmentId, string employeeId, CancellationToken token)
        {
            try
            {
                var comid = User.GetCompanyId();
                var userid = User.GetUserId();

                if (string.IsNullOrEmpty(comid) || string.IsNullOrEmpty(userid))
                {
                    return BadRequest(new { error = true, message = "Invalid company or user ID" });
                }

                // Get all checklist admin tasks for the specific department and company
                var checklistAdmins = await _unitOfWork.empChecklistAdminRepository
                .GetByConditionAsync(x => x.DesignationId == departmentId && x.CompanyId == comid, CancellationToken.None);

                // Filter out records that already exist in the employeechecklists table to avoid duplication
                var existingTasks = await _unitOfWork.empChecklistRepository
                    .GetByConditionAsync(x => x.CompanyId == comid, CancellationToken.None);

                var existingTaskNames = existingTasks
                    .Where(x => x.EmployeeId == employeeId)
                    .Select(x => x.Task.Trim().ToLower())
                    .ToHashSet();

                var newChecklists = checklistAdmins
                    .Where(admin => !existingTaskNames.Contains(admin.Task.Trim().ToLower()))
                    .Select(admin => new EmployeeChecklist
                    {
                        EmployeeId = employeeId,
                        Task = admin.Task.Trim(),
                        CompanyId = comid,
                        Serial = admin.Serial,
                        CreatedByUserId = userid,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        Title = admin.Title,
                        IsDelete = false
                    }).ToList();

                if (newChecklists.Any())
                {
                    await _unitOfWork.empChecklistRepository.AddRangeAsync(newChecklists);
                    await _unitOfWork.SaveAsync(token);

                    return RedirectToAction("EmployeeChecklist", new
                    {
                        employeeId = employeeId,
                        EmpName = "",
                        EmpNumber = "",
                        EmpMail = ""
                    });
                }
                else
                {
                    //return Ok(new { error = false, message = "Load successfully" });
                    return RedirectToAction("EmployeeChecklist", new
                    {
                        employeeId = employeeId,
                        EmpName = "",
                        EmpNumber = "",
                        EmpMail = ""
                    });
                }
            }
            catch (Exception ex)
            {
                // Log the exception if necessary
                return StatusCode(500, new { error = true, message = "An error occurred.", details = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmpVerifiedData(string employeeId, CancellationToken token)
        {
            try
            {
                var comid = User.GetCompanyId();
                var userid = User.GetUserId();

                var verifiedData = await _unitOfWork.empVerificationsRepository.GetVerifiedlistAsync(employeeId, comid, userid, token);

                return Ok(verifiedData);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SaveVerifiedlist([FromBody] EmpVerification model, string Id, string employeeId, string type, CancellationToken token)
        {
            try
            {
                var comid = User.GetCompanyId();
                var userid = User.GetUserId();

                var existingTax = await _unitOfWork.empVerificationsRepository.Single(x => x.Id == Id && x.EmployeeId == employeeId && x.Type == type);

                existingTax.IsRequired = model.IsRequired;

                await _unitOfWork.SaveAsync(token);
                return Ok(new { error = false, message = "Updated successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IActionResult> GetFilteredEmployees(string searchTerm, string empId, int pageNo, int pageSize, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                var employees = await _unitOfWork.employeeRepository.GetFilteredEmployees(searchTerm, empId, pageNo, pageSize, companyId, token);

                // Return the search result in the response
                return Ok(employees);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        public ActionResult EmployeeAllowance(string? employeeId)
        {
            ViewBag.CompanyId = User.GetCompanyId();
            ViewBag.UserId = User.GetUserId();

            if (employeeId == null)
            {
                ViewBag.ActionType = "Create";
            }
            else
            {
                ViewBag.ActionType = "Edit";
            }

            ViewBag.employeeId = employeeId;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetEmpAllowanceData(string employeeId, string templateName = null, CancellationToken token = default)
        {
            try
            {
                var comid = User.GetCompanyId();
                var userid = User.GetUserId();

                var allowanceData = await _unitOfWork.empAllowanceRepository.GetAllowancelistAsync(employeeId, templateName, comid, userid, token);

                if (allowanceData == null || !allowanceData.Any())
                {
                    return Ok(new { noAllowance = true, message = "There are no allowances for this employee. Please choose a template to give allowance." });
                }

                return Ok(allowanceData);
            }
            catch (Exception ex)
            {
                // Better exception handling
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // New method to handle deleting previous template data
        [HttpPost]
        public async Task<IActionResult> SetNewAllowanceTemplate(string employeeId, string templateName, CancellationToken token)
        {
            try
            {
                var comid = User.GetCompanyId();
                var userid = User.GetUserId();

                await _unitOfWork.empAllowanceRepository.DeletePreviousAndSetNewTemplate(employeeId, templateName, comid, userid, token);

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetActiveAllowances(string employeeId, CancellationToken token)
        {
            try
            {
                var comid = User.GetCompanyId();

                var activeAllowances = await _unitOfWork.empAllowanceRepository.GetActiveAllowancesAsync(employeeId, comid, token);

                if (activeAllowances == null || !activeAllowances.Any())
                {
                    return Ok(new { noActiveAllowances = true, message = "No active allowances found for this employee." });
                }

                return Ok(activeAllowances);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SaveEmpHasAllowance(string id, string employeeId, bool hasAllowance, CancellationToken token)
        {
            try
            {
                var comid = User.GetCompanyId();
                var userid = User.GetUserId();

                // Retrieve the existing allowance based on the Id and employeeId
                var existingTax = await _unitOfWork.empAllowanceRepository.Single(x => x.Id == id && x.EmployeeId == employeeId);

                if (existingTax == null)
                {
                    return NotFound(new { error = true, message = "Allowance not found." });
                }

                // Update only the HasAllowance field
                existingTax.HasAllowance = hasAllowance;

                // Save the changes to the database
                await _unitOfWork.SaveAsync(token);

                return Ok(new { error = false, message = "Updated successfully" });
            }
            catch (Exception ex)
            {
                // You can log the exception for debugging purposes
                return StatusCode(500, new { error = true, message = "An error occurred while updating the allowance", details = ex.Message });
            }
        }



        [HttpPost]
        public async Task<IActionResult> SaveEmpAllowance([FromBody] List<EmpAllowance> models, CancellationToken token)
        {
            if (models == null || !models.Any())
            {
                return BadRequest(new { error = true, message = "Invalid or empty allowance data" });
            }

            try
            {
                var companyId = models.First().CompanyId ?? User.GetCompanyId();
                var userId = models.First().CreatedByUserId ?? User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest(new { error = true, message = "CompanyId or UserId is missing" });
                }

                // Validate for duplicate allowances
                foreach (var model in models)
                {
                    var existingAllowance = await _unitOfWork.empAllowanceRepository.SingleOrDefaultAsync(
                        a => a,
                        token,
                        predicate: a =>
                            a.CompanyId == companyId &&
                            a.EmployeeId == model.EmployeeId &&
                            a.AllowanceId == model.AllowanceId &&
                            a.Id != model.Id &&
                            a.IsDelete == true
                    );

                    if (existingAllowance != null)
                    {
                        return BadRequest(new { error = true, message = $"An allowance with already exists for the employee" });
                    }
                }

                // Process all models
                foreach (var model in models)
                {
                    model.CompanyId = companyId;
                    model.CreatedByUserId = userId;
                    model.IsTemplateActive = true;
                    model.ActivationDate = DateTime.UtcNow;

                    if (!string.IsNullOrEmpty(model.Id))
                    {
                        await _unitOfWork.empAllowanceRepository.EditAsync(model);
                    }
                    else
                    {
                        model.Id = Guid.NewGuid().ToString();
                        await _unitOfWork.empAllowanceRepository.AddAsync(model);
                    }
                }

                await _unitOfWork.SaveAsync(token);
                return Ok(new { error = false, message = "All allowances saved successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred while processing the request", details = ex.Message });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteTeamMember(string teamId, CancellationToken token)
        {
            try
            {
                await _unitOfWork.teamMemberRepository.RemoveAsync(teamId);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }



        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteOrgDocument(string docId, CancellationToken token)
        {
            try
            {
                await _unitOfWork.documentRepository.RemoveAsync(docId);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ExpatDocumentSave([FromBody] ExpatDocumentViewModel model, string updateId, CancellationToken token)
        {
            try
            {
                var comid = User.GetCompanyId();
                var userid = User.GetUserId();

                if (model == null)
                {
                    return BadRequest(new { error = true, message = "Invalid data received." });
                }

                foreach (var doc in model.ExpatDocuments)
                {
                    if (doc.StartDate.HasValue && doc.StartDate.Value.Kind != DateTimeKind.Utc)
                    {
                        doc.StartDate = DateTime.SpecifyKind(doc.StartDate.Value, DateTimeKind.Utc);
                    }
                    else if (!doc.StartDate.HasValue)
                    {
                        doc.StartDate = DateTime.UtcNow; // Default to UTC if not provided
                    }

                    if (doc.ExpiryDate.HasValue && doc.ExpiryDate.Value.Kind != DateTimeKind.Utc)
                    {
                        doc.ExpiryDate = DateTime.SpecifyKind(doc.ExpiryDate.Value, DateTimeKind.Utc);
                    }
                    else if (!doc.ExpiryDate.HasValue)
                    {
                        doc.ExpiryDate = DateTime.UtcNow; // Default to UTC if not provided
                    }

                    var existingDoc = await _unitOfWork.expatDocumentRepository.GetByIdAsync(doc.Id);

                    if (Request.Form.Files.Count > 0)
                    {
                        var file = Request.Form.Files[0]; // Assuming one file per document

                        if (file.Length > 0)
                        {
                            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Media", "EmployeeDocFile");

                            if (!Directory.Exists(folderPath))
                            {
                                Directory.CreateDirectory(folderPath);
                            }

                            string fileName = Path.GetFileNameWithoutExtension(file.FileName);
                            string extension = Path.GetExtension(file.FileName);
                            string uniqueFileName = $"{fileName}_{Guid.NewGuid()}{extension}";
                            string filePath = Path.Combine(folderPath, uniqueFileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            var relativeFilePath = Path.Combine("Media", "EmployeeDocFile", Path.GetFileName(filePath));
                            doc.FilePath = relativeFilePath;
                        }
                    }

                    if (existingDoc != null)
                    {
                        // Update the existing record
                        existingDoc.ExpatType = doc.ExpatType;
                        existingDoc.StartDate = doc.StartDate;
                        existingDoc.ExpiryDate = doc.ExpiryDate;
                        existingDoc.FilePath = doc.FilePath;
                        existingDoc.NoticePeriod = doc.NoticePeriod;
                    }
                    else
                    {
                        await _unitOfWork.expatDocumentRepository.AddAsync(doc);
                    }

                    await _unitOfWork.SaveAsync(token);
                }

                return Ok(new { error = false, model.Id, message = "Documents saved/updated successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetExpatDocuments(CancellationToken token, string employeeId, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
        {
            try
            {
                var companyId = User.GetCompanyId();
                ViewBag.CompanyId = companyId;
                ViewBag.UserId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var expatDocuments = await _unitOfWork.expatDocumentRepository.GetExpatDocumentslist(employeeId, searchquery, companyId, token, page, (int)size);

                if (expatDocuments == null || !expatDocuments.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.expatDocumentRepository.GetTotalRecordCountAsync(employeeId, searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return Ok(new
                {
                    success = true,
                    data = expatDocuments,
                    totalRecordCount,
                    pageCount
                });
                //  return Ok(employeeList);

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

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteExpatDocument(string expatDocId, CancellationToken token)
        {
            try
            {
                await _unitOfWork.expatDocumentRepository.SoftDeleteAsync(expatDocId);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SaveExpatDocuments([FromForm] List<ExpatDocumentDto> models, CancellationToken token)
        {
            if (models == null || !models.Any())
            {
                return BadRequest(new { error = true, message = "Invalid expat document data" });
            }

            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
            {
                return BadRequest(new { error = true, message = "Company or user information is missing" });
            }

            try
            {
                // Audit logging setup — আগের SaveEmployee-এর মতোই
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;
                bool isUpdate = models.Any(m => !string.IsNullOrEmpty(m.Id));

                if (isUpdate)
                {
                    // Update case — existing documents লোড
                    var existingDocs = new List<ExpatDocuments>();  // ← এখানে ExpatDocuments (s সহ)

                    foreach (var model in models)
                    {
                        if (!string.IsNullOrEmpty(model.Id))
                        {
                            var existing = await _unitOfWork.expatDocumentRepository.GetExpatDocumentByIdAsync(model.Id, token);
                            if (existing != null)
                            {
                                existingDocs.Add(existing);
                            }
                        }
                    }

                    // deep copy — টাইপ ঠিক করা হয়েছে
                    oldDetached = existingDocs.Select(doc => JsonSerializer.Deserialize<ExpatDocuments>(
                        JsonSerializer.Serialize(doc, jsonOptions), jsonOptions
                    )).ToList();
                }

                // তোমার আসল লজিক — একদম অপরিবর্তিত
                foreach (var model in models)
                {
                    var existingDocument = await _unitOfWork.expatDocumentRepository.GetExpatDocumentByIdAsync(model.Id, token);

                    // Retain existing file path if no new file is uploaded
                    if (model.File == null && existingDocument != null)
                    {
                        model.FilePath = existingDocument.FilePath;
                    }
                    else if (model.File != null)
                    {
                        // Handle file upload
                        string folder = "Media/Uploads/ExpatDocuments";
                        model.FilePath = _fileService.FileUploadProcessing(model.File, folder);

                        // Delete old file if file path changes
                        if (existingDocument != null && !string.IsNullOrEmpty(existingDocument.FilePath) &&
                            !string.Equals(existingDocument.FilePath, model.FilePath, StringComparison.OrdinalIgnoreCase))
                        {
                            _fileService.DeleteFile(existingDocument.FilePath);
                        }
                    }
                }

                // Call repository to add or update the records
                await _unitOfWork.expatDocumentRepository.AddOrUpdateRangeAsync(models, companyId, userId, token);

                // নতুন values capture — File property বাদ দিয়ে (deserialization error এড়ানোর জন্য)
                var newDetached = models.Select(m => new
                {
                    Id = m.Id,
                    ExpatType = m.ExpatType,
                    IsRequired = m.IsRequired,
                    StartDate = m.StartDate,
                    ExpiryDate = m.ExpiryDate,
                    NoticePeriod = m.NoticePeriod,
                    EmployeeId = m.EmployeeId,
                    FilePath = m.FilePath
                    // File property বাদ দেয়া হয়েছে কারণ IFormFile deserialize হয় না
                }).ToList();

                // Audit log insert — ঠিক আগের সব action-এর মতো
                await InsertIntoAuditLog(
                    tableName: "ExpatDocument",
                    action: isUpdate ? "Update" : "Create",
                    oldValues: isUpdate ? oldDetached : null,
                    newValues: newDetached,
                    changedColumns: $"EmployeeId: {models.FirstOrDefault()?.EmployeeId ?? "N/A"} | Documents Count: {models.Count}"
                );

                return Ok(new { error = false, message = "Expat documents saved successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception if necessary
                return StatusCode(500, new { error = true, message = "An error occurred while saving expat documents" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetExpatDocumentsForAdmin(CancellationToken token, string employeeId, string fromDate = "", string toDate = "", string searchquery = "")
        {
            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var expatDocuments = await _unitOfWork.expatDocumentRepository.GetExpatDocumentslistForAdmin(employeeId, searchquery, companyId, token);

                if (expatDocuments == null || !expatDocuments.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No expat documents found for the specified employee."
                    });
                }

                // Return the employee list in JSON format
                return Ok(new
                {
                    success = true,
                    data = expatDocuments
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

        [HttpPost]
        public async Task<IActionResult> SaveEmployeeList([FromBody] List<EmpListUploadDto> employeeDtos, CancellationToken token)
        {
            if (employeeDtos == null || !employeeDtos.Any())
            {
                return BadRequest("The employee list has some issues. Please recheck the Excel data again, and note that the date of birth is required for all employees.");
            }
            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest("Company ID or User ID not found in claims.");
                }

                // Fetch existing employees to determine which ones to update
                var employeeCodes = employeeDtos.Select(dto => dto.EmployeeCode).ToList();
                var existingEmployees = await _unitOfWork.employeeRepository.GetEmployeesByCodesAsync(employeeCodes, companyId, token);

                foreach (var dto in employeeDtos)
                {
                    // Helper method to ensure UTC or null
                    static DateTime? EnsureUtc(DateTime? date) =>
                        date.HasValue ? DateTime.SpecifyKind(date.Value.ToUniversalTime(), DateTimeKind.Utc) : null;

                    // Convert DateTime fields to UTC only if provided
                    if (dto.JoiningDate.HasValue)
                        dto.JoiningDate = EnsureUtc(dto.JoiningDate);
                    if (dto.DOB.HasValue)
                        dto.DOB = EnsureUtc(dto.DOB);
                    if (dto.PassportIssueDate.HasValue)
                        dto.PassportIssueDate = EnsureUtc(dto.PassportIssueDate);
                    if (dto.IncrementDate.HasValue)
                        dto.IncrementDate = EnsureUtc(dto.IncrementDate);
                    if (dto.ConfirmationDate.HasValue)
                        dto.ConfirmationDate = EnsureUtc(dto.ConfirmationDate);
                    if (dto.PromotionDate.HasValue)
                        dto.PromotionDate = EnsureUtc(dto.PromotionDate);

                    // Handle ProbationEndDate
                    if (dto.ProbationEndDate.HasValue)
                    {
                        dto.ProbationEndDate = EnsureUtc(dto.ProbationEndDate);
                    }
                    else if (dto.JoiningDate.HasValue && !existingEmployees.ContainsKey(dto.EmployeeCode))
                    {
                        // Calculate ProbationEndDate only for new employees
                        var company = await _unitOfWork.companyRepository.GetByIdAsync(companyId, token);
                        if (company != null && int.TryParse(company.ProbationMonth, out int probationMonths) && probationMonths > 0)
                        {
                            var calculatedEndDate = dto.JoiningDate.Value.AddMonths(probationMonths);
                            dto.ProbationEndDate = DateTime.SpecifyKind(calculatedEndDate, DateTimeKind.Utc);
                        }
                    }

                    // Validate DateTime Kind (for debugging)
                    foreach (var prop in dto.GetType().GetProperties().Where(p => p.PropertyType == typeof(DateTime?) || p.PropertyType == typeof(DateTime)))
                    {
                        var value = prop.GetValue(dto) as DateTime?;
                        if (value.HasValue && value.Value.Kind != DateTimeKind.Utc)
                        {
                            throw new ArgumentException($"DateTime property {prop.Name} has Kind={value.Value.Kind}, expected UTC.");
                        }
                    }

                    if (string.IsNullOrWhiteSpace(dto.EmployeeCode) || dto.EmployeeCode == "N/A")
                    {
                        var doctypeId = _unitOfWork.docTypeRepository.GetAll()
                            .Where(x => x.DocType == "Employee")
                            .Select(x => x.Id)
                            .FirstOrDefault();

                        var docPrefix = _unitOfWork.documentPrefixRepository.GetAll()
                            .Where(x => x.CompanyId == companyId && x.DocTypeId == doctypeId)
                            .FirstOrDefault();

                        dto.EmployeeCode = GetDocprefixCode(doctypeId);
                    }

                    // Department
                    dto.Department = string.IsNullOrEmpty(dto.Department) ? "N/A" : dto.Department.Trim();
                    dto.DepartmentId = await _unitOfWork.departmentRepository
                        .GetOrCreateDepartmentIdAsync(dto.Department, companyId, token);

                    // Designation (depends on DepartmentId)
                    dto.Designation = string.IsNullOrEmpty(dto.Designation) ? "N/A" : dto.Designation.Trim();
                    dto.DesignationId = await _unitOfWork.designationRepository
                        .GetOrCreateDesignationIdAsync(dto.Designation, companyId, dto.DepartmentId, token);

                    // Section
                    dto.Section = string.IsNullOrEmpty(dto.Section) ? "N/A" : dto.Section.Trim();
                    dto.SectionId = await _unitOfWork.sectionRepository
                        .GetOrCreateSectionIdAsync(dto.Section, companyId, token);

                    // SubSection (depends on SectionId)
                    dto.SubSection = string.IsNullOrEmpty(dto.SubSection) ? "N/A" : dto.SubSection.Trim();
                    dto.SubSectionId = await _unitOfWork.subSectionRepository
                        .GetOrCreateSubSectionIdAsync(dto.SubSection, companyId, dto.SectionId, token);

                    // Line
                    dto.Line = string.IsNullOrEmpty(dto.Line) ? "N/A" : dto.Line.Trim();
                    dto.LineId = await _unitOfWork.lineRepository
                        .GetOrCreateLineIdAsync(dto.Line, companyId, token);

                    // Floor
                    dto.Floor = string.IsNullOrEmpty(dto.Floor) ? "N/A" : dto.Floor.Trim();
                    dto.FloorId = await _unitOfWork.floorRepository
                        .GetOrCreateFloorIdAsync(dto.Floor, companyId, token);

                    // Unit
                    dto.Unit = string.IsNullOrEmpty(dto.Unit) ? "N/A" : dto.Unit.Trim();
                    dto.UnitId = await _unitOfWork.unitRepository
                        .GetOrCreateUnitIdAsync(dto.Unit, companyId, token);

                    // Shift
                    dto.Shift = string.IsNullOrEmpty(dto.Shift) ? "N/A" : dto.Shift.Trim();
                    dto.ShiftId = await _unitOfWork.shiftRepository
                        .GetOrCreateShiftIdAsync(dto.Shift, companyId, token);

                    // ParentEmployeeName → Look up by code
                    dto.ParentEmployeeName = string.IsNullOrEmpty(dto.ParentEmployeeName) ? "N/A" : dto.ParentEmployeeName.Trim();
                    if (dto.ParentEmployeeName == "N/A")
                    {
                        dto.ParentEmployeeName = null;
                    }
                    else
                    {
                        dto.ParentEmployeeName = await _unitOfWork.employeeRepository
                            .GetEmployeeIdByCodeAsync(dto.ParentEmployeeName, companyId, token);
                    }

                    // EmployeeType
                    dto.EmployeeType = string.IsNullOrEmpty(dto.EmployeeType) ? "N/A" : dto.EmployeeType.Trim();
                    dto.EmployeeType = await _unitOfWork.variableRepository
                        .GetOrCreateVariableValueAsync("Employee Type", dto.EmployeeType, companyId, token);

                    // Gender
                    dto.Gender = string.IsNullOrEmpty(dto.Gender) ? "N/A" : dto.Gender.Trim();
                    dto.Gender = await _unitOfWork.variableRepository
                        .GetOrCreateVariableValueAsync("Gender", dto.Gender, companyId, token);

                    // Religion
                    dto.Religion = string.IsNullOrEmpty(dto.Religion) ? "N/A" : dto.Religion.Trim();
                    dto.Religion = await _unitOfWork.variableRepository
                        .GetOrCreateVariableValueAsync("Religion", dto.Religion, companyId, token);

                    // Marital Status
                    dto.MeritalStatus = string.IsNullOrEmpty(dto.MeritalStatus) ? "N/A" : dto.MeritalStatus.Trim();
                    dto.MeritalStatus = await _unitOfWork.variableRepository
                        .GetOrCreateVariableValueAsync("Marital Status", dto.MeritalStatus, companyId, token);

                    // Ensure EmpStatus is only "Probation" or "Confirmed". Anything else → Probation.
                    if (dto.EmpStatus == "Confirmed" || dto.EmpStatus == "Probation")
                    {
                        // Keep the given valid status
                    }
                    else
                    {
                        // Invalid or empty → default to "Probation"
                        dto.EmpStatus = "Probation";
                    }
                }

                // Save or update employees - Capture the returned lists
                var (addedEmployees, updatedEmployees) = await _unitOfWork.employeeRepository.AddOrUpdateEmployeesAsync(employeeDtos, userId, companyId, token);

                // Save changes immediately to generate IDs for new employees
                await _unitOfWork.SaveAsync(token);

                // -------------------------------------------------------------
                // NEW LOGIC: Triggers after Save
                // -------------------------------------------------------------

                // 1. For Newly Created Employees: Approval Flow AND Weekdays
                if (addedEmployees != null && addedEmployees.Any())
                {
                    foreach (var emp in addedEmployees)
                    {
                        await GenerateApprovalFlowInternalAsync(emp.Id);
                        await GenerateEmployeeWeekdaysInternalAsync(emp.Id);
                    }
                }

                // 2. For Updated (Edit) Employees: Approval Flow ONLY
                if (updatedEmployees != null && updatedEmployees.Any())
                {
                    foreach (var emp in updatedEmployees)
                    {
                        await GenerateApprovalFlowInternalAsync(emp.Id);
                    }
                }
                // -------------------------------------------------------------

                return Ok(new { Message = "Employee list saved or updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Error saving employee list", Error = ex.Message });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetEmployeeResources(string employeeId, string designationId, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                var employeeResources = await _unitOfWork.empResourcesRepository.GetEmployeeResourcesAsync(employeeId, designationId, companyId, userId, token);

                return Ok(employeeResources);
            }
            catch (Exception)
            {
                throw;
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> SaveEmpResources([FromForm] List<EmpResourceDto> models, CancellationToken token)
        //{
        //    if (models == null || !models.Any())
        //    {
        //        return BadRequest(new { error = true, message = "Invalid employee resource data" });
        //    }

        //    var companyId = User.GetCompanyId();
        //    var userId = User.GetUserId();

        //    if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        //    {
        //        return BadRequest(new { error = true, message = "Company or user information is missing" });
        //    }

        //    try
        //    {
        //        // Process and validate files
        //        foreach (var model in models)
        //        {
        //            if (string.IsNullOrEmpty(model.ResourceName))
        //            {
        //                return BadRequest(new { error = true, message = "Resource Name is required" });
        //            }

        //            // Only require file for new employee resources
        //            if (string.IsNullOrEmpty(model.Id) && model.File == null)
        //            {
        //                return BadRequest(new { error = true, message = "Document is required for new employee resources" });
        //            }

        //            // Process file if provided
        //            if (model.File != null)
        //            {
        //                string folder = "Media/EmpResources";
        //                model.DocumentFilePath = _fileService.FileUploadProcessing(model.File, folder);
        //            }
        //        }

        //        await _unitOfWork.empResourcesRepository.AddOrUpdateRangeAsync(models, companyId, userId, token);

        //        return Ok(new { error = false, message = "Employee resources saved successfully" });
        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        return BadRequest(new { error = true, message = ex.Message });
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception
        //        return StatusCode(500, new { error = true, message = "An error occurred while saving employee resources" });
        //    }
        //}


        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SaveEmpResources([FromForm] List<EmpResourceDto> models, CancellationToken token)
        {
            if (models == null || !models.Any())
            {
                return BadRequest(new { error = true, message = "Invalid employee resource data" });
            }

            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
            {
                return BadRequest(new { error = true, message = "Company or user information is missing" });
            }

            try
            {
                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;
                bool isUpdate = models.Any(m => !string.IsNullOrEmpty(m.Id));

                if (isUpdate)
                {
                    // Update case — existing employee resources 
                    var existingResources = new List<EmpResource>();

                    foreach (var model in models)
                    {
                        if (!string.IsNullOrEmpty(model.Id))
                        {
                            var existing = await _unitOfWork.empResourcesRepository.GetByIdAsync(model.Id, token);
                            if (existing != null)
                            {
                                existingResources.Add(existing);
                            }
                        }
                    }

                    // deep copy for old values
                    oldDetached = existingResources.Select(r => JsonSerializer.Deserialize<EmpResource>(
                        JsonSerializer.Serialize(r, jsonOptions), jsonOptions
                    )).ToList();
                }

                
                foreach (var model in models)
                {
                    if (string.IsNullOrEmpty(model.ResourceName))
                    {
                        return BadRequest(new { error = true, message = "Resource Name is required" });
                    }

                    // Only require file for new employee resources
                    if (string.IsNullOrEmpty(model.Id) && model.File == null)
                    {
                        return BadRequest(new { error = true, message = "Document is required for new employee resources" });
                    }

                    // Process file if provided
                    if (model.File != null)
                    {
                        string folder = "Media/EmpResources";
                        model.DocumentFilePath = _fileService.FileUploadProcessing(model.File, folder);
                    }
                }

                await _unitOfWork.empResourcesRepository.AddOrUpdateRangeAsync(models, companyId, userId, token);

               
                var newDetached = models.Select(m => new
                {
                    Id = m.Id,
                    EmployeeId = m.EmployeeId,
                    ResourceName = m.ResourceName,
                    Description = m.Description,
                    OnboardingTask = m.OnboardingTask,
                    DocumentFilePath = m.DocumentFilePath
                }).ToList();

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "EmpResource",
                    action: isUpdate ? "Update" : "Create",
                    oldValues: isUpdate ? oldDetached : null,
                    newValues: newDetached,
                    changedColumns: $"CompanyId: {companyId ?? "N/A"} | Resources Count: {models.Count}"
                );

                return Ok(new { error = false, message = "Employee resources saved successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = true, message = ex.Message });
            }
            catch (Exception ex)
            {
                // Log the exception
                return StatusCode(500, new { error = true, message = "An error occurred while saving employee resources" });
            }
        }


        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeletEmpResource(string resourceid, CancellationToken token)
        {
            try
            {
                // Fetch the existing resource for audit
                var existingResource = await _unitOfWork.empResourcesRepository.GetByIdAsync(resourceid, token);
                if (existingResource == null)
                {
                    return NotFound(new { success = "0", msg = "Resource not found" });
                }

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // old values capture (deep copy)
                var oldDetached = JsonSerializer.Deserialize<EmpResource>(
                    JsonSerializer.Serialize(existingResource, jsonOptions), jsonOptions
                );

                
                await _unitOfWork.empResourcesRepository.SoftDeleteAsync(resourceid);
                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "EmpResource",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"ResourceId: {resourceid} | EmployeeId: {existingResource.EmployeeId ?? "N/A"} | ResourceName: {existingResource.ResourceName ?? "N/A"}"
                );

                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SaveEmpContactInfo([FromForm] EmpContactInfoDto model, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                string photoUrl = null;
                string attachmentUrl = null;
                EmpContactInfo contactInfo;

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;

                // Check if we're updating an existing record
                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Fetch the existing contact information by Id
                    contactInfo = await _unitOfWork.empContactInfoRepository.GetByIdAsync(model.Id, token);
                    if (contactInfo == null)
                    {
                        return NotFound(new { error = true, message = "Contact info not found" });
                    }

                    // old values capture 
                    oldDetached = JsonSerializer.Deserialize<EmpContactInfo>(
                        JsonSerializer.Serialize(contactInfo, jsonOptions), jsonOptions
                    );

                    // Handle photo upload
                    if (model.Photo != null)
                    {
                        string folder = "Media/EmployeeContactAttachments";
                        photoUrl = _fileService.FileUploadProcessing(model.Photo, folder);
                        // Delete old photo if it exists and is different
                        if (!string.IsNullOrEmpty(contactInfo.PhotoPath) &&
                            !string.Equals(contactInfo.PhotoPath, photoUrl, StringComparison.OrdinalIgnoreCase))
                        {
                            _fileService.DeleteFile(contactInfo.PhotoPath);
                        }
                    }
                    else
                    {
                        // Retain existing photo
                        photoUrl = contactInfo.PhotoPath;
                    }

                    // Handle attachment upload
                    if (model.Attachment != null)
                    {
                        string folder = "Media/EmployeeContactAttachments";
                        attachmentUrl = _fileService.FileUploadProcessing(model.Attachment, folder);
                        // Delete old attachment if it exists and is different
                        if (!string.IsNullOrEmpty(contactInfo.AttachmentPath) &&
                            !string.Equals(contactInfo.AttachmentPath, attachmentUrl, StringComparison.OrdinalIgnoreCase))
                        {
                            _fileService.DeleteFile(contactInfo.AttachmentPath);
                        }
                    }
                    else
                    {
                        // Retain existing attachment
                        attachmentUrl = contactInfo.AttachmentPath;
                    }

                    // Update existing contact info
                    contactInfo.PhotoPath = photoUrl;
                    contactInfo.AttachmentPath = attachmentUrl;
                    contactInfo.FirstName = model.FirstName;
                    contactInfo.LastName = model.LastName;
                    contactInfo.Occupation = model.Occupation;
                    contactInfo.DoB = model.DoB;
                    contactInfo.Relationship = model.Relationship;
                    contactInfo.Alive = model.Alive;
                    contactInfo.Age = model.Age;
                    contactInfo.PhoneNumber = model.PhoneNumber;
                    contactInfo.Address = model.Address;
                    contactInfo.IsPrimaryNominee = model.IsPrimaryNominee;
                    contactInfo.IsNominee = model.IsNominee;
                    contactInfo.IsEmergencyContact = model.IsEmergencyContact;
                    contactInfo.IsPrimaryEmergencyContact = model.IsPrimaryEmergencyContact;
                    contactInfo.EmployeeId = model.EmployeeId;

                    await _unitOfWork.empContactInfoRepository.EditAsync(contactInfo);
                }
                else
                {
                    // Handle photo upload for new record
                    if (model.Photo != null)
                    {
                        string folder = "Media/EmployeeContactAttachments";
                        photoUrl = _fileService.FileUploadProcessing(model.Photo, folder);
                    }

                    // Handle attachment upload for new record
                    if (model.Attachment != null)
                    {
                        string folder = "Media/EmployeeContactAttachments";
                        attachmentUrl = _fileService.FileUploadProcessing(model.Attachment, folder);
                    }

                    // Create new contact info
                    contactInfo = new EmpContactInfo
                    {
                        Id = Guid.NewGuid().ToString(),
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        EmployeeId = model.EmployeeId,
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        Occupation = model.Occupation,
                        DoB = model.DoB,
                        Relationship = model.Relationship,
                        Alive = model.Alive,
                        Age = model.Age,
                        PhoneNumber = model.PhoneNumber,
                        Address = model.Address,
                        IsPrimaryNominee = model.IsPrimaryNominee,
                        IsNominee = model.IsNominee,
                        IsPrimaryEmergencyContact = model.IsPrimaryEmergencyContact,
                        IsEmergencyContact = model.IsEmergencyContact,
                        PhotoPath = photoUrl,
                        AttachmentPath = attachmentUrl
                    };

                    await _unitOfWork.empContactInfoRepository.AddAsync(contactInfo);
                }

                await _unitOfWork.SaveAsync(token);

                
                var newDetached = new
                {
                    Id = contactInfo.Id,
                    EmployeeId = contactInfo.EmployeeId,
                    FirstName = contactInfo.FirstName,
                    LastName = contactInfo.LastName,
                    Occupation = contactInfo.Occupation,
                    DoB = contactInfo.DoB,
                    Relationship = contactInfo.Relationship,
                    Alive = contactInfo.Alive,
                    Age = contactInfo.Age,
                    PhoneNumber = contactInfo.PhoneNumber,
                    Address = contactInfo.Address,
                    IsPrimaryNominee = contactInfo.IsPrimaryNominee,
                    IsNominee = contactInfo.IsNominee,
                    IsEmergencyContact = contactInfo.IsEmergencyContact,
                    IsPrimaryEmergencyContact = contactInfo.IsPrimaryEmergencyContact,
                    PhotoPath = contactInfo.PhotoPath,
                    AttachmentPath = contactInfo.AttachmentPath
                };

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "EmpContactInfo",
                    action: string.IsNullOrEmpty(model.Id) ? "Create" : "Update",
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"EmployeeId: {contactInfo.EmployeeId ?? "N/A"} | FirstName: {contactInfo.FirstName ?? "N/A"}"
                );

                return Ok(new { error = false, message = $"Contact info {(string.IsNullOrEmpty(model.Id) ? "saved" : "updated")} successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = true,
                    message = "An error occurred while saving the contact info",
                    details = ex.Message
                });
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetEmpContactInfoList(CancellationToken token, string fromDate = "", string employeeId = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
        {
            try
            {
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                if (string.IsNullOrEmpty(employeeId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Employee ID found for the current user."
                    });
                }

                var empContactList = await _unitOfWork.empContactInfoRepository.GetEmpContactInfoListAsync(searchquery, companyId, employeeId, token, page, (int)size);

                if (empContactList == null || !empContactList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employee contact info found for the specified Company ID and Employee ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.empContactInfoRepository.GetTotalEmpContactInfoCountAsync(searchquery, companyId, employeeId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Json(new
                {
                    success = true,
                    data = empContactList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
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

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteFamilyInfo(string familyInfoid, CancellationToken token)
        {
            try
            {
                // Fetch the existing family info record for audit
                var existingFamilyInfo = await _unitOfWork.empContactInfoRepository.GetByIdAsync(familyInfoid, token);

                if (existingFamilyInfo == null)
                {
                    return NotFound(new { success = "0", msg = "Family info not found" });
                }

                // Audit logging setup
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // old values capture
                var oldDetached = JsonSerializer.Deserialize<EmpContactInfo>(
                    JsonSerializer.Serialize(existingFamilyInfo, jsonOptions), jsonOptions
                );

                
                await _unitOfWork.empContactInfoRepository.SoftDeleteAsync(familyInfoid);
                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "EmpContactInfo",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"FamilyInfoId: {familyInfoid} | EmployeeId: {existingFamilyInfo.EmployeeId ?? "N/A"} | FirstName: {existingFamilyInfo.FirstName ?? "N/A"}"
                );

                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<EmpDocumentViewModel>>> GetEmployeeDocumentsData(string designationId, string employeeId, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                var documentData = await _unitOfWork.empDocumentRepository
                    .GetEmployeeDocumentsAsync(employeeId, designationId, companyId, userId, token);

                return Ok(documentData);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> SaveEmpDocuments([FromForm] List<EmpDocumentDto> models, CancellationToken token)
        //{
        //    if (models == null)
        //    {
        //        return BadRequest(new { error = true, message = "Invalid employee document data" });
        //    }

        //    var companyId = User.GetCompanyId();
        //    var userId = User.GetUserId();

        //    if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        //    {
        //        return BadRequest(new { error = true, message = "Company or user information is missing" });
        //    }

        //    try
        //    {
        //        foreach (var model in models)
        //        {
        //            var existingDocument = await _unitOfWork.empDocumentRepository.GetEmpDocumentByIdAsync(model.Id, token);

        //            // Retain existing file path if no new file is uploaded
        //            if (model.File == null && existingDocument != null)
        //            {
        //                model.DocumentPath = existingDocument.DocumentPath;
        //            }
        //            else if (model.File != null)
        //            {
        //                // Handle file upload
        //                string folder = "Media/EmployeeDocuments";
        //                model.DocumentPath = _fileService.FileUploadProcessing(model.File, folder);

        //                // Delete old file if file path changes
        //                if (existingDocument != null && !string.IsNullOrEmpty(existingDocument.DocumentPath) &&
        //                    !string.Equals(existingDocument.DocumentPath, model.DocumentPath, StringComparison.OrdinalIgnoreCase))
        //                {
        //                    _fileService.DeleteFile(existingDocument.DocumentPath);
        //                }
        //            }
        //        }

        //        // Call repository to add or update the records
        //        await _unitOfWork.empDocumentRepository.AddOrUpdateRangeAsync(models, companyId, userId, token);

        //        return Ok(new { error = false, message = "Employee documents saved successfully" });
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception if necessary
        //        return StatusCode(500, new { error = true, message = "An error occurred while saving employee documents" });
        //    }
        //}

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SaveEmpDocuments([FromForm] List<EmpDocumentDto> models, CancellationToken token)
        {
            if (models == null)
            {
                return BadRequest(new { error = true, message = "Invalid employee document data" });
            }

            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
            {
                return BadRequest(new { error = true, message = "Company or user information is missing" });
            }

            try
            {
                
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;
                bool isUpdate = models.Any(m => !string.IsNullOrEmpty(m.Id));

                if (isUpdate)
                {
                   
                    var existingDocs = new List<EmpDocument>();

                    foreach (var model in models)
                    {
                        if (!string.IsNullOrEmpty(model.Id))
                        {
                            var existing = await _unitOfWork.empDocumentRepository.GetEmpDocumentByIdAsync(model.Id, token);
                            if (existing != null)
                            {
                                existingDocs.Add(existing);
                            }
                        }
                    }

                    
                    oldDetached = existingDocs.Select(doc => JsonSerializer.Deserialize<EmpDocument>(
                        JsonSerializer.Serialize(doc, jsonOptions), jsonOptions
                    )).ToList();
                }

                
                foreach (var model in models)
                {
                    var existingDocument = await _unitOfWork.empDocumentRepository.GetEmpDocumentByIdAsync(model.Id, token);

                    // Retain existing file path if no new file is uploaded
                    if (model.File == null && existingDocument != null)
                    {
                        model.DocumentPath = existingDocument.DocumentPath;
                    }
                    else if (model.File != null)
                    {
                        // Handle file upload
                        string folder = "Media/EmployeeDocuments";
                        model.DocumentPath = _fileService.FileUploadProcessing(model.File, folder);

                        // Delete old file if file path changes
                        if (existingDocument != null && !string.IsNullOrEmpty(existingDocument.DocumentPath) &&
                            !string.Equals(existingDocument.DocumentPath, model.DocumentPath, StringComparison.OrdinalIgnoreCase))
                        {
                            _fileService.DeleteFile(existingDocument.DocumentPath);
                        }
                    }
                }

                // Call repository to add or update the records
                await _unitOfWork.empDocumentRepository.AddOrUpdateRangeAsync(models, companyId, userId, token);

                
                var newDetached = models.Select(m => new
                {
                    Id = m.Id,
                    EmployeeId = m.EmployeeId,
                    DocumentName = m.DocumentName,
                    //DocumentType = m.DocumentType,
                    DocumentPath = m.DocumentPath,
                    
                }).ToList();

                
                await InsertIntoAuditLog(
                    tableName: "EmpDocument",
                    action: isUpdate ? "Update" : "Create",
                    oldValues: isUpdate ? oldDetached : null,
                    newValues: newDetached,
                    changedColumns: $"EmployeeId: {models.FirstOrDefault()?.EmployeeId ?? "N/A"} | Documents Count: {models.Count}"
                );

                return Ok(new { error = false, message = "Employee documents saved successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception if necessary
                return StatusCode(500, new { error = true, message = "An error occurred while saving employee documents", detail = ex.Message });
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SaveQuickEmployee([FromBody] QuickCreateEmpDTO model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Employee data" });
            }

            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId))
            {
                return Unauthorized(new { error = true, message = "Company ID not found" });
            }

            try
            {
                
                if (string.IsNullOrWhiteSpace(model.EmployeeCode) || model.EmployeeCode == "N/A")
                {
                    var doctypeId = _unitOfWork.docTypeRepository.GetAll()
                        .Where(x => x.DocType == "Employee")
                        .Select(x => x.Id)
                        .FirstOrDefault();

                    if (doctypeId == null)
                        return Ok(new { error = true, message = "Document type for Employee not configured." });

                    var docPrefix = _unitOfWork.documentPrefixRepository.GetAll()
                        .Where(x => x.CompanyId == companyId && x.DocTypeId == doctypeId)
                        .FirstOrDefault();

                    if (docPrefix == null)
                        return Ok(new { error = true, message = "Document prefix not configured." });

                    model.EmployeeCode = GetDocprefixCode(doctypeId);
                }
                else
                {
                    var isEmployeeCodeExists = await _unitOfWork.employeeRepository
                        .IsEmployeeCodeExistsUnderCompanyAsync(model.EmployeeCode, model.CompanyId);

                    if (isEmployeeCodeExists)
                        return Ok(new { error = true, message = "Employee Code must be unique." });
                }

               
                var employee = new Employee
                {
                    Id = model.Id ?? Guid.NewGuid().ToString(),
                    CompanyId = model.CompanyId,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    EmployeeCode = model.EmployeeCode,
                    EmployeeType = model.EmployeeType,
                    FingerId = model.FingerId,
                    JoiningDate = model.JoiningDate,
                    DOB = model.DOB,
                    Gender = model.Gender,
                    Religion = model.Religion,
                    DepartmentId = model.DepartmentId,
                    DesignationId = model.DesignationId,
                    SectionId = model.SectionId,
                    LineId = model.LineId,
                    FloorId = model.FloorId,
                    ShiftId = model.ShiftId,
                    UnitId = await _unitOfWork.unitRepository.GetOrCreateUnitIdAsync("N/A", model.CompanyId, token),
                    SubSectionId = await _unitOfWork.subSectionRepository.GetOrCreateSubSectionIdAsync("N/A", model.CompanyId, model.SectionId, token),

                    // Defaults / placeholders
                    IsActive = true,
                    EmpStatus = "Probation",
                    IsExpat = false,
                    PassportIssueDate = DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc),
                    IncrementDate = DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc),
                    ConfirmationDate = DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc),
                    PromotionDate = DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc),
                };

               
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                Employee? oldEmployeeDetached = null;
                bool isUpdate = !string.IsNullOrEmpty(model.Id);
                bool isCreate = !isUpdate;

                
                if (isUpdate)
                {
                    var existing = await _unitOfWork.employeeRepository.GetByIdAsync(model.Id, token);
                    if (existing == null)
                    {
                        return NotFound(new { error = true, message = "Employee not found" });
                    }

                    // Capture old state for audit
                    oldEmployeeDetached = JsonSerializer.Deserialize<Employee>(
                        JsonSerializer.Serialize(existing, jsonOptions),
                        jsonOptions
                    );

                    // Overwrite changeable fields (you can add more logic here)
                    existing.FirstName = employee.FirstName;
                    existing.LastName = employee.LastName;
                    existing.EmployeeCode = employee.EmployeeCode;
                    existing.EmployeeType = employee.EmployeeType;
                    existing.FingerId = employee.FingerId;
                    existing.JoiningDate = employee.JoiningDate;
                    existing.DOB = employee.DOB;
                    existing.Gender = employee.Gender;
                    existing.Religion = employee.Religion;
                    existing.DepartmentId = employee.DepartmentId;
                    existing.DesignationId = employee.DesignationId;
                    existing.SectionId = employee.SectionId;
                    existing.LineId = employee.LineId;
                    existing.FloorId = employee.FloorId;
                    existing.ShiftId = employee.ShiftId;
                    existing.UnitId = employee.UnitId;
                    existing.SubSectionId = employee.SubSectionId;

                    existing.DateUpdated = DateTime.UtcNow;
                    existing.UpdateByUserId = userId;

                    // Use the existing entity for save
                    employee = existing;
                }
                else
                {
                    // CREATE
                    employee.CreatedByUserId = userId;
                    employee.DateAdded = DateTime.UtcNow;
                }

                
                if (isUpdate)
                {
                    await _unitOfWork.employeeRepository.EditAsync(employee);
                }
                else
                {
                    await _unitOfWork.employeeRepository.AddAsync(employee);
                }

                await _unitOfWork.SaveAsync(token);

                
                if (isCreate)
                {
                    await GenerateApprovalFlowInternalAsync(employee.Id);
                    await GenerateEmployeeWeekdaysInternalAsync(employee.Id);
                }

                
                var newDetached = JsonSerializer.Deserialize<Employee>(
                    JsonSerializer.Serialize(employee, jsonOptions),
                    jsonOptions
                );

               
                string auditAction = isCreate ? "Create" : "Update";

                await InsertIntoAuditLog(
                    tableName: "Employee",
                    action: auditAction,
                    oldValues: isUpdate ? oldEmployeeDetached : null,
                    newValues: newDetached,
                    changedColumns: $"EmployeeCode: {employee.EmployeeCode} | Name: {employee.FirstName} {employee.LastName}"
                );


                return Ok(new
                {
                    error = false,
                    id = employee.Id,
                    message = isCreate ? "Employee created successfully" : "Employee updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = true,
                    message = "An error occurred while saving the employee",
                    detail = ex.Message
                });
            }
        }


        #region ColumnFilter

        //[AllowAnonymous]
        //[HttpPost]
        //public async Task<IActionResult> ColumnFilterCreation([FromBody] ColumnFilterRequest request, CancellationToken token)
        //{
        //    try
        //    {
        //        //fahad
        //        var ComId = User.GetCompanyId();
        //        var UserId = User.GetUserId();

        //        var columnFilter = _unitOfWork.columnFilterRepository.GetAll().Where(x => x.CreatedByUserId == UserId && x.ListName == request.type && x.CompanyId == ComId).FirstOrDefault();

        //        if (columnFilter == null)
        //        {
        //            var model = new ColumnFilterModel();
        //            model.ListName = request.type;
        //            model.KeyValue = request.keyValue;
        //            model.CompanyId = ComId;
        //            model.CreatedByUserId = UserId;

        //            await _unitOfWork.columnFilterRepository.AddAsync(model);
        //            await _unitOfWork.SaveAsync(token);
        //        }
        //        else
        //        {
        //            columnFilter.ListName = request.type;
        //            columnFilter.KeyValue = request.keyValue;
        //            columnFilter.CompanyId = ComId;
        //            columnFilter.UpdateByUserId = UserId;
        //            columnFilter.DateUpdated = DateTime.UtcNow;

        //            await _unitOfWork.columnFilterRepository.EditAsync(columnFilter);
        //            await _unitOfWork.SaveAsync(token);
        //        }



        //        return Json(new { Success = 1, ex = "Data saved Successfully" });
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}



        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> ColumnFilterCreation([FromBody] ColumnFilterRequest request, CancellationToken token)
        {
            try
            {
                var ComId = User.GetCompanyId();
                var UserId = User.GetUserId();

                // Audit logging setup 
                var jsonOptions = new System.Text.Json.JsonSerializerOptions
                {
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;
                bool isUpdate = false;

                var columnFilter = _unitOfWork.columnFilterRepository.GetAll()
                    .Where(x => x.CreatedByUserId == UserId && x.ListName == request.type && x.CompanyId == ComId)
                    .FirstOrDefault();

                if (columnFilter != null)
                {
                    isUpdate = true;

                    // old values capture (deep copy)
                    oldDetached = System.Text.Json.JsonSerializer.Deserialize<ColumnFilterModel>(
                        System.Text.Json.JsonSerializer.Serialize(columnFilter, jsonOptions), jsonOptions
                    );
                }

                if (columnFilter == null)
                {
                    var model = new ColumnFilterModel();
                    model.ListName = request.type;
                    model.KeyValue = request.keyValue;
                    model.CompanyId = ComId;
                    model.CreatedByUserId = UserId;

                    await _unitOfWork.columnFilterRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);

                    
                    var newDetached = System.Text.Json.JsonSerializer.Deserialize<ColumnFilterModel>(
                        System.Text.Json.JsonSerializer.Serialize(model, jsonOptions), jsonOptions
                    );

                    await InsertIntoAuditLog(
                        tableName: "ColumnFilter",
                        action: "Create",
                        oldValues: null,
                        newValues: newDetached,
                        changedColumns: $"ListName: {request.type ?? "N/A"} | CompanyId: {ComId ?? "N/A"}"
                    );
                }
                else
                {
                    columnFilter.ListName = request.type;
                    columnFilter.KeyValue = request.keyValue;
                    columnFilter.CompanyId = ComId;
                    columnFilter.UpdateByUserId = UserId;
                    columnFilter.DateUpdated = DateTime.UtcNow;

                    await _unitOfWork.columnFilterRepository.EditAsync(columnFilter);
                    await _unitOfWork.SaveAsync(token);

                    
                    var newDetached = System.Text.Json.JsonSerializer.Deserialize<ColumnFilterModel>(
                        System.Text.Json.JsonSerializer.Serialize(columnFilter, jsonOptions), jsonOptions
                    );

                    await InsertIntoAuditLog(
                        tableName: "ColumnFilter",
                        action: "Update",
                        oldValues: oldDetached,
                        newValues: newDetached,
                        changedColumns: $"ListName: {request.type ?? "N/A"} | CompanyId: {ComId ?? "N/A"}"
                    );
                }

                return Json(new { Success = 1, ex = "Data saved Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }
        [AllowAnonymous]
        public IActionResult GetFilteredColumn(string type)
        {
            var ComId = User.GetCompanyId();
            var UserId = User.GetUserId();

            var columnFilter = _unitOfWork.columnFilterRepository.GetAll().Where(x => x.CreatedByUserId == UserId && x.ListName == type && x.CompanyId == ComId).FirstOrDefault();

            if (columnFilter == null)
            {
                return Json(new { Success = 0 });
            }
            else
            {
                return Json(new { Success = 1, data = columnFilter });
            }
        }

        //[AllowAnonymous]
        //[HttpGet]
        //public JsonResult DeleteColumnFilter(ColumnFilterRemove Filter, CancellationToken token)
        //{
        //    try
        //    {

        //        var ComId = User.GetCompanyId();
        //        var UserId = User.GetUserId();

        //        var columnFilter = _unitOfWork.columnFilterRepository.GetAll().Where(x => x.CreatedByUserId == UserId && x.ListName == Filter.type && x.CompanyId == ComId).FirstOrDefault();

        //        if (columnFilter != null)
        //        {
        //            columnFilter.ListName = Filter.type;

        //            _unitOfWork.columnFilterRepository.Remove(columnFilter);
        //            _unitOfWork.SaveAsync(token);
        //            return Json(new { success = "1", msg = "Deleted Successfully" });
        //        }

        //        return Json(new { success = "0", msg = "No items found to delete." });

        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = "0", msg = "No items found to delete." }); //msg = ex.ToString()
        //        throw ex;
        //    }
        //}

        [AllowAnonymous]
        [HttpGet]
        public async Task<JsonResult> DeleteColumnFilter(ColumnFilterRemove Filter, CancellationToken token)
        {
            try
            {
                var ComId = User.GetCompanyId();
                var UserId = User.GetUserId();

                var columnFilter = _unitOfWork.columnFilterRepository.GetAll()
                    .Where(x => x.CreatedByUserId == UserId && x.ListName == Filter.type && x.CompanyId == ComId)
                    .FirstOrDefault();

                if (columnFilter == null)
                {
                    return Json(new { success = "0", msg = "No items found to delete." });
                }

                // Audit logging setup — আগের সব delete action-এর মতোই
                var jsonOptions = new System.Text.Json.JsonSerializerOptions
                {
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                };

                // old values capture (deep copy)
                var oldDetached = System.Text.Json.JsonSerializer.Deserialize<ColumnFilterModel>(
                    System.Text.Json.JsonSerializer.Serialize(columnFilter, jsonOptions), jsonOptions
                );

                // তোমার আসল লজিক — একদম অপরিবর্তিত
                columnFilter.ListName = Filter.type;
                _unitOfWork.columnFilterRepository.Remove(columnFilter);
                await _unitOfWork.SaveAsync(token);

                // Audit log insert — আগের স্টাইলে (Delete)
                await InsertIntoAuditLog(
                    tableName: "ColumnFilter",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"ListName: {Filter.type ?? "N/A"} | CompanyId: {ComId ?? "N/A"} | CreatedByUserId: {UserId ?? "N/A"}"
                );

                return Json(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = "0", msg = "An error occurred while deleting." });
            }
        }



        public class ColumnFilterRequest
        {
            public string keyValue { get; set; }
            public string type { get; set; }
        }


        public class ColumnFilterRemove
        {
            public string type { get; set; }
        }

        #endregion

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteEmpDocument(string docid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.empDocumentRepository.SoftDeleteAsync(docid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteEmpChecklistTasks([FromBody] List<string> checklistIds, CancellationToken token)
        {
            if (checklistIds == null || !checklistIds.Any())
            {
                return BadRequest(new { success = "0", msg = "No IDs provided for deletion" });
            }

            try
            {
                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // old values capture 
                var existingChecklists = new List<EmployeeChecklist>();
                foreach (var checklistId in checklistIds)
                {
                    var existing = await _unitOfWork.empChecklistRepository.GetByIdAsync(checklistId, token);
                    if (existing != null)
                    {
                        existingChecklists.Add(existing);
                    }
                }

                object? oldDetached = null;
                if (existingChecklists.Any())
                {
                    oldDetached = existingChecklists.Select(c => JsonSerializer.Deserialize<EmployeeChecklist>(
                        JsonSerializer.Serialize(c, jsonOptions), jsonOptions
                    )).ToList();
                }

                
                foreach (var checklistId in checklistIds)
                {
                    await _unitOfWork.empChecklistRepository.SoftDeleteAsync(checklistId);
                }

                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "EmployeeChecklist",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"EmployeeId: {existingChecklists.FirstOrDefault()?.EmployeeId ?? "N/A"} | Deleted Count: {checklistIds.Count}"
                );

                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                return StatusCode(500, new { success = "0", msg = "An error occurred while deleting tasks", error = ex.Message });
            }
        }


        [HttpPost]
        public async Task<IActionResult> UpdateEmployeeChecklist([FromBody] EmployeeChecklistUpdateModel model, CancellationToken token)
        {
            if (model == null || string.IsNullOrEmpty(model.EmployeeId))
            {
                return BadRequest(new { error = true, message = "Invalid or empty Checklist data" });
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                // Audit logging setup
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;
                bool isUpdate = model.Checklists.Any(c => !string.IsNullOrEmpty(c.Id) && c.Id != "0");

                if (isUpdate)
                {
                    // Update case 
                    var existingChecklists = new List<EmployeeChecklist>();

                    foreach (var checklist in model.Checklists)
                    {
                        if (!string.IsNullOrEmpty(checklist.Id) && checklist.Id != "0")
                        {
                            var existing = await _unitOfWork.empChecklistRepository.GetByIdAsync(checklist.Id, token);
                            if (existing != null)
                            {
                                existingChecklists.Add(existing);
                            }
                        }
                    }

                    // deep copy for old values
                    oldDetached = existingChecklists.Select(c => JsonSerializer.Deserialize<EmployeeChecklist>(
                        JsonSerializer.Serialize(c, jsonOptions), jsonOptions
                    )).ToList();
                }

                var checklistRepo = _unitOfWork.empChecklistRepository;
                var checklistModels = new List<EmployeeChecklist>();

                foreach (var checklist in model.Checklists)
                {
                    if (string.IsNullOrEmpty(checklist.Id) || checklist.Id == "0") // New checklist item
                    {
                        checklistModels.Add(new EmployeeChecklist
                        {
                            Id = Guid.NewGuid().ToString(),
                            EmployeeId = model.EmployeeId,
                            CompanyId = companyId,
                            CreatedByUserId = userId,
                            Title = checklist.Title,
                            InDays = checklist.InDays,
                            Task = checklist.Tasks,
                            Notes = checklist.Notes,
                            PointofContact = checklist.PointofContact,
                            PocEmail = checklist.PocEmail,
                            Status = checklist.Status,
                            StartDate = null,
                            EndDate = null
                        });
                    }
                    else // Edit existing checklist item
                    {
                        var existingChecklist = await checklistRepo.GetByIdAsync(checklist.Id, token);
                        if (existingChecklist != null)
                        {
                            existingChecklist.Title = checklist.Title;
                            existingChecklist.InDays = checklist.InDays;
                            existingChecklist.Task = checklist.Tasks;
                            existingChecklist.Notes = checklist.Notes;
                            existingChecklist.PointofContact = checklist.PointofContact;
                            existingChecklist.PocEmail = checklist.PocEmail;
                            existingChecklist.Status = checklist.Status;
                            await checklistRepo.EditAsync(existingChecklist);
                        }
                    }
                }

                if (checklistModels.Any())
                {
                    await checklistRepo.AddRangeAsync(checklistModels);
                }

                await _unitOfWork.SaveAsync(token);

                
                var newDetached = model.Checklists.Select(c => new
                {
                    Id = c.Id,
                    Title = c.Title,
                    InDays = c.InDays,
                    Tasks = c.Tasks,
                    Notes = c.Notes,
                    PointofContact = c.PointofContact,
                    PocEmail = c.PocEmail,
                    Status = c.Status
                }).ToList();

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "EmployeeChecklist",
                    action: isUpdate ? "Update" : "Create",
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"EmployeeId: {model.EmployeeId} | Checklists Count: {model.Checklists.Count}"
                );

                return Ok(new { error = false, message = "Checklist updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }
        [HttpGet]
        public async Task<IActionResult> ReassignEmployeeResources(string employeeId, string newDesignationId, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                var result = await _unitOfWork.empResourcesRepository.ReassignEmployeeResourcesAsync(employeeId, newDesignationId, companyId, userId, token);

                return Ok(result); // Returns the list of updated employee resources
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpGet]
        public async Task<IActionResult> SearchEmployeebyDepartment(string searchTerm, string departmentId, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var employees = await _unitOfWork.employeeRepository.GetAllEmployeesbyDepartment(searchTerm, companyId, departmentId, token);

                // Return the search result in the response
                return Ok(employees);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }



        [HttpGet]
        public async Task<IActionResult> GetActiveEmployeeList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "", string filterData = null)
        {
            try
            {
                var companyId = User.GetCompanyId();
                ViewBag.CompanyId = companyId;
                ViewBag.UserId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Ok(new
                    {
                        success = false,
                        message = "No Company ID found for the current user.",
                        data = new List<object>(),
                        last_page = 0,
                        totalRecordCount = 0,
                        pageCount = 0
                    });
                }

                // Parse filter data if provided
                Dictionary<string, FilterDTO.FilterField> filters = null;
                if (!string.IsNullOrEmpty(filterData))
                {
                    var options = new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    try
                    {
                        filters = (Dictionary<string, FilterDTO.FilterField>)System.Text.Json.JsonSerializer.Deserialize(filterData, typeof(Dictionary<string, FilterDTO.FilterField>), options);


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
                        return BadRequest(new
                        {
                            success = false,
                            message = "Invalid filter format: " + ex.Message
                        });
                    }
                }

                // Fetch filtered data for active employees only
                var employeeList = await _unitOfWork.employeeRepository.GetActiveEmployeeListAsync(
                    searchquery,
                    companyId,
                    token,
                    page,
                    (int)size,
                    filters);

                employeeList ??= new List<EmpListResponseDTO>(); // Ensure it's never null

                // Calculate total record count with filters applied
                var totalRecordCount = await _unitOfWork.employeeRepository.GetActiveTotalRecordCountAsync(
                    searchquery,
                    companyId,
                    token,
                    filters);

                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Ok(new
                {
                    success = true,
                    data = employeeList,
                    last_page = pageCount,
                    totalRecordCount,
                    pageCount
                });
            }
            catch (Exception ex)
            {
                // Log the exception here
                Console.WriteLine("Error processing active employee list: " + ex.Message);
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while fetching active employee data.",
                    data = new List<object>(),
                    last_page = 0,
                    totalRecordCount = 0,
                    pageCount = 0
                });
            }
        }


        [HttpGet]
        public async Task<JsonResult> GetEmpListForUser(CancellationToken token, string searchquery = "", int page = 1, int size = 5, string filter = "all")
        {
            try
            {
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var empList = await _unitOfWork.employeeRepository.GetEmpListForUserAsync(searchquery, companyId, filter, token, page, size);

                if (empList == null || !empList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified filters."
                    });
                }

                var totalRecordCount = await _unitOfWork.employeeRepository.GetTotalEmpCountForUserAsync(searchquery, companyId, filter, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Json(new
                {
                    success = true,
                    data = empList,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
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

        public async Task<IActionResult> GetFilteredEmployeesLeave(string searchTerm, string empId, DateTime fromDate, DateTime toDate, int pageNo, int pageSize, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                var employees = await _unitOfWork.employeeRepository.GetFilteredEmployees(searchTerm, empId, pageNo, pageSize, companyId, token);
                var overlappingEmployeeIds = await _unitOfWork.empLeaveableRepository
           .GetOverlappingEmployeeIdsAsync(fromDate, toDate, companyId);
                // Return the search result in the response
                employees.Employees = employees.Employees
            .Where(e => !overlappingEmployeeIds.Contains(e.Id))
            .ToList();
                return Ok(employees);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }


        private async Task GenerateApprovalFlowInternalAsync(string employeeId)
        {
            // Get CompanyId from logged-in user's claims
            var companyId = User.GetCompanyId();

            // Core logic for approval flow generation
            await _unitOfWork.approvalLevelRepository.GenerateSubApprovalLevelsAsync(employeeId, companyId);
        }
        private async Task GenerateEmployeeWeekdaysInternalAsync(string employeeId)
        {
            // Get CompanyId from logged-in user's claims (same as your approval method)
            var companyId = User.GetCompanyId();

            await _unitOfWork.empweekdaysRepository.SyncEmployeeWeekdaysFromCompanyAsync(employeeId, companyId);
        }

    }
}