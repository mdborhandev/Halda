using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO;
using Halda.Core.Enums;
using Halda.Core.Models;
using Halda.Core.Models.Process;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class FestivalBonusController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public FestivalBonusController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
        }

        //public IActionResult Index()
        //{
        //    return View();
        //}

        public IActionResult Index()
        {
            return View("~/Views/ProcessIndex/Index.cshtml");
        }

        public IActionResult FestivalBonusData()
        {
            return View("~/Views/ProcessIndex/FestivalBonusData.cshtml");
        }


        [HttpGet]
        public async Task<IActionResult> GetBonusTypes()
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var bonusTypes = await _unitOfWork.festivalBonusRepository.GetBonusTypesByCompanyAsync(companyId);

                return Json(new { success = true, data = bonusTypes });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveBonusType([FromBody] SaveBonusTypeDto dto)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                if (string.IsNullOrWhiteSpace(dto.BonusTypeName))
                {
                    return Json(new { success = false, message = "Bonus type name is required." });
                }

                // Check if bonus type already exists for this company
                var existingBonusType = await _unitOfWork.festivalBonusRepository
                    .CheckBonusTypeExistsAsync(companyId, dto.BonusTypeName.Trim());

                if (existingBonusType)
                {
                    return Json(new { success = false, message = "This bonus type already exists." });
                }

                // Get the next order number
                var maxOrder = await _unitOfWork.festivalBonusRepository.GetMaxOrderByTypeAsync(companyId, "Bonus");

                var variableData = new VariableData
                {
                    Id = Guid.NewGuid().ToString(),
                    Type = "Bonus",
                    Value = dto.BonusTypeName.Trim(),
                    CompanyId = companyId,
                    Order = maxOrder + 1
                };

                await _unitOfWork.festivalBonusRepository.AddAsync(variableData);
                await _unitOfWork.SaveAsync(CancellationToken.None);

                return Json(new
                {
                    success = true,
                    message = "Bonus type saved successfully.",
                    data = new { id = variableData.Id, text = variableData.Value }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ProcessFestivalBonus([FromBody] FestivalBonusProcessDto dto)
        {
            try
            {
                if (dto == null)
                {
                    Console.WriteLine("DTO is null");
                    return Json(new { success = false, message = "Request body is null or invalid." });
                }

                var companyId = User.GetCompanyId();
                Console.WriteLine($"Company ID: {companyId}");
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                if (dto.EmployeeIds == null || !dto.EmployeeIds.Any())
                {
                    return Json(new { success = false, message = "No employees selected." });
                }

                if (string.IsNullOrEmpty(dto.BonusTypeId))
                {
                    return Json(new { success = false, message = "Bonus type is required." });
                }

                if (dto.ServiceLengthRanges == null || !dto.ServiceLengthRanges.Any())
                {
                    return Json(new { success = false, message = "At least one service length range is required." });
                }

                // Validate service length ranges
                foreach (var range in dto.ServiceLengthRanges)
                {
                    if (range.MinServiceLength < 0 || range.MaxServiceLength <= range.MinServiceLength)
                    {
                        return Json(new { success = false, message = "Invalid service length range." });
                    }
                    if (range.Percentage <= 0 || range.Percentage > 100)
                    {
                        return Json(new { success = false, message = "Percentage must be between 0 and 100." });
                    }
                }

                if (!DateTime.TryParse(dto.BonusDate, out var parsedBonusDate))
                {
                    return Json(new { success = false, message = "Invalid bonus date format. Expected YYYY-MM-DD." });
                }

                // Convert to UTC
                var localTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Asia Standard Time");
                var localDateTime = DateTime.SpecifyKind(parsedBonusDate, DateTimeKind.Unspecified);
                var localDateTimeWithOffset = new DateTimeOffset(localDateTime, localTimeZone.GetUtcOffset(localDateTime));
                var utcBonusDate = localDateTimeWithOffset.ToUniversalTime().DateTime;
                utcBonusDate = DateTime.SpecifyKind(utcBonusDate, DateTimeKind.Utc);

                Console.WriteLine($"Parsed UTC Bonus Date: {utcBonusDate:yyyy-MM-dd HH:mm:ss.ffffffZ}");

                var (success, processedCount, message) = await _unitOfWork.festivalBonusRepository.ProcessFestivalBonusAsync(
                    companyId,
                    dto.EmployeeIds,
                    dto.BonusTypeId,
                    utcBonusDate,
                    dto.SalaryType,
                    dto.ServiceLengthRanges,
                    dto.Stamp
                );

                // Split the message into success and error parts
                string successMessage = "";
                string errorMessage = "";

                if (message.Contains(". Issues with:"))
                {
                    var parts = message.Split(new[] { ". Issues with:" }, StringSplitOptions.None);
                    successMessage = parts[0].Trim();
                    errorMessage = parts.Length > 1 ? "Issues with: " + parts[1].Trim() : "";
                }
                else if (message.StartsWith("Successfully processed"))
                {
                    successMessage = message;
                }
                else
                {
                    errorMessage = message;
                }

                return Json(new
                {
                    success = success,
                    processedCount = processedCount,
                    successMessage = successMessage,
                    errorMessage = errorMessage
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.ToString()}");
                return Json(new
                {
                    success = false,
                    message = $"Error processing festival bonus: {ex.Message}",
                    successMessage = "",
                    errorMessage = $"Error processing festival bonus: {ex.Message}"
                });
            }
        }

        //[HttpGet]
        //public async Task<IActionResult> GetFestivalBonusData()
        //{
        //    try
        //    {
        //        var companyId = User.GetCompanyId();
        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return Json(new { success = false, message = "Company ID is missing." });
        //        }

        //        var bonusData = await _unitOfWork.festivalBonusRepository.GetFestivalBonusDataAsync(companyId);

        //        return Json(new { success = true, data = bonusData });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = ex.Message });
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> DeleteFestivalBonus([FromBody] DeleteBonusDto dto)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                if (string.IsNullOrEmpty(dto.Id))
                {
                    return Json(new { success = false, message = "Bonus record ID is missing." });
                }

                var success = await _unitOfWork.festivalBonusRepository.DeleteFestivalBonusAsync(dto.Id, companyId);
                if (!success)
                {
                    return Json(new { success = false, message = "Festival bonus record not found or already deleted." });
                }

                await _unitOfWork.SaveAsync(CancellationToken.None);
                return Json(new { success = true, message = "Festival bonus record deleted successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error deleting festival bonus: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetFestivalBonusData(
    [FromQuery] string filterType = "monthly",
    [FromQuery] int? year = null,
    [FromQuery] int? month = null,
    [FromQuery] string quarter = null)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                var filter = new FestivalBonusFilterDto
                {
                    FilterType = filterType,
                    Year = year,
                    Month = month,
                    Quarter = quarter
                };

                var bonusData = await _unitOfWork.festivalBonusRepository
                    .GetFestivalBonusDataAsync(companyId, filter);

                return Json(new { success = true, data = bonusData });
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