using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO.Administration;
using Halda.Core.Models.Attendance;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Halda.Application.APIControllers
{
   // [ChitraAuthorization]
    public class MShiftController : MApiBaseController
    {

        private readonly IUnitOfWork unitOfWork;

        public MShiftController(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        [HttpPost]
        [Route("SaveShiftApi")]
        public async Task<IActionResult> SaveShiftApi([FromBody] ShiftDTO model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid shift data" });
            }

            try
            {
                var companyId =  User.GetCompanyId();
                var userId = User.GetUserId();

                // Check for duplicate department name within the same company
                var existingShift = await unitOfWork.shiftRepository.SingleOrDefaultAsync(
                    d => d,
                    token,
                    predicate: d =>
                        d.CompanyId == companyId &&
                        d.ShiftName.ToLower() == model.ShiftName.ToLower() &&
                        d.Id != model.Id // Exclude the current department when updating
                );

                if (existingShift != null)
                {
                    return BadRequest(new { error = true, message = "This shift was already exists in the company" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.UserId = userId;

                // Map DepartmentDTO to Department entity
                var Shift = new Shift
                {
                    ShiftName = model.ShiftName,
                    ShiftType = model.ShiftType,
                    ShiftIn = model.ShiftIn,
                    ShiftOut = model.ShiftOut,
                    ShiftLate = model.ShiftLate,
                    BreakIn = model.BreakIn,
                    BreakOut = model.BreakOut,
                    SecondBreakIn = model.SecondBreakIn,
                    SecondBreakOut = model.SecondBreakOut,
                    EarlyEntryMarginTime = model.EarlyEntryMarginTime,
                    LateEntryMarginTime = model.LateEntryMarginTime,
                    EarlyExitMarginTime = model.EarlyExitMarginTime,
                    LateExitMarginTime = model.LateExitMarginTime,
                    ThirdBreakIn = model.ThirdBreakIn,
                    ThirdBreakOut = model.ThirdBreakOut,
                    NightCross = model.NightCross,
                    WeekendAllowTime = model.WeekendAllowTime,
                    TotalHour = model.TotalHour,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = string.IsNullOrEmpty(model.Id) ? DateTime.UtcNow : null,
                    DateUpdated = !string.IsNullOrEmpty(model.Id) ? DateTime.UtcNow : null
                };

                if (!string.IsNullOrEmpty(model.Id))
                {
                    var ShiftUpdate = new Shift
                    {
                        Id =  model.Id ,
                        ShiftName = model.ShiftName,
                        ShiftType = model.ShiftType,
                        ShiftIn = model.ShiftIn,
                        ShiftOut = model.ShiftOut,
                        ShiftLate = model.ShiftLate,
                        BreakIn = model.BreakIn,
                        BreakOut = model.BreakOut,
                        SecondBreakIn = model.SecondBreakIn,
                        SecondBreakOut = model.SecondBreakOut,
                        ThirdBreakIn = model.ThirdBreakIn,
                           EarlyEntryMarginTime = model.EarlyEntryMarginTime,
                    LateEntryMarginTime = model.LateEntryMarginTime,
                    EarlyExitMarginTime = model.EarlyExitMarginTime,
                    LateExitMarginTime = model.LateExitMarginTime,
                        
                        ThirdBreakOut = model.ThirdBreakOut,
                        NightCross = model.NightCross,
                        WeekendAllowTime = model.WeekendAllowTime,
                        TotalHour = model.TotalHour,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        DateAdded = string.IsNullOrEmpty(model.Id) ? DateTime.UtcNow : null,
                        DateUpdated = !string.IsNullOrEmpty(model.Id) ? DateTime.UtcNow : null
                    };
                    await unitOfWork.shiftRepository.EditAsync(ShiftUpdate);
                    await unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    //model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await unitOfWork.shiftRepository.AddAsync(Shift);
                    await unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    [HttpGet] 
    [Route("GetShifts")]   
    public async Task<IActionResult> GetShifts(CancellationToken token)
    {
        try
        {
            var companyId =  User.GetCompanyId();
                var userId = User.GetUserId();
            var shifts = await unitOfWork.shiftRepository.GetAsync(
                token
            );

            if (shifts == null || !shifts.Any())
            {
                return Ok(new { error = false, message = "No shifts found", data = new List<object>() });
            }

            return Ok(new { data = shifts });

            




    }
    catch (Exception ex)
    {
        return StatusCode(500, new { error = true, message = "An error occurred while fetching shifts", details = ex.Message });
    }
    
    }


        [HttpGet]
        [Route("ShiftsDropdown")]
        public async Task<IActionResult> GetShiftsForDropdown(CancellationToken token)
        {
            try
            {
                var companyId =  User.GetCompanyId();
                var shifts = await unitOfWork.shiftRepository.GetAsync(
                    token
                );

                if (shifts == null || !shifts.Any())
                {
                    return Ok(new { error = false, message = "No shifts found", data = new List<object>() });
                }

                return Ok(new { error = false, message = "Shifts retrieved successfully", data = shifts });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred while fetching shifts", details = ex.Message });
            }
        }
     
        [HttpGet]
        [Route("GetShiftList")]
        public async Task<IActionResult> GetShiftList(string? comId, string? searchTerm, CancellationToken token)
        {
            try
            {
                var companyId = comId != null ? comId : User.GetCompanyId();
                //var companyId = User.Claims.FirstOrDefault(x => x.Type == ChitraClaim.CompanyId)?.Value;
                var shifts = await unitOfWork.shiftRepository.GetShiftList(searchTerm, companyId!, token);

                if (string.IsNullOrEmpty(companyId))
                {
                    return new JsonResult(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                if (shifts == null || !shifts.Any())
                {
                    return Ok(new { error = false, message = "No shifts found", data = new List<object>() });
                }

                return Ok(new { error = false, message = "Shifts retrieved successfully", data = shifts });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred while fetching shifts", details = ex.Message });
            }
        }

    // detect     shift 
    [HttpGet]
    [Route("DeleteShiftInfo")]
    public async Task<IActionResult> DeleteShift(string id, CancellationToken token)
    {
        try
        {
            var companyId =  User.GetCompanyId();
            var userId = User.GetUserId();
            var shift = await unitOfWork.shiftRepository.SingleOrDefaultAsync(
                d => d,
                token,
                predicate: d =>
                    d.CompanyId == companyId &&
                    d.Id == id
            );

            if (shift == null)
            {
                return BadRequest(new { error = true, message = "Shift not found" });
            }

            await unitOfWork.shiftRepository.RemoveAsync(shift);
            await unitOfWork.SaveAsync(token);

            return Ok(new { error = false, message = "Shift deleted successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = true, message = "This Has been Assign by Employee", details = ex.Message });
        }
    }
}}