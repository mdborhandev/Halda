//using Halda.Application.Handler;
//using Halda.Core.Const;
//using Halda.Core.DTO.Learning;
//using Halda.Core.Models.Learning;
//using Halda.DataAccess.Repositories;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using System.Security.Claims;

//namespace Halda.Application.Controllers
//{
//    public class LearningUserController : BaseController
//    {

//        private readonly IUnitOfWork _unitOfWork;

//        public LearningUserController(IUnitOfWork unitOfWork)
//        {
//            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
//        }

//        public IActionResult Index()
//        {
//            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
//            return View();

//        }



//        //khaled
//        [HttpGet("/images/{filename}")]
//        public IActionResult GetImage(string filename)
//        {
//            var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "Media", "Photos", filename);

//            if (!System.IO.File.Exists(imagePath))
//            {
//                return NotFound();
//            }

//            var imageBytes = System.IO.File.ReadAllBytes(imagePath);
//            var contentType = "image/jpeg";
//            return File(imageBytes, contentType);
//        }



//        //Update course status
//        //var userid ="6e8364b9-b279-4ed3-adc0-2ebd3b47fb1a"
//        //var courseid = "66d972c9-05c2-45d3-8eec-f1bff583946c"

//        [HttpGet]
//        [Route("LearningUser/GetTrainingDetails")]
//        public async Task<IActionResult> GetTrainingDetails()
//        {
//            try
//            {
//                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
//                var employeeId = Request.Cookies["EmployeeId"]?.Trim();
//                var userId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
//                //userId = "fb1d511a-29cd-4b0d-8eb4-b30c94e24c69";

//                if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(companyId))
//                {
//                    return BadRequest("User session is invalid.");
//                }

//                var trainingAssignments = await _unitOfWork.employeeTrainingRepository.Query()
//                    .Where(et => et.EmployeeId == employeeId && et.CompanyId == companyId)
//                    .Select(et => new
//                    {
//                        et.TrainingId,
//                        et.Status,
//                        et.Progress
//                    })
//                    .ToListAsync();

//                if (!trainingAssignments.Any())
//                {
//                    return Ok(new { OngoingTrainings = new List<object>(), CompletedTrainings = new List<object>() });
//                }

//                var trainingIds = trainingAssignments.Select(ta => ta.TrainingId).ToList();
//                var trainings = await _unitOfWork.trainingRepository.Query()
//                    .Where(t => trainingIds.Contains(t.Id) && t.CompanyId == companyId)
//                    .ToListAsync();

//                var instructorIds = trainings.Select(t => t.Instructor).Distinct().ToList();
//                var employees = await _unitOfWork.employeeRepository.Query()
//                    .Where(emp => instructorIds.Contains(emp.Id) && emp.CompanyId == companyId)
//                    .Select(emp => new
//                    {
//                        emp.Id,
//                        emp.FirstName,
//                        emp.LastName,
//                        emp.PhotoPath,
//                        emp.DesignationId
//                    })
//                    .ToListAsync();

//                var designations = await _unitOfWork.designationRepository.Query()
//                    .ToDictionaryAsync(d => d.Id, d => d.DesigName);

//                var employeesWithDesignations = employees.Select(emp => new
//                {
//                    emp.Id,
//                    emp.FirstName,
//                    emp.LastName,
//                    emp.PhotoPath,
//                    DesignationName = emp.DesignationId != null && designations.ContainsKey(emp.DesignationId)
//                        ? designations[emp.DesignationId]
//                        : "N/A"
//                }).ToList();

//                var result = trainingAssignments.Join(trainings,
//                    et => et.TrainingId,
//                    t => t.Id,
//                    (et, t) => new
//                    {
//                        t.Id,
//                        t.TrainingTitle,
//                        t.Purpose,
//                        t.Duration,
//                        t.Date,
//                        t.Type,
//                        t.Message,
//                        t.ImgPath,
//                        Status = et.Status,
//                        Progress = et.Progress,
//                        Instructor = employeesWithDesignations.FirstOrDefault(emp => emp.Id == t.Instructor)
//                    });

//                return Ok(new
//                {
//                    OngoingTrainings = result.Where(r => r.Status == "Ongoing").ToList(),
//                    CompletedTrainings = result.Where(r => r.Status == "Completed").ToList()
//                });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, "An error occurred while fetching training details.");
//            }
//        }








