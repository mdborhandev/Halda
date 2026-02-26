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
    public class DesignationController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public DesignationController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
        }


        public ActionResult AddDesignation()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> SavePlusDesignation([FromBody] Designation model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Designation data" });
            }

            try
            {
                var CompanyId = User.GetCompanyId(); ;
                var UserId = User.GetUserId();

                var existingDesignation = await _unitOfWork.designationRepository.SingleOrDefaultAsync(
                   d => d,
                   token,
                   predicate: d =>
                       d.DepartmentId == model.DepartmentId && // Ensure it's within the same department
                       d.DesigName.ToLower() == model.DesigName.ToLower() &&
                       d.CompanyId == CompanyId
               );

                if (existingDesignation != null)
                {
                    return BadRequest(new { error = true, message = "A Designation with this name already exists under the same Department, and company" });
                }


                model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                await _unitOfWork.designationRepository.AddAsync(model);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { error = false, model.Id, model.DesigName, message = "Saved successfully" });

            }
            catch (Exception ex)
            {
                throw;
            }
        }


        [HttpPost]
        public async Task<IActionResult> SaveDesignation([FromBody] Designation model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Designation data" });
            }

            try
            {
                // Get CompanyId and CreatedByUserId from claims
                var companyId = User.GetCompanyId(); ;
                var userId = User.GetUserId();

                // Check for duplicate designation name within the same company and department
                var existingDesignation = await _unitOfWork.designationRepository.SingleOrDefaultAsync(
                    d => d,
                    token,
                    predicate: d =>
                        d.CompanyId == companyId &&
                        d.DepartmentId == model.DepartmentId && // Ensure it's within the same department
                        d.DesigName.ToLower() == model.DesigName.ToLower() &&
                        d.Id != model.Id // Exclude the current designation when updating
                );

                if (existingDesignation != null)
                {
                    return BadRequest(new { error = true, message = "A designation with this name already exists in the department and company" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                if (model.IsRoot == true)
                {
                    // Fetch all other designations in the same company and department that are marked as root
                    var otherRootDesignations = (await _unitOfWork.designationRepository
                        .Find(x => x.CompanyId == companyId
                            && x.DepartmentId == model.DepartmentId
                            && x.Id != model.Id
                            && x.IsRoot == true))
                        .ToList();

                    // Set IsRoot = false for all those other designations
                    foreach (var desig in otherRootDesignations)
                    {
                        desig.IsRoot = false;
                        await _unitOfWork.designationRepository.EditAsync(desig);
                    }
                }


                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.designationRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set

                    // Doc Prefix code
                    string uniqueNumber = "C-" + DateTime.Now.ToString("ddMMyyHHmmssfff");
                    var doctypeId = _unitOfWork.docTypeRepository.GetAll().Where(x => x.DocType == "Designation").Select(x => x.Id).FirstOrDefault();
                    if (doctypeId != null)
                    {
                        var docPrefix = _unitOfWork.documentPrefixRepository.GetAll().Where(x => x.CompanyId == companyId && x.DocTypeId == doctypeId).FirstOrDefault();
                        if (docPrefix != null)
                        {
                            uniqueNumber = GetSalesCode(doctypeId);
                        }
                    }

                    if (model.DesigCode == "N/A" || model.DesigCode.Length == 0)
                    {
                        model.DesigCode = uniqueNumber;
                    }
                    // Doc Prefix code

                    await _unitOfWork.designationRepository.AddAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Saved successfully" });
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // Doc Prefix function //
        public string GetSalesCode(string doctypeId)
        {
            var companyId = User.GetCompanyId();
            ViewBag.CompanyId = companyId;

            var docPrefix = _unitOfWork.documentPrefixRepository.GetAll().Where(x => x.CompanyId == companyId && x.DocTypeId == doctypeId).FirstOrDefault();

            if (docPrefix.MonthSuffix == false && docPrefix.YearSuffix == false && docPrefix.DateSuffix == false)
            {
                var docNo = docPrefix.LastDocNo + 1;
                var code = docPrefix.DocPrefix + "_" + docNo.ToString();

                docPrefix.LastDocNo += 1;
                docPrefix.LastGeneratedCode = code;
                _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                return code;
            }
            else if (docPrefix.YearSuffix == true)
            {
                string yearFormat = docPrefix.Format.Contains("yyyy") ? "yyyy" : "yy";


                DateTime currentDate = DateTime.Now;

                int currentYear = int.Parse(currentDate.ToString(yearFormat));

                if (docPrefix.LastGeneratedCode == null)
                {
                    var docNo = docPrefix.LastDocNo + 1;
                    var code = docPrefix.DocPrefix + "_" + currentYear.ToString() + "_" + docNo.ToString();

                    docPrefix.LastDocNo += 1;
                    docPrefix.LastGeneratedCode = code;
                    _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                    return code;
                }
                else
                {
                    int firstUnderscoreIndex = docPrefix.LastGeneratedCode.IndexOf('_');

                    int secondUnderscoreIndex = docPrefix.LastGeneratedCode.IndexOf('_', firstUnderscoreIndex + 1);

                    int yearSubstring = int.Parse(docPrefix.LastGeneratedCode.Substring(firstUnderscoreIndex + 1, secondUnderscoreIndex - firstUnderscoreIndex - 1));

                    if (yearFormat == "yy" && yearSubstring > 100)
                    {
                        yearSubstring = yearSubstring % 100;
                    }

                    if (yearSubstring < currentYear)
                    {
                        var docNo = docPrefix.FirstDocNo + 1;
                        var code = docPrefix.DocPrefix + "_" + currentYear.ToString() + "_" + docNo.ToString();

                        docPrefix.LastDocNo = docPrefix.FirstDocNo;
                        docPrefix.LastDocNo += 1;
                        docPrefix.LastGeneratedCode = code;
                        _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                        return code;
                    }
                    else
                    {
                        var docNo = docPrefix.LastDocNo + 1;
                        var code = docPrefix.DocPrefix + "_" + currentYear.ToString() + "_" + docNo.ToString();

                        docPrefix.LastDocNo += 1;
                        docPrefix.LastGeneratedCode = code;
                        _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                        return code;
                    }
                }
            }
            else if (docPrefix.MonthSuffix == true)
            {
                DateTime currentDate = DateTime.Now;

                string[] formatparts = docPrefix.Format.Split('/');


                int currentYear = int.Parse(currentDate.ToString(formatparts[1]));
                int currentMonth = int.Parse(currentDate.ToString(formatparts[0]));

                if (docPrefix.LastGeneratedCode == null)
                {
                    var docNo = docPrefix.LastDocNo + 1;
                    var code = docPrefix.DocPrefix + "_" + currentMonth.ToString() + "/" + currentYear.ToString() + "_" + docNo.ToString();

                    docPrefix.LastDocNo += 1;
                    docPrefix.LastGeneratedCode = code;
                    _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                    return code;
                }
                else
                {
                    string[] parts = docPrefix.LastGeneratedCode.Split('_');
                    string[] parts2 = parts[1].Split('/');

                    int month = int.Parse(parts2[0]);
                    int year = int.Parse(parts2[1]);

                    if (month < currentMonth && year <= currentYear)
                    {
                        var docNo = docPrefix.FirstDocNo + 1;
                        var code = docPrefix.DocPrefix + "_" + currentMonth.ToString() + "/" + currentYear.ToString() + "_" + docNo.ToString();

                        docPrefix.LastDocNo = docPrefix.FirstDocNo;
                        docPrefix.LastDocNo += 1;
                        docPrefix.LastGeneratedCode = code;
                        _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                        return code;
                    }
                    else
                    {
                        var docNo = docPrefix.LastDocNo + 1;
                        var code = docPrefix.DocPrefix + "_" + currentMonth.ToString() + "/" + currentYear.ToString() + "_" + docNo.ToString();

                        docPrefix.LastDocNo += 1;
                        docPrefix.LastGeneratedCode = code;
                        _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                        return code;
                    }
                }
            }
            else if (docPrefix.DateSuffix == true)
            {
                DateTimeOffset currentDate = DateTimeOffset.Now;

                var dateFormat = docPrefix.Format;
                string formattedDate = $"{currentDate.ToString(dateFormat)}";


                if (docPrefix.LastGeneratedCode == null)
                {
                    var docNo = docPrefix.LastDocNo + 1;
                    var code = docPrefix.DocPrefix + "_" + formattedDate + "_" + docNo.ToString();

                    docPrefix.LastDocNo += 1;
                    docPrefix.LastGeneratedCode = code;
                    _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                    return code;
                }
                else
                {
                    string inputString = docPrefix.LastGeneratedCode;
                    string[] parts = inputString.Split('_');

                    string dateString = parts[1];

                    DateTime date = DateTime.Parse(dateString);

                    if (date.Date < currentDate.Date)
                    {
                        var docNo = docPrefix.FirstDocNo + 1;
                        var code = docPrefix.DocPrefix + "_" + formattedDate + "_" + docNo.ToString();

                        docPrefix.LastDocNo = docPrefix.FirstDocNo;
                        docPrefix.LastDocNo += 1;
                        docPrefix.LastGeneratedCode = code;
                        _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                        return code;
                    }
                    else
                    {
                        var docNo = docPrefix.LastDocNo + 1;
                        var code = docPrefix.DocPrefix + "_" + formattedDate + "_" + docNo.ToString();

                        docPrefix.LastDocNo += 1;
                        docPrefix.LastGeneratedCode = code;
                        _unitOfWork.documentPrefixRepository.EditAsync(docPrefix);
                        return code;
                    }
                }
            }

            return "";
        }


        [AllowAnonymous]
        public async Task<JsonResult> GetDesignationList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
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

                var desgList = await _unitOfWork.designationRepository.GetDesignationListAsync(searchquery, companyId, token, page, (int)size);

                if (desgList == null || !desgList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.designationRepository.GetTotalRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = desgList,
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
        public async Task<IActionResult> DeleteDesignation(string desgid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.designationRepository.SoftDeleteAsync(desgid);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = "1", msg = "Deleted Successfully" });

            }
            catch (Exception)
            {

                throw;
            }
        }

        //[HttpPost]
        //[AllowAnonymous]
        //public async Task<IActionResult> SaveDesignation([FromBody] Designation model, CancellationToken token)
        //{
        //    try
        //    {
        //        var comid =  User.GetCompanyId();;
        //        var userid = User.GetUserId();

        //        model.CompanyId = "d5ba21d9-e99c-46a5-8ab0-191039dc4e06";
        //        model.CreatedByUserId = "a605e7ca-e449-440f-816a-6016b9d52322";

        //        await _unitOfWork.designationRepository.AddAsync(model);
        //        await _unitOfWork.Save(token);
        //        TempData["Message"] = "Data Save Successfully";
        //        TempData["Status"] = "1";
        //        return Ok(new { error = false, message = "Saved successfully" });


        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}

        //[HttpPut]
        //public async Task<IActionResult> UpdateDesignation(string id, [FromBody] Designation model, CancellationToken token)
        //{
        //    try
        //    {
        //        var comid =  User.GetCompanyId();;
        //        var userid = User.GetUserId();

        //        var update = await _unitOfWork.designationRepository.GetByIdAsync(model.Id, token);


        //        update.DesigName = model.DesigName;
        //        update.DesigCode = model.DesigCode;
        //        update.LocalName = model.LocalName;
        //        update.Order = model.Order;


        //        update.CompanyId = "d5ba21d9-e99c-46a5-8ab0-191039dc4e06";
        //        update.CreatedByUserId = "a605e7ca-e449-440f-816a-6016b9d52322";


        //        await _unitOfWork.designationRepository.EditAsync(update);
        //        await _unitOfWork.Save(token);
        //        TempData["Message"] = "Data Save Successfully";
        //        TempData["Status"] = "1";
        //        return Ok(new { error = false, message = "Saved successfully" });


        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}

        //[HttpDelete]
        //public async Task<IActionResult> DeleteDesignation(string id, [FromBody] Designation model, CancellationToken token)
        //{
        //    try
        //    {
        //        var delete = await _unitOfWork.designationRepository.GetByIdAsync(model.Id, token);

        //        await _unitOfWork.designationRepository.RemoveAsync(delete);
        //        await _unitOfWork.Save(token);

        //        return Ok(new { error = false, message = "Data Delete successfully" });


        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}

        [HttpGet]
        public async Task<IActionResult> SearchDesignation(string searchTerm, string departmentId, string selectedvalue, CancellationToken token)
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
                var designations = await _unitOfWork.designationRepository.GetAllDesignation(searchTerm, departmentId, companyId, selectedvalue, token);

                // Return the search result in the response
                return Ok(designations);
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
                var Sl = await _unitOfWork.designationRepository.GetSLNo(companyId, token);

                return Ok(Sl);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDesigWithDept(CancellationToken token)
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
                var designations = await _unitOfWork.designationRepository.GetDesigWithDept(companyId, token);

                // Return the search result in the response
                return Ok(designations);
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetDesignations(string searchTerm, string selectedvalue, CancellationToken token)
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
                var designations = await _unitOfWork.designationRepository.GetAllDesignations(searchTerm, companyId, selectedvalue, token);

                // Return the search result in the response
                return Ok(designations);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

    }
}
