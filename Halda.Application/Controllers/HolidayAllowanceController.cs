using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO;
using Halda.Core.Enums;
using Halda.Core.Models;
using Halda.Core.Models.Process;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Halda.Application.Controllers
{
    public class HolidayAllowanceController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public HolidayAllowanceController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult HolidayAllowance()
        {
            return View("~/Views/ProcessIndex/HolidayAllowance.cshtml");
        }
        public IActionResult HolidayAllowanceSetup()
        {
            return View("~/Views/ProcessSetup/HolidayAllowanceSetup.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeTypes()
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID is missing." });
            }

            try
            {
                var employeeTypes = await _unitOfWork.holidayAllowanceRepository.GetEmployeeTypesAsync(companyId);
                var result = employeeTypes.Select(e => new CommonDataTypeDto
                {
                    Id = e.Id,
                    Text = e.Value
                }).ToList();

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while fetching employee types: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveHolidayAllowanceConfig([FromBody] HolidayAllowanceConfigDto request)
        {
            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID is missing." });
            }

            try
            {
                // Validate stamp if withStamp is true
                if (request.WithStamp && (!request.StampAmount.HasValue || request.StampAmount.Value < 0))
                {
                    return Json(new { success = false, message = "Please enter a valid stamp amount when 'Include Stamp Amount' is checked." });
                }

                // Validate that no employee type is used in multiple holiday types
                var employeeTypeUsage = new Dictionary<string, List<string>>();

                foreach (var config in request.Configurations)
                {
                    if (!employeeTypeUsage.ContainsKey(config.EmployeeTypeId))
                    {
                        employeeTypeUsage[config.EmployeeTypeId] = new List<string>();
                    }

                    if (!employeeTypeUsage[config.EmployeeTypeId].Contains(config.HolidayType))
                    {
                        employeeTypeUsage[config.EmployeeTypeId].Add(config.HolidayType);
                    }
                }

                // Check for duplicates
                var duplicateEmployeeTypes = employeeTypeUsage
                    .Where(x => x.Value.Count > 1)
                    .Select(x => x.Key)
                    .ToList();

                if (duplicateEmployeeTypes.Any())
                {
                    // Get employee type names for better error message
                    var employeeTypeNames = new List<string>();
                    var allEmployeeTypes = await _unitOfWork.holidayAllowanceRepository.GetEmployeeTypesAsync(companyId);

                    foreach (var empTypeId in duplicateEmployeeTypes)
                    {
                        var empType = allEmployeeTypes.FirstOrDefault(x => x.Id == empTypeId);
                        if (empType != null)
                        {
                            var usedInTypes = string.Join(", ", employeeTypeUsage[empTypeId]);
                            employeeTypeNames.Add($"{empType.Value} (used in: {usedInTypes})");
                        }
                    }

                    var errorMessage = employeeTypeNames.Count == 1
                        ? $"Employee type '{employeeTypeNames[0]}' cannot be used in multiple holiday types. Please select it in only one holiday type (Daily, Hourly, or Balance)."
                        : $"The following employee types are used in multiple holiday types: {string.Join("; ", employeeTypeNames)}. Each employee type can only be used in one holiday type.";

                    return Json(new { success = false, message = errorMessage });
                }

                // Soft delete existing configurations for this company
                await _unitOfWork.holidayAllowanceRepository.DeleteExistingConfigurationsAsync(companyId);

                var configurations = new List<HolidayAllowanceSetup>();

                // Parse period enum
                HolidayAllowancePeriod? period = null;
                if (request.WithSalary && !string.IsNullOrEmpty(request.Period))
                {
                    period = request.Period switch
                    {
                        "Monthly" => HolidayAllowancePeriod.Monthly,
                        "Quarterly" => HolidayAllowancePeriod.Quartarly,
                        "Yearly" => HolidayAllowancePeriod.Yearly,
                        _ => null
                    };
                }

                foreach (var config in request.Configurations)
                {
                    // Parse holiday type enum
                    var holidayType = config.HolidayType switch
                    {
                        "Daily" => HolidayAllowanceType.Daily,
                        "Hourly" => HolidayAllowanceType.Hourly,
                        "Balance" => HolidayAllowanceType.Balance,
                        _ => HolidayAllowanceType.Daily
                    };

                    // Parse day type enum
                    var dayType = config.DayType switch
                    {
                        "Holiday" => HolidayAllowanceDay.Holiday,
                        "Weekend" => HolidayAllowanceDay.Weekend,
                        "HolidayAndWeekend" => HolidayAllowanceDay.Holiday_Weekend,
                        _ => HolidayAllowanceDay.Holiday
                    };

                    if (config.HolidayType == "Balance" && config.SalaryRanges != null && config.SalaryRanges.Any())
                    {
                        // Create separate records for each salary range
                        foreach (var range in config.SalaryRanges)
                        {
                            configurations.Add(new HolidayAllowanceSetup
                            {
                                CompanyId = companyId,
                                CreatedByUserId = userId,
                                WithSalary = request.WithSalary,
                                HolidayAllowancePeriod = period,
                                HolidayAllowanceType = holidayType,
                                EmployeeTypeId = config.EmployeeTypeId,
                                HolidayAllowanceDay = dayType,
                                SalaryType = config.SalaryType.HasValue
                                    ? (SalaryType)config.SalaryType.Value
                                    : (SalaryType?)null,
                                Rate = null,
                                MinSalary = range.MinSalary,
                                MaxSalary = range.MaxSalary,
                                Percentage = range.Percentage,
                                Stamp = request.WithStamp ? request.StampAmount : null,
                                IsDelete = false // Explicitly set to false for new records
                            });
                        }
                    }
                    else
                    {
                        // For Daily and Hourly types
                        configurations.Add(new HolidayAllowanceSetup
                        {
                            CompanyId = companyId,
                            CreatedByUserId = userId,
                            WithSalary = request.WithSalary,
                            HolidayAllowancePeriod = period,
                            HolidayAllowanceType = holidayType,
                            EmployeeTypeId = config.EmployeeTypeId,
                            HolidayAllowanceDay = dayType,
                            SalaryType = null,
                            Rate = config.Rate,
                            MinSalary = null,
                            MaxSalary = null,
                            Percentage = null,
                            Stamp = request.WithStamp ? request.StampAmount : null,
                            IsDelete = false // Explicitly set to false for new records
                        });
                    }
                }

                var result = await _unitOfWork.holidayAllowanceRepository.SaveHolidayAllowanceConfigAsync(configurations);

                if (result)
                {
                    return Json(new { success = true, message = "Holiday allowance configuration saved successfully!" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to save holiday allowance configuration." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetHolidayAllowanceConfig()
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID is missing." });
            }

            try
            {
                var configurations = await _unitOfWork.holidayAllowanceRepository.GetHolidayAllowanceConfigAsync(companyId);

                if (!configurations.Any())
                {
                    return Json(new { success = true, data = (object)null });
                }

                // Get the withSalary, period, and stamp from first record (same for all)
                var firstConfig = configurations.First();
                var withSalary = firstConfig.WithSalary;
                var period = firstConfig.HolidayAllowancePeriod.HasValue
                    ? firstConfig.HolidayAllowancePeriod.Value.ToString()
                    : "";
                var withStamp = firstConfig.Stamp.HasValue;
                var stampAmount = firstConfig.Stamp;

                // Group configurations by holiday type, day type, and salary type (for Balance)
                var groupedConfigs = configurations
                    .GroupBy(c => new
                    {
                        c.HolidayAllowanceType,
                        c.HolidayAllowanceDay,
                        c.SalaryType,
                        c.Rate
                    })
                    .Select(g => {
                        var firstItem = g.First();
                        var dayType = g.Key.HolidayAllowanceDay switch
                        {
                            HolidayAllowanceDay.Holiday => "Holiday",
                            HolidayAllowanceDay.Weekend => "Weekend",
                            HolidayAllowanceDay.Holiday_Weekend => "HolidayAndWeekend",
                            _ => "Holiday"
                        };

                        // Get all unique employee types for this configuration
                        var employeeTypeIds = g.Select(x => x.EmployeeTypeId).Distinct().ToList();
                        var rate = firstItem.Rate ?? 0m;
                        var salaryType = firstItem.SalaryType.HasValue ? (int?)((int)firstItem.SalaryType.Value) : (int?)null;

                        // Get unique salary ranges (not duplicated per employee type)
                        var salaryRanges = g
                            .Where(x => x.MinSalary.HasValue && x.MaxSalary.HasValue && x.Percentage.HasValue)
                            .GroupBy(x => new { x.MinSalary, x.MaxSalary, x.Percentage })
                            .Select(rangeGroup => new
                            {
                                minSalary = rangeGroup.Key.MinSalary.Value,
                                maxSalary = rangeGroup.Key.MaxSalary.Value,
                                percentage = rangeGroup.Key.Percentage.Value
                            })
                            .OrderBy(x => x.minSalary)
                            .ToList();

                        return new
                        {
                            holidayType = g.Key.HolidayAllowanceType.ToString(),
                            dayType = dayType,
                            employeeTypeIds = employeeTypeIds,
                            rate = rate,
                            salaryType = salaryType,
                            salaryRanges = salaryRanges
                        };
                    })
                    .ToList();

                var response = new
                {
                    withSalary = withSalary,
                    period = period,
                    withStamp = withStamp,
                    stampAmount = stampAmount,
                    configurations = groupedConfigs
                };

                return Json(new { success = true, data = response });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }


        [HttpPost]
        public async Task<IActionResult> ProcessHolidayAllowance([FromBody] ProcessHolidayAllowanceRequest request)
        {
            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID is missing." });
            }

            if (request.EmployeeIds == null || !request.EmployeeIds.Any())
            {
                return Json(new { success = false, message = "No employees selected." });
            }

            try
            {
                var (success, message) = await _unitOfWork.holidayAllowanceRepository.ProcessHolidayAllowanceWithSpAsync(
                    request.EmployeeIds,
                    companyId,
                    userId
                );

                return Json(new { success = success, message = message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public IActionResult HolidayAllowanceData()
        {
            return View("~/Views/ProcessIndex/HolidayAllowanceData.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> GetHolidayAllowanceData(
            [FromQuery] string filterType = "monthly",
            [FromQuery] int? year = null,
            [FromQuery] int? month = null,
            [FromQuery] string quarter = null)
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID is missing." });
            }

            try
            {
                var filter = new HolidayAllowanceFilterDto
                {
                    FilterType = filterType,
                    Year = year,
                    Month = month,
                    Quarter = quarter
                };

                var data = await _unitOfWork.holidayAllowanceRepository.GetEmployeeHolidayAllowancesAsync(companyId, filter);
                return Json(new { success = true, data = data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteHolidayAllowance([FromBody] DeleteHolidayAllowanceRequest request)
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(request?.Id))
            {
                return BadRequest(new { success = false, message = "Invalid request parameters." });
            }

            try
            {
                var success = await _unitOfWork.holidayAllowanceRepository.SoftDeleteEmployeeHolidayAllowanceAsync(request.Id, companyId);
                if (success)
                {
                    return Ok(new { success = true, message = "Record deleted successfully." });
                }
                return BadRequest(new { success = false, message = "Record not found or already deleted." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCompanyInfo(CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                    return Json(new { success = false, message = "Company ID is missing." });

                var company = await _unitOfWork.companyRepository.GetByIdAsync(companyId, cancellationToken);
                if (company == null)
                    return Json(new { success = false, message = "Company not found." });

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        companyCode = company.CompanyCode,
                        companyName = company.CompanyName,
                        primaryAddress = company.PrimaryAddress
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}