using DocumentFormat.OpenXml.Bibliography;
using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Onboarding;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using static Halda.Core.DTO.FilterDTO.FilterDTO;

namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class ShareTemplateController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;

        public ShareTemplateController(IUnitOfWork unitOfWork, IFileService fileService, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var companyId = User.GetCompanyId();
            return View();
        }
    

        [HttpGet("ShareTemplate/get-employees")]
        public async Task<IActionResult> GetEmployeeList(CancellationToken token, string fromDate = "", string toDate = "", int page = 1, decimal size = 5, string searchquery = "", string filterData = null, string isActive = "")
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
                    filters,
                    isActive);  // Pass filters to repository

                employeeList ??= new List<EmpListResponseDTO>(); // Ensure it's never null

                // Calculate total record count with filters applied
                var totalRecordCount = await _unitOfWork.employeeRepository.GetTotalRecordCountAsync(
                    searchquery,
                    companyId,
                    token,
                    filters,
                    isActive);  // Pass filters to count method as well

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

        [HttpGet("ShareTemplate/get-departments")]
        public async Task<IList<Halda.Core.Models.Variable.Department>> GetDepartments(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var departments = await _unitOfWork.departmentRepository.GetAllForDropDownAsync(token);
                return departments; // Return the list directly
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"Error retrieving departments: {ex}");
                return new List<Halda.Core.Models.Variable.Department>(); // Return empty list
            }
        }
    }
}