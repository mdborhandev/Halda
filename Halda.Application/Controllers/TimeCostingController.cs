using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO.Budgeting;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class TimeCostingController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public TimeCostingController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ActionResult> Index(CancellationToken token)
        {
            var companyId =  User.GetCompanyId();;
            ViewBag.Departments = await _unitOfWork.departmentRepository.GetAllDepartment(null, companyId, null, token);
            ViewBag.Designations = await _unitOfWork.budgetingRepository.GetAllDesignation(null, companyId, null, token);

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetTimeCostingData(string designationId, CancellationToken token)
        {
            try
            {
                // Extract the company ID from the user's claims
                var companyId = User.GetCompanyId(); ;

                // Check if company ID is present
                if (string.IsNullOrEmpty(companyId))
                {
                    return Unauthorized("No company associated with the user");
                }

                // Retrieve data for the specific designation and company
                var forecast = await _unitOfWork.forecastingRepository.GetLatestForecastByDesignation(designationId, companyId, token);
                var requisition = await _unitOfWork.requisitionRepository.GetLatestRequisitionByDesignation(designationId, companyId, token);
                var budget = await _unitOfWork.budgetingRepository.GetLatestBudgetByDesignation(designationId, companyId, token);
                var jobPost = await _unitOfWork.jobPostRepository.GetLatestJobPostByDesignation(designationId, companyId, token);

                // Map the data to the view model
                var timeCostingData = new TimeCostingViewModel
                {
                    Forecast = forecast,
                    Requisition = requisition,
                    Budget = budget,
                    JobPost = jobPost
                };

                return Ok(timeCostingData);
            }
            catch (Exception ex)
            {
                // Log the exception (consider using a logging framework)
                return StatusCode(500, "An error occurred while retrieving time costing data");
            }
        }
    }
}
