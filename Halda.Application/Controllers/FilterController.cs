using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Onboarding;
using Halda.DataAccess.Repositories;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using static Halda.Core.DTO.FilterDTO.FilterDTO;

namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    [Route("[controller]")]
    public class FilterController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;

        public FilterController(IUnitOfWork unitOfWork, IFileService fileService)
        {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
        }

        [HttpGet]
        [Route("index")]
        public IActionResult Index()
        {
            var companyId = User.GetCompanyId();
            // Add any required ViewBag data
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "", string filterData = null)
        {
            try
            {
                var companyId = User.GetCompanyId();
                ViewBag.CompanyId = companyId;
                ViewBag.UserId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return Ok(new
                    {
                        success = false,
                        message = "No Company ID found for the current user.",
                        data = new List<object>(),
                        last_page = 0,
                        totalRecordCount = 0,
                        pageCount = 0
                    });
                }

                // Parse filter data if provided
                Dictionary<string, FilterDTO.FilterField> filters = null;
                if (!string.IsNullOrEmpty(filterData))
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    try
                    {
                        filters = JsonSerializer.Deserialize<Dictionary<string, FilterDTO.FilterField>>(filterData, options);

                        // Optional logging for debugging
                        Console.WriteLine("Deserialized filters count: " + (filters?.Count ?? 0));
                        if (filters != null)
                        {
                            foreach (var filter in filters)
                            {
                                Console.WriteLine($"Field: {filter.Key}, Values count: {filter.Value.Values?.Count ?? 0}");
                            }
                        }
                    }
                    catch (JsonException ex)
                    {
                        return BadRequest(new
                        {
                            success = false,
                            message = "Invalid filter format: " + ex.Message
                        });
                    }
                }

                // Fetch filtered data
                var employeeList = await _unitOfWork.employeeRepository.GetEmployeeListAsync(
                    searchquery,
                    companyId,
                    token,
                    page,
                    (int)size,
                    filters);  // Pass filters to repository

                employeeList ??= new List<EmpListResponseDTO>(); // Ensure it's never null

                // Calculate total record count with filters applied
                var totalRecordCount = await _unitOfWork.employeeRepository.GetTotalRecordCountAsync(
                    searchquery,
                    companyId,
                    token,
                    filters);  // Pass filters to count method as well

                var pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

                return Ok(new
                {
                    success = true,
                    data = employeeList,
                    last_page = pageCount,
                    totalRecordCount,
                    pageCount
                });
            }
            catch (Exception ex)
            {
                // Log the exception here
                Console.WriteLine("Error processing employee list: " + ex.Message);
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while fetching employee data.",
                    data = new List<object>(),
                    last_page = 0,
                    totalRecordCount = 0,
                    pageCount = 0
                });
            }
        }
    }
}
