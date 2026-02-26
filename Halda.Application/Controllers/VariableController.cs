using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO.PreOnboarding;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using static Halda.Application.Controllers.RecruitmentController;
namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class VariableController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public VariableController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> SearchVariable(string type, string searchTerm, CancellationToken token)
        {
            try
            {
                var VariableData = await _unitOfWork.variableRepository.GetAllVariableData(type, searchTerm, token);

                // Return the search result in the response
                return Ok(VariableData);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchVariableByCom(string type, string searchTerm, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId(); // Get the company ID from the authenticated user
                var variableData = await _unitOfWork.variableRepository.GetAllVariableDataByCom(type, searchTerm, companyId, token);

                return Ok(variableData);
            }
            catch (Exception)
            {
                // Consider logging the exception before throwing
                throw;
            }
        }
        [HttpGet]
        public async Task<IActionResult> SearchVariableWithCom(string type, string searchTerm, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId(); // Get the company ID from the authenticated user
                var variableData = await _unitOfWork.variableRepository.GetAllVariableDataWithCom(type, searchTerm, companyId, token);

                return Ok(variableData);
            }
            catch (Exception)
            {
                // Consider logging the exception before throwing
                throw;
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetApplicaitonFilter(string jobPostId, string type, CancellationToken token)
        {
            try
            {
                var comId = User.GetCompanyId(); ;

                var result = await _unitOfWork.variableRepository.GetApplicaitonFilter(jobPostId, type, comId, token);

                // Return the search result in the response
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetApplicants([FromBody] GetApplicantsDTO request, CancellationToken token)
        {
            try
            {
                if (request == null)
                {
                    // Log the incoming request body for debugging
                    var body = await new StreamReader(Request.Body).ReadToEndAsync();
                    throw new Exception("Invalid request body");
                }
                // Set the Company ID from the logged-in user context
                request.ComId = User.GetCompanyId();

                // 1) Pull out "matchedPairs" from request.Filters (if present).
                //    Then remove it so your dynamic-linq or property filter won't throw an exception.
                List<JobApplicantPair>? matchedPairs = null;
                if (request.Filters != null && request.Filters.TryGetValue("matchedPairs", out var matchedPairsJson))
                {
                    matchedPairs = JsonSerializer.Deserialize<List<JobApplicantPair>>(matchedPairsJson);
                    request.Filters.Remove("matchedPairs"); // IMPORTANT: remove from Filters
                }

                // 2) Call the repository to get the base applicant list.
                var paginatedResult = await _unitOfWork.variableRepository.GetApplicants(request, token);

                // 3) Now apply the matchedPairs filtering in memory.
                if (matchedPairs != null && matchedPairs.Any())
                {
                    paginatedResult.Items = paginatedResult.Items
                        .Where(a => matchedPairs.Any(pair =>
                            pair.JobPostId == a.JobPostId &&
                            pair.ApplicantId == a.ApplicantId))
                        .ToList();

                    // Recalculate total count and total pages after filtering
                    paginatedResult.TotalCount = paginatedResult.Items.Count;
                    paginatedResult.TotalPages = (int)Math.Ceiling(paginatedResult.TotalCount / (double)request.Size);
                }

                // 4) Return paginated result
                return Ok(new
                {
                    items = paginatedResult.Items,
                    page = request.Page,
                    size = request.Size,
                    totalPages = paginatedResult.TotalPages,
                    totalCount = paginatedResult.TotalCount
                });
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpGet]
        public async Task<IActionResult> PreOnboardingVar(string jobPostId, CancellationToken token)
        {
            try
            {
                var result = await _unitOfWork.recruitmentVariableRepository.PreOnBoardingVar(jobPostId, token);

                // Handle the null case, return an appropriate message if result is null
                if (result == null)
                {
                    return NotFound("No data found for the specified job post.");
                }

                // Return the search result in the response
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [HttpGet]
        public async Task<IActionResult> RejectOptions(CancellationToken token)
        {
            try
            {
                var result = await _unitOfWork.recruitmentVariableRepository.RejectOptions(token);

                // Return the search result in the response
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IActionResult> SurveyOptions(CancellationToken token)
        {
            try
            {
                var result = await _unitOfWork.recruitmentVariableRepository.SurveyOptions(token);

                // Return the search result in the response
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchShift(string searchTerm, string selectedvalue, CancellationToken token)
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
                // Fetch shifts from the repository based on the search term
                var shifts = await _unitOfWork.shiftRepository.GetAllShifts(searchTerm, companyId, selectedvalue, token);

                // Return the search result in the response
                return Ok(shifts);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return StatusCode(500, new { error = true, message = ex.Message });
            }
        }

        public async Task<IActionResult> GetPreProcessChecklistVar(string type, CancellationToken token)
        {
            try
            {
                var comId = User.GetCompanyId();
                var result = await _unitOfWork.recruitmentVariableRepository.GetPreProcessChecklistVar(type, comId, token);
                var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);
                var checklistExists = await _unitOfWork.salaryProcessedDataRepository.ChecklistExists(type, comId, currentDate, token);

                if (result == null)
                {
                    return NotFound("No data found for the specified job post.");
                }

                return Ok(new
                {
                    Data = result,
                    ChecklistExists = checklistExists
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public IActionResult GetCommonTypes([FromQuery] string searchTerm, [FromQuery] string type)
        {
            var results = _unitOfWork.variableRepository.GetAllCommonDataType(searchTerm, type);
            return Ok(results); // Important fix
        }

        [HttpGet]
        public IActionResult GetCommonPMSTypes([FromQuery] string searchTerm, [FromQuery] string type)
        {
            var results = _unitOfWork.variableRepository.GetAllCommonDataPMSType(searchTerm, type);
            return Ok(results); // Important fix
        }
    }
}
