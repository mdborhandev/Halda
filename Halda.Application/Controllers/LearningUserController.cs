using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO.Learning;
using Halda.Core.Enums;
using Halda.Core.Models.Learning;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Halda.Utilities.Email;
using Halda.Utilities.FileUpload;
using Halda.Utilities.Report;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Reporting.Map.WebForms.BingMaps;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Text.Json;

namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class LearningUserController : BaseController
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IWebHostEnvironment _webHost;
        private readonly IReportService _reportService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IEmailService _emailService;
        public LearningUserController(IWebHostEnvironment webHostEnvironment, IUnitOfWork unitOfWork, IFileService fileService, IWebHostEnvironment webHost, IReportService reportService, IEmailService emailService, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _webHost = webHost;
            _reportService = reportService;
            _webHostEnvironment = webHostEnvironment;
            _emailService = emailService;
        }
        public IActionResult Index()
        {
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            var employee = _unitOfWork.employeeRepository.GetById(employeeId);
            ViewBag.EmployeeId = employeeId;
            ViewBag.DesignationId = employee.DesignationId;
            return View();

        }
        public IActionResult Index2()
        {
            return View();

        }

        public IActionResult Course(string courseId)
        {

            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            var designationId = _unitOfWork.employeeRepository.GetById(employeeId).DesignationId;
            bool isEnrolled = _unitOfWork.employeeCourseRepository.IsEmployeeEnrolledInCourse(employeeId, courseId);
            if (isEnrolled)
            {
                return RedirectToAction("EnrolledCourse", new { courseId = courseId });
            }
            ViewBag.courseId = courseId;
            ViewBag.employeeId = employeeId;
            ViewBag.designationId = designationId;
            return View();
        }


        public IActionResult EnrolledCourse(string courseId)
        {
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            var designationId = _unitOfWork.employeeRepository.GetById(employeeId).DesignationId;
            ViewBag.courseId = courseId;
            ViewBag.employeeId = employeeId;
            ViewBag.designationId = designationId;
            return View();
        }


        public IActionResult CourseMaterial()
        {
            return View();
        }

        public IActionResult Certificate()
        {
            return View();
        }

        public IActionResult Assesment(string courseId)
        {
            ViewBag.courseId = courseId;

            return View();
        }

        public IActionResult Quiz(string materialId, string courseId)
        {
            ViewBag.materialId = materialId;
            ViewBag.courseId = courseId;
            return View();
        }

        public IActionResult AssesmentResult(string ans)
        {
            return View();
        }
        public IActionResult Test()
        {
            return View();
        }

        [HttpGet("getcourse/{cid}")]
        public async Task<IActionResult> GetCourseData(string cid)
        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            Course? course = await _unitOfWork.courseRepository.GetCourseDataAsync(cid, companyId);

            if (course == null)
            {
                return NotFound(new { Message = "Course not found." });
            }

            return new JsonResult(course);
        }


        [HttpGet]
        public async Task<IActionResult> GetEmployeeCourseData(string courseId)
        {
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            var employeeCourse = await _unitOfWork.employeeCourseRepository.GetEmployeeCourseAsync(courseId, employeeId);


            if (employeeCourse != null)
            {
                return Json(employeeCourse);
            }

            return NotFound("The employee is not enrolled in the course.");
        }


        [HttpGet("getcourse_modules")]
        public IActionResult GetModules(string courseId)
        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            try
            {
                var modules = _unitOfWork.courseModuleRepository.GetModulesByCourseAndCompany(courseId, companyId);
                return Json(modules);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        [HttpGet("getcourse_materials")]
        public IActionResult GetMaterials(string moduleId)
        {
            try
            {
                var materials = _unitOfWork.course_MaterialRepository.GetMaterialsByModuleIds(moduleId);
                return Json(materials);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        [HttpGet("getfinalassessment/{courseId}")]
        public async Task<ActionResult<IEnumerable<Assessment>>> GetFinalAssessmentsByCourseId(string courseId)
        {

            var assessments = await _unitOfWork.assessmentRepository.GetFinalAssessmentsByCourseIdAsync(courseId);

            if (assessments == null)
            {
                return NotFound();
            }

            return Ok(assessments);
        }


        [HttpGet("getquiz/{materialId}")]
        public async Task<ActionResult<IEnumerable<Assessment>>> GetQuizByMaterialId(string materialId)
        {

            var assessments = await _unitOfWork.assessmentRepository.GetQuizByMaterialIdAsync(materialId);

            if (assessments == null)
            {
                return NotFound();
            }

            return Ok(assessments);
        }



        [HttpPost("updateEmployeeCourseStatus")]
        public async Task<IActionResult> UpdateStatus(string courseId, float result, string status, CancellationToken cancellationToken)
        {
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            if (string.IsNullOrEmpty(courseId) || string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(status))
                return BadRequest("Invalid input data.");

            await _unitOfWork.employeeCourseRepository.UpdateStatusAsync(courseId, employeeId, result, status);


            return Ok("Status updated successfully.");
        }


        [HttpGet("getEmployeeCourse")]
        public async Task<IActionResult> GetEmployeeCourse(string courseId)
        {
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            var employeeCourse = await _unitOfWork.employeeCourseRepository.GetEmployeeCourseAsync(courseId, employeeId);
            if (employeeCourse == null)
            {
                return NotFound("EmployeeCourse not found.");
            }
            return Ok(employeeCourse);
        }

        [HttpGet("getCoursebyDesignation")]
        public async Task<IActionResult> GetCourseByDesignationId(string designationId)
        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            try
            {
                //var courses = await _unitOfWork.courseRepository.GetCourseByDesignationId(designationId, companyId);
                var courses = (await _unitOfWork.courseRepository
                 .GetCourseByDesignationId(designationId, companyId))
                 .OrderByDescending(item => item.Rating)
                 .Take(6)
                 .ToList();

                return Json(courses);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        [HttpGet("getFAQbyCourse")]
        public async Task<IActionResult> GetAllFAQByCourseID(string courseId)
        {
            try
            {
                var faqs = await _unitOfWork.fAQRepository.GetAllFAQbyCourseID(courseId);
                return Json(faqs);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        [HttpGet("getDesignationbyID")]
        public async Task<IActionResult> GetDesignationById(string designationId)
        {
            try
            {
                var designation = _unitOfWork.designationRepository.GetById(designationId);

                if (designation == null)
                {
                    return NotFound($"No designation found with ID: {designationId}");
                }

                return Json(designation);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        [HttpGet("moduleMaterialsIDs")]
        public async Task<IActionResult> GetModuleMaterialIds(string courseId)
        {
            try
            {
                var result = await _unitOfWork.courseRepository.GetModuleMaterialIds(courseId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }


        [HttpGet("CheckModuleStatus/{moduleId}")]
        public async Task<bool> CheckModuleMaterialStatus(string moduleId)
        {
            return await _unitOfWork.employee_Course_MaterialRepository.AreAllModuleMaterialsCompleted(moduleId);
        }

        [HttpGet("assignCourse")]
        public async Task<IActionResult> AssignCourseToEmployee(string courseId, string employeeId, CancellationToken cancellationToken)
        {

            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var userId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            var employee = _unitOfWork.employeeRepository.GetById(employeeId);

            if (employee != null && !employee.IsActive)
            {
                return BadRequest($"Employee is not Active.");

            }
            try
            {
                var moduleMaterialsList = await _unitOfWork.courseRepository.GetModuleMaterialIds(courseId);

                var employeeCourse = new EmployeeCourse
                {

                    // BaseModel Properties
                    Id = Guid.NewGuid().ToString(),
                    CompanyId = companyId,
                    //Serial = 1001,
                    CreatedByUserId = userId,
                    UpdateByUserId = userId,
                    IsDelete = false,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow,

                    Guid = Guid.NewGuid().ToString(),
                    L_id = 101,
                    Short_id = 202,
                    Employee_id = employeeId,
                    Course_id = courseId,
                    Progress = 0,
                    Certificate_file = "None",
                    Final_assessment_result = -1,
                    Rating = 0,
                    Review = "None",
                    Profile_link = "None",
                    Completion_Date = DateTime.UtcNow,
                    Request_status = "None",
                    Status = "Ongoing",
                    Remark = "None",
                    qrPath = "None"
                };


                bool exists = await _unitOfWork.employeeCourseRepository.EmployeeCourseIfNotExists(courseId, employeeId);
                if (!exists)
                {
                    return BadRequest("Course already assigned to employee.");
                }
                else
                {
                    await _unitOfWork.employeeCourseRepository.AddAsync(employeeCourse);
                }


                foreach (var module in moduleMaterialsList)
                {

                    // Create EmployeeCourseMaterial records for each material in the module
                    foreach (var materialId in module.MaterialIds)
                    {
                        var employeeCourseMaterial = new EmployeeCourseMaterial
                        {
                            // BaseModel Properties
                            Id = Guid.NewGuid().ToString(),
                            CompanyId = companyId,
                            //Serial = 1001,
                            CreatedByUserId = userId,
                            UpdateByUserId = userId,
                            IsDelete = false,
                            DateAdded = DateTime.UtcNow,
                            DateUpdated = DateTime.UtcNow,

                            Guid = Guid.NewGuid().ToString(),
                            L_id = 101,
                            Short_id = 202,
                            Employee_id = employeeId,
                            Material_id = materialId,
                            Type = "None",
                            Grade = 0,
                            Status = false,
                            Reviews = "None"
                        };

                        bool ifexists = await _unitOfWork.employee_Course_MaterialRepository.EmployeeCourseMaterialIfNotExists(materialId, employeeId);
                        if (!ifexists)
                        {
                            return BadRequest("Course material already assigned to employee.");
                        }
                        else
                        {
                            await _unitOfWork.employee_Course_MaterialRepository.AddAsync(employeeCourseMaterial);
                        }
                    }
                }

                await _unitOfWork.SaveAsync(cancellationToken);

                return Ok(new { moduleMaterialsList, message = "Course assigned to employee successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        [HttpGet("reviews/{courseId}")]
        public async Task<IActionResult> GetReviewsByCourseId(string courseId)
        {
            try
            {
                var reviews = await _unitOfWork.expertReviewRepository.GetReviewsWithEmployeeDetailsByCourseIdAsync(courseId);

                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        [HttpGet("fileDownload")]
        public IActionResult DownloadFile(string filePath)
        {

            if (string.IsNullOrEmpty(filePath))
                return BadRequest("File path is required.");

            var fileStream = _fileService.PrepareFileDownload(filePath);
            if (fileStream == null)
                return NotFound("File not found.");

            var fileName = Path.GetFileName(filePath);
            return File(fileStream, "application/pdf", fileName);
        }

        [HttpGet("fileView")]
        public IActionResult ViewFile(string filePath)
        {
            //filePath = "Media/Course/Pdfs/file.pdf";
            if (string.IsNullOrEmpty(filePath))
                return BadRequest("File path is required.");

            var fileStream = _fileService.PrepareFileDownload(filePath);
            if (fileStream == null)
                return NotFound("File not found.");

            return File(fileStream, "application/pdf");
        }


        public async Task<IActionResult> GetInstructorsByCourseId(string courseId)
        {
            if (string.IsNullOrEmpty(courseId))
            {
                return BadRequest("CourseId cannot be null or empty.");
            }

            var instructorsWithEmployee = await _unitOfWork.courseInstructorRepository.GetInstructorsByCourseId(courseId);

            if (instructorsWithEmployee == null || instructorsWithEmployee.Count == 0)
            {
                return NotFound("No instructors found for the given CourseId.");
            }

            return Json(instructorsWithEmployee); // Return the result to a view (optional)
        }























        //khaled start
        [HttpGet("/images/{filename}")]
        public IActionResult GetImage(string filename)
        {
            var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "Media", "Photos", filename);

            if (!System.IO.File.Exists(imagePath))
            {
                return NotFound();
            }

            var imageBytes = System.IO.File.ReadAllBytes(imagePath);
            var contentType = "image/jpeg";
            return File(imageBytes, contentType);
        }

        [HttpGet]
        [Route("LearningUser/GetTrainingDetails")]
        public async Task<IActionResult> GetTrainingDetails()
        {
            try
            {
                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
                var employeeId = Request.Cookies["EmployeeId"]?.Trim();
                var userId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
                //userId = "fb1d511a-29cd-4b0d-8eb4-b30c94e24c69";

                if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(companyId))
                {
                    return BadRequest("User session is invalid.");
                }

                var trainingAssignments = await _unitOfWork.employeeTrainingRepository.Query()
                    .Where(et => et.EmployeeId == employeeId && et.CompanyId == companyId && !et.IsDelete)
                    .Select(et => new
                    {
                        et.TrainingId,
                        et.Status,
                        et.Progress
                    })
                    .ToListAsync();

                if (!trainingAssignments.Any())
                {
                    return Ok(new { OngoingTrainings = new List<object>(), CompletedTrainings = new List<object>() });
                }

                var trainingIds = trainingAssignments.Select(ta => ta.TrainingId).ToList();
                var trainings = await _unitOfWork.trainingRepository.Query()
                    .Where(t => trainingIds.Contains(t.Id) && t.CompanyId == companyId)
                    .ToListAsync();

                var instructorIds = trainings.Select(t => t.Instructor).Distinct().ToList();
                var employees = await _unitOfWork.employeeRepository.Query()
                    .Where(emp => instructorIds.Contains(emp.Id) && emp.CompanyId == companyId)
                    .Select(emp => new
                    {
                        emp.Id,
                        emp.FirstName,
                        emp.LastName,
                        emp.PhotoPath,
                        emp.DesignationId
                    })
                    .ToListAsync();

                var designations = await _unitOfWork.designationRepository.Query()
                    .ToDictionaryAsync(d => d.Id, d => d.DesigName);

                var employeesWithDesignations = employees.Select(emp => new
                {
                    emp.Id,
                    emp.FirstName,
                    emp.LastName,
                    emp.PhotoPath,
                    DesignationName = emp.DesignationId != null && designations.ContainsKey(emp.DesignationId)
                        ? designations[emp.DesignationId]
                        : "N/A"
                }).ToList();

                var result = trainingAssignments.Join(trainings,
                et => et.TrainingId,
                t => t.Id,
                (et, t) =>
                {
                    var externalInstructorParts = t.Instructor?.StartsWith("OUT_") == true
                        ? t.Instructor.Split('_')
                        : Array.Empty<string>();

                    return new
                    {
                        t.Id,
                        t.TrainingTitle,
                        t.Purpose,
                        t.Duration,
                        t.Date,
                        t.Type,
                        t.Message,
                        t.ImgPath,
                        Status = et.Status,
                        Progress = et.Progress,
                        Instructor = t.Instructor != null && employeesWithDesignations.Any(emp => emp.Id == t.Instructor)
                            ? employeesWithDesignations.FirstOrDefault(emp => emp.Id == t.Instructor)
                            : new
                            {
                                Id = $"OUT_{t.Instructor}",
                                FirstName = externalInstructorParts.Length > 1 ? externalInstructorParts[1].Replace("-", " ") : "Unknown",
                                LastName = "",
                                PhotoPath = externalInstructorParts.Length > 4 ? externalInstructorParts[4] : null,
                                DesignationName = "External Instructor"
                            }
                    };
                }).ToList();


                return Ok(new
                {
                    OngoingTrainings = result.Where(r => r.Status == "Ongoing").ToList(),
                    CompletedTrainings = result.Where(r => r.Status == "Completed").ToList()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while fetching training details.");
            }
        }

        [HttpGet]
        [Route("LearningUser/GetTrainingDetailsById")]
        public async Task<IActionResult> GetTrainingDetailsById([FromQuery] string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("Training ID is required.");

            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();

            // 1) Fetch the base training record (including the raw Instructor string)
            var trainingRecord = await _unitOfWork.trainingRepository.Query()
                .Where(t => t.Id == id && t.CompanyId == companyId && !t.IsDelete)
                .Select(t => new
                {
                    t.ImgPath,
                    t.TrainingTitle,
                    t.Purpose,
                    t.Duration,
                    t.Date,
                    RawInstructorId = t.Instructor
                })
                .FirstOrDefaultAsync();

            if (trainingRecord == null)
                return NotFound();

            // 2) Determine Instructor DTO
            object instructorDto;
            var raw = trainingRecord.RawInstructorId ?? "";
            if (raw.StartsWith("OUT_"))
            {
                // expected format: OUT_<uuid>_<Name-with-dashes>_<email>_<linkedin>_<picfile>
                var parts = raw.Split('_');
                var name = parts.Length > 2 ? parts[1].Replace('-', ' ') : "Unknown";
                var email = parts.Length > 3 ? parts[2] : "";
                var picFile = parts.Length > 5 ? parts[5] : "";

                var photoPath = string.IsNullOrEmpty(picFile)
                    ? ""
                    : $"Media/Photos/{picFile}";

                instructorDto = new
                {
                    PhotoPath = photoPath,
                    Name = name,
                    Designation = email
                };
            }
            else
            {
                // internal: lookup employee + designation
                var emp = await _unitOfWork.employeeRepository.Query()
                    .Where(e => e.Id == raw && e.CompanyId == companyId)
                    .Select(e => new
                    {
                        PhotoPath = e.PhotoPath,
                        Name = e.FirstName + " " + e.LastName,
                        Designation = _unitOfWork.designationRepository.Query()
                                           .Where(d => d.Id == e.DesignationId)
                                           .Select(d => d.DesigName)
                                           .FirstOrDefault()
                    })
                    .FirstOrDefaultAsync();

                instructorDto = emp ?? new { PhotoPath = "", Name = "Unknown", Designation = "" };
            }

            // 3) Fetch any existing feedback
            var feedback = await _unitOfWork.employeeTrainingRepository.Query()
                .Where(et => et.TrainingId == id && et.EmployeeId == employeeId)
                .Select(et => new { et.Summary, et.Rating })
                .FirstOrDefaultAsync();

            // 4) Build and return
            var result = new
            {
                trainingRecord.ImgPath,
                trainingRecord.TrainingTitle,
                trainingRecord.Purpose,
                trainingRecord.Duration,
                trainingRecord.Date,
                Instructor = instructorDto,
                Summary = feedback?.Summary,
                Rating = feedback?.Rating
            };

            return Ok(result);
        }


        [HttpGet]
        public async Task<IActionResult> GetDesignationByUserId(CancellationToken cancellationToken)
        {
            // Retrieve the User ID from claims
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            var userId = User.GetUserId();

            if (string.IsNullOrEmpty(employeeId))
            {
                return BadRequest(new { message = "User ID is missing or invalid." });
            }

            // Fetch the employee data using the repository
            var employee = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(employeeId, cancellationToken);

            if (employee == null || string.IsNullOrEmpty(employee.DesignationId))
            {
                return NotFound(new { message = "Designation not found for the given user." });
            }

            // Return both userId and designationId
            return Ok(new
            {
                userId = employeeId, // Ensure this matches frontend usage
                designationId = employee.DesignationId // Use a clear name for designation ID
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetDesigNameById(string did, CancellationToken cancellationToken)
        {
            // Call the repository method to get the Designation Name
            var desigName = await _unitOfWork.designationRepository.GetDesigNameByIdAsync(did, cancellationToken);

            if (string.IsNullOrEmpty(desigName))
            {
                return NotFound(); // Return 404 if designation not found
            }

            // Return the designation name as JSON
            return Json(new { DesigName = desigName });
        }

        [HttpGet]
        public async Task<IActionResult> GetTrainingStatusCounts(string employeeId)
        {
            //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            employeeId = Request.Cookies["EmployeeId"]?.Trim();

            if (string.IsNullOrEmpty(employeeId))
            {
                return BadRequest("Employee ID cannot be null or empty.");
            }

            var counts = await _unitOfWork.employeeTrainingRepository.GetTrainingStatusCountsAsync(employeeId);

            // Return counts for each status
            return Ok(new
            {
                EnrolledCount = counts.EnrolledCount,
                OngoingCount = counts.OngoingCount,
                CompletedCount = counts.CompletedCount
            });
        }



        [HttpGet]
        public async Task<IActionResult> GetTotalStatusCounts(string employeeId)
        {
            // Get employeeId from cookies (or however you prefer)
            employeeId = Request.Cookies["EmployeeId"]?.Trim();

            if (string.IsNullOrEmpty(employeeId))
            {
                return BadRequest("Employee ID cannot be null or empty.");
            }

            var trainingCounts = await _unitOfWork.employeeTrainingRepository.GetTrainingStatusCountsAsync(employeeId);
            var courseCounts = await _unitOfWork.employeeCourseRepository.GetCourseStatusCountsAsync(employeeId);

            // Aggregated counts for the chart remain the same.
            // Additionally, include separate counts for ongoing and completed statuses.
            var totalCounts = new
            {
                EnrolledCount = trainingCounts.EnrolledCount + courseCounts.EnrolledCount,
                OngoingCount = trainingCounts.OngoingCount + courseCounts.OngoingCount,
                CompletedCount = trainingCounts.CompletedCount + courseCounts.CompletedCount,

                // New fields for separate display in the dashboard:
                OngoingTrainingCount = trainingCounts.OngoingCount,   // Ongoing trainings count
                OngoingCourseCount = courseCounts.OngoingCount,         // Ongoing courses count
                CompletedTrainingCount = trainingCounts.CompletedCount, // Completed trainings count
                CompletedCourseCount = courseCounts.CompletedCount        // Completed courses count
            };

            return Ok(totalCounts);
        }






        //ALL Available Course
        [HttpGet]
        public async Task<IActionResult> GetAvailableCourses(string employeeId, CancellationToken cancellationToken)
        {
            //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            employeeId = Request.Cookies["EmployeeId"]?.Trim();

            if (string.IsNullOrEmpty(employeeId))
            {
                return BadRequest("Employee ID cannot be null or empty.");
            }

            // Fetch all available courses with the cancellation token
            var availableCourses = await _unitOfWork.courseRepository.GetAllAsync(cancellationToken);

            if (availableCourses == null || !availableCourses.Any())
            {
                return NotFound("No available courses found.");
            }

            return Ok(availableCourses);
        }

        private async Task<string> SaveDocumentAsync(IFormFile document)
        {
            try
            {
                if (document == null || document.Length == 0)
                    return string.Empty;
                if (document.Length > 5 * 1024 * 1024)
                {
                    throw new InvalidOperationException("File size exceeds the limit of 5 MB.");
                }

                var allowedExtensions = new[] { ".jpg", ".png", ".pdf", ".jpeg", ".docx" };
                var extension = Path.GetExtension(document.FileName).ToLower();
                if (!allowedExtensions.Contains(extension))
                {
                    throw new InvalidOperationException("Invalid file type. Only .jpg, .png, .pdf, and .docx are allowed.");
                }

                var uploadsFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "Media/CourseCertificates");
                if (!Directory.Exists(uploadsFolderPath))
                {
                    Directory.CreateDirectory(uploadsFolderPath);
                    Console.WriteLine("Created uploads directory at " + uploadsFolderPath);
                }

                var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(document.FileName)}";
                var filePath = Path.Combine(uploadsFolderPath, uniqueFileName);

                Console.WriteLine($"Attempting to save file to path: {filePath}");

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await document.CopyToAsync(stream);
                }

                Console.WriteLine("File saved successfully at " + filePath);
                return $"/uploads/{uniqueFileName}";
            }
            catch (UnauthorizedAccessException uaEx)
            {
                Console.WriteLine($"Unauthorized access error while saving document: {uaEx.Message}");
                throw;
            }
            catch (PathTooLongException ptEx)
            {
                Console.WriteLine($"File path too long error: {ptEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General error saving document: {ex.Message}");
                throw;
            }
        }

        [HttpPost]
        [Route("LearningUser/AddCourse")]
        public async Task<IActionResult> AddCourse([FromBody] Course course, CancellationToken cancellationToken)
        {
            if (course == null)
            {
                return BadRequest(new { message = "Invalid request data." });
            }

            if (string.IsNullOrWhiteSpace(course.Title))
            {
                return BadRequest(new { message = "Course Title cannot be empty." });
            }

            if (string.IsNullOrWhiteSpace(course.Purpose))
            {
                return BadRequest(new { message = "Course Purpose cannot be empty." });
            }

            if (string.IsNullOrWhiteSpace(course.Resource))
            {
                return BadRequest(new { message = "Organization Name cannot be empty." });
            }

            var comid = User.GetCompanyId();
            var userid = User.GetUserId();
            //var employeeId = "6e8364b9-b279-4ed3-adc0-2ebd3b47fb1a"; // Manually set Employee ID
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();

            if (string.IsNullOrEmpty(comid))
            {
                return BadRequest(new { message = "Company ID is missing." });
            }

            var employee = await _unitOfWork.employeeRepository.GetEmployeeByIdAsync(employeeId, cancellationToken);

            if (employee.IsActive == true)
            {
                // Create new Course with requested = true
                var newCourse = new Course
                {
                    Id = Guid.NewGuid().ToString(),
                    Title = course.Title.Trim(),
                    Purpose = course.Purpose.Trim(),
                    Duration = course.Duration,
                    Duration_unit = course.Duration_unit,
                    Fee = course.Fee,
                    Link = course.Link,
                    Orgname = course.Orgname,
                    requested = true,  // Set requested to true
                    CompanyId = comid,
                    CreatedByUserId = userid,
                    UpdateByUserId = "user",
                    About = "None",
                    Completed = 0,
                    Course_id = "None",
                    Designation_id = "None",
                    Guid = "None",
                    currency = course.currency,
                    Certificate = "None"


                };

                await _unitOfWork.courseRepository.AddAsync(newCourse);

                // Create EmployeeCourse with Employee ID and Course ID
                var employeecourse = new EmployeeCourse
                {
                    Id = Guid.NewGuid().ToString(),
                    Course_id = newCourse.Id,
                    Employee_id = employeeId,
                    CompanyId = comid,
                    CreatedByUserId = userid,
                    UpdateByUserId = "user",
                    Request_status = "Request",
                    Review = "None",
                    Status = "None",
                    Certificate_file = "None",
                    Guid = "None",
                    Profile_link = "None",
                    qrPath = "None"
                };

                await _unitOfWork.employeeCourseRepository.AddAsync(employeecourse);

                // Save changes to database
                await _unitOfWork.SaveAsync(cancellationToken);

                return Ok(new { message = "Course and EmployeeCourse added successfully.", employeecourse });
            }
            else
            {
                return NotFound("User Deactivated");
            }



        }

        [HttpPost]
        public async Task<IActionResult> UpdateCourseRequest([FromBody] Course updatedCourse, CancellationToken cancellationToken)
        {
            if (updatedCourse == null)
            {
                return BadRequest("Invalid course data or ID mismatch.");
            }

            try
            {
                await _unitOfWork.courseRepository.UpdateCourseAsync(updatedCourse, cancellationToken);
                return Json(updatedCourse);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while updating the course: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("LearningUser/GetCoursesByRequestStatus")]
        public async Task<IActionResult> GetCoursesByRequestStatus()
        {
            try
            {
                // Get CompanyId from User Claims
                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
                var employeeId = Request.Cookies["EmployeeId"]?.Trim();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { message = "Company ID is missing from user claims." });
                }

                // Define the statuses to filter
                string[] statuses = { "Request", "Approve", "Reject" };

                // Use Unit of Work to fetch courses by request status
                var courses = await _unitOfWork.employeeCourseRepository.GetEmployeeCoursesByRequestStatusAsyncUser(statuses, companyId, employeeId);

                // Check if any courses were retrieved
                if (courses == null || !courses.Any())
                {
                    return NoContent(); // Return 204 No Content if no courses found
                }

                // Return courses as JSON
                return Ok(courses);
            }
            catch (Exception ex)
            {
                // Log exception and return a 500 status
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetExternalInstructors(string courseId)
        {
            var instructors = await _unitOfWork.courseInstructorRepository.GetExternalInstructorsByCourseId(courseId);

            if (instructors == null || !instructors.Any())
            {
                return NotFound("No external instructors found for the given course ID.");
            }

            return Json(instructors); // Assuming you want to return a View
        }

        [HttpGet]
        [Route("GetCareerPathsbyDesignation")]
        public async Task<IActionResult> GetCareerPathsbyDesignation(string designationId)
        {
            var companyId = User.GetCompanyId(); ;

            if (string.IsNullOrEmpty(companyId))
                return BadRequest(new { message = "CompanyId is required." });

            try
            {
                var careerPaths = await _unitOfWork.careerPathRepository.GetCareerPathsByCompanyIdAndDesignationIdAsync(companyId, designationId);
                Console.WriteLine(careerPaths);
                if (careerPaths == null || !careerPaths.Any())
                    return NotFound(new { message = "No CareerPaths found for the provided CompanyId and DesignationId." });

                return Ok(careerPaths);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeDetails(string id)
        {
            //id = "fb1d511a-29cd-4b0d-8eb4-b30c94e24c69";
            //id = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            id = Request.Cookies["EmployeeId"]?.Trim();

            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Employee ID is required.");
            }

            var employeeData = await _unitOfWork.employeeRepository.GetEmployeeByIdAsync(id, CancellationToken.None);
            if (employeeData == null)
            {
                return NotFound("Employee not found.");
            }

            Console.WriteLine($"PhotoPath: {employeeData.PhotoPath}"); // Debug log

            var response = new
            {
                FirstName = employeeData.FirstName,
                LastName = employeeData.LastName,
                PrimaryMNo = employeeData.PrimaryMNo,
                PrimaryEmail = employeeData.PrimaryEmail,
                IsActive = employeeData.IsActive,
                PhotoPath = employeeData.PhotoPath,
                EmployeeCode = employeeData.EmployeeCode

            };

            return Ok(response);
        }

        public IActionResult GetImagproduct(string fileName)
        {
            // Remove "Media/Photos/" prefix if present
            const string prefix = "Media/Photos/";
            if (fileName == null)
            {
                return NotFound("File not found");
            }
            if (fileName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                fileName = fileName.Substring(prefix.Length);
            }

            // Construct the file path
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Media", "Photos", fileName);

            // Check if the file exists
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound(); // Return 404 if the file does not exist
            }

            // Serve the file
            var contentType = "image/jpeg"; // Adjust as necessary
            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, contentType);
        }

        public IActionResult GetImagproductTraining(string fileName)
        {
            // Remove "Media/Photos/" prefix if present
            const string prefix = "Media/Training/";
            if (fileName == null)
            {
                return NotFound("File not found");
            }
            if (fileName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                fileName = fileName.Substring(prefix.Length);
            }
            else
            {
                return NotFound("No Image.");
            }

            // Construct the file path
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Media", "Training", fileName);

            // Check if the file exists
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound(); // Return 404 if the file does not exist
            }

            // Serve the file
            var contentType = "image/jpeg"; // Adjust as necessary
            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, contentType);
        }
        public IActionResult GetImagproductCourse(string fileName)
        {
            // Remove "Media/Photos/" prefix if present
            const string prefix = "Media/Course/";
            if (fileName == null)
            {
                return NotFound("File not found");
            }
            if (fileName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                fileName = fileName.Substring(prefix.Length);
            }

            // Construct the file path
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Media", "Course", fileName);

            // Check if the file exists
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound(); // Return 404 if the file does not exist
            }

            // Serve the file
            var contentType = "image/jpeg"; // Adjust as necessary
            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, contentType);
        }

        [HttpGet]
        public async Task<IActionResult> GetCareerProgressStatus(string employeeId, string careerPathId)
        {
            //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            employeeId = Request.Cookies["EmployeeId"]?.Trim();

            if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(careerPathId))
            {
                return BadRequest("EmployeeId or CareerPathId is missing.");
            }

            var careerProgress = await _unitOfWork.careerProgressRepository.GetCareerProgressAsync(employeeId, careerPathId);
            if (careerProgress == null)
            {
                return NotFound("Career progress not found.");
            }

            if (careerProgress.Status == "Assigned")
            {
                var assignedStatus = new EmployeeCareerPathStatus
                {
                    Modules = new List<ModuleStatus>(),
                    TotalEstimatedTime = 0
                };

                return Ok(assignedStatus);
            }

            var status = CareerPathStatusHelper.ExtractStatusFromString(careerProgress.Status);
            return Ok(status);
        }

        [HttpPost]
        [Route("LearningUser/SaveTrainingFeedback")]
        public async Task<IActionResult> SaveTrainingFeedback([FromBody] FeedbackRequest feedbackRequest)
        {
            try
            {
                //var userId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
                var employeeId = Request.Cookies["EmployeeId"]?.Trim();
                //userId = "fb1d511a-29cd-4b0d-8eb4-b30c94e24c69";

                if (string.IsNullOrEmpty(employeeId))
                {
                    return BadRequest("User session is invalid.");
                }

                if (feedbackRequest == null || string.IsNullOrEmpty(feedbackRequest.TrainingId))
                {
                    return BadRequest("Invalid feedback data.");
                }

                var employeeTraining = await _unitOfWork.employeeTrainingRepository.Query()
                    .FirstOrDefaultAsync(et => et.EmployeeId == employeeId && et.TrainingId == feedbackRequest.TrainingId);

                if (employeeTraining == null)
                {
                    return NotFound("Training record not found.");
                }

                // Update summary and rating
                employeeTraining.Summary = feedbackRequest.Summary;
                employeeTraining.Rating = feedbackRequest.Rating;

                _unitOfWork.employeeTrainingRepository.Update(employeeTraining);
                await _unitOfWork.SaveAsync(CancellationToken.None); // Save changes

                return Ok(new { message = "Feedback and rating saved successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while saving feedback.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetContinuousDesignations()
        {
            try
            {
                var employeeId = Request.Cookies["EmployeeId"]?.Trim();
                // Given values
                //string deptId = "79910df6-c483-4ec7-aa32-507e21b5b213"; // Department ID
                //string companyId = "d5ba21d9-e99c-46a5-8ab0-191039dc4e06"; // Company ID (eid)
                var companyId = User.GetCompanyId(); ;
                //string desigId = "33234b54-2383-495f-a9b2-bf14a15ead48"; // Designation ID
                var result = await _unitOfWork.employeeRepository.GetDesignationAndDepartmentByEmployeeIdAsync(employeeId);

                // Extract the DesignationId and DepartmentId from the tuple
                var desigId = result.DesignationId;
                var deptId = result.DepartmentId;
                // Call the service to get the continuous designations
                var designations = await _unitOfWork.designationRepository.GetContinuousDesignationsAsync(deptId, companyId, desigId);

                // Return the result as JSON
                return Ok(designations);
            }
            catch (Exception ex)
            {
                // Handle any errors that occur during the process
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCareerPathIdByDesignationId()
        {
            string desigId = "33234b54-2383-495f-a9b2-bf14a15ead48";
            try
            {
                var careerPathId = await _unitOfWork.careerPathRepository.GetCareerPathIdByDesignationIdAsync(desigId);
                return Ok(new { CareerPathId = careerPathId });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCareerProgressdataWithDetails(string employeeId, string desigId)
        {
            employeeId = Request.Cookies["EmployeeId"]?.Trim();

            var employee = _unitOfWork.employeeRepository.GetById(employeeId);

            if (employee != null && !employee.IsActive)
            {
                return NotFound(new { message = "Employee is not Active" });
            }

            var careerPathId = await _unitOfWork.careerPathRepository.GetCareerPathIdByDesignationIdAsync(desigId);
            try
            {
                var careerProgress = await _unitOfWork.careerProgressRepository.GetCareerProgressByEmployeeAndCareerPathAsync(employeeId, careerPathId);
                return Ok(careerProgress);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("GetByCareerPathId")]
        public async Task<IActionResult> GetByPathsIdAsync(string careerPathId)
        {
            try
            {
                var paths = await _unitOfWork.pathsRepository.GetByPathsIdAsync(careerPathId);

                if (paths == null || !paths.Any())
                {
                    return NotFound(new { message = "No paths found for the given Career Path ID." });
                }

                return Ok(paths);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching the paths.", details = ex.Message });
            }

        }

        [HttpGet]
        public async Task<IActionResult> GetCareerPathWithModules(string desigId)
        {
            try
            {
                // Retrieve CareerPathId by DesignationId
                var careerPathId = await _unitOfWork.careerPathRepository.GetCareerPathIdByDesignationIdAsync(desigId);

                if (careerPathId == null)
                {
                    return NotFound(new { message = "Career path not found for the given designation." });
                }

                // Retrieve the CareerPath along with its associated Modules (Paths)
                var modules = await _unitOfWork.careerPathRepository
                    .GetCareerPathModulesAsync(careerPathId);

                if (modules == null || !modules.Any())
                {
                    return NotFound(new { message = "No modules found for the career path." });
                }

                // Prepare the data to return (career path details with modules)
                var careerPathWithModules = modules.Select(m => new
                {
                    m.CareerPathId,
                    m.PathName,
                    m.Id
                }).ToList();

                // Return only the CareerPath data with its associated Modules
                return Ok(careerPathWithModules);
            }
            catch (Exception ex)
            {
                // Log the exception (you can replace this with a proper logging mechanism)
                return StatusCode(500, new { message = "An error occurred while retrieving the career path.", details = ex.Message });
            }
        }


        public class CareerPathStatus
        {
            public string careerPathId { get; set; }
            public string status { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCareerProgressStatus(string eid, string did, string newStatus, CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId(); ;
            try
            {
                // Step 1: Get the CareerPathId by DesignationId
                var careerPathId = await _unitOfWork.careerPathRepository.GetCareerPathIdByDesignationIdAsync(did);
                if (careerPathId == null)
                {
                    return NotFound(new { message = "CareerPath not found for the given DesignationId." });
                }

                // Step 2: Find the CareerProgress entry for the given EmployeeId and CareerPathId
                var careerProgress = await _unitOfWork.careerProgressRepository.GetByEmployeeAndCareerPathAsync(eid, careerPathId);

                if (careerProgress == null)
                {
                    return NotFound(new { message = "CareerProgress entry not found for the given EmployeeId and CareerPathId." });
                }

                // Step 3: Update the Status
                careerProgress.Status = newStatus;

                var careerPaths = JsonSerializer.Deserialize<List<CareerPathStatus>>(newStatus);

                // Update the status where the careerPathId matches
                foreach (var path in careerPaths)
                {
                    if (path.status == "Pending for Approval")
                    {

                        string tabvalueid = careerProgress.Id.Substring(0, 18) + path.careerPathId.Substring(18, 18);
                        bool exists = await _unitOfWork.approvalDataReposiotry.ExistsByTblvalueidAsync(tabvalueid);
                        if (!exists)
                        {
                            var res = await SaveEmployeeTaskRequest(tabvalueid, cancellationToken);
                            //Email
                            var pathname = _unitOfWork.pathsRepository.GetById(path.careerPathId);
                            var employeeDetails = _unitOfWork.employeeRepository.GetById(eid);

                            var employeedept = _unitOfWork.departmentRepository.GetById(employeeDetails.DepartmentId);
                            var employeedeig = _unitOfWork.designationRepository.GetById(employeeDetails.DesignationId);
                            var firstapproverid = await _unitOfWork.approvalLevelRepository.GetFirstApproverDataAsync("CareerPath Task Request", companyId, employeeDetails.Id);

                            if (firstapproverid == null)
                            {
                                var employeeId = Request.Cookies["EmployeeId"]?.Trim();

                                await _unitOfWork.careerProgressRepository.DefaultCareerpathProcessApprovalDataAsync(employeeId, careerPathId, path.careerPathId);
                                return Ok(new { message = $"Approver is not set" });
                            }
                            var approvaldetails = _unitOfWork.employeeRepository.GetById(firstapproverid.ApproverId);
                            string subject = "CareerPath Task Approval Request";
                            //string link = Url.Action("ApprovingList", "Administration", null, Request.Scheme);
                            string link = Url.Action("ApprovingList", "Administration", new
                            {
                                type = firstapproverid.ApprovalType,
                                associateType = firstapproverid.AssociatedType,
                                associateId = firstapproverid.AssociatedId,
                                associateName = firstapproverid.AssociatedName,
                            }, Request.Scheme);

                            string htmlMessage = $@"
                    <p>Hello,</p>
                    <p>A new CareerPath Task requires your approval.</p>
                    <p><strong>CareerPath Task:</strong> {pathname.PathName}</p>
                    <p><strong>Employee Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
                     <p><strong>Dept.:</strong> {employeedept?.DeptName}</p>
                     <p><strong>Designation:</strong> {employeedeig?.DesigName}</p>
                    <p><strong>ID:</strong> {employeeDetails?.EmployeeCode}</p>

                    <p>Please choose one of the options for Approve or Reject.</p>
                  
                    <p>You can view the request form <a href='{link}'>Approve or Reject</a>.</p>

                    <p>Thank you,<br/>Halda Team</p>";


                            try
                            {
                                await _emailService.SendEmailAsync(approvaldetails.PrimaryEmail, subject, htmlMessage);
                                Console.WriteLine("✅ Email sent successfully.");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"❌ Failed to send email: {ex.Message}");
                            }
                        }
                        else
                        {
                            continue;
                        }
                    }
                }



                // Save changes to the database
                await _unitOfWork.careerProgressRepository.UpdateAsync(careerProgress);
                await _unitOfWork.SaveAsync(cancellationToken);

                return Ok(new { message = "CareerProgress status updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetMaterialTime(string id)
        {
            var material = _unitOfWork.course_MaterialRepository.GetById(id);

            if (material == null)
            {
                return NotFound();
            }

            return Json(material);
        }




        //[HttpGet]
        //public async Task<IActionResult> GetCourseStatusCounts(string employeeId)
        //{
        //    //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
        //    employeeId = Request.Cookies["EmployeeId"]?.Trim();

        //    if (string.IsNullOrEmpty(employeeId))
        //    {
        //        return BadRequest("Employee ID cannot be null or empty.");
        //    }

        //    var counts = await _unitOfWork.employeeCourseRepository.GetCourseStatusCountsAsync(employeeId);

        //    // Return counts for each status
        //    return Ok(new
        //    {
        //        EnrolledCount = counts.EnrolledCount,
        //        OngoingCount = counts.OngoingCount,
        //        CompletedCount = counts.CompletedCount
        //    });
        //}

        // POST: Update the CareerProgress Status
        //[HttpPost]
        //public async Task<IActionResult> UpdateCareerProgressStatus(string employeeId, string careerPathId, [FromBody] EmployeeCareerPathStatus status,CancellationToken token)
        //{
        //    //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
        //    employeeId = Request.Cookies["EmployeeId"]?.Trim();

        //    if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(careerPathId) || status == null)
        //    {
        //        return BadRequest("Invalid data.");
        //    }

        //    // Format the EmployeeCareerPathStatus to a string
        //    string statusString = CareerPathStatusHelper.FormatStatusString(status);

        //    // Update the status in the database
        //    var result = await _unitOfWork.careerProgressRepository.UpdateCareerProgressStatusAsync(employeeId, careerPathId, statusString);
        //    _ = _unitOfWork.SaveChangesAsync(token);
        //    if (!result)
        //    {
        //        return NotFound("Career progress not found.");
        //    }

        //    return Ok("Status updated successfully.");
        //}

        //[HttpGet]
        //public async Task<IActionResult> GetCoursesUpdatedByAdmin(CancellationToken cancellationToken)
        //{
        //    try
        //    {
        //        var comid = User.GetCompanyId(); ;
        //        var courses = await _unitOfWork.courseRepository.GetCoursesUpdatedByAdminAsync(comid, cancellationToken);

        //        if (courses == null || !courses.Any())
        //        {
        //            return NotFound("No courses updated by admin were found.");
        //        }

        //        return Ok(courses);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
        //    }
        //}

        //[HttpGet]
        //public async Task<IActionResult> GetAllCourses(string employeeId)
        //{
        //    //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
        //    employeeId = Request.Cookies["EmployeeId"]?.Trim();

        //    if (string.IsNullOrEmpty(employeeId))
        //    {
        //        return BadRequest("Employee ID cannot be null or empty.");
        //    }

        //    var courses = await _unitOfWork.employeeCourseRepository.GetAllEmployeeCoursesAsync(employeeId);

        //    if (courses == null || !courses.Any())
        //    {
        //        return NotFound("No courses found for the given employee ID.");
        //    }

        //    return Ok(courses);
        //}



        //Update course status
        //var userid ="6e8364b9-b279-4ed3-adc0-2ebd3b47fb1a"
        //var courseid = "66d972c9-05c2-45d3-8eec-f1bff583946c"

        //[HttpGet]
        //public async Task<IActionResult> GetCourseByCourseId(string cid, CancellationToken cancellationToken)
        //{


        //    if (string.IsNullOrEmpty(cid))
        //    {
        //        return BadRequest(new { message = "Course ID cannot be null or empty." });
        //    }

        //    var courseDto = await _unitOfWork.courseRepository.GetCourseByIdAsync(cid, cancellationToken);

        //    if (courseDto == null)
        //    {
        //        return NotFound(new { message = "Course not found." });
        //    }

        //    return Ok(courseDto);

        //}

        //[HttpGet]
        //public async Task<IActionResult> GetCourseModuleStatuses(string employeeId, string moduleIds)
        //{
        //    //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
        //    employeeId = Request.Cookies["EmployeeId"]?.Trim();

        //    var moduleIdsList = moduleIds.Split(',').ToList(); ;

        //    // Call the repository method to fetch the data
        //    //var courseModuleStatuses = await _unitOfWork.courseModuleStatusRepository.GetCourseModuleStatusesAsync(moduleIdsList, employeeId);

        //    //// If no data found, return 404 Not Found
        //    //if (courseModuleStatuses == null || courseModuleStatuses.Count == 0)
        //    //{
        //    //    return NotFound("No course module statuses found.");
        //    //}

        //    // Return 200 OK with the list of course module statuses
        //    //return Ok(courseModuleStatuses);
        //}


        //[HttpPost]
        //public async Task<IActionResult> UpdateStatus(string ModuleId, string CourseId, string employeeId, double Progress, string Status)
        //{
        //    //EmployeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
        //    employeeId = Request.Cookies["EmployeeId"]?.Trim();

        //    //var result = await _unitOfWork.courseModuleStatusRepository.UpdateStatusAsync(CourseId, ModuleId, employeeId, Progress, Status);

        //    if (!result)
        //    {
        //        return NotFound(new { message = "Course module status not found." });
        //    }

        //    return Ok(new { message = "Status updated successfully." });
        //}

        //[HttpPost]
        //public async Task<IActionResult> UpdateCourseDetails(string courseId, string employeeId, string summary, int rating, string profileLink, IFormFile certificateFile)
        //{
        //    //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
        //    employeeId = Request.Cookies["EmployeeId"]?.Trim();

        //    // Save the certificate using SaveDocumentAsync
        //    string certificateUrl = string.Empty;
        //    if (certificateFile != null)
        //    {
        //        try
        //        {
        //            certificateUrl = await SaveDocumentAsync(certificateFile);
        //        }
        //        catch (Exception ex)
        //        {
        //            return BadRequest(new { message = "Error saving certificate: " + ex.Message });
        //        }
        //    }

        //    var result = await _unitOfWork.employeeCourseRepository.UpdateCourseDetailsAsync(
        //    courseId,
        //    employeeId,
        //    summary ?? string.Empty,
        //    rating,
        //    profileLink ?? string.Empty,
        //    certificateUrl);

        //    if (!result)
        //    {
        //        return NotFound(new { message = "Employee course record not found." });
        //    }

        //    return Ok(result);
        //}


        //[HttpGet]
        //public async Task<IActionResult> GetCourseCompletionDetails(string courseId, string employeeId)
        //{
        //    //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
        //    employeeId = Request.Cookies["EmployeeId"]?.Trim();

        //    var courseDetails = await _unitOfWork.employeeCourseRepository.GetCourseCompletionDetailsAsync(courseId, employeeId);

        //    if (courseDetails == null)
        //    {
        //        return NotFound("Course not found for this employee.");
        //    }

        //    return Ok(courseDetails);
        //}

        //Onging and Completed Courses
        //[HttpGet]
        //public async Task<IActionResult> GetEmployeeCoursesByStatus(string employeeId, string status)
        //{
        //    employeeId = Request.Cookies["EmployeeId"]?.Trim();

        //    if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(status))
        //    {
        //        return BadRequest("Employee ID and Status cannot be null or empty.");
        //    }

        //    var courses = await _unitOfWork.employeeCourseRepository.GetEmployeeCoursesByStatusAsync(new string[] { status }, employeeId);

        //    return Ok(courses);
        //}

        public async Task<IActionResult> GetEmployeeCoursesbyStatus(string status)
        {
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            if (string.IsNullOrEmpty(status))
            {
                return BadRequest(new { Message = " Status are required." });
            }

            var employeecourse = await _unitOfWork.employeeCourseRepository.GetEmployeeCoursesWithDetailsAsync(employeeId, status);

            if (employeecourse == null)
            {
                return NotFound(new { Message = $"No courses found for Employee ID {employeeId} with status '{status}'." });
            }

            return Json(employeecourse);
        }

        [HttpGet("GetAllAvailableCourses")]
        public async Task<IActionResult> GetAllCourses(CancellationToken cancellationToken)
        {

            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            var courses = await _unitOfWork.courseRepository.GetAllCoursesForEmployeeAsync(companyId, employeeId, cancellationToken);

            if (courses == null || !courses.Any())
            {
                return Ok(new { Message = "No available courses found." });
            }

            return Json(courses);
        }


        [HttpPost("AddOrUpdateEmployeeCourseMaterial")]
        public async Task<IActionResult> AddOrUpdateEmployeeCourseMaterial(string materialId, string type, float grade)
        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            var userId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            var employeeCourseMaterial = new EmployeeCourseMaterial
            {
                // BaseModel Properties
                Id = Guid.NewGuid().ToString(),
                CompanyId = companyId,
                //Serial = 1001,
                CreatedByUserId = userId,
                UpdateByUserId = userId,
                IsDelete = false,
                DateAdded = DateTime.UtcNow,
                DateUpdated = DateTime.UtcNow,

                Guid = Guid.NewGuid().ToString(),
                L_id = 1,
                Short_id = 101,
                Employee_id = employeeId,
                Material_id = materialId,
                Type = type,
                Grade = grade,
                Status = true,
                Reviews = "None"
            };

            if (ModelState.IsValid)
            {
                try
                {
                    // Call repository method to add or update
                    await _unitOfWork.employee_Course_MaterialRepository.AddOrUpdateEmployeeCourseMaterial(employeeCourseMaterial);

                    return Ok();
                    //return RedirectToAction("Index"); 
                }
                catch (Exception ex)
                {
                    // Handle exceptions or log them
                    ModelState.AddModelError(string.Empty, "An error occurred: " + ex.Message);
                }
            }

            return StatusCode(500, new { message = "An error occurred." });
        }



        [HttpPost("update-progress")]
        public async Task<IActionResult> UpdateProgress(string courseId)
        {
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            if (string.IsNullOrWhiteSpace(courseId) || string.IsNullOrWhiteSpace(employeeId))
            {
                return BadRequest("CourseId and EmployeeId are required.");
            }

            double progress = await _unitOfWork.employeeCourseRepository.CalculateAndSaveCourseProgress(courseId, employeeId);

            return Ok(new { Progress = progress });
        }



        [HttpGet("GenerateCertificate")]
        [Route("LearningUser/GenerateCertificate")]
        public async Task<IActionResult> GenerateCertificate(string employeeId, string courseId, CancellationToken cancellationToken)
        {
            try
            {
                // Get employeeId from cookie
                employeeId = Request.Cookies["EmployeeId"]?.Trim();

                // Get the company ID from the user's claims.
                var identity = User.Identity as ClaimsIdentity;
                var companyId = identity?.FindFirst("CompanyId")?.Value;
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new { message = "Company ID not found in user claims." });
                }

                // Validate parameters
                if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(courseId))
                {
                    return BadRequest(new { message = "Employee ID and Course ID are required." });
                }

                // Retrieve records using the provided cancellation token
                var employee = await _unitOfWork.employeeRepository.GetEmployeeByIdAsync(employeeId, cancellationToken);
                var course = await _unitOfWork.courseRepository.GetCourseByIdAsync(courseId, cancellationToken);
                var employeeCourse = await _unitOfWork.employeeCourseRepository.GetByEmployeeAndCourseAsync(employeeId, courseId, cancellationToken);

                if (employee == null || course == null || employeeCourse == null)
                {
                    return NotFound(new { message = "Employee or Course not found." });
                }

                // Generate a certificate number
                string certificateNumber = new Random().Next(10000, 99999).ToString();

                // Update image paths:
                // 1. Signature image is now located in "Media/CertificateSignatures"
                string signatureImageUrl = Path.Combine(_webHostEnvironment.ContentRootPath, "Media", "CompanyAssets", $"signature_{companyId}.png");
                if (!System.IO.File.Exists(signatureImageUrl))

                    return NotFound(new { message = $"Signature file not found: {signatureImageUrl}" });

                Directory.CreateDirectory(Path.GetDirectoryName(signatureImageUrl)!);
                byte[] bgBytes_sign = System.IO.File.ReadAllBytes(signatureImageUrl);

                // 2. Determine the background image file based on the course.Certificate value.
                //    For example, if course.Certificate == "certificate1", use "certificate1.png", etc.
                string backgroundImageFileName = "certificate1.png";
                if (!string.IsNullOrEmpty(course.Certificate))
                {
                    if (course.Certificate.Equals("certificate1.png", StringComparison.OrdinalIgnoreCase))
                        backgroundImageFileName = "certificate1.png";
                    else if (course.Certificate.Equals("certificate2.png", StringComparison.OrdinalIgnoreCase))
                        backgroundImageFileName = "certificate2.png";
                    else if (course.Certificate.Equals("certificate3.png", StringComparison.OrdinalIgnoreCase))
                        backgroundImageFileName = "certificate3.png";
                }
                // Assume background images are now stored under "Media/CertificateBackgrounds"
                string backgroundImagePath = Path.Combine(_webHostEnvironment.WebRootPath, "Media", "Background", backgroundImageFileName);
                if (!System.IO.File.Exists(backgroundImagePath))
                    return NotFound(new { message = $"Background file not found: {backgroundImagePath}" });

                Directory.CreateDirectory(Path.GetDirectoryName(backgroundImagePath)!);
                byte[] bgBytes_bg = System.IO.File.ReadAllBytes(backgroundImagePath);

                // 3. Company logo now located in "Media/CompanyLogos"
                string logoPath = Path.Combine(_webHostEnvironment.WebRootPath, "Media", "CompanyLogos", $"logo_{companyId}.png");
                if (!System.IO.File.Exists(logoPath))
                    return NotFound(new { message = $"Logo file not found: {logoPath}" });

                Directory.CreateDirectory(Path.GetDirectoryName(logoPath)!);
                byte[] bgBytes_logo = System.IO.File.ReadAllBytes(logoPath);

                // 4. Seal image (left unchanged if not specified to move)
                //string sealPath = Path.Combine(_webHostEnvironment.WebRootPath, "User", $"seal_{companyId}.png");
                //byte[] bgBytes_seal = System.IO.File.ReadAllBytes(sealPath);

                // Generate QR code image
                string shareUrl = $"{Request.Scheme}://{Request.Host}/LearningUser/ShowCertificate?employeeId={employeeId}&courseId={courseId}";
                string qrFileName = $"qr_{companyId}_{employeeId}_{courseId}.png";
                string qrPath = Path.Combine(_webHostEnvironment.WebRootPath, "User", qrFileName);

                var writer = new ZXing.BarcodeWriterPixelData
                {
                    Format = ZXing.BarcodeFormat.QR_CODE,
                    Options = new ZXing.Common.EncodingOptions
                    {
                        Height = 300,
                        Width = 300,
                        Margin = 1
                    }
                };

                var pixelData = writer.Write(shareUrl);

                using (var bitmap = new System.Drawing.Bitmap(pixelData.Width, pixelData.Height, System.Drawing.Imaging.PixelFormat.Format32bppRgb))
                {
                    var bitmapData = bitmap.LockBits(
                        new System.Drawing.Rectangle(0, 0, pixelData.Width, pixelData.Height),
                        System.Drawing.Imaging.ImageLockMode.WriteOnly,
                        System.Drawing.Imaging.PixelFormat.Format32bppRgb);

                    System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
                    bitmap.UnlockBits(bitmapData);
                    bitmap.Save(qrPath, System.Drawing.Imaging.ImageFormat.Png);
                }

                byte[] bgBytes_qr = System.IO.File.ReadAllBytes(qrPath);

                // Prepare data for the report
                var reportData = new List<object>
        {
            new
            {
                CertificateNo = certificateNumber,
                Name = $"{employee.FirstName} {employee.LastName}",
                Email = employee.PrimaryEmail,
                EmployeeCode = employee.EmployeeCode,
                SoftwareName = course.Title,
                IssueDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                Signimage = bgBytes_sign,
                Background = bgBytes_bg,
                Logoimage = bgBytes_logo,
                //Sealimage = bgBytes_seal,
                qrimage = bgBytes_qr,
                BgMime = "image/png"
            }
        };

                // Choose the RDLC file based on the course.Certificate value.
                string rdlcFile = "rptCertificatePrint1.rdlc"; // default
                if (!string.IsNullOrEmpty(course.Certificate))
                {
                    if (course.Certificate.Equals("certificate1.png", StringComparison.OrdinalIgnoreCase))
                        rdlcFile = "rptCertificatePrint1.rdlc";
                    else if (course.Certificate.Equals("certificate2.png", StringComparison.OrdinalIgnoreCase))
                        rdlcFile = "rptCertificatePrint2.rdlc";
                    else if (course.Certificate.Equals("certificate3.png", StringComparison.OrdinalIgnoreCase))
                        rdlcFile = "rptCertificatePrint3.rdlc";
                }
                var reportPathRdlc = Path.Combine(_webHost.ContentRootPath, "ReportRDLC", rdlcFile);

                // Generate the report using the selected RDLC template.
                var report = await _reportService.GenerateReportAsync(reportPathRdlc, RenderType.PDF, "DataSet1", reportData);

                // Define output paths for PDF and JPEG
                string certificateFolderPath = Path.Combine(_webHostEnvironment.WebRootPath, "Media", "Certificate");
                if (!Directory.Exists(certificateFolderPath))
                {
                    Directory.CreateDirectory(certificateFolderPath);
                }

                string fileName = $"Certificate_{employeeId}_{courseId}.pdf";
                string filePath = Path.Combine(certificateFolderPath, fileName);
                string pdfFullPath = filePath;
                string jpegFullPath = Path.Combine(_webHostEnvironment.WebRootPath, "Media", "CertificateImage");
                if (!Directory.Exists(jpegFullPath))
                {
                    Directory.CreateDirectory(jpegFullPath);
                }
                jpegFullPath = Path.Combine(_webHostEnvironment.WebRootPath, "Media", "CertificateImage", $"Certificate_{employeeId}_{courseId}.jpg");



                // Write the PDF file to disk, passing in the cancellation token.
                await System.IO.File.WriteAllBytesAsync(filePath, report.Report, cancellationToken);
                //ConvertPdfToJpeg(pdfFullPath, jpegFullPath);

                // Update the employeeCourse record.
                employeeCourse.Certificate_file = $"/Media/Certificate/{fileName}";
                employeeCourse.Status = "Ongoing";
                _unitOfWork.employeeCourseRepository.Update(employeeCourse);
                await _unitOfWork.employeeCourseRepository.UpdateStatustoCompleteandApprovedAsync(employeeCourse.Id, "Completed");
                await _unitOfWork.SaveAsync(cancellationToken);
                return Ok(new { message = "Certificate generated and saved successfully.", filePath });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while generating the certificate.", error = ex.Message });
            }
        }


        [HttpGet]
        public IActionResult Certificate(string courseId, string employeeId)
        {
            employeeId = Request.Cookies["EmployeeId"]?.Trim();
            if (string.IsNullOrEmpty(courseId) || string.IsNullOrEmpty(employeeId))
            {
                return BadRequest("Course ID and Employee ID are required.");
            }
            string pdfFolderPath = Path.Combine(_webHostEnvironment.WebRootPath, "Media", "Certificate");
            string pdfFileName = $"Certificate_{employeeId}_{courseId}.pdf";
            string pdfFilePath = Path.Combine(pdfFolderPath, pdfFileName);
            bool pdfExists = System.IO.File.Exists(pdfFilePath);

            string certificateUrl = pdfExists
                ? $"/Media/Certificate/{pdfFileName}?v={DateTime.Now.Ticks}"
                : string.Empty;

            ViewData["CourseId"] = courseId;
            ViewData["EmployeeId"] = employeeId;
            ViewData["CertificateExists"] = pdfExists;
            ViewData["CertificatePath"] = certificateUrl;

            return View();
        }

        [HttpGet("Certificates")]
        [Route("LearningUser/Certificates")]
        public IActionResult Certificates(string courseId)
        {
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();

            string jpgFileName = $"Certificate_{employeeId}_{courseId}.pdf";
            string jpgFullPath = Path.Combine(_webHostEnvironment.WebRootPath, "Media", "Certificate", jpgFileName);
            bool exists = System.IO.File.Exists(jpgFullPath);

            return Json(new
            {
                success = true,
                certificateExists = exists,
                certificatePath = exists ? $"/Media/Certificate/{jpgFileName}?v={DateTime.Now.Ticks}" : "",
                employeeId = employeeId,
                courseId = courseId
            });
        }




        [HttpPost]
        public async Task<IActionResult> SaveRating([FromBody] RatingRequest model, CancellationToken cancellationToken = default)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var companyId = User.FindFirstValue("CompanyId");
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            if (string.IsNullOrEmpty(model.CourseId) || model.Rating < 1 || model.Rating > 5 || string.IsNullOrEmpty(model.Review))
            {
                return BadRequest(new { message = "Invalid rating or review data." });
            }

            var course = await _unitOfWork.courseRepository.GetByIdAsync(model.CourseId, cancellationToken);
            if (course == null)
            {
                return NotFound(new { message = "Course not found." });
            }

            var employeeCourse = await _unitOfWork.employeeCourseRepository.GetByEmployeeAndCourseAsync(employeeId, model.CourseId, cancellationToken);

            if (employeeCourse == null)
            {
                employeeCourse = new EmployeeCourse
                {
                    Guid = Guid.NewGuid().ToString(),
                    Employee_id = userId,
                    Course_id = model.CourseId,
                    Rating = model.Rating,
                    Review = model.Review,
                    Completion_Date = DateTime.UtcNow,
                    Status = "Completed",
                    Request_status = "None",
                    qrPath = "None"
                };
                await _unitOfWork.employeeCourseRepository.AddAsync(employeeCourse);
            }
            else
            {
                employeeCourse.Rating = model.Rating;
                employeeCourse.Review = model.Review;
                employeeCourse.Status = "Completed";
                employeeCourse.Request_status = "None";
                employeeCourse.Completion_Date = DateTime.UtcNow;
                employeeCourse.Progress = 100;
                employeeCourse.qrPath = "None";
                _unitOfWork.employeeCourseRepository.Update(employeeCourse);
            }

            var allRatingsForCourse = await _unitOfWork.employeeCourseRepository.GetAllAsync(cancellationToken);
            var ratingsForCourse = allRatingsForCourse.Where(ec => ec.Course_id == model.CourseId).Select(ec => ec.Rating).ToList();

            if (ratingsForCourse.Any())
            {
                course.Number_of_review = ratingsForCourse.Count();
                course.Rating = ratingsForCourse.Average();
            }
            else
            {
                course.Number_of_review = 0;
                course.Rating = 0;
            }

            _unitOfWork.courseRepository.Update(course);
            await _unitOfWork.SaveAsync(cancellationToken);

            return Ok(new { message = "Rating and review saved successfully." });
        }

        public class RatingRequest
        {
            public string CourseId { get; set; }
            public decimal Rating { get; set; }
            public string Review { get; set; }
        }



        [HttpGet]
        [Route("LearningAdmin/GetEmployeeById")]
        public async Task<IActionResult> GetEmployeeById(string id, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Employee id is required.");
            }

            // Include related Designation and Department (assumes these are set up as navigation properties)
            var employee = await _unitOfWork.employeeRepository.Query()
                .Include(e => e.Designation)
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

            if (employee == null)
            {
                return NotFound("Employee not found.");
            }

            var result = new
            {
                FullName = $"{employee.FirstName} {employee.LastName}",
                Gender = employee.Gender,
                PhotoPath = employee.PhotoPath,
                Email = employee.PrimaryEmail,
                DesignationName = employee.Designation?.DesigName ?? "N/A",
                DepartmentName = employee.Department?.DeptName ?? "N/A"
            };

            return Ok(result);
        }

        [HttpGet]
        [Route("LearningUser/GetTotalHoursByEmployee")]
        public async Task<IActionResult> GetTotalHoursByEmployee(string employeeId)
        {
            // If you fetch employeeId from cookies or claims, do it here. Example:
            // employeeId = Request.Cookies["EmployeeId"]?.Trim();
            // or:
            // employeeId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(employeeId))
            {
                return BadRequest("Employee ID is required.");
            }

            // Get sum of durations for completed trainings
            var totalHours = await _unitOfWork.employeeTrainingRepository
                .GetCompletedTrainingHoursByEmployeeAsync(employeeId);

            // Return in JSON format
            return Ok(new { totalHours });
        }


        // In your LearningUserController.cs
        [AllowAnonymous]
        [Route("LearningUser/DownloadCertificate")]
        public IActionResult DownloadCertificate(string employeeId, string courseId)
        {
            if (string.IsNullOrEmpty(employeeId))
            {
                employeeId = Request.Cookies["EmployeeId"]?.Trim();
            }
            if (string.IsNullOrEmpty(courseId) || string.IsNullOrEmpty(employeeId))
            {
                return NotFound("Course ID and Employee ID are required.");
            }

            string certificateFolderPath = Path.Combine(_webHostEnvironment.WebRootPath, "Media", "Certificate");
            string searchPattern = $"Certificate_{employeeId}_{courseId}.pdf";
            string[] matchingFiles = Directory.GetFiles(certificateFolderPath, searchPattern);

            if (matchingFiles.Length == 0)
            {
                return NotFound("Certificate not found.");
            }

            string certificateFilePath = matchingFiles[0];
            string fileName = Path.GetFileName(certificateFilePath);

            byte[] fileBytes = System.IO.File.ReadAllBytes(certificateFilePath);

            // Return the file as a byte array.
            return File(fileBytes, "application/pdf", fileName);
        }



        [HttpPost]
        public async Task<IActionResult> DeleteCourse(string employeeId, string courseId)
        {
            // Optionally, add validation or authorization using employeeId

            // Call the repository to mark the course as deleted
            await _unitOfWork.courseRepository.DeleteCourseAsync(courseId);

            // Return a success response
            return Ok(new { Message = "Course marked as deleted successfully." });
        }






        [HttpGet]
        [Route("LearningUser/ShowCertificate")]
        public async Task<IActionResult> ShowCertificate(
            string employeeId,
            string courseId,
            CancellationToken cancellationToken)
        {
            var employee = await _unitOfWork.employeeRepository.Query()
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .FirstOrDefaultAsync(e => e.Id == employeeId, cancellationToken);

            if (employee == null)
            {
                return NotFound("Employee not found.");
            }

            var course = await _unitOfWork.courseRepository
                .Query()
                .FirstOrDefaultAsync(c => c.Id == courseId, cancellationToken);


            if (course == null)
            {
                return NotFound("Course not found.");
            }
            string employeePhotoUrl;
            string physicalPhotoPath = !string.IsNullOrEmpty(employee.PhotoPath)
                ? Path.Combine(_webHostEnvironment.ContentRootPath, employee.PhotoPath)
                : string.Empty;

            if (!string.IsNullOrEmpty(physicalPhotoPath) && System.IO.File.Exists(physicalPhotoPath))
            {
                employeePhotoUrl = Url.Action(
                    "GetPhoto",
                    "Home",
                    new { photoPath = employee.PhotoPath },
                    protocol: Request.Scheme
                );
            }
            else
            {
                employeePhotoUrl = Url.Content("~/User/img/default-profile.jpg");
            }


            string certificateFileName = $"Certificate_{employeeId}_{courseId}.pdf";
            string certificateImageUrl = $"{Request.Scheme}://{Request.Host}/Media/Certificate/{certificateFileName}?v={DateTime.Now.Ticks}";

            //string pdfFullPath = Path.Combine(_webHostEnvironment.WebRootPath, "Media", "Certificate", $"Certificate_{employeeId}_{courseId}.pdf");
            //string jpegFullPath = Path.Combine(_webHostEnvironment.WebRootPath, "Media", "CertificateImage", $"Certificate_{employeeId}_{courseId}.jpg");


            //ConvertPdfToJpeg(pdfFullPath, jpegFullPath);

            var viewModel = new CertificateViewModel
            {
                EmployeeFullName = $"{employee.FirstName} {employee.LastName}",
                EmployeeCode = employee.EmployeeCode ?? string.Empty,
                EmployeeEmail = employee.PrimaryEmail ?? string.Empty,
                EmployeeDepartment = employee.Department?.DeptName ?? string.Empty,
                EmployeeDesignation = employee.Designation?.DesigName ?? string.Empty,
                EmployeePhotoUrl = employeePhotoUrl ?? string.Empty,

                CourseTitle = course.Title ?? string.Empty,
                CourseDuration = course.Duration,
                CompletionDateString = DateTime.Now.ToString("MMMM dd, yyyy"),
                CertificateImageUrl = certificateImageUrl
            };

            return View(viewModel);
        }


        //private void ConvertPdfToJpeg(string pdfFullPath, string outputJpegPath)
        //{
        //    if (!System.IO.File.Exists(pdfFullPath))
        //        throw new FileNotFoundException("PDF file not found.", pdfFullPath);

        //    if (System.IO.File.Exists(outputJpegPath))
        //    {
        //        System.IO.File.Delete(outputJpegPath); // Delete existing JPEG if it exists
        //    }

        //    using (var document = PdfiumViewer.PdfDocument.Load(pdfFullPath))
        //    {
        //        using (var image = document.Render(0, 300, 300, true))
        //        {
        //            image.Save(outputJpegPath, System.Drawing.Imaging.ImageFormat.Jpeg);
        //        }
        //    }
        //}

        public class NativeMethods
        {
            [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
            public static extern IntPtr LoadLibrary(string lpFileName);
        }

        private void ConvertPdfToJpeg(string pdfFullPath, string outputJpegPath)
        {
            // Updated path to match .csproj output
            string dllPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pdfium.dll");
            IntPtr dllHandle = NativeMethods.LoadLibrary(dllPath);
            if (dllHandle == IntPtr.Zero)
            {
                int errorCode = Marshal.GetLastWin32Error();
                throw new Exception($"Failed to load pdfium.dll. Error code: {errorCode}");
            }

            if (!System.IO.File.Exists(pdfFullPath))
                throw new FileNotFoundException("PDF file not found.", pdfFullPath);

            if (System.IO.File.Exists(outputJpegPath))
            {
                System.IO.File.Delete(outputJpegPath);
            }

            using (var document = PdfiumViewer.PdfDocument.Load(pdfFullPath))
            {
                using (var image = document.Render(0, 300, 300, true))
                {
                    image.Save(outputJpegPath, System.Drawing.Imaging.ImageFormat.Jpeg);
                }
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCurrencySymbol()
        {
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            var companyId = User.FindFirst("CompanyId")?.Value;

            if (string.IsNullOrEmpty(companyId))
                return BadRequest("Company ID not found");

            var company = await _unitOfWork.companyRepository.GetCompanyByIdAsync(companyId, CancellationToken.None);
            if (company == null)
                return NotFound("Company not found");

            if (string.IsNullOrEmpty(company.CountryId))
                return Json(new { currency = "Tk" });

            var country = await _unitOfWork.countryRepository.GetByIdAsync(company.CountryId, CancellationToken.None);

            return Json(new
            {
                currency = country?.CurrencyShortName ?? "USD"
            });
        }








        [HttpPost]
        public async Task<IActionResult> SaveEmployeeCourseRequest(string EmployeeCourseId, CancellationToken token)
        {

            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var userId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            //// BaseModel Properties
            //Id = Guid.NewGuid().ToString(),
            //CompanyId = companyId,
            ////Serial = 1001,
            //CreatedByUserId = userId,
            //UpdateByUserId = userId,
            //IsDelete = false,
            //DateAdded = DateTime.UtcNow,
            //DateUpdated = DateTime.UtcNow,

            if (EmployeeCourseId == null)
            {
                return BadRequest(new { error = true, message = "Invalid course data" });
            }



            // Fetch employee's relevant information
            var employee = await _unitOfWork.employeeRepository.SingleOrDefaultAsync(
                predicate: u => u.Id == employeeId && u.CompanyId == companyId,
                selector: u => new
                {
                    u.DepartmentId,
                    u.DesignationId,
                    u.SectionId,
                    u.LineId,
                    u.FloorId,
                    u.UnitId
                },
                token: token
            );


            if (employee == null)
            {
                return NotFound(new { error = true, message = $"Employee with ID {employeeId} not found." });
            }

            // Fetch approval levels for Leave Request
            var approvalLevels = await _unitOfWork.approvalLevelRepository
                .GetApprovalLevelsByTypeAndCompanyId("Employee Course", companyId, token);



            if (approvalLevels == null || !approvalLevels.Any())
            {
                //    // If no approval levels found, set the LeaveStatus to "Request"
                //    leaveDto.LeaveStatus = Core.Enums.Status.Request;
            }
            else
            {
                // Check if there are any matching approval levels
                var matchingApprovalLevel = approvalLevels.Any(level =>
                {
                    var associatedType = level.AssociatedType ?? string.Empty;
                    bool isMatching = false;

                    switch (associatedType)
                    {
                        case "All":
                            isMatching = true;  // Applies to all employees
                            break;

                        case "Department":
                            isMatching = level.AssociatedId == employee.DepartmentId;
                            break;

                        case "Designation":
                            isMatching = level.AssociatedId == employee.DesignationId;
                            break;

                        case "Section":
                            isMatching = level.AssociatedId == employee.SectionId;
                            break;

                        case "Line":
                            isMatching = level.AssociatedId == employee.LineId;
                            break;

                        case "Unit":
                            isMatching = level.AssociatedId == employee.UnitId;
                            break;

                        case "Floor":
                            isMatching = level.AssociatedId == employee.FloorId;
                            break;

                        default:
                            isMatching = false;
                            break;
                    }

                    return isMatching;
                });
            }



            // Process Approval Levels
            List<ApprovalData> approvalDataList = new();

            foreach (var level in approvalLevels.Where(l => l.ApprovalType == "Employee Course"))
            {
                var associatedType = level.AssociatedType ?? string.Empty;
                bool isMatching = false;

                switch (associatedType)
                {
                    case "All":
                        isMatching = true;  // Applies to all employees
                        break;

                    case "Department":
                        isMatching = level.AssociatedId == employee.DepartmentId;
                        break;

                    case "Designation":
                        isMatching = level.AssociatedId == employee.DesignationId;
                        break;

                    case "Section":
                        isMatching = level.AssociatedId == employee.SectionId;
                        break;

                    case "Line":
                        isMatching = level.AssociatedId == employee.LineId;
                        break;

                    case "Unit":
                        isMatching = level.AssociatedId == employee.UnitId;
                        break;

                    case "Floor":
                        isMatching = level.AssociatedId == employee.FloorId;
                        break;

                    default:
                        isMatching = false;
                        break;
                }

                if (isMatching)
                {
                    approvalDataList.Add(new ApprovalData
                    {
                        UpdateByUserId = userId,
                        IsDelete = false,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        Id = Guid.NewGuid().ToString(),
                        ApprovalType = level.ApprovalType,
                        ApprovaerID = level.ApproverId,
                        Status = Status.Pending,
                        tblvalueid = EmployeeCourseId,
                        CompanyId = companyId,
                        CreatedByUserId = userId
                    });
                }
            }

            // Save Approval Data if available
            if (approvalDataList.Any())
            {
                await _unitOfWork.approvalDataReposiotry.AddRangeAsync(approvalDataList);
                await _unitOfWork.employeeCourseRepository.UpdatesentRequest(EmployeeCourseId, "Pending for Approval");
            }

            await _unitOfWork.SaveAsync(token);



            return Ok(new
            {
                error = false,

                message = "Course records processed successfully."
            });
        }




        [HttpPost]
        public async Task<IActionResult> SaveEmployeeTaskRequest(string EmployeeCareerPathId, CancellationToken token)
        {

            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var userId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();


            if (EmployeeCareerPathId == null)
            {
                return BadRequest(new { error = true, message = "Invalid Path data" });
            }



            // Fetch employee's relevant information
            var employee = await _unitOfWork.employeeRepository.SingleOrDefaultAsync(
                predicate: u => u.Id == employeeId && u.CompanyId == companyId,
                selector: u => new
                {
                    u.DepartmentId,
                    u.DesignationId,
                    u.SectionId,
                    u.LineId,
                    u.FloorId,
                    u.UnitId
                },
                token: token
            );


            if (employee == null)
            {
                return NotFound(new { error = true, message = $"Employee with ID {employeeId} not found." });
            }

            // Fetch approval levels for Leave Request
            var approvalLevels = await _unitOfWork.approvalLevelRepository
                .GetApprovalLevelsByTypeAndCompanyId("CareerPath Task Request", companyId, token);

            if (approvalLevels == null || !approvalLevels.Any())
            {
                //    // If no approval levels found, set the LeaveStatus to "Request"
                //    leaveDto.LeaveStatus = Core.Enums.Status.Request;
            }
            else
            {
                // Check if there are any matching approval levels
                var matchingApprovalLevel = approvalLevels.Any(level =>
                {
                    var associatedType = level.AssociatedType ?? string.Empty;
                    bool isMatching = false;

                    switch (associatedType)
                    {
                        case "All":
                            isMatching = true;  // Applies to all employees
                            break;

                        case "Department":
                            isMatching = level.AssociatedId == employee.DepartmentId;
                            break;

                        case "Designation":
                            isMatching = level.AssociatedId == employee.DesignationId;
                            break;

                        case "Section":
                            isMatching = level.AssociatedId == employee.SectionId;
                            break;

                        case "Line":
                            isMatching = level.AssociatedId == employee.LineId;
                            break;

                        case "Unit":
                            isMatching = level.AssociatedId == employee.UnitId;
                            break;

                        case "Floor":
                            isMatching = level.AssociatedId == employee.FloorId;
                            break;

                        default:
                            isMatching = false;
                            break;
                    }

                    return isMatching;
                });


            }


            // Process Approval Levels
            List<ApprovalData> approvalDataList = new();

            foreach (var level in approvalLevels.Where(l => l.ApprovalType == "CareerPath Task Request"))
            {
                var associatedType = level.AssociatedType ?? string.Empty;
                bool isMatching = false;

                switch (associatedType)
                {
                    case "All":
                        isMatching = true;  // Applies to all employees
                        break;

                    case "Department":
                        isMatching = level.AssociatedId == employee.DepartmentId;
                        break;

                    case "Designation":
                        isMatching = level.AssociatedId == employee.DesignationId;
                        break;

                    case "Section":
                        isMatching = level.AssociatedId == employee.SectionId;
                        break;

                    case "Line":
                        isMatching = level.AssociatedId == employee.LineId;
                        break;

                    case "Unit":
                        isMatching = level.AssociatedId == employee.UnitId;
                        break;

                    case "Floor":
                        isMatching = level.AssociatedId == employee.FloorId;
                        break;

                    default:
                        isMatching = false;
                        break;
                }

                if (isMatching)
                {
                    approvalDataList.Add(new ApprovalData
                    {


                        UpdateByUserId = userId,
                        IsDelete = false,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        Id = Guid.NewGuid().ToString(),
                        ApprovalType = level.ApprovalType,
                        ApprovaerID = level.ApproverId,
                        Status = Status.Pending,
                        tblvalueid = EmployeeCareerPathId,
                        CompanyId = companyId,
                        CreatedByUserId = userId
                    });
                }
            }

            // Save Approval Data if available
            if (approvalDataList.Any())
            {
                await _unitOfWork.approvalDataReposiotry.AddRangeAsync(approvalDataList);
            }

            await _unitOfWork.SaveAsync(token);


            return Ok(new
            {
                error = false,
                message = "Course records processed successfully."
            });
        }





        [HttpGet]
        public async Task<IActionResult> CareerPathProcessApproval(string desigId)
        {
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            var careerPathId = await _unitOfWork.careerPathRepository.GetCareerPathIdByDesignationIdAsync(desigId);
            bool result = await _unitOfWork.careerProgressRepository.CareerpathProcessApprovalDataAsync(employeeId, careerPathId);

            return Ok(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> EmployeeCourseProcessApprovalData()

        {
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            if (string.IsNullOrEmpty(employeeId))
            {
                return BadRequest("Employee ID cannot be null or empty.");
            }

            var success = await _unitOfWork.employeeCourseRepository.EmployeeCourseProcessApprovalDataAsync(employeeId);

            if (success)
            {
                return Ok("Approval data processed successfully.");
            }
            else
            {
                return BadRequest("No employee courses found or processing failed.");
            }
        }



        [HttpPost]
        public async Task<IActionResult> ProcessEmployeeCourseRequest(string courseId, CancellationToken cancellationToken)
        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            var employeecourse = await _unitOfWork.employeeCourseRepository.GetEmployeeCourseAsync(courseId, employeeId);
            if (employeecourse.Request_status != "Pending for Approval" && employeecourse.Request_status != "Not Approved" && employeecourse.Request_status != "Course Approved")
            {
                if (employeecourse == null)
                {
                    return BadRequest("Employee course not found.");
                }

                var result = await SaveEmployeeCourseRequest(employeecourse.Id, cancellationToken);
                if (result is OkObjectResult)
                {

                    var employeeDetails = _unitOfWork.employeeRepository.GetById(employeecourse.Employee_id);
                    var courseDetails = _unitOfWork.courseRepository.GetById(employeecourse.Course_id);
                    var employeedept = _unitOfWork.departmentRepository.GetById(employeeDetails.DepartmentId);
                    var employeedeig = _unitOfWork.designationRepository.GetById(employeeDetails.DesignationId);
                    var firstapproverid = await _unitOfWork.approvalLevelRepository.GetFirstApproverDataAsync("Employee Course", companyId, employeeDetails.Id);
                    var approvaldetails = _unitOfWork.employeeRepository.GetById(firstapproverid.ApproverId);
                    string subject = "Course Approval Request";
                    //string link = Url.Action("ApprovingList", "Administration", null, Request.Scheme);
                    string link = Url.Action("ApprovingList", "Administration", new
                    {
                        type = firstapproverid.ApprovalType,
                        associateType = firstapproverid.AssociatedType,
                        associateId = firstapproverid.AssociatedId,
                        associateName = firstapproverid.AssociatedName,
                    }, Request.Scheme);

                    string htmlMessage = $@"
                    <p>Hello,</p>
                    <p>A new course requires your approval.</p>
                    <p><strong>Course Name:</strong> {courseDetails?.Title}</p>
                    <p><strong>Student Name:</strong> {employeeDetails?.FirstName} {employeeDetails?.LastName}</p>
                     <p><strong>Dept.:</strong> {employeedept?.DeptName}</p>
                     <p><strong>Designation:</strong> {employeedeig?.DesigName}</p>
                    <p><strong>ID:</strong> {employeeDetails?.EmployeeCode}</p>

                    <p>Please choose one of the options for Approve or Reject.</p>
                  
                    <p>You can view the request form <a href='{link}'>Approve or Reject</a>.</p>

                    <p>Thank you,<br/>Halda Team</p>";


                    try
                    {
                        await _emailService.SendEmailAsync(approvaldetails.PrimaryEmail, subject, htmlMessage);
                        Console.WriteLine("✅ Email sent successfully.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Failed to send email: {ex.Message}");
                    }
                    return Ok("Employee course processed successfully.");
                }
                else
                {
                    return BadRequest("Failed to save employee course request.");
                }
            }
            else
            {
                return Ok("Already Requested.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateRequest(string id, string status)
        {
            bool result = await _unitOfWork.employeeCourseRepository.UpdatesentRequest(id, status);

            if (result)
            {
                return Json(new { success = true, message = "Request status updated successfully." });
            }
            else
            {
                return Json(new { success = false, message = "Course not found or already deleted." });
            }
        }

        [HttpGet("material-status/{moduleId}")]
        public async Task<IActionResult> GetMaterialStatus(string moduleId)
        {
            if (string.IsNullOrEmpty(moduleId))
                return BadRequest("Module ID is required.");

            var materialStatuses = await _unitOfWork.employee_Course_MaterialRepository.GetCourseMaterialsStatusAsync(moduleId);

            if (materialStatuses == null || !materialStatuses.Any())
                return NotFound("No materials found for the given module.");

            return Ok(materialStatuses.Select(ms => new
            {
                MaterialId = ms.MaterialId,
                Status = ms.Status
            }));
        }

    }
}