//        [HttpGet]
//        [Route("LearningUser/GetTrainingDetailsById")]
//        public async Task<IActionResult> GetTrainingDetailsById([FromQuery] string id)
//        {
//            try
//            {
//                if (string.IsNullOrEmpty(id))
//                {
//                    return BadRequest("Training ID is required.");
//                }

//                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;

//                // Fetch the training details for the specified ID
//                var training = await _unitOfWork.trainingRepository.Query()
//                    .Where(t => t.Id == id && t.CompanyId == companyId)
//                    .Select(t => new
//                    {
//                        t.ImgPath, // Training Image
//                        t.TrainingTitle, // Title
//                        t.Purpose,
//                        t.Duration, // Duration
//                        t.Date, // Training Date/Time
//                        Instructor = _unitOfWork.employeeRepository.Query()
//                            .Where(emp => emp.Id == t.Instructor && emp.CompanyId == companyId)
//                            .Select(emp => new
//                            {
//                                emp.PhotoPath, // Instructor Image
//                                Name = emp.FirstName + " " + emp.LastName, // Instructor Name
//                                Designation = _unitOfWork.designationRepository.Query()
//                                    .Where(desig => desig.Id == emp.DesignationId)
//                                    .Select(desig => desig.DesigName)
//                                    .FirstOrDefault() // Instructor Designation
//                            })
//                            .FirstOrDefault()
//                    })
//                    .FirstOrDefaultAsync();

//                if (training == null)
//                {
//                    return NotFound();
//                }

//                return Ok(training);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, "An error occurred while fetching training details.");
//            }
//        }



//        [HttpGet]
//        public async Task<IActionResult> GetDesignationByUserId(CancellationToken cancellationToken)
//        {
//            // Retrieve the User ID from claims
//            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
//            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
//            var userId = User.GetUserId();

//            if (string.IsNullOrEmpty(employeeId))
//            {
//                return BadRequest(new { message = "User ID is missing or invalid." });
//            }

//            // Fetch the employee data using the repository
//            var employee = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(employeeId, cancellationToken);

//            if (employee == null || string.IsNullOrEmpty(employee.DesignationId))
//            {
//                return NotFound(new { message = "Designation not found for the given user." });
//            }

//            // Return both userId and designationId
//            return Ok(new
//            {
//                userId = employeeId, // Ensure this matches frontend usage
//                designationId = employee.DesignationId // Use a clear name for designation ID
//            });
//        }









//        [HttpGet]
//        public async Task<IActionResult> GetDesigNameById(string did, CancellationToken cancellationToken)
//        {
//            // Call the repository method to get the Designation Name
//            var desigName = await _unitOfWork.designationRepository.GetDesigNameByIdAsync(did, cancellationToken);

//            if (string.IsNullOrEmpty(desigName))
//            {
//                return NotFound(); // Return 404 if designation not found
//            }

//            // Return the designation name as JSON
//            return Json(new { DesigName = desigName });
//        }






//        //rakib
//        [HttpGet]
//        public async Task<IActionResult> GetTrainingStatusCounts(string employeeId)
//        {
//            //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
//            employeeId = Request.Cookies["EmployeeId"]?.Trim();

//            if (string.IsNullOrEmpty(employeeId))
//            {
//                return BadRequest("Employee ID cannot be null or empty.");
//            }

//            var counts = await _unitOfWork.employeeTrainingRepository.GetTrainingStatusCountsAsync(employeeId);

//            // Return counts for each status
//            return Ok(new
//            {
//                EnrolledCount = counts.EnrolledCount,
//                OngoingCount = counts.OngoingCount,
//                CompletedCount = counts.CompletedCount
//            });
//        }

//        [HttpGet]
//        public async Task<IActionResult> GetCourseStatusCounts(string employeeId)
//        {
//            //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
//            employeeId = Request.Cookies["EmployeeId"]?.Trim();

//            if (string.IsNullOrEmpty(employeeId))
//            {
//                return BadRequest("Employee ID cannot be null or empty.");
//            }

//            var counts = await _unitOfWork.employeeCourseRepository.GetCourseStatusCountsAsync(employeeId);

//            // Return counts for each status
//            return Ok(new
//            {
//                EnrolledCount = counts.EnrolledCount,
//                OngoingCount = counts.OngoingCount,
//                CompletedCount = counts.CompletedCount
//            });
//        }

