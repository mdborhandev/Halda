using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class SectionController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public SectionController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor): base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
        }

        public ActionResult AddSection()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SavePlusSection([FromBody] Section model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Section data" });
            }

            try
            {
                var CompanyId = User.GetCompanyId(); ;
                var UserId = User.GetUserId();

                var existingDesignation = await _unitOfWork.sectionRepository.SingleOrDefaultAsync(
                  d => d,
                  token,
                  predicate: d =>
                      d.SecName.ToLower() == model.SecName.ToLower() &&
                      d.CompanyId == CompanyId
                );

                if (existingDesignation != null)
                {
                    return BadRequest(new { error = true, message = "This name already exists in the Section" });
                }

                model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                await _unitOfWork.sectionRepository.AddAsync(model);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { error = false, model.Id, model.SecName, message = "Saved successfully" });

            }
            catch (Exception ex)
            {
                throw;
            }
        }


        [HttpPost]
        public async Task<IActionResult> SavePlusSubSection([FromBody] SubSection model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Section data" });
            }

            try
            {
                var CompanyId = User.GetCompanyId(); ;
                var UserId = User.GetUserId();

                // Check if a subsection with the same name already exists under the same section
                var existingSubSection = await _unitOfWork.subSectionRepository.SingleOrDefaultAsync(
                    d => d,
                    token,
                    predicate: d =>
                        d.SubSectionName.ToLower() == model.SubSectionName.ToLower() &&
                        d.SectionId == model.SectionId && // Ensure it's within the same section
                        d.CompanyId == CompanyId
                );

                if (existingSubSection != null)
                {
                    return BadRequest(new { error = true, message = "A sub-section with this name already exists under the same section, and company" });
                }

                model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                await _unitOfWork.subSectionRepository.AddAsync(model);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { error = false, model.Id, model.SubSectionName, message = "Saved successfully" });

            }
            catch (Exception ex)
            {
                throw;
            }
        }


        [HttpPost]
        public async Task<IActionResult> SaveSection([FromBody] Section model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Section data" });
            }

            try
            {
                // Get CompanyId from claims
                var companyId = User.GetCompanyId(); ;
                var userId = User.GetUserId();

                // Validate uniqueness within the same Department and Company
                var existingSection = await _unitOfWork.sectionRepository.SingleOrDefaultAsync(
                    s => s,
                    token,
                    predicate: s =>
                        s.CompanyId == companyId &&
                        s.SecName.ToLower() == model.SecName.ToLower() &&
                        s.Id != model.Id // Exclude the current section when updating
                );

                if (existingSection != null)
                {
                    return BadRequest(new { error = true, message = "A section with this name already exists under the same department and company" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.sectionRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.sectionRepository.AddAsync(model);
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
        public async Task<JsonResult> GetSectionList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
        {
            try
            {
                var companyId = User.GetCompanyId(); ;
                //var companyId = "d5ba21d9-e99c-46a5-8ab0-191039dc4e06";

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var sectionlist = await _unitOfWork.sectionRepository.GetSectionListAsync(searchquery, companyId, token, page, (int)size);

                if (sectionlist == null || !sectionlist.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.sectionRepository.GetTotalRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = sectionlist,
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
        public async Task<IActionResult> DeleteSection(string sectionid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.sectionRepository.SoftDeleteAsync(sectionid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });

            }
            catch (Exception)
            {

                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchSection(string searchTerm, string selectedvalue, CancellationToken token)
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
                var sections = await _unitOfWork.sectionRepository.GetAllSection(searchTerm, companyId, selectedvalue, token);

                // Return the search result in the response
                return Ok(sections);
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
                var Sl = await _unitOfWork.sectionRepository.GetSLNo(companyId, token);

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
