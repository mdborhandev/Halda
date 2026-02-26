using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]

    public class DepartmentController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public DepartmentController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
        }


        public ActionResult AddDepartment()
        {
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SavePlusDepartment([FromBody] Department model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Department data" });
            }

            try
            {
                var CompanyId = User.GetCompanyId();
                var UserId = User.GetUserId();

                var existingDesignation = await _unitOfWork.departmentRepository.SingleOrDefaultAsync(
                  d => d,
                  token,
                  predicate: d =>
                      d.DeptName.ToLower() == model.DeptName.ToLower() &&
                      d.CompanyId == CompanyId
              );

                if (existingDesignation != null)
                {
                    return BadRequest(new { error = true, message = "This name already exists in the department" });
                }

                model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                await _unitOfWork.departmentRepository.AddAsync(model);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { error = false, model.Id, model.DeptName, message = "Saved successfully" });

            }
            catch (Exception ex)
            {
                throw;
            }
        }


        [HttpPost]
        public async Task<IActionResult> SaveDepartment([FromBody] Department model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid Department data" });
            }

            try
            {
                // Get CompanyId from claims
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                // Check for duplicate department name within the same company
                var existingDepartment = await _unitOfWork.departmentRepository.SingleOrDefaultAsync(
                    d => d,
                    token,
                    predicate: d =>
                        d.CompanyId == companyId &&
                        d.DeptName.ToLower() == model.DeptName.ToLower() &&
                        d.Id != model.Id // Exclude the current department when updating
                );

                if (existingDepartment != null)
                {
                    return BadRequest(new { error = true, message = "A department with this name already exists in the company" });
                }

                // Set CompanyId and CreatedByUserId
                model.CompanyId = companyId;
                model.CreatedByUserId = userId;

                // ✅ Ensure only one root per company
                if (model.IsRoot == true)
                {
                    var otherRootDepartments = (await _unitOfWork.departmentRepository
     .Find(x => x.CompanyId == companyId && x.Id != model.Id && x.IsRoot == true))
     .ToList();


                    foreach (var dept in otherRootDepartments)
                    {
                        dept.IsRoot = false;
                        await _unitOfWork.departmentRepository.EditAsync(dept);
                    }
                }


                if (!string.IsNullOrEmpty(model.Id))
                {
                    // Update existing entry
                    await _unitOfWork.departmentRepository.EditAsync(model);
                    await _unitOfWork.SaveAsync(token);
                    return Ok(new { error = false, message = "Updated successfully" });
                }
                else
                {
                    // Create new entry
                    model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set

                    // Doc Prefix code
                    string uniqueNumber = "C-" + DateTime.Now.ToString("ddMMyyHHmmssfff");
                    var doctypeId = _unitOfWork.docTypeRepository.GetAll().Where(x => x.DocType == "Department").Select(x => x.Id).FirstOrDefault();
                    if (doctypeId != null)
                    {
                        var docPrefix = _unitOfWork.documentPrefixRepository.GetAll().Where(x => x.CompanyId == companyId && x.DocTypeId == doctypeId).FirstOrDefault();
                        if (docPrefix != null)
                        {
                            uniqueNumber = GetSalesCode(doctypeId);
                        }
                    }

                    if (model.DeptCode == "N/A" || model.DeptCode.Length == 0)
                    {
                        model.DeptCode = uniqueNumber;
                    }
                    // Doc Prefix code

                    await _unitOfWork.departmentRepository.AddAsync(model);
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
        public async Task<JsonResult> GetDepartmentList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "")
        {
            try
            {
                // var companyId = User.GetCompanyId(); ;
                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                var employeeList = await _unitOfWork.departmentRepository.GetDepartmentListAsync(searchquery, companyId, token, page, (int)size);

                if (employeeList == null || !employeeList.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No employees found for the specified Company ID."
                    });
                }

                var totalRecordCount = await _unitOfWork.departmentRepository.GetTotalRecordCountAsync(searchquery, companyId, token);
                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                // Return the employee list and pagination info in JSON format
                return Json(new
                {
                    success = true,
                    data = employeeList,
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
        public async Task<IActionResult> DeleteDepartment(string deptid, CancellationToken token)
        {
            try
            {
                await _unitOfWork.departmentRepository.SoftDeleteAsync(deptid);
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
        //public async Task<IActionResult> SaveDepartment([FromBody] Department model, CancellationToken token)
        //{
        //    try
        //    {
        //        var comid =  User.GetCompanyId();;
        //        var userid = User.GetUserId();

        //        model.CompanyId = "d5ba21d9-e99c-46a5-8ab0-191039dc4e06";
        //        model.CreatedByUserId = "a605e7ca-e449-440f-816a-6016b9d52322";

        //        await _unitOfWork.departmentRepository.AddAsync(model);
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
        //public async Task<IActionResult> UpdateDepartment(string id, [FromBody] Department model, CancellationToken token)
        //{
        //    try
        //    {
        //        var comid =  User.GetCompanyId();;
        //        var userid = User.GetUserId();

        //        var update = await _unitOfWork.departmentRepository.GetByIdAsync(model.Id, token);


        //        update.DeptName = model.DeptName;
        //        update.DeptCode = model.DeptCode;
        //        update.LocalName = model.LocalName;
        //        update.Order = model.Order;


        //        update.CompanyId = "d5ba21d9-e99c-46a5-8ab0-191039dc4e06"; 
        //        update.CreatedByUserId = "a605e7ca-e449-440f-816a-6016b9d52322";   


        //        await _unitOfWork.departmentRepository.EditAsync(update);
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
        //public async Task<IActionResult> DeleteDepartment(string id, [FromBody] Department model, CancellationToken token)
        //{
        //    try
        //    {                
        //        var delete = await _unitOfWork.departmentRepository.GetByIdAsync(model.Id, token);

        //        await _unitOfWork.departmentRepository.RemoveAsync(delete);
        //        await _unitOfWork.Save(token);

        //        return Ok(new { error = false, message = "Data Delete successfully" });


        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}

        [HttpGet]
        public async Task<IActionResult> SearchDepartment(string searchTerm, string selectedvalue, CancellationToken token)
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
                var departments = await _unitOfWork.departmentRepository.GetAllDepartment(searchTerm, companyId, selectedvalue, token);

                // Return the search result in the response
                return Ok(departments);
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
                var Sl = await _unitOfWork.departmentRepository.GetSLNo(companyId, token);

                return Ok(Sl);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetOrCreateDepartmentIdAsynac(string sectionName, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(sectionName) || string.IsNullOrEmpty(companyId))
            {
                return BadRequest("Department name or company ID is missing.");
            }

            try
            {
                // Get or create department ID
                string departmentId = await _unitOfWork.sectionRepository.GetOrCreateSectionIdAsync(sectionName, companyId, token);
                return Json(new { departmentId });
            }
            catch (Exception ex)
            {
                // Log the exception and return an error response
                return StatusCode(500, new { error = "An error occurred while processing your request.", details = ex.Message });
            }
        }




    }
}