//        [HttpGet]
//        public async Task<IActionResult> GetTotalStatusCounts(string employeeId)
//        {
//            // Check if the employee ID is provided
//            //employeeId = "a605e7ca-e449-440f-816a-6016b9d52322";
//            //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
//            employeeId = Request.Cookies["EmployeeId"]?.Trim();

//            if (string.IsNullOrEmpty(employeeId))
//            {
//                return BadRequest("Employee ID cannot be null or empty.");
//            }

//            // Call the existing methods to get counts for training and course statuses
//            var trainingCounts = await _unitOfWork.employeeTrainingRepository.GetTrainingStatusCountsAsync(employeeId);
//            var courseCounts = await _unitOfWork.employeeCourseRepository.GetCourseStatusCountsAsync(employeeId);

//            // Combine the counts (sum the counts of Enrolled, Ongoing, and Completed)
//            var totalCounts = new
//            {
//                EnrolledCount = trainingCounts.EnrolledCount + courseCounts.EnrolledCount,
//                OngoingCount = trainingCounts.OngoingCount + courseCounts.OngoingCount,
//                CompletedCount = trainingCounts.CompletedCount + courseCounts.CompletedCount
//            };

//            // Return the combined counts as a JSON response
//            return Ok(totalCounts);
//        }



//        //Onging and Completed Courses
//        [HttpGet]
//        public async Task<IActionResult> GetEmployeeCoursesByStatus(string employeeId, string status)
//        {
//            //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
//            employeeId = Request.Cookies["EmployeeId"]?.Trim();

//            Console.WriteLine(employeeId);
//            if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(status))
//            {
//                return BadRequest("Employee ID and Status cannot be null or empty.");
//            }

//            var courses = await _unitOfWork.employeeCourseRepository.GetEmployeeCoursesByStatusAsync(employeeId, status);
//            Console.WriteLine(courses);

//            //if (courses == null || !courses.Any())
//            //{
//            //    return NotFound("No courses found for the given employee ID and status.");
//            //}


//            return Ok(courses);
//        }


//        //ALL Available Course
//        [HttpGet]
//        public async Task<IActionResult> GetAvailableCourses(string employeeId, CancellationToken cancellationToken)
//        {
//            //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
//            employeeId = Request.Cookies["EmployeeId"]?.Trim();

//            if (string.IsNullOrEmpty(employeeId))
//            {
//                return BadRequest("Employee ID cannot be null or empty.");
//            }

//            // Fetch all available courses with the cancellation token
//            var availableCourses = await _unitOfWork.courseRepository.GetAllAsync(cancellationToken);

//            if (availableCourses == null || !availableCourses.Any())
//            {
//                return NotFound("No available courses found.");
//            }

//            return Ok(availableCourses);
//        }




//        [HttpGet]
//        public async Task<IActionResult> GetCoursesUpdatedByAdmin(CancellationToken cancellationToken)
//        {
//            try
//            {
//                var comid =  User.GetCompanyId();;
//                var courses = await _unitOfWork.courseRepository.GetCoursesUpdatedByAdminAsync(comid, cancellationToken);

//                if (courses == null || !courses.Any())
//                {
//                    return NotFound("No courses updated by admin were found.");
//                }

//                return Ok(courses);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
//            }
//        }

//        [HttpGet]
//        public async Task<IActionResult> GetAllCourses(string employeeId)
//        {
//            //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
//            employeeId = Request.Cookies["EmployeeId"]?.Trim();

//            if (string.IsNullOrEmpty(employeeId))
//            {
//                return BadRequest("Employee ID cannot be null or empty.");
//            }

//            var courses = await _unitOfWork.employeeCourseRepository.GetAllEmployeeCoursesAsync(employeeId);

//            if (courses == null || !courses.Any())
//            {
//                return NotFound("No courses found for the given employee ID.");
//            }

//            return Ok(courses);
//        }



//        //Update course status
//        //var userid ="6e8364b9-b279-4ed3-adc0-2ebd3b47fb1a"
//        //var courseid = "66d972c9-05c2-45d3-8eec-f1bff583946c"

//        [HttpGet]
//        public async Task<IActionResult> GetCourseByCourseId(string cid, CancellationToken cancellationToken)
//        {


