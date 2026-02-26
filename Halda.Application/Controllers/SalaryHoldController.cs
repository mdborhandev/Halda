using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.Models.Attendance;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Payroll;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.RawQueryHelper;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Newtonsoft.Json;
using System.Linq.Expressions;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class SalaryHoldController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly IFileService _fileService;
        private readonly IRawQueryHelper _rawQueryHelper;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly ILogger<SalaryHoldController> _logger;
        private readonly AuditLogDbContext _auditContext;

        public SalaryHoldController(
            IUnitOfWork unitOfWork,
            IConfiguration configuration,
            IFileService fileService,
            IRawQueryHelper rawQueryHelper,
            AuditLogDbContext auditContext,
            IWebHostEnvironment hostEnvironment,
            ILogger<SalaryHoldController> logger, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, auditContext, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _fileService = fileService;
            _rawQueryHelper = rawQueryHelper;
            _hostEnvironment = hostEnvironment;
            _logger = logger;
            _auditContext = auditContext;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetSalaryHoldList(int page = 1, int size = 10, string searchquery = "", string filterData = null, CancellationToken token = default)
        {
            try
            {
                // Get the current company ID from cookies
                var companyId = User.GetCompanyId();
                if (string.IsNullOrWhiteSpace(companyId))
                {
                    return Unauthorized("Company ID is missing.");
                }

                // Create filter expression
                Expression<Func<SalaryHold, bool>> filter = sh => sh.CompanyId == companyId;

                // Apply search if provided
                if (!string.IsNullOrEmpty(searchquery))
                {
                    var searchQueryLower = searchquery.ToLower().Trim();
                    filter = CombineFilters(filter, sh =>
                        (sh.Employee.FirstName + " " + sh.Employee.LastName).ToLower().Contains(searchQueryLower) ||
                        (sh.Employee.EmployeeCode != null && sh.Employee.EmployeeCode.ToLower().Contains(searchQueryLower)) ||
                        (sh.Reason != null && sh.Reason.ToLower().Contains(searchQueryLower)) ||
                        (sh.Employee.Section != null && sh.Employee.Section.SecName.ToLower().Contains(searchQueryLower)) ||
                        (sh.Employee.Line != null && sh.Employee.Line.LineName.ToLower().Contains(searchQueryLower)) ||
                        (sh.Employee.Department != null && sh.Employee.Department.DeptName.ToLower().Contains(searchQueryLower)) ||
                        (sh.Employee.Designation != null && sh.Employee.Designation.DesigName.ToLower().Contains(searchQueryLower))
                    );
                }

                // Apply additional filters if provided
                if (!string.IsNullOrEmpty(filterData))
                {
                    try
                    {
                        // Parse the filter data - using a dictionary with complex filter configuration
                        var filterDict = JsonConvert.DeserializeObject<Dictionary<string, FilterConfig>>(filterData);

                        if (filterDict != null)
                        {
                            foreach (var filterItem in filterDict)
                            {
                                string field = filterItem.Key;
                                var config = filterItem.Value;

                                if (config?.Values == null || !config.Values.Any())
                                    continue;

                                // Process each field based on its name
                                switch (field.ToLower())
                                {
                                    case "employeecode":
                                        filter = ApplyFilterValues(filter, config.Values, value => sh =>
                                            sh.Employee.EmployeeCode != null &&
                                            sh.Employee.EmployeeCode.ToLower().Contains(value.ToLower()));
                                        break;
                                    case "employeename":
                                        filter = ApplyFilterValues(filter, config.Values, value => sh =>
                                            (sh.Employee.FirstName + " " + sh.Employee.LastName).ToLower().Contains(value.ToLower()));
                                        break;
                                    case "reason":
                                        filter = ApplyFilterValues(filter, config.Values, value => sh =>
                                            sh.Reason != null &&
                                            sh.Reason.ToLower().Contains(value.ToLower()));
                                        break;
                                    case "section":
                                        filter = ApplyFilterValues(filter, config.Values, value => sh =>
                                            sh.Employee.Section != null &&
                                            sh.Employee.Section.SecName != null &&
                                            sh.Employee.Section.SecName.ToLower().Contains(value.ToLower()));
                                        break;
                                    case "line":
                                        filter = ApplyFilterValues(filter, config.Values, value => sh =>
                                            sh.Employee.Line != null &&
                                            sh.Employee.Line.LineName != null &&
                                            sh.Employee.Line.LineName.ToLower().Contains(value.ToLower()));
                                        break;
                                    case "department":
                                        filter = ApplyFilterValues(filter, config.Values, value => sh =>
                                            sh.Employee.Department != null &&
                                            sh.Employee.Department.DeptName != null &&
                                            sh.Employee.Department.DeptName.ToLower().Contains(value.ToLower()));
                                        break;
                                    case "designation":
                                    case "designationname":
                                        filter = ApplyFilterValues(filter, config.Values, value => sh =>
                                            sh.Employee.Designation != null &&
                                            sh.Employee.Designation.DesigName != null &&
                                            sh.Employee.Designation.DesigName.ToLower().Contains(value.ToLower()));
                                        break;
                                        // Add more filter cases as needed
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        return StatusCode(500, new { error = true, message = ex.Message });
                    }
                }

                // Define include function for Employee navigation property
                Func<IQueryable<SalaryHold>, IIncludableQueryable<SalaryHold, object>> include =
                     query => query
                         .Include(sh => sh.Employee)
                             .ThenInclude(e => e.Department)
                         .Include(sh => sh.Employee)
                             .ThenInclude(e => e.Designation)
                         .Include(sh => sh.Employee)
                             .ThenInclude(e => e.Section)
                         .Include(sh => sh.Employee)
                             .ThenInclude(e => e.Line);

                // Define ordering
                Func<IQueryable<SalaryHold>, IOrderedQueryable<SalaryHold>> orderBy =
                    query => query.OrderByDescending(sh => sh.StartDate);

                // Get paginated data
                var (salaryHolds, total, totalDisplay) = await _unitOfWork.salaryHoldRepository
                    .GetAsync(filter, orderBy, include, page, size, true);

                // Get employee IDs to fetch salary information
                var employeeIds = salaryHolds.Select(sh => sh.EmployeeId).ToList();

                // Update the following line to explicitly specify the parameters to resolve the ambiguity
                var employeeSalaries = await _unitOfWork.empSalRepository.GetAsync(
                    filter: es => employeeIds.Contains(es.EmployeeId),
                    orderBy: null,
                    include: null,
                    isTrackingOff: true
                );
                // Create a dictionary for quick lookup by employee ID
                var salaryDict = employeeSalaries.ToDictionary(es => es.EmployeeId);

                // Map to view model
                var result = salaryHolds.Select(sh =>
                {
                    // Calculate max earning if active salary exists for this employee
                    double maxEarning = 0;
                    if (salaryDict.TryGetValue(sh.EmployeeId, out var activeSalary))
                    {
                        // Get all earning values into a list
                        var earnings = new List<double>
            {
                activeSalary.earn1, activeSalary.earn2, activeSalary.earn3, activeSalary.earn4, activeSalary.earn5,
                activeSalary.earn6, activeSalary.earn7, activeSalary.earn8, activeSalary.earn9, activeSalary.earn10,
                activeSalary.earn11, activeSalary.earn12, activeSalary.earn13, activeSalary.earn14, activeSalary.earn15,
                activeSalary.earn16, activeSalary.earn17, activeSalary.earn18, activeSalary.earn19, activeSalary.earn20,
                activeSalary.earn21, activeSalary.earn22, activeSalary.earn23, activeSalary.earn24, activeSalary.earn25
            };

                        // Find the maximum value
                        maxEarning = earnings.Max();
                    }

                    return new
                    {
                        id = sh.Id,
                        employeeId = sh.EmployeeId,
                        employeeCode = sh.Employee?.EmployeeCode,
                        employeeName = $"{sh.Employee?.FirstName} {sh.Employee?.LastName}",
                        section = sh.Employee?.Section?.SecName,
                        line = sh.Employee?.Line?.LineName,
                        department = sh.Employee?.Department?.DeptName,
                        designationName = sh.Employee?.Designation?.DesigName,
                        photoPath = sh.Employee?.PhotoPath,
                        grossSalary = maxEarning, // Use the maximum earning value instead of Employee.GrossSalary
                        startDate = sh.StartDate,
                        endDate = sh.EndDate,
                        reason = sh.Reason,
                        reference = sh.Reference
                    };
                }).ToList();

                return Json(new
                {
                    data = result,
                    last_page = (int)Math.Ceiling(total / (double)size),
                    success = true
                    
                });
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error getting salary hold list: {Message}", ex.Message);
                return StatusCode(500, new { success = false, message = "An error occurred while retrieving salary holds", error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployees(string searchTerm = "", CancellationToken token = default)
        {
            try
            {
                // Get the current company ID from cookies
                var companyId = User.GetCompanyId();
                if (string.IsNullOrWhiteSpace(companyId))
                {
                    return Unauthorized("Company ID is missing.");
                }

                searchTerm = searchTerm?.ToLower().Trim() ?? "";

                // Create filter expression
                Expression<Func<Employee, bool>> filter = e => e.CompanyId == companyId;

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    filter = CombineFilters(filter, e =>
                        e.EmployeeCode.ToLower().Contains(searchTerm) ||
                        e.FirstName.ToLower().Contains(searchTerm) ||
                        e.LastName.ToLower().Contains(searchTerm)
                    );
                }

                // Define ordering
                Func<IQueryable<Employee>, IOrderedQueryable<Employee>> orderBy =
                    query => query.OrderBy(e => e.FirstName);

                // Get employees
                var employees = await _unitOfWork.employeeRepository.GetAsync(filter, orderBy, null, true);

                // Map to result
                var result = employees.Select(e => new
                {
                    id = e.Id,
                    text = $"{e.EmployeeCode} {e.FirstName} {e.LastName}"
                }).Take(20).ToList();

                return Json(result);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error getting employees: {Message}", ex.Message);
                return StatusCode(500, new { success = false, message = "An error occurred while retrieving employees", error = ex.Message });
            }
        }

        [Route("SalaryHold/GetById/{id}")]
        [HttpGet]
        public async Task<IActionResult> GetById(string id, CancellationToken token)
        {
            try
            {
                // Get the current company ID from cookies
                var companyId = User.GetCompanyId();
                if (string.IsNullOrWhiteSpace(companyId))
                {
                    return Unauthorized("Company ID is missing.");
                }

                // Define filter
                Expression<Func<SalaryHold, bool>> filter = sh => sh.Id == id && sh.CompanyId == companyId;

                // Define include
                Func<IQueryable<SalaryHold>, IIncludableQueryable<SalaryHold, object>> include =
                    query => query.Include(sh => sh.Employee);

                // Get salary hold
                var salaryHolds = await _unitOfWork.salaryHoldRepository.GetAsync(filter, null, include, true);
                var salaryHold = salaryHolds.FirstOrDefault();

                if (salaryHold == null)
                {
                    return Json(new { success = false, message = "Salary hold not found" });
                }

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        id = salaryHold.Id,
                        employeeId = salaryHold.EmployeeId,
                        employee = new
                        {
                            employeeCode = salaryHold.Employee?.EmployeeCode,
                            firstName = salaryHold.Employee?.FirstName,
                            lastName = salaryHold.Employee?.LastName
                        },
                        startDate = salaryHold.StartDate.ToString("yyyy-MM-dd"),
                        endDate = salaryHold.EndDate.ToString("yyyy-MM-dd"),
                        reason = salaryHold.Reason,
                        reference = salaryHold.Reference
                    }
                });
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error getting salary hold by ID: {Message}", ex.Message);
                return StatusCode(500, new { success = false, message = "An error occurred while retrieving salary hold details", error = ex.Message });
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> Create(string employeeId, DateTime startDate, DateTime endDate, string reason, IFormFile referenceFile, CancellationToken token = default)
        //{
        //    try
        //    {
        //        // Get the current company ID from cookies
        //        var companyId = User.GetCompanyId();
        //        if (string.IsNullOrWhiteSpace(companyId))
        //        {
        //            return Unauthorized("Company ID is missing.");
        //        }

        //        // Validate input
        //        if (string.IsNullOrWhiteSpace(employeeId))
        //        {
        //            return BadRequest(new { success = false, message = "Employee ID is required" });
        //        }

        //        if (endDate < startDate)
        //        {
        //            return BadRequest(new { success = false, message = "End date cannot be earlier than start date" });
        //        }

        //        // Check if employee exists
        //        var employeeExists = await _unitOfWork.employeeRepository.AnyAsync(
        //            e => e.Id == employeeId && e.CompanyId == companyId,
        //            token
        //        );

        //        if (!employeeExists)
        //        {
        //            return NotFound(new { success = false, message = "Employee not found" });
        //        }

        //        // Check for overlapping salary holds
        //        var dateStart = DateOnly.FromDateTime(startDate);
        //        var dateEnd = DateOnly.FromDateTime(endDate);

        //        var existingHolds = await _unitOfWork.salaryHoldRepository.GetAsync(
        //            sh => sh.EmployeeId == employeeId && sh.CompanyId == companyId &&
        //                    ((sh.StartDate <= dateEnd && sh.EndDate >= dateStart) ||
        //                    (sh.StartDate >= dateStart && sh.StartDate <= dateEnd)),
        //            null,null,true
        //        );

        //        if (existingHolds.Any())
        //        {
        //            return Conflict(new { success = false, message = "There is already a salary hold for this employee during the specified period" });
        //        }

        //        // Create new salary hold
        //        var salaryHold = new SalaryHold
        //        {
        //            Id = Guid.NewGuid().ToString(),
        //            EmployeeId = employeeId,
        //            StartDate = dateStart,
        //            EndDate = dateEnd,
        //            Reason = reason,
        //            CompanyId = companyId,
        //            DateAdded = DateTime.UtcNow
        //        };

        //        // Handle file upload
        //        if (referenceFile != null)
        //        {
        //            string fileName = $"{Guid.NewGuid()}_{Path.GetFileName(referenceFile.FileName)}";

        //            string filePath = _fileService.FileUploadProcessing(referenceFile, "Media/salaryhold", fileName);
        //            salaryHold.Reference = filePath;                    

        //        }

        //        // Save the salary hold
        //        await _unitOfWork.salaryHoldRepository.AddAsync(salaryHold);
        //        await _unitOfWork.SaveAsync(token);



        //        return Json(new { success = true, message = "Salary hold created successfully" });
        //    }
        //    catch (Exception ex)
        //    {
        //        //_logger.LogError(ex, "Error creating salary hold: {Message}", ex.Message);
        //        return StatusCode(500, new { success = false, message = "An error occurred while creating salary hold", error = ex.Message });
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> Create(string employeeId, DateTime startDate, DateTime endDate, string reason, IFormFile referenceFile, CancellationToken token = default)
        {
            try
            {
                // Get the current company ID from cookies
                var companyId = User.GetCompanyId();
                if (string.IsNullOrWhiteSpace(companyId))
                {
                    return Unauthorized("Company ID is missing.");
                }

                // Validate input
                if (string.IsNullOrWhiteSpace(employeeId))
                {
                    return BadRequest(new { success = false, message = "Employee ID is required" });
                }

                if (endDate < startDate)
                {
                    return BadRequest(new { success = false, message = "End date cannot be earlier than start date" });
                }

                // Check if employee exists
                var employeeExists = await _unitOfWork.employeeRepository.AnyAsync(
                    e => e.Id == employeeId && e.CompanyId == companyId,
                    token
                );

                if (!employeeExists)
                {
                    return NotFound(new { success = false, message = "Employee not found" });
                }

                // Check for overlapping salary holds
                var dateStart = DateOnly.FromDateTime(startDate);
                var dateEnd = DateOnly.FromDateTime(endDate);

                var existingHolds = await _unitOfWork.salaryHoldRepository.GetAsync(
                    sh => sh.EmployeeId == employeeId && sh.CompanyId == companyId &&
                            ((sh.StartDate <= dateEnd && sh.EndDate >= dateStart) ||
                            (sh.StartDate >= dateStart && sh.StartDate <= dateEnd)),
                    null, null, true
                );

                if (existingHolds.Any())
                {
                    return Conflict(new { success = false, message = "There is already a salary hold for this employee during the specified period" });
                }

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // Create new salary hold
                var salaryHold = new SalaryHold
                {
                    Id = Guid.NewGuid().ToString(),
                    EmployeeId = employeeId,
                    StartDate = dateStart,
                    EndDate = dateEnd,
                    Reason = reason,
                    CompanyId = companyId,
                    DateAdded = DateTime.UtcNow
                };

                // Handle file upload
                if (referenceFile != null)
                {
                    string fileName = $"{Guid.NewGuid()}_{Path.GetFileName(referenceFile.FileName)}";
                    string filePath = _fileService.FileUploadProcessing(referenceFile, "Media/salaryhold", fileName);
                    salaryHold.Reference = filePath;
                }

                // Save the salary hold
                await _unitOfWork.salaryHoldRepository.AddAsync(salaryHold);
                await _unitOfWork.SaveAsync(token);

                
                var newDetached = System.Text.Json.JsonSerializer.Deserialize<SalaryHold>(
                    System.Text.Json.JsonSerializer.Serialize(salaryHold, jsonOptions), jsonOptions
                );

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "SalaryHold",
                    action: "Create",
                    oldValues: null,
                    newValues: newDetached,
                    changedColumns: $"EmployeeId: {employeeId ?? "N/A"} | StartDate: {dateStart} | EndDate: {dateEnd}"
                );

                return Json(new { success = true, message = "Salary hold created successfully" });
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error creating salary hold: {Message}", ex.Message);
                return StatusCode(500, new { success = false, message = "An error occurred while creating salary hold", error = ex.Message });
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> Update(string id, string employeeId, DateTime startDate, DateTime endDate, string reason, IFormFile referenceFile, CancellationToken token = default)
        //{
        //    try
        //    {
        //        // Get the current company ID from cookies
        //        var companyId = User.GetCompanyId();
        //        if (string.IsNullOrWhiteSpace(companyId))
        //        {
        //            return Unauthorized("Company ID is missing.");
        //        }

        //        // Validate input
        //        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(employeeId))
        //        {
        //            return BadRequest(new { success = false, message = "ID and Employee ID are required" });
        //        }

        //        if (endDate < startDate)
        //        {
        //            return BadRequest(new { success = false, message = "End date cannot be earlier than start date" });
        //        }

        //        // Get existing salary hold
        //        var salaryHold = await _unitOfWork.salaryHoldRepository.GetByIdAsync(id, token);

        //        if (salaryHold == null || salaryHold.CompanyId != companyId)
        //        {
        //            return NotFound(new { success = false, message = "Salary hold not found" });
        //        }

        //        // Check for overlapping salary holds (excluding current one)
        //        var dateStart = DateOnly.FromDateTime(startDate);
        //        var dateEnd = DateOnly.FromDateTime(endDate);

        //        var existingHolds = await _unitOfWork.salaryHoldRepository.GetAsync(
        //            sh => sh.EmployeeId == employeeId && sh.CompanyId == companyId && sh.Id != id &&
        //                    ((sh.StartDate <= dateEnd && sh.EndDate >= dateStart) ||
        //                    (sh.StartDate >= dateStart && sh.StartDate <= dateEnd)),
        //            null, null, true
        //        );

        //        if (existingHolds.Any())
        //        {
        //            return Conflict(new { success = false, message = "There is already another salary hold for this employee during the specified period" });
        //        }

        //        // Update salary hold
        //        salaryHold.StartDate = dateStart;
        //        salaryHold.EndDate = dateEnd;
        //        salaryHold.Reason = reason;
        //        salaryHold.DateUpdated = DateTime.UtcNow;

        //        // Handle file upload
        //        if (referenceFile != null)
        //        {
        //            // Delete old file if exists
        //            if (!string.IsNullOrEmpty(salaryHold.Reference))
        //            {
        //                _fileService.DeleteFile(salaryHold.Reference);
        //            }

        //            // Save new file
        //            string fileName = $"{Guid.NewGuid()}_{Path.GetFileName(referenceFile.FileName)}";
        //            string filePath = _fileService.FileUploadProcessing(referenceFile, "salaryhold", fileName);
        //            salaryHold.Reference = filePath;
        //        }

        //        // Save changes
        //        await _unitOfWork.salaryHoldRepository.EditAsync(salaryHold);
        //        await _unitOfWork.SaveAsync(token);


        //        return Json(new { success = true, message = "Salary hold updated successfully" });
        //    }
        //    catch (Exception ex)
        //    {
        //        //_logger.LogError(ex, "Error updating salary hold: {Message}", ex.Message);
        //        return StatusCode(500, new { success = false, message = "An error occurred while updating salary hold", error = ex.Message });
        //    }
        //}


        [HttpPost]
        public async Task<IActionResult> Update(string id, string employeeId, DateTime startDate, DateTime endDate, string reason, IFormFile referenceFile, CancellationToken token = default)
        {
            try
            {
                // Get the current company ID from cookies
                var companyId = User.GetCompanyId();
                if (string.IsNullOrWhiteSpace(companyId))
                {
                    return Unauthorized("Company ID is missing.");
                }

                // Validate input
                if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(employeeId))
                {
                    return BadRequest(new { success = false, message = "ID and Employee ID are required" });
                }

                if (endDate < startDate)
                {
                    return BadRequest(new { success = false, message = "End date cannot be earlier than start date" });
                }

                // Get existing salary hold
                var salaryHold = await _unitOfWork.salaryHoldRepository.GetByIdAsync(id, token);
                if (salaryHold == null || salaryHold.CompanyId != companyId)
                {
                    return NotFound(new { success = false, message = "Salary hold not found" });
                }

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // old values capture (deep copy)
                var oldDetached = System.Text.Json.JsonSerializer.Deserialize<SalaryHold>(
                    System.Text.Json.JsonSerializer.Serialize(salaryHold, jsonOptions), jsonOptions
                );

                // Check for overlapping salary holds (excluding current one)
                var dateStart = DateOnly.FromDateTime(startDate);
                var dateEnd = DateOnly.FromDateTime(endDate);

                var existingHolds = await _unitOfWork.salaryHoldRepository.GetAsync(
                    sh => sh.EmployeeId == employeeId && sh.CompanyId == companyId && sh.Id != id &&
                            ((sh.StartDate <= dateEnd && sh.EndDate >= dateStart) ||
                            (sh.StartDate >= dateStart && sh.StartDate <= dateEnd)),
                    null, null, true
                );

                if (existingHolds.Any())
                {
                    return Conflict(new { success = false, message = "There is already another salary hold for this employee during the specified period" });
                }

                // Update salary hold
                salaryHold.StartDate = dateStart;
                salaryHold.EndDate = dateEnd;
                salaryHold.Reason = reason;
                salaryHold.DateUpdated = DateTime.UtcNow;

                // Handle file upload
                if (referenceFile != null)
                {
                    // Delete old file if exists
                    if (!string.IsNullOrEmpty(salaryHold.Reference))
                    {
                        _fileService.DeleteFile(salaryHold.Reference);
                    }

                    // Save new file
                    string fileName = $"{Guid.NewGuid()}_{Path.GetFileName(referenceFile.FileName)}";
                    string filePath = _fileService.FileUploadProcessing(referenceFile, "salaryhold", fileName);
                    salaryHold.Reference = filePath;
                }

                // Save changes
                await _unitOfWork.salaryHoldRepository.EditAsync(salaryHold);
                await _unitOfWork.SaveAsync(token);


                var newDetached = System.Text.Json.JsonSerializer.Deserialize<SalaryHold>(
                    System.Text.Json.JsonSerializer.Serialize(salaryHold, jsonOptions), jsonOptions
                );

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "SalaryHold",
                    action: "Update",
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"EmployeeId: {employeeId ?? "N/A"} | StartDate: {dateStart} | EndDate: {dateEnd}"
                );

                return Json(new { success = true, message = "Salary hold updated successfully" });
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error updating salary hold: {Message}", ex.Message);
                return StatusCode(500, new { success = false, message = "An error occurred while updating salary hold", error = ex.Message });
            }
        }


        //[Route("SalaryHold/Delete/{id}")]
        //[HttpPost]
        //public async Task<IActionResult> Delete(string id, CancellationToken token = default)
        //{
        //    try
        //    {
        //        // Get the current company ID from cookies
        //        var companyId = User.GetCompanyId();
        //        if (string.IsNullOrWhiteSpace(companyId))
        //        {
        //            return Unauthorized("Company ID is missing.");
        //        }

        //        // Get the salary hold
        //        var salaryHold = await _unitOfWork.salaryHoldRepository.GetByIdAsync(id, token);

        //        if (salaryHold == null || salaryHold.CompanyId != companyId)
        //        {
        //            return NotFound(new { success = false, message = "Salary hold not found" });
        //        }

        //        // Delete reference file if exists
        //        if (!string.IsNullOrEmpty(salaryHold.Reference))
        //        {
        //            _fileService.DeleteFile(salaryHold.Reference);
        //        }

        //        // Remove the salary hold
        //        await _unitOfWork.salaryHoldRepository.SoftDeleteAsync(salaryHold);
        //        await _unitOfWork.SaveAsync(token);


        //        return Json(new { success = true, message = "Salary hold deleted successfully" });
        //    }
        //    catch (Exception ex)
        //    {
        //        //_logger.LogError(ex, "Error deleting salary hold: {Message}", ex.Message);
        //        return StatusCode(500, new { success = false, message = "An error occurred while deleting salary hold", error = ex.Message });
        //    }
        //}


        [Route("SalaryHold/Delete/{id}")]
        [HttpPost]
        public async Task<IActionResult> Delete(string id, CancellationToken token = default)
        {
            try
            {
                // Get the current company ID from cookies
                var companyId = User.GetCompanyId();
                if (string.IsNullOrWhiteSpace(companyId))
                {
                    return Unauthorized("Company ID is missing.");
                }

                // Get the salary hold
                var salaryHold = await _unitOfWork.salaryHoldRepository.GetByIdAsync(id, token);
                if (salaryHold == null || salaryHold.CompanyId != companyId)
                {
                    return NotFound(new { success = false, message = "Salary hold not found" });
                }

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // old values capture (deep copy)
                var oldDetached = System.Text.Json.JsonSerializer.Deserialize<SalaryHold>(
                    System.Text.Json.JsonSerializer.Serialize(salaryHold, jsonOptions), jsonOptions
                );

                // Delete reference file if exists
                if (!string.IsNullOrEmpty(salaryHold.Reference))
                {
                    _fileService.DeleteFile(salaryHold.Reference);
                }

                // Remove the salary hold
                await _unitOfWork.salaryHoldRepository.SoftDeleteAsync(salaryHold);
                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "SalaryHold",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"SalaryHoldId: {id} | EmployeeId: {salaryHold.EmployeeId ?? "N/A"} | StartDate: {salaryHold.StartDate} | EndDate: {salaryHold.EndDate}"
                );

                return Json(new { success = true, message = "Salary hold deleted successfully" });
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error deleting salary hold: {Message}", ex.Message);
                return StatusCode(500, new { success = false, message = "An error occurred while deleting salary hold", error = ex.Message });
            }
        }

        [HttpGet]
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
                //Console.WriteLine("File Not Found: " + ex.Message);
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

        #region HelperFunctions

        private Expression<Func<T, bool>> CombineFilters<T>(Expression<Func<T, bool>> filter1, Expression<Func<T, bool>> filter2)
        {
            var parameter = Expression.Parameter(typeof(T));

            var leftVisitor = new ReplaceExpressionVisitor(filter1.Parameters[0], parameter);
            var left = leftVisitor.Visit(filter1.Body);

            var rightVisitor = new ReplaceExpressionVisitor(filter2.Parameters[0], parameter);
            var right = rightVisitor.Visit(filter2.Body);

            return Expression.Lambda<Func<T, bool>>(Expression.AndAlso(left, right), parameter);
        }

        public class FilterConfig
        {
            public List<string> Values { get; set; }
            public string Operator { get; set; } = "Or";
        }

        // Helper method to apply multiple filter values with OR logic
        private Expression<Func<SalaryHold, bool>> ApplyFilterValues(
            Expression<Func<SalaryHold, bool>> baseFilter,
            List<string> values,
            Func<string, Expression<Func<SalaryHold, bool>>> createFilterExpression)
        {
            if (values == null || !values.Any())
                return baseFilter;

            // Start with first value
            var combinedFilter = createFilterExpression(values[0]);

            // Add additional values with OR logic
            for (int i = 1; i < values.Count; i++)
            {
                combinedFilter = OrElse(combinedFilter, createFilterExpression(values[i]));
            }

            // Combine with base filter using AND logic
            return CombineFilters(baseFilter, combinedFilter);
        }

        // Helper method to combine expressions with OR logic
        private Expression<Func<SalaryHold, bool>> OrElse(
            Expression<Func<SalaryHold, bool>> expr1,
            Expression<Func<SalaryHold, bool>> expr2)
        {
            var parameter = Expression.Parameter(typeof(SalaryHold), "sh");

            var leftVisitor = new ReplaceExpressionVisitor(expr1.Parameters[0], parameter);
            var left = leftVisitor.Visit(expr1.Body);

            var rightVisitor = new ReplaceExpressionVisitor(expr2.Parameters[0], parameter);
            var right = rightVisitor.Visit(expr2.Body);

            return Expression.Lambda<Func<SalaryHold, bool>>(
                Expression.OrElse(left, right), parameter);
        }

        private class ReplaceExpressionVisitor : ExpressionVisitor
        {
            private readonly Expression _oldValue;
            private readonly Expression _newValue;

            public ReplaceExpressionVisitor(Expression oldValue, Expression newValue)
            {
                _oldValue = oldValue;
                _newValue = newValue;
            }

            public override Expression Visit(Expression node)
            {
                if (node == _oldValue)
                    return _newValue;
                return base.Visit(node);
            }
        }

        #endregion HelperFunctions
    }
}

