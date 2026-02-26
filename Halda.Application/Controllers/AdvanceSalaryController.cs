using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Models.Payroll;
using Halda.Core.Models.Process;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Halda.Application.Controllers
{
    //[ChitraAuthorization]
    [Route("[controller]")]
    public class AdvanceSalaryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdvanceSalaryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: /AdvanceSalary/AdvanceSalary
        [HttpGet]
        [Route("AdvanceSalary")]
        public IActionResult AdvanceSalary()
        {
            ViewBag.CompanyId = User.GetCompanyId();
            ViewBag.UserId = User.GetUserId();
            return View("~/Views/processIndex/AdvanceSalary.cshtml");
        }

        // GET: /AdvanceSalary/AdvanceSalaryView
        [HttpGet]
        [Route("AdvanceSalaryView")]
        public IActionResult AdvanceSalaryView()
        {
            ViewBag.CompanyId = User.GetCompanyId();
            return View("~/Views/processIndex/AdvanceSalaryView.cshtml");
        }

        // GET: /AdvanceSalary/GetAdvanceSalarySetting
        [HttpGet]
        [Route("GetAdvanceSalarySetting")]
        public async Task<IActionResult> GetAdvanceSalarySetting([FromQuery] string companyId)
        {
            if (string.IsNullOrEmpty(companyId))
                companyId = User.GetCompanyId();

            if (string.IsNullOrEmpty(companyId))
                return Json(new { success = false, message = "Company not identified." });

            var setting = await _unitOfWork.advanceSalaryRepository.GetSettingAsync(companyId);

            return Json(new { success = true, data = setting });
        }

        // POST: /AdvanceSalary/SaveAdvanceSalarySetting
        [HttpPost]
        [Route("SaveAdvanceSalarySetting")]
        public async Task<IActionResult> SaveAdvanceSalarySetting([FromBody] AdvanceSalarySetting model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return Json(new { success = false, message = "Validation failed", errors = errors });
                }

                if (string.IsNullOrEmpty(model.CompanyId))
                    model.CompanyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(model.CompanyId))
                    return Json(new { success = false, message = "Company ID is required" });

                // Validate advance type
                if (string.IsNullOrEmpty(model.AdvanceType))
                    return Json(new { success = false, message = "Advance Type is required" });

                // Validate advance basis
                if (string.IsNullOrEmpty(model.AdvanceBasis))
                    return Json(new { success = false, message = "Advance Basis is required" });

                // Validate percentage or fixed amount based on basis
                if (model.AdvanceBasis == "fixed")
                {
                    if (!model.FixedAmount.HasValue || model.FixedAmount <= 0)
                        return Json(new { success = false, message = "Fixed Amount must be greater than 0" });
                    model.Percentage = null; // Clear percentage when using fixed
                }
                else
                {
                    if (!model.Percentage.HasValue || model.Percentage <= 0)
                        return Json(new { success = false, message = "Percentage must be greater than 0" });
                    model.FixedAmount = null; // Clear fixed amount when using percentage
                }

                if (string.IsNullOrEmpty(model.Id))
                {
                    model.Id = Guid.NewGuid().ToString();
                    model.DateAdded = DateTime.UtcNow;
                    model.CreatedByUserId = User.GetUserId();
                }
                else
                {
                    model.DateUpdated = DateTime.UtcNow;
                }

                model.UpdateByUserId = User.GetUserId();

                await _unitOfWork.advanceSalaryRepository.SaveSettingAsync(model);

                return Json(new { success = true, data = model, message = "Settings saved successfully" });
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine($"Error in SaveAdvanceSalarySetting: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");

                return Json(new
                {
                    success = false,
                    message = $"Error saving settings: {ex.Message}",
                    detail = ex.InnerException?.Message
                });
            }
        }

        // POST: /AdvanceSalary/DeleteAdvanceSalarySetting
        [HttpPost]
        [Route("DeleteAdvanceSalarySetting")]
        public async Task<IActionResult> DeleteAdvanceSalarySetting([FromForm] string id)
        {
            if (string.IsNullOrEmpty(id))
                return Json(new { success = false, message = "Invalid ID." });

            await _unitOfWork.advanceSalaryRepository.DeleteSettingAsync(id);

            return Json(new { success = true });
        }

        // POST: /AdvanceSalary/ProcessAdvanceSalary
        [HttpPost]
        [Route("ProcessAdvanceSalary")]
        public async Task<IActionResult> ProcessAdvanceSalary([FromBody] ProcessAdvanceSalaryRequest request)
        {
            try
            {
                if (request?.EmployeeIds == null || !request.EmployeeIds.Any())
                    return Json(new { success = false, message = "No employees selected." });

                if (string.IsNullOrEmpty(request.FromDate) || string.IsNullOrEmpty(request.ToDate))
                    return Json(new { success = false, message = "Date range is required." });

                // Parse dates with proper format handling
                if (!DateTime.TryParseExact(request.FromDate, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out DateTime fromDate))
                    return Json(new { success = false, message = "Invalid from date format. Use YYYY-MM-DD." });

                if (!DateTime.TryParseExact(request.ToDate, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out DateTime toDate))
                    return Json(new { success = false, message = "Invalid to date format. Use YYYY-MM-DD." });

                if (fromDate > toDate)
                    return Json(new { success = false, message = "From date cannot be after to date." });

                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                    return Json(new { success = false, message = "Company not identified." });

                var setting = await _unitOfWork.advanceSalaryRepository.GetSettingAsync(companyId);
                if (setting == null)
                    return Json(new { success = false, message = "Advance salary setting not configured." });

                var validEmployees = await _unitOfWork.employeeRepository.GetAsync(
                    filter: x => x.CompanyId == companyId && request.EmployeeIds.Contains(x.Id),
                    orderBy: null,
                    include: null,
                    isTrackingOff: true
                );

                var validEmployeeIds = validEmployees.Select(x => x.Id).ToList();

                if (!validEmployeeIds.Any())
                    return Json(new { success = false, message = "No valid employees found." });

                await _unitOfWork.advanceSalaryRepository.GenerateAdvanceSalaryForEmployeesAsync(
                    companyId, validEmployeeIds, fromDate, toDate);

                return Json(new
                {
                    success = true,
                    message = $"{validEmployeeIds.Count} employee(s) processed successfully for {fromDate:dd MMM yyyy} to {toDate:dd MMM yyyy}."
                });
            }
            catch (Exception ex)
            {
                // Log detailed error information
                Console.WriteLine($"Error in ProcessAdvanceSalary: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                    Console.WriteLine($"Inner Stack Trace: {ex.InnerException.StackTrace}");
                }

                return Json(new { success = false, message = $"Error processing advance salary: {ex.Message}" });
            }
        }

        // GET: /AdvanceSalary/GetAdvanceSalaryList
        [HttpGet]
        [Route("GetAdvanceSalaryList")]
        public async Task<IActionResult> GetAdvanceSalaryList([FromQuery] int month, [FromQuery] int year)
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
                return Json(new { success = false, message = "Company not identified." });

            if (month == 0)
                month = DateTime.Today.Month;
            if (year == 0)
                year = DateTime.Today.Year;

            try
            {
                // Fetch advance salary records
                var advanceSalaries = await _unitOfWork.advanceSalaryRepository.GetAsync(
                    filter: x => x.CompanyId == companyId &&
                                x.Month == month &&
                                x.Year == year &&
                                x.IsVisible == true,
                    orderBy: q => q.OrderBy(x => x.EmployeeCode),
                    include: null,
                    isTrackingOff: true);

                if (!advanceSalaries.Any())
                {
                    return Json(new { success = true, data = new List<object>() });
                }

                // Get all unique employee IDs from advance salary records
                var employeeIds = advanceSalaries.Select(x => x.EmpId).Distinct().ToList();

                // Fetch all employees with their related data
                var employees = await _unitOfWork.employeeRepository.GetAsync(
                    filter: e => employeeIds.Contains(e.Id),
                    orderBy: null,
                    include: q => q.Include(e => e.Department)
                                   .Include(e => e.Designation),
                    isTrackingOff: true);

                // Create a lookup dictionary for faster access
                var employeeLookup = employees.ToDictionary(e => e.Id);

                // Map to response with employee details
                var response = advanceSalaries.Select(r =>
                {
                    var employee = employeeLookup.ContainsKey(r.EmpId) ? employeeLookup[r.EmpId] : null;

                    return new
                    {
                        r.Id,
                        r.EmpId,
                        r.EmployeeCode,
                        r.CompanyId,
                        r.Month,
                        r.Year,

                        // Employee Details
                        EmployeeName = employee != null
                            ? $"{employee.FirstName} {employee.LastName}".Trim()
                            : "N/A",
                        FullName = employee != null
                            ? $"{employee.FirstName} {employee.LastName}".Trim()
                            : "N/A",
                        DeptName = employee?.Department?.DeptName ?? "N/A",
                        DesigName = employee?.Designation?.DesigName ?? "N/A",

                        // Advance Details
                        r.AdvanceType,
                        r.AdvanceBasis,
                        r.AdvancePercentage,
                        r.AdvanceFixedAmount,
                        r.AdvanceAmount,

                        // Salary Information
                        r.Base,
                        BasicSalary = r.Base,
                        r.MaxEarning,
                        GrossSalary = r.Earn1 + r.Earn2 + r.Earn3 + r.Earn4 + r.Earn5 +
                                     r.Earn6 + r.Earn7 + r.Earn8 + r.Earn9 + r.Earn10,

                        // All Earn fields
                        r.Earn1,
                        r.Earn2,
                        r.Earn3,
                        r.Earn4,
                        r.Earn5,
                        r.Earn6,
                        r.Earn7,
                        r.Earn8,
                        r.Earn9,
                        r.Earn10,

                        // Payment Details
                        r.NetPayable,
                        r.PayMode,
                        r.PaymentDate,
                        r.ProcessedOn,
                        r.DateAdded
                    };
                }).ToList();

                return Json(new { success = true, data = response });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAdvanceSalaryList: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // GET: /AdvanceSalary/GetEmployeeAdvanceSalary/{empId}
        [HttpGet]
        [Route("GetEmployeeAdvanceSalary/{empId}")]
        public async Task<IActionResult> GetEmployeeAdvanceSalary(string empId, [FromQuery] int month, [FromQuery] int year)
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
                return Json(new { success = false, message = "Company not identified." });

            if (month == 0)
                month = DateTime.Today.Month;
            if (year == 0)
                year = DateTime.Today.Year;

            var records = await _unitOfWork.advanceSalaryRepository.GetAsync(
                filter: x => x.CompanyId == companyId &&
                            x.EmpId == empId &&
                            x.Month == month &&
                            x.Year == year,
                orderBy: null,
                include: null,
                isTrackingOff: true);

            var record = records.FirstOrDefault();

            if (record == null)
                return Json(new { success = false, message = "No advance salary record found." });

            // Fetch employee details
            var employees = await _unitOfWork.employeeRepository.GetAsync(
                filter: e => e.Id == record.EmpId,
                orderBy: null,
                include: q => q.Include(e => e.Department)
                               .Include(e => e.Designation),
                isTrackingOff: true);

            var employee = employees.FirstOrDefault();

            var response = new
            {
                record.Id,
                record.EmpId,
                record.EmployeeCode,
                EmployeeName = employee != null
                    ? $"{employee.FirstName} {employee.LastName}".Trim()
                    : "N/A",
                DeptName = employee?.Department?.DeptName ?? "N/A",
                DesigName = employee?.Designation?.DesigName ?? "N/A",
                record.AdvanceType,
                record.AdvanceBasis,
                record.AdvanceAmount,
                record.NetPayable,
                record.Month,
                record.Year
            };

            return Json(new { success = true, data = response });
        }
    }

    // Request model for processing
    public class ProcessAdvanceSalaryRequest
    {
        public List<string> EmployeeIds { get; set; }
        public string FromDate { get; set; }  // Change to string to handle the format from frontend
        public string ToDate { get; set; }    // Change to string to handle the format from frontend
    }
}