//            if (string.IsNullOrEmpty(cid))
//            {
//                return BadRequest(new { message = "Course ID cannot be null or empty." });
//            }

//            var courseDto = await _unitOfWork.courseRepository.GetCourseByIdAsync(cid, cancellationToken);

//            if (courseDto == null)
//            {
//                return NotFound(new { message = "Course not found." });
//            }

//            return Ok(courseDto);

//        }

//        [HttpGet]
//        public async Task<IActionResult> GetCourseModuleStatuses(string employeeId, string moduleIds)
//        {
//            //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
//            employeeId = Request.Cookies["EmployeeId"]?.Trim();

//            var moduleIdsList = moduleIds.Split(',').ToList(); ;

//            // Call the repository method to fetch the data
//            //var courseModuleStatuses = await _unitOfWork.courseModuleStatusRepository.GetCourseModuleStatusesAsync(moduleIdsList, employeeId);

//            //// If no data found, return 404 Not Found
//            //if (courseModuleStatuses == null || courseModuleStatuses.Count == 0)
//            //{
//            //    return NotFound("No course module statuses found.");
//            //}

//            // Return 200 OK with the list of course module statuses
//            //return Ok(courseModuleStatuses);
//        }


//        [HttpPost]
//        public async Task<IActionResult> UpdateStatus(string ModuleId, string CourseId, string employeeId, double Progress, string Status)
//        {
//            //EmployeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
//            employeeId = Request.Cookies["EmployeeId"]?.Trim();

//            //var result = await _unitOfWork.courseModuleStatusRepository.UpdateStatusAsync(CourseId, ModuleId, employeeId, Progress, Status);

//            if (!result)
//            {
//                return NotFound(new { message = "Course module status not found." });
//            }

//            return Ok(new { message = "Status updated successfully." });
//        }

//        [HttpPost]
//        public async Task<IActionResult> UpdateCourseDetails(string courseId, string employeeId, string summary, int rating, string profileLink, IFormFile certificateFile)
//        {
//            //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
//            employeeId = Request.Cookies["EmployeeId"]?.Trim();

//            // Save the certificate using SaveDocumentAsync
//            string certificateUrl = string.Empty;
//            if (certificateFile != null)
//            {
//                try
//                {
//                    certificateUrl = await SaveDocumentAsync(certificateFile);
//                }
//                catch (Exception ex)
//                {
//                    return BadRequest(new { message = "Error saving certificate: " + ex.Message });
//                }
//            }

//            var result = await _unitOfWork.employeeCourseRepository.UpdateCourseDetailsAsync(
//            courseId,
//            employeeId,
//            summary ?? string.Empty,
//            rating,
//            profileLink ?? string.Empty,
//            certificateUrl);

//            if (!result)
//            {
//                return NotFound(new { message = "Employee course record not found." });
//            }

//            return Ok(result);
//        }


//        [HttpGet]
//        public async Task<IActionResult> GetCourseCompletionDetails(string courseId, string employeeId)
//        {
//            //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
//            employeeId = Request.Cookies["EmployeeId"]?.Trim();

//            var courseDetails = await _unitOfWork.employeeCourseRepository.GetCourseCompletionDetailsAsync(courseId, employeeId);

//            if (courseDetails == null)
//            {
//                return NotFound("Course not found for this employee.");
//            }

//            return Ok(courseDetails);
//        }


//        private async Task<string> SaveDocumentAsync(IFormFile document)
//        {
//            try
//            {
//                if (document == null || document.Length == 0)
//                    return string.Empty;
//                if (document.Length > 5 * 1024 * 1024)
//                {
//                    throw new InvalidOperationException("File size exceeds the limit of 5 MB.");
//                }

//                var allowedExtensions = new[] { ".jpg", ".png", ".pdf", ".jpeg", ".docx" };
//                var extension = Path.GetExtension(document.FileName).ToLower();
//                if (!allowedExtensions.Contains(extension))
//                {
//                    throw new InvalidOperationException("Invalid file type. Only .jpg, .png, .pdf, and .docx are allowed.");
//                }

//                var uploadsFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "Media/CourseCertificates");
//                if (!Directory.Exists(uploadsFolderPath))
//                {
//                    Directory.CreateDirectory(uploadsFolderPath);
//                    Console.WriteLine("Created uploads directory at " + uploadsFolderPath);
//                }

