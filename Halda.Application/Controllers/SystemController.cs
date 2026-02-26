using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Models.System;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;



namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class SystemController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public SystemController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
        }


        //public IActionResult Index()
        //{
        //    ViewBag.CompanyId = User.GetCompanyId(); ;
        //    ViewBag.CreatedByUserId = User.GetUserId();
        //    return View();
        //}

        public IActionResult Helplinkinfo()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();
            return View();
        }

        //public async Task<IActionResult> Index()
        //{
        //    var helpLinkInfo = await _unitOfWork.helpLinkInfoRepository.GetAllAsync(CancellationToken.None);
        //    return View(helpLinkInfo);
        //}


        //// GET: System/Create
        //public IActionResult Create()
        //{
        //    return View();
        //}

        //// POST: System/Create
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(HelpLinkInfo helpLinkInfo)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            await _unitOfWork.helpLinkInfoRepository.AddAsync(helpLinkInfo);
        //            await _unitOfWork.helpLinkInfoRepository.SaveAsync();
        //            return RedirectToAction(nameof(Index));
        //        }
        //        catch (Exception ex)
        //        {
        //            ModelState.AddModelError("", "Error occurred while saving: " + ex.Message);
        //        }
        //    }
        //    return View(helpLinkInfo);
        //}


        //// GET: System/Edit/{id}
        //public async Task<IActionResult> Edit(string id)
        //{
        //    if (id == null) return NotFound();

        //    var helpLinkInfo = await _unitOfWork.helpLinkInfoRepository.GetByIdAsync(id, CancellationToken.None);
        //    if (helpLinkInfo == null) return NotFound();

        //    return View(helpLinkInfo);
        //}

        //// POST: System/Edit/{id}
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(string id, HelpLinkInfo helpLinkInfo)
        //{
        //    if (id != helpLinkInfo.Id) return NotFound();

        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            await _unitOfWork.helpLinkInfoRepository.EditAsync(helpLinkInfo);
        //            await _unitOfWork.helpLinkInfoRepository.SaveAsync();
        //            return RedirectToAction(nameof(Index));
        //        }
        //        catch (Exception ex)
        //        {
        //            ModelState.AddModelError("", "Error occurred while updating: " + ex.Message);
        //        }
        //    }
        //    return View(helpLinkInfo);
        //}

        //// GET: System/Delete/{id}
        //public async Task<IActionResult> Delete(string id)
        //{
        //    if (id == null) return NotFound();

        //    var helpLinkInfo = await _unitOfWork.helpLinkInfoRepository.GetByIdAsync(id, CancellationToken.None);
        //    if (helpLinkInfo == null) return NotFound();

        //    return View(helpLinkInfo);
        //}

        //// POST: System/Delete/{id}
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed(string id)
        //{
        //    try
        //    {
        //        await _unitOfWork.helpLinkInfoRepository.RemoveAsync(id);
        //        await _unitOfWork.helpLinkInfoRepository.SaveAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch (Exception ex)
        //    {
        //        ModelState.AddModelError("", "Error occurred while deleting: " + ex.Message);
        //        var helpLinkInfo = await _unitOfWork.helpLinkInfoRepository.GetByIdAsync(id, CancellationToken.None);
        //        return View("Delete", helpLinkInfo);
        //    }
        //}


        //[HttpGet]
        //public async Task<IActionResult> GetPageHelp(string pageKey)
        //{
        //    var helpInfo = await _unitOfWork.helpLinkInfoRepository
        //        .SingleOrDefaultAsync(
        //            selector: x => new
        //            {
        //                x.Description,  // Modal title
        //                x.PageInfo,     // Modal content
        //                x.VideoUrl      // Video URL
        //            },
        //            predicate: x => x.PageKey == pageKey,
        //            token: CancellationToken.None // Provide a valid CancellationToken
        //        );

        //    return Json(helpInfo);
        //}

        //--------------------Based on Halda action method------------------------------



        //[HttpGet]
        //public async Task<IActionResult> SearchHelpLinkInfo(string searchTerm, string selectedvalue,HelpLinkInfo model, CancellationToken token)
        //{
        //    try
        //    {
        //        var companyId = User.GetCompanyId(); ;

        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "No Company ID found for the current user."
        //            });
        //        }
        //        var banks = await _unitOfWork.bankRepository.GetAllBank(searchTerm, companyId, selectedvalue, token);

        //        // Return the search result in the response
        //        return Ok(banks);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle exceptions
        //        return StatusCode(500, new { error = true, message = ex.Message });
        //    }
        //}





        [HttpPost]
        public async Task<IActionResult> SaveHelplinkinfo([FromBody] HelpLinkInfo model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid help link data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId(); ;
                var userId = User.GetUserId();

                // Validate uniqueness of BranchName under the same CompanyId
                //var existinghelplinkinfo = await _unitOfWork.helpLinkInfoRepository.SingleOrDefaultAsync(
                //    b => b,
                //    token,
                //    predicate: b =>
                //        b.CompanyId == companyId &&
                //        b.PageKey.ToLower() == model.PageKey.ToLower() &&
                //        b.Id != model.Id // Exclude the current bank when updating
                //);
                // Check for existing help link only if PageKey is provided
                if (!string.IsNullOrEmpty(model.PageKey))
                {
                    var existinghelplinkinfo = await _unitOfWork.helpLinkInfoRepository.SingleOrDefaultAsync(
                        b => b,
                        token,
                        predicate: b =>
                            b.CompanyId == companyId &&
                            b.PageKey != null &&
                            b.PageKey.ToLower() == model.PageKey.ToLower() &&
                            b.Id != model.Id
                    );

                    if (existinghelplinkinfo != null)
                    {
                        return BadRequest(new { error = true, message = "A Help link with this page key already exists in the company" });
                    }
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.helpLinkInfoRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                    await _unitOfWork.helpLinkInfoRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
           catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }






        [AllowAnonymous]
        public async Task<JsonResult> GetAllHelpLinkInfo(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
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

                var helpLinkList = await _unitOfWork.helpLinkInfoRepository.GetHelpLinkInfoAsync(searchquery, companyId, token, page, (int)size);

                if (helpLinkList == null || !helpLinkList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.helpLinkInfoRepository.GetTotalRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = helpLinkList,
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
        public async Task<IActionResult> DeleteHelpLink(string id, CancellationToken token)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest(new { success = "0", msg = "Invalid Id" });
            try
            {
                await _unitOfWork.helpLinkInfoRepository.SoftDeleteAsync(id);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }



        //Help Link
        [HttpGet]
        public async Task<IActionResult> GetPageHelp(string pageKey)
        {
            try
            {
                if (string.IsNullOrEmpty(pageKey))
                    return Json(new { error = true, message = "Page key is required" });

                var companyId = User.GetCompanyId();

                var helpInfo = await _unitOfWork.helpLinkInfoRepository.SingleOrDefaultAsync(
                    selector: x => new
                    {
                        x.Description,  // Modal title
                        x.PageInfo,    // Modal content
                        x.VideoUrl,    // Video URL
                        x.PageKey      // For debugging
                    },
                    predicate: x => x.PageKey.ToLower() == pageKey.ToLower() &&
                                   x.CompanyId == companyId &&
                                   !x.IsDelete,
                    token: CancellationToken.None
                );

                if (helpInfo == null)
                {
                    return Json(new { error = true, message = $"No help content found for page: {pageKey}" });
                }

                return Json(new { error = false, data = helpInfo });
            }
            catch (Exception ex)
            {
                return Json(new { error = true, message = ex.Message });
            }
        }

    }
}
