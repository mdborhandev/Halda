using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Enums;
using Halda.Core.Models.Process;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class SalaryTaxController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public SalaryTaxController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult SalaryTax()
        {
            return View("~/Views/ProcessIndex/SalaryTax.cshtml");
        }

        public IActionResult SalaryTaxSetup()
        {
            return View("~/Views/ProcessSetup/SalaryTaxSetup.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> SaveConfiguration([FromBody] TaxConfigurationRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                    return Json(new { success = false, message = "Company ID is missing." });

                var userId = User.GetUserId();

                if (request == null)
                    return Json(new { success = false, message = "Invalid configuration data." });

                // Validate required fields
                if (string.IsNullOrEmpty(request.SalaryType))
                    return Json(new { success = false, message = "Salary type is required." });

                if (request.Genders == null || !request.Genders.Any())
                    return Json(new { success = false, message = "At least one gender must be selected." });

                if (!Enum.TryParse<SalaryType>(request.SalaryType, true, out var salaryType))
                    return Json(new { success = false, message = "Invalid salary type." });

                // Validate Exemption
                if (request.IncludeExemption)
                {
                    if (string.IsNullOrWhiteSpace(request.ExemptionFraction) || !System.Text.RegularExpressions.Regex.IsMatch(request.ExemptionFraction.Trim(), @"^\d+/\d+$"))
                        return Json(new { success = false, message = "Exemption fraction must be in format '1/3'." });

                    if (!request.ExemptionCap.HasValue || request.ExemptionCap <= 0)
                        return Json(new { success = false, message = "Exemption cap must be positive." });
                }

                // NEW: Validate Investment Allowance
                if (request.IncludeInvestmentAllowance)
                {
                    if (request.InvestmentRebatePercent <= 0 || request.InvestmentRebatePercent > 100)
                        return Json(new { success = false, message = "Investment rebate % must be between 0.01 and 100." });
                }

                var configurations = new List<SalaryTaxConfiguration>();

                foreach (var genderSlab in request.GenderSlabs ?? new List<GenderSlabDto>())
                {
                    if (genderSlab.Slabs == null || !genderSlab.Slabs.Any()) continue;

                    foreach (var slab in genderSlab.Slabs)
                    {
                        configurations.Add(new SalaryTaxConfiguration
                        {
                            Id = Guid.NewGuid().ToString(),
                            CompanyId = companyId,
                            CreatedByUserId = userId,
                            DateAdded = DateTime.UtcNow,
                            SalaryType = salaryType,
                            IncludeFestivalBonus = request.IncludeFestivalBonus,
                            GenderId = genderSlab.GenderId,
                            FromAmount = slab.FromAmount,
                            ToAmount = slab.ToAmount,
                            TaxPercentage = slab.Percentage,
                            IncludeMinTax = request.IncludeMinTax,
                            MinTaxAmount = request.MinTaxAmount,
                            IncludeExemption = request.IncludeExemption,
                            ExemptionFraction = request.IncludeExemption ? request.ExemptionFraction?.Trim() : null,
                            ExemptionCap = request.IncludeExemption ? request.ExemptionCap : null,
                            // NEW
                            IncludeInvestRebate = request.IncludeInvestmentAllowance,
                            InvestRebatePercent = request.IncludeInvestmentAllowance ? request.InvestmentRebatePercent : null,
                            IsDelete = false
                        });
                    }
                }

                if (!configurations.Any())
                    return Json(new { success = false, message = "No valid slab data to save." });

                var hasExisting = await _unitOfWork.salaryTaxRepository.HasExistingConfigurationAsync(companyId, cancellationToken);

                bool result;
                string message;

                if (hasExisting)
                {
                    result = await _unitOfWork.salaryTaxRepository.UpdateSalaryTaxConfigurationAsync(companyId, configurations, cancellationToken);
                    message = "Tax configuration updated successfully!";
                }
                else
                {
                    result = await _unitOfWork.salaryTaxRepository.SaveSalaryTaxConfigurationAsync(configurations, cancellationToken);
                    message = "Tax configuration saved successfully!";
                }

                return Json(new { success = result, message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetConfiguration(CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                    return Json(new { success = false, message = "Company ID is missing." });

                var configs = await _unitOfWork.salaryTaxRepository.GetSalaryTaxConfigurationsAsync(companyId, cancellationToken);

                if (configs == null || !configs.Any())
                    return Json(new { success = true, data = (TaxConfigurationRequest)null });

                var first = configs.First();

                // Get all gender IDs from the configuration
                var configGenderIds = configs
                    .Where(c => !string.IsNullOrEmpty(c.GenderId))
                    .Select(c => c.GenderId)
                    .Distinct()
                    .ToList();

                Console.WriteLine($"Gender IDs from config: {string.Join(", ", configGenderIds)}");

                // Load actual gender data from VariableData to get correct IDs
                var genderData = await _unitOfWork.salaryTaxRepository.GetGenderTypesAsync(companyId, cancellationToken);

                Console.WriteLine($"Gender data from VariableData: {string.Join(", ", genderData.Select(g => $"{g.Value}={g.Id}"))}");

                // Create a mapping: if the genderid in config doesn't exist in variabledata,
                // try to match by checking if it's in the Genders navigation property
                var validGenderIds = new List<string>();

                foreach (var config in configs.Where(c => !string.IsNullOrEmpty(c.GenderId)))
                {
                    // Check if this genderid exists in VariableData
                    var matchingGender = genderData.FirstOrDefault(g => g.Id == config.GenderId);

                    if (matchingGender != null && !validGenderIds.Contains(matchingGender.Id))
                    {
                        validGenderIds.Add(matchingGender.Id);
                    }
                    // If not found, try to match by value through navigation property
                    else if (config.Genders != null)
                    {
                        var genderByValue = genderData.FirstOrDefault(g =>
                            g.Value.Equals(config.Genders.Value, StringComparison.OrdinalIgnoreCase));

                        if (genderByValue != null && !validGenderIds.Contains(genderByValue.Id))
                        {
                            validGenderIds.Add(genderByValue.Id);
                        }
                    }
                }

                Console.WriteLine($"Valid gender IDs for dropdown: {string.Join(", ", validGenderIds)}");

                var genderSlabs = configs
                    .Where(c => !string.IsNullOrEmpty(c.GenderId))
                    .GroupBy(c => c.GenderId)
                    .Select(g => {
                        var genderName = g.First().Genders?.Value ?? "Unknown";
                        // Find the correct ID from VariableData
                        var correctGenderId = genderData.FirstOrDefault(gd =>
                            gd.Value.Equals(genderName, StringComparison.OrdinalIgnoreCase))?.Id ?? g.Key;

                        return new GenderSlabDto
                        {
                            GenderId = correctGenderId, // Use the correct ID from VariableData
                            GenderName = genderName,
                            Slabs = g.Select(s => new TaxSlab
                            {
                                FromAmount = s.FromAmount ?? 0,
                                ToAmount = s.ToAmount ?? 0,
                                Percentage = s.TaxPercentage ?? 0
                            }).ToList()
                        };
                    }).ToList();

                var response = new TaxConfigurationRequest
                {
                    SalaryType = first.SalaryType?.ToString().ToLower(),
                    IncludeFestivalBonus = first.IncludeFestivalBonus ?? false,
                    IncludeMinTax = first.IncludeMinTax ?? false,
                    MinTaxAmount = first.MinTaxAmount ?? 0,
                    IncludeExemption = first.IncludeExemption ?? false,
                    ExemptionFraction = first.IncludeExemption == true ? first.ExemptionFraction : null,
                    ExemptionCap = first.IncludeExemption == true ? first.ExemptionCap ?? 0 : 0,
                    IncludeInvestmentAllowance = first.IncludeInvestRebate ?? false,
                    InvestmentRebatePercent = first.IncludeInvestRebate == true ? first.InvestRebatePercent ?? 0 : 0,
                    SetupDate = first.DateUpdated ?? first.DateAdded,
                    Genders = validGenderIds, // Use the corrected IDs
                    GenderSlabs = genderSlabs
                };

                return Json(new { success = true, data = response });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetConfiguration error: {ex.Message}");
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteConfiguration(CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                // Mark all configurations as deleted
                var result = await _unitOfWork.salaryTaxRepository
                    .UpdateSalaryTaxConfigurationAsync(companyId, new List<SalaryTaxConfiguration>(), cancellationToken);

                if (result)
                {
                    return Json(new
                    {
                        success = true,
                        message = "Tax configuration deleted successfully!"
                    });
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = "Failed to delete configuration. Please try again."
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"An error occurred: {ex.Message}"
                });
            }
        }

    

        [HttpGet]
        public async Task<IActionResult> GetGenderTypes(CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var genderTypes = await _unitOfWork.salaryTaxRepository
                    .GetGenderTypesAsync(companyId, cancellationToken);

                var genderList = genderTypes.Select(g => new
                {
                    id = g.Id,
                    value = g.Value,
                    text = g.Value
                }).ToList();

                return Json(new
                {
                    success = true,
                    data = genderList
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"An error occurred: {ex.Message}"
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ProcessSalaryTax([FromBody] ProcessSalaryTaxRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var userId = User.GetUserId();

                if (request == null || request.EmployeeIds == null || !request.EmployeeIds.Any())
                {
                    return Json(new { success = false, message = "No employees selected." });
                }

                var result = await _unitOfWork.salaryTaxRepository
                    .ProcessSalaryTaxAsync(companyId, request.EmployeeIds, userId, cancellationToken);

                if (result)
                {
                    return Json(new
                    {
                        success = true,
                        message = $"Salary tax processed successfully for {request.EmployeeIds.Count} employee(s)!"
                    });
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = "Failed to process salary tax. Please try again."
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"An error occurred: {ex.Message}"
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SalaryTaxData(CancellationToken cancellationToken)
        {
            return View("~/Views/ProcessIndex/SalaryTaxData.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> GetSalaryTaxData(
            string filterType = "monthly",
            int? month = null,
            string quarter = null,
            int? year = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                    return Json(new { success = false, message = "Company ID missing." });

                var data = await _unitOfWork.salaryTaxRepository
                    .GetEmployeeSalaryTaxDataAsync(companyId, filterType, month, quarter, year, cancellationToken);

                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSalaryTaxRecord([FromBody] DeleteRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(request.Id))
                    return Json(new { success = false, message = "Invalid request." });

                var result = await _unitOfWork.salaryTaxRepository
                    .DeleteEmployeeSalaryTaxAsync(companyId, request.Id, cancellationToken);

                return Json(new
                {
                    success = result,
                    message = result ? "Record deleted successfully." : "Failed to delete record."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCompanyInfo(CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var company = await _unitOfWork.companyRepository
                    .GetByIdAsync(companyId, cancellationToken);

                if (company == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Company information not found."
                    });
                }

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
                return Json(new
                {
                    success = false,
                    message = $"An error occurred: {ex.Message}"
                });
            }
        }
    }
   
}