//                var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(document.FileName)}";
//                var filePath = Path.Combine(uploadsFolderPath, uniqueFileName);

//                Console.WriteLine($"Attempting to save file to path: {filePath}");

//                using (var stream = new FileStream(filePath, FileMode.Create))
//                {
//                    await document.CopyToAsync(stream);
//                }

//                Console.WriteLine("File saved successfully at " + filePath);
//                return $"/uploads/{uniqueFileName}";
//            }
//            catch (UnauthorizedAccessException uaEx)
//            {
//                Console.WriteLine($"Unauthorized access error while saving document: {uaEx.Message}");
//                throw;
//            }
//            catch (PathTooLongException ptEx)
//            {
//                Console.WriteLine($"File path too long error: {ptEx.Message}");
//                throw;
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"General error saving document: {ex.Message}");
//                throw;
//            }
//        }


//        [HttpPost]
//        [Route("LearningUser/AddCourse")]
//        public async Task<IActionResult> AddCourse([FromBody] CourseRequestDto courseRequestDto, CancellationToken cancellationToken)
//        {
//            if (!ModelState.IsValid)
//                return BadRequest(ModelState);

//            var comid =  User.GetCompanyId();;
//            var userid = User.GetUserId();
//            //var employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
//            var employeeId = Request.Cookies["EmployeeId"]?.Trim();


//            if (string.IsNullOrEmpty(comid) || string.IsNullOrEmpty(employeeId))
//                return BadRequest(new { message = "User authentication information is missing." });

//            // Save image and get path
//            var imagePath = "No Image";


//            // Create Course object from DTO data
//            var course = new Course
//            {
//                Id = Guid.NewGuid().ToString(),
//                Title = courseRequestDto.Title,
//                Purpose = courseRequestDto.Purpose,
//                Duration = courseRequestDto.Duration.ToString(),
//                Resource = courseRequestDto.OrgName,
//                OrgName = courseRequestDto.Resource,
//                Fee = courseRequestDto.Fee,
//                Type = courseRequestDto.Type,
//                ImgPath = imagePath,
//                CompanyId = comid,
//                CreatedByUserId = employeeId,
//                UpdateByUserId = "user"
//            };

//            // Add course to the repository
//            await _unitOfWork.courseRepository.AddAsync(course);

//            var employeecourse = new EmployeeCourse
//            {
//                Id = Guid.NewGuid().ToString(),
//                CourseId = course.Id,
//                EmployeeId = employeeId,
//                RequestStatus = "Request",
//                Progress = 0,
//                Status = "None",
//                CompanyId = comid,
//                CreatedByUserId = userid,
//                UpdateByUserId = "user"
//            };

//            // Add Employeecourse to the repository
//            await _unitOfWork.employeeCourseRepository.AddAsync(employeecourse);

//            // Save changes to the database
//            await _unitOfWork.Save(cancellationToken);

//            // Return success response
//            return Ok(employeecourse);
//        }



//        [HttpGet]
//        [Route("LearningUser/GetCoursesByRequestStatus")]
//        public async Task<IActionResult> GetCoursesByRequestStatus()
//        {
//            try
//            {
//                // Get CompanyId from User Claims
//                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;

//                if (string.IsNullOrEmpty(companyId))
//                {
//                    return BadRequest(new { message = "Company ID is missing from user claims." });
//                }

//                // Define the statuses to filter
//                string[] statuses = { "Request", "Approve", "Reject" };

//                // Use Unit of Work to fetch courses by request status
//                var courses = await _unitOfWork.employeeCourseRepository.GetEmployeeCoursesByRequestStatusAsync(statuses, companyId);

//                // Check if any courses were retrieved
//                if (courses == null || !courses.Any())
//                {
//                    return NoContent(); // Return 204 No Content if no courses found
//                }

//                // Return courses as JSON
//                return Ok(courses);
//            }
//            catch (Exception ex)
//            {
//                // Log exception and return a 500 status
//                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
//            }
//        }

//        [HttpGet]
//        [Route("GetCareerPathsbyDesignation")]
//        public async Task<IActionResult> GetCareerPathsbyDesignation(string designationId)
//        {
//            var companyId =  User.GetCompanyId();;

//            if (string.IsNullOrEmpty(companyId))
//                return BadRequest(new { message = "CompanyId is required." });

