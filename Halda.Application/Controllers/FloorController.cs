using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class FloorController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public FloorController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
        }

        public ActionResult AddFloor()
        {
            ViewBag.CompanyId =  User.GetCompanyId();;
            ViewBag.UserId = User.GetUserId();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SaveFloor([FromBody] Floor model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Floor data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId =  User.GetCompanyId();;
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                // Check for duplicate floor name within the same company
                var existingFloor = await _unitOfWork.floorRepository.SingleOrDefaultAsync(
                    f => f,
                    token,
                    predicate: f =>
                        f.CompanyId == companyId &&
                        f.FloorName.ToLower() == model.FloorName.ToLower() &&
                        f.Id != model.Id // Exclude the current floor when updating
                );

                if (existingFloor != null)
                {
                    return BadRequest(new { error = true, message = "A floor with this name already exists in the company" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.floorRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.floorRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [AllowAnonymous]
        public async Task<JsonResult> GetFloorList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
        {
            try
            {
                var companyId =  User.GetCompanyId();;
                //var companyId = "d5ba21d9-e99c-46a5-8ab0-191039dc4e06";

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var floorlist = await _unitOfWork.floorRepository.GetFloorListAsync(searchquery, companyId, token, page, (int)size);

                if (floorlist == null || !floorlist.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.floorRepository.GetTotalRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = floorlist,
                    totalRecordCount = totalRecordCount,
                    pageCount = pageCount
                });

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
        public async Task<IActionResult> DeleteFloor(string floorid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.floorRepository.SoftDeleteAsync(floorid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });

            }
            catch (Exception)
            {

                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchFloor(string searchTerm, CancellationToken token)
        {
            try
            {
                var companyId =  User.GetCompanyId();;

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                var floors = await _unitOfWork.floorRepository.GetAllFloor(searchTerm, companyId, token);

                // Return the search result in the response
                return Ok(floors);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }
        
        [HttpGet]
        public async Task<IActionResult> GetSLNo(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId(); 
                var Sl = await _unitOfWork.floorRepository.GetSLNo(companyId, token);
                
                return Ok(Sl);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }
    }
}
