using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class LineController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public LineController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
        }

        public ActionResult AddLine()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SavePlusLine([FromBody] Line model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Line data" });
            }

            try
            {
                var CompanyId = User.GetCompanyId(); ;
                var UserId = User.GetUserId();

                var existingDesignation = await _unitOfWork.lineRepository.SingleOrDefaultAsync(
                 d => d,
                 token,
                 predicate: d =>
                     d.LineName.ToLower() == model.LineName.ToLower() &&
                     d.CompanyId == CompanyId
             );

                if (existingDesignation != null)
                {
                    return BadRequest(new { error = true, message = "This name already exists in the Line" });
                }

                model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                await _unitOfWork.lineRepository.AddAsync(model);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { error = false, model.Id, model.LineName, message = "Saved successfully" });

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveLine([FromBody] Line model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Line data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId(); ;
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { error = true, message = "CompanyId is missing" });
                }

                // Check for duplicate line name within the same company
                var existingLine = await _unitOfWork.lineRepository.SingleOrDefaultAsync(
                    l => l,
                    token,
                    predicate: l =>
                        l.CompanyId == companyId &&
                        l.LineName.ToLower() == model.LineName.ToLower() &&
                        l.Id != model.Id // Exclude the current line when updating
                );

                if (existingLine != null)
                {
                    return BadRequest(new { error = true, message = "A line with this name already exists in the company" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.lineRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.lineRepository.AddAsync(model);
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
        public async Task<JsonResult> GetLineList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
        {
            try
            {
                var companyId = User.GetCompanyId(); ;
                // var companyId = "d5ba21d9-e99c-46a5-8ab0-191039dc4e06";

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var lineList = await _unitOfWork.lineRepository.GetLineListAsync(searchquery, companyId, token, page, (int)size);

                if (lineList == null || !lineList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.lineRepository.GetTotalRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = lineList,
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
        public async Task<IActionResult> DeleteLine(string lineid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.lineRepository.RemoveAsync(lineid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });

            }
            catch (Exception)
            {

                throw;
            }
        }


        [HttpGet]
        public async Task<IActionResult> SearchLine(string searchTerm, string selectedvalue, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId(); ;

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }
                var lines = await _unitOfWork.lineRepository.GetAllLine(searchTerm, companyId, selectedvalue, token);

                // Return the search result in the response
                return Ok(lines);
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
                var Sl = await _unitOfWork.lineRepository.GetSLNo(companyId, token);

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