//            try
//            {
//                var careerPaths = await _unitOfWork.careerPathRepository.GetCareerPathsByCompanyIdAndDesignationIdAsync(companyId, designationId);
//                Console.WriteLine(careerPaths);
//                if (careerPaths == null || !careerPaths.Any())
//                    return NotFound(new { message = "No CareerPaths found for the provided CompanyId and DesignationId." });

//                return Ok(careerPaths);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }










//        [HttpGet]
//        public async Task<IActionResult> GetEmployeeDetails(string id)
//        {
//            //id = "fb1d511a-29cd-4b0d-8eb4-b30c94e24c69";
//            //id = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
//            id = Request.Cookies["EmployeeId"]?.Trim();

//            if (string.IsNullOrEmpty(id))
//            {
//                return BadRequest("Employee ID is required.");
//            }

//            var employeeData = await _unitOfWork.employeeRepository.GetEmployeeByIdAsync(id, CancellationToken.None);
//            if (employeeData == null)
//            {
//                return NotFound("Employee not found.");
//            }

//            Console.WriteLine($"PhotoPath: {employeeData.PhotoPath}"); // Debug log

//            var response = new
//            {
//                FirstName = employeeData.FirstName,
//                LastName = employeeData.LastName,
//                PrimaryMNo = employeeData.PrimaryMNo,
//                PrimaryEmail = employeeData.PrimaryEmail,
//                IsActive = employeeData.IsActive,
//                PhotoPath = employeeData.PhotoPath // Ensure this is included

//            };

//            return Ok(response);
//        }

//        public IActionResult GetImagproduct(string fileName)
//        {
//            // Remove "Media/Photos/" prefix if present
//            const string prefix = "Media/Photos/";
//            if (fileName == null)
//            {
//                return NotFound("File not found");
//            }
//            if (fileName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
//            {
//                fileName = fileName.Substring(prefix.Length);
//            }

//            // Construct the file path
//            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Media", "Photos", fileName);

//            // Check if the file exists
//            if (!System.IO.File.Exists(filePath))
//            {
//                return NotFound(); // Return 404 if the file does not exist
//            }

//            // Serve the file
//            var contentType = "image/jpeg"; // Adjust as necessary
//            var fileBytes = System.IO.File.ReadAllBytes(filePath);
//            return File(fileBytes, contentType);
//        }

//        public IActionResult GetImagproductTraining(string fileName)
//        {
//            // Remove "Media/Photos/" prefix if present
//            const string prefix = "Media/Training/";
//            if (fileName == null)
//            {
//                return NotFound("File not found");
//            }
//            if (fileName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
//            {
//                fileName = fileName.Substring(prefix.Length);
//            }
//            else
//            {
//                return NotFound("No Image.");
//            }

//            // Construct the file path
//            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Media", "Training", fileName);

//            // Check if the file exists
//            if (!System.IO.File.Exists(filePath))
//            {
//                return NotFound(); // Return 404 if the file does not exist
//            }

//            // Serve the file
//            var contentType = "image/jpeg"; // Adjust as necessary
//            var fileBytes = System.IO.File.ReadAllBytes(filePath);
//            return File(fileBytes, contentType);
//        }
//        public IActionResult GetImagproductCourse(string fileName)
//        {
//            // Remove "Media/Photos/" prefix if present
//            const string prefix = "Media/Course/";
//            if (fileName == null)
//            {
//                return NotFound("File not found");
//            }
//            if (fileName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
//            {
//                fileName = fileName.Substring(prefix.Length);
//            }

//            // Construct the file path
//            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Media", "Course", fileName);

//            // Check if the file exists
//            if (!System.IO.File.Exists(filePath))
//            {
//                return NotFound(); // Return 404 if the file does not exist
//            }

//            // Serve the file
//            var contentType = "image/jpeg"; // Adjust as necessary
//            var fileBytes = System.IO.File.ReadAllBytes(filePath);
//            return File(fileBytes, contentType);
//        }




//        [HttpGet]
//        public async Task<IActionResult> GetCareerProgressStatus(string employeeId, string careerPathId)
//        {
//            //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
//            employeeId = Request.Cookies["EmployeeId"]?.Trim();

//            if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(careerPathId))
//            {
//                return BadRequest("EmployeeId or CareerPathId is missing.");
//            }

