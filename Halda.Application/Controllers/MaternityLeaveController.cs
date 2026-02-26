using Halda.Application.AuthorizationAttribute;
using Halda.Core.Enums;
using Halda.Core.Models.Process;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.Interface;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class MaternityLeaveController : Controller
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;

        public MaternityLeaveController(IUnitOfWork unitOfWork, IFileService fileService)
        {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
        }

        public IActionResult MaternityLeave()
        {
            ViewBag.CompanyId = User?.FindFirst("CompanyId")?.Value ?? "defaultCompanyId";
            return View("~/Views/processIndex/MaternityLeave.cshtml");
        }

        public IActionResult MaternityLeaveView()
        {
            ViewBag.CompanyId = User?.FindFirst("CompanyId")?.Value ?? "defaultCompanyId";
            return View("~/Views/processIndex/MaternityLeaveView.cshtml");
        }
        public IActionResult MaternityLeaveSetup()
        {
            ViewBag.CompanyId = User?.FindFirst("CompanyId")?.Value ?? "defaultCompanyId";
            return View("~/Views/processIndex/MaternityLeaveSetup.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> ProcessMaternityLeave()
        {
            string requestBody;
            using (var reader = new StreamReader(Request.Body))
            {
                requestBody = await reader.ReadToEndAsync();
            }

            Console.WriteLine($"Raw request body: {requestBody}");

            MaternityLeaveProcessRequest request;
            try
            {
                request = JsonConvert.DeserializeObject<MaternityLeaveProcessRequest>(requestBody);
                Console.WriteLine($"Deserialized request: {JsonConvert.SerializeObject(request)}");
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Invalid JSON format: {ex.Message}" });
            }

            if (request == null)
            {
                return Json(new { success = false, message = "Request is null after deserialization." });
            }

            if (request.EmployeeIds == null || !request.EmployeeIds.Any())
            {
                return Json(new { success = false, message = "No employees selected." });
            }

            try
            {
                foreach (var employeeId in request.EmployeeIds)
                {
                    Console.WriteLine($"Processing employee: {employeeId}");

                    SalaryType salaryTypeEnum = (SalaryType)request.SalaryType;

                    await _unitOfWork.maternityLeaveRespository.ProcessMaternityLeaveAsync(
                        request.CompanyId,
                        employeeId,
                        request.ProcessType,
                        request.SalaryPeriod,
                        salaryTypeEnum,
                        request.LeaveDays,
                        request.DateRange,
                        request.Payment,
                        request.PaymentType,
                        request.MaternityProcessType,
                        request.EddDate
                    );
                }

                return Json(new { success = true, message = "Maternity leave processed successfully." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMaternityLeaveSettings(string companyId)
        {
            var settings = await _unitOfWork.maternityLeaveRespository.GetSettingsAsync(companyId);
            return Json(new { success = true, data = settings });
        }

        [HttpPost]
        public async Task<IActionResult> SaveMaternityLeaveSettings([FromBody] MaternityLeaveSettings settings)
        {
            // Check if the settings object is null
            if (settings == null)
            {
                return Json(new { success = false, message = "Settings data is null or invalid." });
            }

            // Check if the model state is valid
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return Json(new { success = false, message = "Invalid data.", errors = errors });
            }

            try
            {
                await _unitOfWork.maternityLeaveRespository.SaveSettingsAsync(settings);
                return Json(new { success = true, message = "Settings saved successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMaternityLeaveList(string companyId, string filterType, int? month, string quarter, int? year)
        {
            try
            {
                var data = await _unitOfWork.maternityLeaveRespository.GetMaternityLeaveListAsync(companyId, filterType, month, quarter, year);
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMaternityLeaveApplications(string companyId)
        {
            try
            {
                var applications = await _unitOfWork.maternityLeaveRespository.GetMaternityLeaveApplicationsAsync(companyId);
                return Json(new { success = true, data = applications });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMaternityLeaveApplicationDetails(string applicationId, string companyId)
        {
            try
            {
                var application = await _unitOfWork.maternityLeaveRespository.GetMaternityLeaveApplicationDetailsAsync(applicationId, companyId);
                if (application == null)
                {
                    return Json(new { success = false, message = "Application not found" });
                }
                return Json(new { success = true, data = application });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }

    public class MaternityLeaveProcessRequest
    {
        public string CompanyId { get; set; }
        public List<string> EmployeeIds { get; set; }
        public int SalaryPeriod { get; set; }
        public int SalaryType { get; set; }
        public int LeaveDays { get; set; }
        public string DateRange { get; set; }
        public string Payment { get; set; }
        public string PaymentType { get; set; }
        public int ProcessType { get; set; }
        public int MaternityProcessType { get; set; }
        public string EddDate { get; set; }
    }


    public class ChecklistCategory
    {
        public string CategoryName { get; set; }
        public List<ChecklistMilestone> Milestones { get; set; }
    }

    public class ChecklistMilestone
    {
        public string MilestoneName { get; set; }
        public string MilestoneId { get; set; }
        public int Status { get; set; }
    }

}