using DocumentFormat.OpenXml.Spreadsheet;
using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO.OrganizationFlowchart;
using Halda.Core.Models.Hierarchy;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using NuGet.Protocol.Core.Types;

namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class OrganizationFlowchartController : Controller
    {

        private readonly IUnitOfWork _unitOfWork;

        public OrganizationFlowchartController(IUnitOfWork unitOfWork)
        {

            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {

            return View();
        }


       // https://localhost:7044/organizationFlowchart/DepartmentView?departmentId=79910df6-c483-4ec7-aa32-507e21b5b213
        public IActionResult DepartmentView(string departmentId)
        {
            ViewBag.DepartmentId = departmentId;
            return View();
        }



        public IActionResult Dashboard()
        {

            return View();
        }

        public IActionResult Chart()
        {

            return View();
        }

        public IActionResult Performance()
        {

            return View();
        }

        public IActionResult Employee()
        {

            return View();
        }


        //////Rakib//////////





        //1
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Designation>>> GetDesignationHierarchyData(string departmentId, int depth)

        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;


            var result = await _unitOfWork.organizationHierarchyRepository.GetDesignationHierarchyDataAsync(companyId, departmentId, depth);

            // Instead of returning NotFound, return an empty array if no results are found.
            if (result == null || !result.Any())
            {
                return Json(new List<Designation>());
            }

            return Json(result);
        }

        //2
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Department>>> GetDepartmentHierarchyData(int depth)

        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;


            var result = await _unitOfWork.organizationHierarchyRepository.GetDepartmentHierarchyDataAsync(companyId, depth);

            // Instead of returning NotFound, return an empty array if no results are found.
            if (result == null || !result.Any())
            {
                return Json(new List<Department>());
            }

            return Json(result);
        }

        //3
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeHierarchyResult>>> GetEmployeeHierarchyData(int depth)

        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;


            var result = await _unitOfWork.organizationHierarchyRepository.GetEmployeeHierarchyDataAsync(companyId, depth);

            // Instead of returning NotFound, return an empty array if no results are found.
            if (result == null || !result.Any())
            {
                return Json(new List<EmployeeHierarchyResult>());
            }

            return Json(result);
        }


        //4
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TeamHierarchy>>> GetTeamHierarchyData(string teamName)

        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;


            var result = await _unitOfWork.organizationHierarchyRepository.GetTeamHierarchyDataAsync(companyId, teamName);

            // Instead of returning NotFound, return an empty array if no results are found.
            if (result == null || !result.Any())
            {
                return Json(new List<TeamHierarchy>());
            }

            return Json(result);
        }


        //Statistics 
    
        //5
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Object>>> GetStaticsData( string attribute, string departmentId,string filtersJson = null)

        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var filters = string.IsNullOrWhiteSpace(filtersJson)
        ? new Dictionary<string, List<string>>()
        : JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filtersJson);
            var result = await _unitOfWork.organizationHierarchyRepository.GetStateByAttribute(companyId, departmentId, attribute,filters);

            // Instead of returning NotFound, return an empty array if no results are found.
            if (result == null || !result.Any())
            {
                return Json(new List<Object>());
            }

            return Json(result);
        }

        //6
        [HttpGet]
        public async Task<ActionResult<IEnumerable<String>>> GetAllAttributeValues(string attribute)

        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;

            var result = await _unitOfWork.organizationHierarchyRepository.GetUniqueAttributeValues(companyId, attribute);

            // Instead of returning NotFound, return an empty array if no results are found.
            if (result == null || !result.Any())
            {
                return Json(new List<String>());
            }

            return Json(result);
        }


        //7
        [HttpGet]
        
        public async Task<ActionResult<object>> GetDetailsData(string type, string id)
        {
            if (string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(id))
                return BadRequest("Type or ID is missing.");

            object result = null;

            switch (type)
            {
                case "Department":
                    result =  _unitOfWork.departmentRepository.GetById(id);
                    break;
                case "Designation":
                    result =  _unitOfWork.designationRepository.GetById(id);
                    break;
                case "Employee":
                    result =  _unitOfWork.employeeRepository.GetById(id);
                    break;
                default:
                    return BadRequest("Invalid type.");
            }

            if (result == null)
                return NotFound("No data found for the given ID.");

            return Ok(result);
        }


        //8
        [HttpGet]
        public async Task<ActionResult<IEnumerable<String>>> GetAllTeamsNames()

        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;

            var result = await _unitOfWork.organizationHierarchyRepository.GetUniqueTeamNamesAsync(companyId);

            // Instead of returning NotFound, return an empty array if no results are found.
            if (result == null || !result.Any())
            {
                return Json(new List<String>());
            }

            return Json(result);
        }



        //9
        [HttpGet]
        public async Task<IActionResult> GetAllProjectIdsAndNames()
        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;

            var result = await _unitOfWork.organizationHierarchyRepository.GetUniqueProjectsAsync(companyId);

            if (result == null || !result.Any())
            {
                return new JsonResult(new List<object>());
            }

            // Convert tuple list to anonymous object list for JSON serialization
            var jsonResult = result.Select(p => new { ProjectId = p.ProjectId, ProjectName = p.ProjectName }).ToList();

            return new JsonResult(jsonResult);
        }

        //10
        [HttpGet]
        public async Task<ActionResult<List<ProjectHierarchy>>> GetProjectHierarchyData(string projectId)
        {
            var projectHierarchyData = await _unitOfWork.organizationHierarchyRepository.GetProjectHierarchyByProjectIdAsync(projectId);

            if (projectHierarchyData == null || !projectHierarchyData.Any())
            {
                return NotFound("No project hierarchy data found for the provided project ID.");
            }

            return Ok(projectHierarchyData);
        }

        //11
        
        [HttpGet]
        public async Task<ActionResult<Dictionary<string, string>>> GetDepartmentsByCompany()
        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var departments = await _unitOfWork.departmentRepository.GetDepartmentLookupAsync(companyId);

            if (departments == null || departments.Count == 0)
                return Json(new Dictionary<string, string>());

            return Json(departments);
        }


      //12
        
        [HttpGet]
        public async Task<ActionResult<Dictionary<string, string>>> GetDesignationsByCompany()
        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var designation = await _unitOfWork.designationRepository.GetDesignationLookupAsync(companyId);

            if (designation == null || designation.Count == 0)
                return Json(new Dictionary<string, string>());

            return Json(designation);
        }


        //13

        [HttpGet]
        public async Task<ActionResult<Dictionary<string, string>>> GetFloorByCompany()
        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var floors = await _unitOfWork.floorRepository.GetFloorLookupAsync(companyId);

            if (floors == null || floors.Count == 0)
                return Json(new Dictionary<string, string>());

            return Json(floors);
        }

        //14

        [HttpGet]
        public async Task<ActionResult<Dictionary<string, string>>> GetSectionByCompany()
        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var section = await _unitOfWork.sectionRepository.GetSectionLookupAsync(companyId);

            if (section == null || section.Count == 0)
                return Json(new Dictionary<string, string>());

            return Json(section);
        }

        //15

        [HttpGet]
        public async Task<ActionResult<Dictionary<string, string>>> GetUnitByCompany()
        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var unit = await _unitOfWork.unitRepository.GetUnitLookupAsync(companyId);

            if (unit == null || unit.Count == 0)
                return Json(new Dictionary<string, string>());

            return Json(unit);
        }




        [HttpGet]
        public async Task<IActionResult> GetEmployeeStatistics()
        {
            var companyId = User.FindFirst("CompanyId")?.Value;

            if (string.IsNullOrWhiteSpace(companyId))
                return BadRequest("Company ID not found in user claims.");

            var result = await _unitOfWork.organizationHierarchyRepository.GetEmployeeStatisticsAsync(companyId);

            return Json(result);
        }


        [HttpGet]
        public async Task<IActionResult> GetEmployeeDepthCounts(int? maxDepth = null)
        {
            var companyId = User.FindFirst("CompanyId")?.Value;

            if (string.IsNullOrEmpty(companyId))
                return BadRequest("Company ID missing.");

            var result = await _unitOfWork.organizationHierarchyRepository
                .GetEmployeeCountByDepthAsync(companyId, maxDepth);

            return Json(result);
        }





        [HttpGet]
        public async Task<IActionResult> GetStateByAttributeforDepts(string attribute)
        {
            var companyId = User.FindFirst("CompanyId")?.Value;

            if (string.IsNullOrWhiteSpace(companyId))
                return BadRequest("Company ID is missing.");

            var result = await _unitOfWork.organizationHierarchyRepository
                .GetStateByAttributeforDepartments(companyId, attribute);

            return Ok(result);
        }




        [HttpGet]
        public async Task<IActionResult> GetServiceLengthDistribution()
        {
            var companyId = User.FindFirst("CompanyId")?.Value;

            if (string.IsNullOrWhiteSpace(companyId))
                return BadRequest("Company ID is missing.");

            var result = await _unitOfWork.organizationHierarchyRepository
                .GetServiceLengthStatisticsAsync(companyId);

            return Json(result);
        }




        /// ///////////////////////// After Design Update ///////////////////////////////////////////






        [HttpGet]
        public async Task<IActionResult> GetDesignationsWithEmployees()
        {
            var companyId = User.FindFirst("CompanyId")?.Value;

            if (string.IsNullOrWhiteSpace(companyId))
                return BadRequest("Company ID is missing.");

            var result = await _unitOfWork.organizationHierarchyRepository
                .GetDesignationsByCompanyIdAsync(companyId);

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetDesignationsWithEmployeesDetails()
        {
            var companyId = User.FindFirst("CompanyId")?.Value;

            if (string.IsNullOrWhiteSpace(companyId))
                return BadRequest("Company ID is missing.");

            var result = await _unitOfWork.organizationHierarchyRepository
                .GetDesignationWithEmployeesByCompanyIdAsync(companyId);

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetDepartmentsWithEmployees()
        {
            var companyId = User.FindFirst("CompanyId")?.Value;

            if (string.IsNullOrWhiteSpace(companyId))
                return BadRequest("Company ID is missing.");

            var result = await _unitOfWork.organizationHierarchyRepository
                .GetDepartmentsByCompanyIdAsync(companyId);

            return Json(result);
        }



        [HttpGet]
        public async Task<IActionResult> GetDepartmentsWithEmployeesDetails()
        {
            var companyId = User.FindFirst("CompanyId")?.Value;

            if (string.IsNullOrWhiteSpace(companyId))
                return BadRequest("Company ID is missing.");

            var result = await _unitOfWork.organizationHierarchyRepository
                .GetDepartmentsWithEmployeesByCompanyIdAsync(companyId);

            return Json(result);
        }





        [HttpPost]
   
        public async Task<IActionResult> GetEmployeesByIds([FromBody]  List<string> employeeIds)
        {
            if (employeeIds == null || !employeeIds.Any())
                return BadRequest("Employee IDs list is empty.");

            var employees = await _unitOfWork.organizationHierarchyRepository.GetEmployeesByIdsAsync(employeeIds);

            return Json(employees);
        }





        [HttpGet]
        public async Task<IActionResult> fetchGetEmployeeRetirementInfobyEmployee()
        {
            var companyId = User.FindFirst("CompanyId")?.Value;
            var result = await _unitOfWork.organizationHierarchyRepository
                .GetEmployeeRetirementInfoAsync(companyId);

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetDesignationVacancyHierarchy(string attribute)
        {
            var companyId = User.FindFirst("CompanyId")?.Value;

            if (string.IsNullOrWhiteSpace(companyId))
                return BadRequest("Company ID is missing.");

            if (attribute != "employee" && attribute != "department")
                return BadRequest("Invalid attribute. Use 'employee' or 'dept'.");

            var data = await _unitOfWork.organizationHierarchyRepository
                .GetDesignationHierarchyByAttributeAsync(companyId, attribute);

            return Ok(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetRetirementInfoByAttribute(string attribute)
        {
            var companyId = User.FindFirst("CompanyId")?.Value;

            if (string.IsNullOrWhiteSpace(companyId))
                return BadRequest("Company ID is missing.");

            try
            {
                var result = await _unitOfWork.organizationHierarchyRepository
                    .GetRetirementInfoByAttributeAsync(companyId, attribute);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }




        /////////Rakib End///////////

        [HttpGet]
        public IActionResult TeamhierarchyView()
        {
            return View("TeamhierarchyView");
        }

        [HttpGet]
        public IActionResult ProjecthierarchyView()
        {
            return View("ProjecthierarchyView");
        }


        //[HttpGet]
        //public async Task<IActionResult> GetFlattenedHierarchy([FromQuery] string companyId, [FromQuery] string departmentId)
        //{
        //    var result = await _unitOfWork.employeeHierarchiesRepository.GetFlattenedHierarchyAsync(companyId, departmentId);
        //    return Json(result);
        //}

        //[HttpGet]
        //public async Task<IActionResult> GetAllEmployees()
        //{
        //    var result = await _unitOfWork.employeeHierarchiesRepository.GetAllEmployeesAsync();
        //    return Json(result);
        //}

        //[HttpPost]
        //public async Task<IActionResult> AssignEmployeeHierarchy([FromQuery] string employeeId, [FromQuery] string parentDesignationId, [FromQuery] string companyId)
        //{
        //    var (success, message) = await _unitOfWork.employeeHierarchiesRepository.AssignEmployeeHierarchyAsync(employeeId, parentDesignationId, companyId);
        //    if (!success)
        //        return BadRequest(new { message });

        //    return Ok(new { message = "Employee hierarchy assigned successfully." });
        //}



        // Returns all employees for dropdowns
        [HttpGet]
        public async Task<IActionResult> GetEmployees(CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId();
            var all = await _unitOfWork.employeeRepository.GetAllAsync(cancellationToken);
            var employees = all
                .Where(e => e.CompanyId == companyId)
                .Select(e => new { id = e.Id, name = $"{e.FirstName} {e.LastName}" })
                .ToList();
            return Json(employees);
        }


        public class TeamHierarchyDto
        {
            public string TeamName { get; set; }
            public string ProjectName { get; set; }
            public string companyid { get; set; }
            public List<UserRoleDto> Roles { get; set; }
        }

        public class UserRoleDto
        {
            public string RoleName { get; set; }
            public string EmployeeId { get; set; }
            public string ParentId { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> SaveTeamHierarchy([FromBody] TeamHierarchyDto dto,CancellationToken cancellationToken)
        {
            if (dto == null
             || string.IsNullOrWhiteSpace(dto.TeamName)
             || string.IsNullOrWhiteSpace(dto.ProjectName))
            {
                return BadRequest(new { message = "Invalid team or project data." });
            }

            var companyId = User.GetCompanyId();

            // clear existing entries
            await _unitOfWork.teamHierarchyRepository
                .DeleteByTeamAndProjectAsync(dto.TeamName, dto.ProjectName, cancellationToken);

            foreach (var role in dto.Roles ?? new List<UserRoleDto>())
            {
                var entry = new TeamHierarchy
                {
                    team_name = dto.TeamName,
                    project_name = dto.ProjectName,
                    employeeid = role.EmployeeId,
                    parentid = string.IsNullOrWhiteSpace(role.ParentId) ? null : role.ParentId,
                    role = role.RoleName ?? string.Empty,
                    CompanyId = companyId      // ← use PascalCase
                };

                await _unitOfWork.teamHierarchyRepository.AddAsync(entry);
            }

            await _unitOfWork.SaveAsync(cancellationToken);
            return Ok(new { message = "Team hierarchy saved successfully." });
        }










        // ── DTOs ──
        public class ProjectModuleDto
        {
            public string Id { get; set; }           // ✅ NEW
            public string ModuleName { get; set; }
            public string EmployeeId { get; set; }
            public string ParentId { get; set; }
            public float EstimationDuration { get; set; }
            public string EstimationDurationUnit { get; set; }
        }


        public class ProjectHierarchyDto
        {
            public string ProjectName { get; set; }
            public string LeadEmployeeId { get; set; }

            // new: carry the project‐level estimation through the POST
            public float ProjectEstimationDuration { get; set; }
            public string ProjectEstimationDurationUnit { get; set; }

            public List<ProjectModuleDto> Modules { get; set; }
        }

        // ── GET employees ──
        [HttpGet]
        public async Task<IActionResult> GetProjectEmployees(CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId();
            var all = await _unitOfWork.employeeRepository.GetAllAsync(cancellationToken);
            var employees = all
                .Where(e => e.CompanyId == companyId)
                .Select(e => new { id = e.Id, name = $"{e.FirstName} {e.LastName}" })
                .ToList();
            return Json(employees);
        }

        // ── POST save hierarchy ──
        [HttpPost]
        public async Task<IActionResult> SaveProjectHierarchy(
    [FromBody] ProjectHierarchyDto dto,
    CancellationToken cancellationToken)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.ProjectName))
            {
                return BadRequest(new { message = "Invalid project data." });
            }

            var companyId = User.GetCompanyId();
            var projectId = Guid.NewGuid().ToString();

            await _unitOfWork.projectHierarchyRepository
                .DeleteByProjectNameAsync(dto.ProjectName, companyId, cancellationToken);

            var idMap = new Dictionary<string, string>(); // tempId → realId

            // ── Insert Root ──
            var rootRealId = Guid.NewGuid().ToString();
            idMap["root"] = rootRealId;

            var root = new ProjectHierarchy
            {
                Id = rootRealId,
                projectid = projectId,
                moduleid = Guid.NewGuid().ToString(),
                parentid = "root",
                employeeid = dto.LeadEmployeeId,
                Modulename = null,
                projectname = dto.ProjectName,
                estimation_duration = dto.ProjectEstimationDuration,
                estimation_duration_unit = dto.ProjectEstimationDurationUnit,
                CompanyId = companyId
            };

            await _unitOfWork.projectHierarchyRepository.AddAsync(root);

            // ── Insert Modules/Submodules/Employees ──
            foreach (var m in dto.Modules ?? Enumerable.Empty<ProjectModuleDto>())
            {
                var realId = Guid.NewGuid().ToString();
                idMap[m.Id] = realId;

                var parentId = string.IsNullOrWhiteSpace(m.ParentId)
                    ? null
                    : idMap.GetValueOrDefault(m.ParentId);

                var isModule = !string.IsNullOrWhiteSpace(m.ModuleName);
                var moduleId = isModule ? Guid.NewGuid().ToString() : null;

                // fallback for employee row if moduleId is null
                if (!isModule)
                {
                    // Try to inherit module ID from parent node (if exists)
                    var parentNode = dto.Modules.FirstOrDefault(x => x.Id == m.ParentId);
                    if (parentNode != null && !string.IsNullOrWhiteSpace(parentNode.ModuleName))
                    {
                        moduleId = idMap[parentNode.Id];
                    }
                    else
                    {
                        moduleId ??= root.moduleid; // fallback to root's moduleid
                    }
                }

                var entity = new ProjectHierarchy
                {
                    Id = realId,
                    projectid = projectId,
                    moduleid = moduleId ?? Guid.NewGuid().ToString(),
                    parentid = parentId,
                    employeeid = string.IsNullOrWhiteSpace(m.EmployeeId) ? null : m.EmployeeId,
                    Modulename = m.ModuleName,
                    projectname = dto.ProjectName,
                    estimation_duration = m.EstimationDuration,
                    estimation_duration_unit = m.EstimationDurationUnit,
                    CompanyId = companyId
                };

                await _unitOfWork.projectHierarchyRepository.AddAsync(entity);
            }

            await _unitOfWork.SaveAsync(cancellationToken);
            return Ok(new { message = "Project hierarchy saved successfully." });
        }







       










    }
}