//            var careerProgress = await _unitOfWork.careerProgressRepository.GetCareerProgressAsync(employeeId, careerPathId);
//            if (careerProgress == null)
//            {
//                return NotFound("Career progress not found.");
//            }

//            if (careerProgress.Status == "Assigned")
//            {
//                var assignedStatus = new EmployeeCareerPathStatus
//                {
//                    Modules = new List<ModuleStatus>(),
//                    TotalEstimatedTime = 0
//                };

//                return Ok(assignedStatus);
//            }

//            var status = CareerPathStatusHelper.ExtractStatusFromString(careerProgress.Status);
//            return Ok(status);
//        }



//        // POST: Update the CareerProgress Status
//        //[HttpPost]
//        //public async Task<IActionResult> UpdateCareerProgressStatus(string employeeId, string careerPathId, [FromBody] EmployeeCareerPathStatus status,CancellationToken token)
//        //{
//        //    //employeeId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
//        //    employeeId = Request.Cookies["EmployeeId"]?.Trim();

//        //    if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(careerPathId) || status == null)
//        //    {
//        //        return BadRequest("Invalid data.");
//        //    }

//        //    // Format the EmployeeCareerPathStatus to a string
//        //    string statusString = CareerPathStatusHelper.FormatStatusString(status);

//        //    // Update the status in the database
//        //    var result = await _unitOfWork.careerProgressRepository.UpdateCareerProgressStatusAsync(employeeId, careerPathId, statusString);
//        //    _ = _unitOfWork.SaveChangesAsync(token);
//        //    if (!result)
//        //    {
//        //        return NotFound("Career progress not found.");
//        //    }

//        //    return Ok("Status updated successfully.");
//        //}









//        [HttpPost]
//        [Route("LearningUser/SaveTrainingFeedback")]
//        public async Task<IActionResult> SaveTrainingFeedback([FromBody] FeedbackRequest feedbackRequest)
//        {
//            try
//            {
//                //var userId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
//                var employeeId = Request.Cookies["EmployeeId"]?.Trim();
//                //userId = "fb1d511a-29cd-4b0d-8eb4-b30c94e24c69";

//                if (string.IsNullOrEmpty(employeeId))
//                {
//                    return BadRequest("User session is invalid.");
//                }

//                if (feedbackRequest == null || string.IsNullOrEmpty(feedbackRequest.TrainingId))
//                {
//                    return BadRequest("Invalid feedback data.");
//                }

//                var employeeTraining = await _unitOfWork.employeeTrainingRepository.Query()
//                    .FirstOrDefaultAsync(et => et.EmployeeId == employeeId && et.TrainingId == feedbackRequest.TrainingId);

//                if (employeeTraining == null)
//                {
//                    return NotFound("Training record not found.");
//                }

//                // Update summary and rating
//                employeeTraining.Summary = feedbackRequest.Summary;
//                employeeTraining.Rating = feedbackRequest.Rating;

//                _unitOfWork.employeeTrainingRepository.Update(employeeTraining);
//                await _unitOfWork.SaveAsync(CancellationToken.None); // Save changes

//                return Ok(new { message = "Feedback and rating saved successfully." });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, "An error occurred while saving feedback.");
//            }
//        }


//        [HttpGet]
//        public async Task<IActionResult> GetContinuousDesignations()
//        {
//            try
//            {
//                var employeeId = Request.Cookies["EmployeeId"]?.Trim();
//                // Given values
//                //string deptId = "79910df6-c483-4ec7-aa32-507e21b5b213"; // Department ID
//                //string companyId = "d5ba21d9-e99c-46a5-8ab0-191039dc4e06"; // Company ID (eid)
//                var companyId =  User.GetCompanyId();;
//                //string desigId = "33234b54-2383-495f-a9b2-bf14a15ead48"; // Designation ID
//                var result = await _unitOfWork.employeeRepository.GetDesignationAndDepartmentByEmployeeIdAsync(employeeId);

//                // Extract the DesignationId and DepartmentId from the tuple
//                var desigId = result.DesignationId;
//                var deptId = result.DepartmentId;
//                // Call the service to get the continuous designations
//                var designations = await _unitOfWork.designationRepository.GetContinuousDesignationsAsync(deptId, companyId, desigId);

//                // Return the result as JSON
//                return Ok(designations);
//            }
//            catch (Exception ex)
//            {
//                // Handle any errors that occur during the process
//                return BadRequest(new { message = ex.Message });
//            }
//        }


//        [HttpGet]
//        public async Task<IActionResult> GetCareerPathIdByDesignationId()
//        {
//            string desigId = "33234b54-2383-495f-a9b2-bf14a15ead48";
//            try
//            {
//                var careerPathId = await _unitOfWork.careerPathRepository.GetCareerPathIdByDesignationIdAsync(desigId);
//                return Ok(new { CareerPathId = careerPathId });
//            }
//            catch (Exception ex)
//            {
//                return NotFound(new { message = ex.Message });
//            }
//        }

//        [HttpGet]
//        public async Task<IActionResult> GetCareerProgressdataWithDetails(string employeeId, string desigId)
//        {
//            employeeId = Request.Cookies["EmployeeId"]?.Trim();

//            var careerPathId = await _unitOfWork.careerPathRepository.GetCareerPathIdByDesignationIdAsync(desigId);
//            try
//            {
//                var careerProgress = await _unitOfWork.careerProgressRepository.GetCareerProgressByEmployeeAndCareerPathAsync(employeeId, careerPathId);
//                return Ok(careerProgress);
//            }
//            catch (Exception ex)
//            {
//                return NotFound(new { message = ex.Message });
//            }
//        }


//        [HttpGet("GetByCareerPathId")]
//        public async Task<IActionResult> GetByPathsIdAsync(string careerPathId)
//        {
//            try
//            {
//                var paths = await _unitOfWork.pathsRepository.GetByPathsIdAsync(careerPathId);

//                if (paths == null || !paths.Any())
//                {
//                    return NotFound(new { message = "No paths found for the given Career Path ID." });
//                }

//                return Ok(paths);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = "An error occurred while fetching the paths.", details = ex.Message });
//            }

//        }


//        [HttpGet]
//        public async Task<IActionResult> GetCareerPathWithModules(string desigId)
//        {
//            try
//            {
//                // Retrieve CareerPathId by DesignationId
//                var careerPathId = await _unitOfWork.careerPathRepository.GetCareerPathIdByDesignationIdAsync(desigId);

//                if (careerPathId == null)
//                {
//                    return NotFound(new { message = "Career path not found for the given designation." });
//                }

//                // Retrieve the CareerPath along with its associated Modules (Paths)
//                var modules = await _unitOfWork.careerPathRepository
//                    .GetCareerPathModulesAsync(careerPathId);

//                if (modules == null || !modules.Any())
//                {
//                    return NotFound(new { message = "No modules found for the career path." });
//                }

//                // Prepare the data to return (career path details with modules)
//                var careerPathWithModules = modules.Select(m => new
//                {
//                    m.CareerPathId,
//                    m.PathName,
//                    m.Id
//                }).ToList();

//                // Return only the CareerPath data with its associated Modules
//                return Ok(careerPathWithModules);
//            }
//            catch (Exception ex)
//            {
//                // Log the exception (you can replace this with a proper logging mechanism)
//                return StatusCode(500, new { message = "An error occurred while retrieving the career path.", details = ex.Message });
//            }
//        }

//        [HttpPost]
//        public async Task<IActionResult> UpdateCareerProgressStatus(string eid, string did, string newStatus, CancellationToken cancellationToken)
//        {
//            try
//            {
//                // Step 1: Get the CareerPathId by DesignationId
//                var careerPathId = await _unitOfWork.careerPathRepository.GetCareerPathIdByDesignationIdAsync(did);
//                if (careerPathId == null)
//                {
//                    return NotFound(new { message = "CareerPath not found for the given DesignationId." });
//                }

//                // Step 2: Find the CareerProgress entry for the given EmployeeId and CareerPathId
//                var careerProgress = await _unitOfWork.careerProgressRepository.GetByEmployeeAndCareerPathAsync(eid, careerPathId);

//                if (careerProgress == null)
//                {
//                    return NotFound(new { message = "CareerProgress entry not found for the given EmployeeId and CareerPathId." });
//                }

//                // Step 3: Update the Status
//                careerProgress.Status = newStatus;

//                // Save changes to the database
//                await _unitOfWork.careerProgressRepository.UpdateAsync(careerProgress);
//                await _unitOfWork.SaveChangesAsync(cancellationToken);

//                return Ok(new { message = "CareerProgress status updated successfully." });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }




//    }
//}
