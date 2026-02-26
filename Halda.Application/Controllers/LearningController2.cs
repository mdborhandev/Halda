//using Halda.Core.Const;
//using Halda.Core.DTO.Learning;
//using Halda.Core.Models.Learning;
//using Halda.DataAccess.Repositories;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Halda.Application.Handler;

//namespace Halda.Application.Controllers
//{
//    public class LearningController : BaseController
//    {
//        private readonly IUnitOfWork _unitOfWork;

//        public LearningController(IUnitOfWork unitOfWork)
//        {
//            _unitOfWork = unitOfWork;
//        }
//        public IActionResult LoadTrainingViewCard()
//        {
//            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
//            return PartialView("_TrainingViewCard");
//        }
//        public IActionResult GetImagproduct(string fileName)
//        {
//            // Remove "Media/Photos/" prefix if present
//            const string prefix = "Media/Photos/";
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


//        [HttpGet]
//        [Route("Learning/GetTrainingData")]
//        public async Task<IActionResult> GetTrainingData()
//        {
//            try
//            {
//                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;

//                if (string.IsNullOrEmpty(companyId))
//                {
//                    return BadRequest("User session is invalid.");
//                }

//                var employeeTrainings = await _unitOfWork.employeeTrainingRepository.Query()
//                    .Include(et => et.Employee)
//                        .ThenInclude(e => e.Designation)
//                    .Include(et => et.Training)
//                    .Where(et => et.Training.CompanyId == companyId)
//                    .Select(et => new
//                    {
//                        EmployeeId = et.EmployeeId,
//                        TrainingId = et.TrainingId,
//                        EmployeeName = $"{et.Employee.FirstName} {et.Employee.LastName}",
//                        PhotoPath = et.Employee.PhotoPath != null
//                            ? Path.Combine(et.Employee.PhotoPath).Replace("\\", "/")
//                            : "https://via.placeholder.com/40",
//                        et.Employee.Designation.DesigName,
//                        et.Training.TrainingTitle,
//                        et.Training.Purpose,
//                        InstructorName = _unitOfWork.employeeRepository.Query()
//                            .Where(emp => emp.Id == et.Training.Instructor)
//                            .Select(emp => $"{emp.FirstName} {emp.LastName}")
//                            .FirstOrDefault() ?? "Unknown",
//                        et.Training.Duration,
//                        et.Training.Type,
//                        et.Training.Date,
//                        et.Status,
//                        CompletionTime = et.CompletionTime ?? DateTime.MinValue
//                    })
//                    .ToListAsync();

//                ;


//                return Ok(employeeTrainings);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, "An error occurred while fetching training data.");
//            }
//        }





//        [HttpGet]
//        [Route("Learning/GetInstructors")]
//        public async Task<IActionResult> GetInstructors(CancellationToken cancellationToken)
//        {
//            var companyId =  User.GetCompanyId();;

//            if (string.IsNullOrEmpty(companyId))
//            {
//                return BadRequest("Company ID is missing.");
//            }

//            var employees = await _unitOfWork.employeeRepository.GetAllAsync(cancellationToken);

//            //foreach (var employee in employees)
//            //{
//            //    Console.WriteLine($"Employee: {employee.FirstName} {employee.LastName}, CompanyId: {employee.CompanyId}");
//            //}

//            var filteredEmployees = employees
//                .Where(e => e.CompanyId == companyId)
//                .Select(e => new
//                {
//                    Id = e.Id,
//                    FullName = $"{e.FirstName} {e.LastName}"
//                })
//                .ToList();

//            //foreach (var emp in filteredEmployees)
//            //{
//            //    Console.WriteLine($"Id: {emp.Id}, FullName: {emp.FullName}");
//            //}

//            return Json(filteredEmployees);
//        }

//        [HttpGet]
//        [Route("Learning/GetDesignation")]
//        public async Task<IActionResult> GetDesignation(string instructorId, CancellationToken cancellationToken)
//        {
//            var companyId =  User.GetCompanyId();;

//            if (string.IsNullOrEmpty(companyId))
//            {
//                return BadRequest("Company ID is missing.");
//            }

//            var employees = await _unitOfWork.employeeRepository.GetAllAsync(cancellationToken);
//            var employee = employees.FirstOrDefault(e => e.Id == instructorId && e.CompanyId == companyId);

//            if (employee == null)
//            {
//                return NotFound("Employee not found.");
//            }

//            var designations = await _unitOfWork.designationRepository.GetAllAsync(cancellationToken);
//            var designation = designations.FirstOrDefault(d => d.Id == employee.DesignationId);

//            if (designation == null)
//            {
//                return NotFound("Designation not found.");
//            }

//            return Json(new { designationName = designation.DesigName });
//        }





//        [HttpGet]
//        [Route("Learning/GetEmployees")]
//        public async Task<IActionResult> GetEmployees(CancellationToken cancellationToken)
//        {
//            var companyId =  User.GetCompanyId();;

//            if (string.IsNullOrEmpty(companyId))
//            {
//                return BadRequest("Company ID is missing.");
//            }

//            var employees = await _unitOfWork.employeeRepository.GetAllAsync(cancellationToken);
//            var filteredEmployees = employees
//                .Where(e => e.CompanyId == companyId)
//                .Select(e => new
//                {
//                    id = e.Id,
//                    primaryemail = e.PrimaryEmail,
//                    photopath = e.PhotoPath ?? "https://via.placeholder.com/40"
//                })
//                .ToList();

//            return Json(filteredEmployees);
//        }




//        [HttpPost]
//        [Route("Learning/CreateTraining")]
//        public async Task<IActionResult> CreateTraining([FromForm] AddTrainingDTO model, CancellationToken cancellationToken)
//        {
//            var companyId =  User.GetCompanyId();;
//            var userId = User.GetUserId();
//            var employeeId = Request.Cookies["EmployeeId"]?.Trim();

//            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(employeeId))
//            {
//                return BadRequest("User session is invalid.");
//            }

//            // Save document/image and get the file path
//            string imgPath = string.Empty;
//            if (model.Document != null)
//            {
//                try
//                {
//                    imgPath = await SaveDocumentAsyncs(model.Document);
//                }
//                catch (Exception ex)
//                {
//                    return BadRequest($"Error saving document: {ex.Message}");
//                }
//            }

//            var training = new Training
//            {
//                CompanyId = companyId,
//                CreatedByUserId = employeeId,
//                TrainingTitle = model.TrainingTitle,
//                Purpose = model.Purpose,
//                Duration = model.Duration,
//                Date = model.Date.ToUniversalTime(),
//                Message = model.Message,
//                Instructor = model.Instructor,
//                Designation = model.Designation,
//                Type = model.Type,
//                ImgPath = imgPath,
//                DateAdded = DateTime.UtcNow,
//                DateUpdated = DateTime.UtcNow,
//            };

//            await _unitOfWork.trainingRepository.AddAsync(training, cancellationToken);

//            if (model.SelectedEmployeeIds != null && model.SelectedEmployeeIds.Any())
//            {
//                var employeeTrainings = model.SelectedEmployeeIds.Select(employeeId => new EmployeeTraining
//                {
//                    EmployeeId = employeeId,
//                    TrainingId = training.Id,
//                    Progress = 5,
//                    Status = "Ongoing",
//                    //Summary = model.Message,
//                    Rating = 0,
//                    Certificate = null,
//                    CompletionTime = null,
//                    CompanyId = companyId,
//                    CreatedByUserId = userId,
//                    DateAdded = DateTime.UtcNow,
//                }).ToList();

//                await _unitOfWork.employeeTrainingRepository.AddRangeAsync(employeeTrainings, cancellationToken);
//                await _unitOfWork.SaveAsync(cancellationToken);
//            }

//            return Ok("Training created successfully!");
//        }






//        private async Task<string> SaveDocumentAsyncs(IFormFile document)
//        {
//            if (document == null || document.Length == 0)
//                throw new Exception("Invalid document.");

//            var uploadFolder = Path.Combine("E:\\GTR_Github\\Halda_Enterprise\\Halda.Application\\Media\\Training");
//            if (!Directory.Exists(uploadFolder))
//            {
//                Directory.CreateDirectory(uploadFolder);
//            }

//            var fileName = Guid.NewGuid() + Path.GetExtension(document.FileName);
//            var filePath = Path.Combine(uploadFolder, fileName);

//            using (var stream = new FileStream(filePath, FileMode.Create))
//            {
//                await document.CopyToAsync(stream);
//            }

//            // Return relative path for database storage
//            return Path.Combine("Media", "Training", fileName).Replace("\\", "/");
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

//                var allowedExtensions = new[] { ".jpg", ".png", ".pdf", ".docx" };
//                var extension = Path.GetExtension(document.FileName).ToLower();
//                if (!allowedExtensions.Contains(extension))
//                {
//                    throw new InvalidOperationException("Invalid file type. Only .jpg, .png, .pdf, and .docx are allowed.");
//                }

//                var uploadsFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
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
//        [Route("Learning/UpdateTraining")]
//        public async Task<IActionResult> UpdateTraining([FromBody] UpdateTrainingDTO model, CancellationToken cancellationToken)
//        {
//            try
//            {
//                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;

//                if (string.IsNullOrEmpty(companyId))
//                {
//                    return BadRequest("User session is invalid.");
//                }

//                var training = await _unitOfWork.trainingRepository.Query()
//                    .FirstOrDefaultAsync(t => t.Id == model.Id && t.CompanyId == companyId, cancellationToken);

//                if (training == null)
//                {
//                    return NotFound("Training not found.");
//                }

//                // Check if AssignedEmployeeIds is null or empty
//                if (model.AssignedEmployeeIds == null || !model.AssignedEmployeeIds.Any())
//                {
//                    return BadRequest("Please assign at least one employee to the training.");
//                }

//                // Update training fields
//                training.TrainingTitle = model.TrainingTitle;
//                training.Purpose = model.Purpose;
//                training.Duration = model.Duration;
//                training.Date = model.Date.ToUniversalTime();
//                training.Message = model.Message;
//                training.Type = model.Type;
//                training.Instructor = model.Instructor;
//                training.DateUpdated = DateTime.UtcNow;

//                // Fetch existing assignments
//                var existingAssignments = await _unitOfWork.employeeTrainingRepository.Query()
//                    .Where(et => et.TrainingId == training.Id)
//                    .ToListAsync(cancellationToken);

//                // Employees to retain
//                var assignedEmployeeIds = model.AssignedEmployeeIds;

//                // Determine employees to add
//                var existingEmployeeIds = existingAssignments.Select(ea => ea.EmployeeId).ToHashSet();
//                var toAdd = assignedEmployeeIds
//                    .Where(empId => !existingEmployeeIds.Contains(empId))
//                    .Select(empId => new EmployeeTraining
//                    {
//                        TrainingId = training.Id,
//                        EmployeeId = empId,
//                        CompanyId = companyId,
//                        Status = "Ongoing",
//                        Progress = 0,
//                        DateAdded = DateTime.UtcNow,
//                        DateUpdated = DateTime.UtcNow,
//                    }).ToList();

//                // Determine employees to remove
//                var toRemove = existingAssignments
//                    .Where(ea => !assignedEmployeeIds.Contains(ea.EmployeeId))
//                    .ToList();

//                // Update the remaining employees (retaining their current status and progress)
//                foreach (var assignment in existingAssignments)
//                {
//                    if (assignedEmployeeIds.Contains(assignment.EmployeeId))
//                    {
//                        assignment.DateUpdated = DateTime.UtcNow;
//                    }
//                }

//                // Apply changes to the database
//                if (toAdd.Any())
//                {
//                    await _unitOfWork.employeeTrainingRepository.AddRangeAsync(toAdd, cancellationToken);
//                }

//                if (toRemove.Any())
//                {
//                    _unitOfWork.employeeTrainingRepository.RemoveRange(toRemove);
//                }

//                // Save changes to the training
//                _unitOfWork.trainingRepository.Update(training);
//                await _unitOfWork.SaveAsync(cancellationToken);

//                return Ok("Training updated successfully.");
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"An error occurred: {ex.Message}");
//            }
//        }



//        [HttpGet]
//        [Route("Learning/GetAssignedEmployees/{trainingId}")]
//        public async Task<IActionResult> GetAssignedEmployees(string trainingId, CancellationToken cancellationToken)
//        {
//            try
//            {
//                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;

//                if (string.IsNullOrEmpty(companyId))
//                {
//                    return BadRequest("User session is invalid.");
//                }

//                var assignedEmployees = await _unitOfWork.employeeTrainingRepository.Query()
//                    .Where(et => et.TrainingId == trainingId && et.CompanyId == companyId)
//                    .Select(et => new
//                    {
//                        et.EmployeeId,
//                        et.Status,
//                        et.Progress
//                    })
//                    .ToListAsync(cancellationToken);

//                return Ok(assignedEmployees);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"An error occurred: {ex.Message}");
//            }
//        }


//        [HttpPost]
//        [Route("Learning/UpdateEmployeeAssignments")]
//        public async Task<IActionResult> UpdateEmployeeAssignments([FromBody] UpdateEmployeeAssignmentsDTO model, CancellationToken cancellationToken)
//        {
//            try
//            {
//                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;

//                if (string.IsNullOrEmpty(companyId))
//                {
//                    return BadRequest("User session is invalid.");
//                }

//                if (string.IsNullOrEmpty(model.TrainingId) || model.AssignedEmployeeIds == null)
//                {
//                    return BadRequest("Training ID and assigned employees are required.");
//                }

//                // Fetch existing assignments for the training
//                var existingAssignments = await _unitOfWork.employeeTrainingRepository.Query()
//                    .Where(et => et.TrainingId == model.TrainingId && et.CompanyId == companyId)
//                    .ToListAsync(cancellationToken);

//                var existingEmployeeIds = existingAssignments.Select(ea => ea.EmployeeId).ToHashSet();

//                // Determine new assignments to add
//                var toAdd = model.AssignedEmployeeIds
//                    .Where(empId => !existingEmployeeIds.Contains(empId))
//                    .Select(empId => new EmployeeTraining
//                    {
//                        TrainingId = model.TrainingId,
//                        EmployeeId = empId,
//                        CompanyId = companyId,
//                        Progress = 0,
//                        Status = "Ongoing",
//                        DateAdded = DateTime.UtcNow,
//                        DateUpdated = DateTime.UtcNow
//                    })
//                    .ToList();

//                // Determine assignments to remove
//                var toRemove = existingAssignments
//                    .Where(ea => !model.AssignedEmployeeIds.Contains(ea.EmployeeId))
//                    .ToList();

//                if (toAdd.Any())
//                {
//                    await _unitOfWork.employeeTrainingRepository.AddRangeAsync(toAdd, cancellationToken);
//                }

//                if (toRemove.Any())
//                {
//                    _unitOfWork.employeeTrainingRepository.RemoveRange(toRemove);
//                }

//                // Save changes
//                await _unitOfWork.SaveAsync(cancellationToken);

//                return Ok("Employee assignments updated successfully.");
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"An error occurred: {ex.Message}");
//            }
//        }












//        [HttpPost]
//        [Route("Learning/DeleteEmployeeTraining")]
//        public async Task<IActionResult> DeleteEmployeeTraining([FromBody] DeleteEmployeeTrainingDTO payload, CancellationToken cancellationToken)
//        {
//            try
//            {
//                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;

//                if (string.IsNullOrEmpty(payload.EmployeeId) || string.IsNullOrEmpty(payload.TrainingId) || string.IsNullOrEmpty(companyId))
//                {
//                    return BadRequest("Invalid Employee ID, Training ID, or Company session.");
//                }

//                // Fetch the EmployeeTraining record
//                var employeeTraining = await _unitOfWork.employeeTrainingRepository.Query()
//                    .FirstOrDefaultAsync(et => et.EmployeeId == payload.EmployeeId
//                                                && et.TrainingId == payload.TrainingId
//                                                && et.Training.CompanyId == companyId,
//                                          cancellationToken);

//                if (employeeTraining == null)
//                {
//                    return NotFound("Employee training record not found.");
//                }

//                // Delete the record
//                _unitOfWork.employeeTrainingRepository.Remove(employeeTraining);
//                await _unitOfWork.SaveAsync(cancellationToken);






//                // Check remaining training IDs in the EmployeeTraining table
//                var remainingTrainingIds = await _unitOfWork.employeeTrainingRepository.Query()
//                    .Select(et => et.TrainingId)
//                    .Distinct()
//                    .ToListAsync(cancellationToken);

//                // Fetch all training IDs from the Training table
//                var allTrainingIds = await _unitOfWork.trainingRepository.Query()
//                    .Where(t => t.CompanyId == companyId)
//                    .Select(t => t.Id)
//                    .ToListAsync(cancellationToken);

//                // Identify unmatched training IDs
//                var unmatchedTrainingIds = allTrainingIds.Except(remainingTrainingIds).ToList();

//                if (unmatchedTrainingIds.Any())
//                {
//                    // Delete unmatched training records from the Training table
//                    var unmatchedTrainings = await _unitOfWork.trainingRepository.Query()
//                        .Where(t => unmatchedTrainingIds.Contains(t.Id))
//                        .ToListAsync(cancellationToken);

//                    _unitOfWork.trainingRepository.RemoveRange(unmatchedTrainings);
//                    await _unitOfWork.SaveAsync(cancellationToken);
//                }






//                return Ok("Employee training record deleted successfully.");
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"An error occurred: {ex.Message}");
//            }
//        }





//        //Learning Admin View
//        public IActionResult Index()
//        {
//            return View();
//        }



//        //Create Course

//        [HttpPost]

//        public async Task<IActionResult> AddCourse([FromForm] CourseDto courseDto, CancellationToken cancellationToken)
//        {
//            if (!ModelState.IsValid)
//                return BadRequest(ModelState);
//            var comid =  User.GetCompanyId();;
//            var userid = User.GetUserId();
//            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
//            // Save image and get path
//            var imagePath = "No Image";
//            if (courseDto.ImageUpload != null)
//            {
//                imagePath = await SaveDocumentAsync(courseDto.ImageUpload);
//            }


//            var course = new Course
//            {
//                Id = courseDto.Id,
//                Title = courseDto.CourseTitle,
//                Purpose = courseDto.CoursePurpose,
//                Duration = courseDto.CourseDuration.ToString(),
//                Resource = courseDto.Resource,
//                Description = courseDto.CourseDescription,
//                OrgName = courseDto.OrganizationName,
//                Fee = courseDto.CourseFee,
//                Schedule = DateOnly.Parse(courseDto.Schedule.ToString("yyyy-MM-dd")),
//                Type = courseDto.CourseMode,
//                ImgPath = imagePath,
//                CompanyId = comid,
//                CreatedByUserId = userid,
//                UpdateByUserId = "admin"
//            };

//            await _unitOfWork.courseRepository.AddAsync(course);


//            // Adding course modules
//            foreach (var moduleDto in courseDto.Modules)
//            {
//                if (moduleDto.IsChecked)
//                {
//                    var courseModule = new CourseModule
//                    {
//                        Id = moduleDto.Id,
//                        CourseId = course.Id,
//                        ModuleName = moduleDto.ModuleName,
//                        Duration = moduleDto.Duration,
//                        SerialNo = courseDto.Modules.IndexOf(moduleDto) + 1,
//                        CompanyId = comid,
//                        CreatedByUserId = userid,

//                    };

//                    await _unitOfWork.courseModuleRepository.AddAsync(courseModule);

//                }
//            }

//            await _unitOfWork.Save(cancellationToken);

//            return Ok(new { message = "Course and modules added successfully" });
//        }




//        [HttpPost]
//        public async Task<IActionResult> UpdateCourse([FromForm] CourseUpdateDto courseDto, CancellationToken cancellationToken)
//        {
//            if (!ModelState.IsValid)
//                return BadRequest(ModelState);

//            var comid =  User.GetCompanyId();;
//            var userid = User.GetUserId();

//            // Save image if provided and update path
//            var imagePath = "No Image";
//            if (courseDto.ImageUpload != null)
//            {
//                imagePath = await SaveDocumentAsync(courseDto.ImageUpload);
//            }

//            // Fetch the existing course
//            var existingCourse = _unitOfWork.courseRepository.GetById(courseDto.Id);
//            if (existingCourse == null)
//                return NotFound(new { message = "Course not found" });

//            // Update course details
//            existingCourse.Title = courseDto.CourseTitle;
//            existingCourse.Purpose = courseDto.CoursePurpose;
//            existingCourse.Duration = courseDto.CourseDuration.ToString();
//            existingCourse.Resource = courseDto.Resource;
//            existingCourse.Description = courseDto.CourseDescription;
//            existingCourse.OrgName = courseDto.OrganizationName;
//            existingCourse.Fee = courseDto.CourseFee;
//            existingCourse.Type = courseDto.CourseMode;
//            existingCourse.ImgPath = courseDto.ImageUpload != null ? imagePath : existingCourse.ImgPath;
//            existingCourse.CompanyId = comid;
//            existingCourse.CreatedByUserId = userid;
//            existingCourse.UpdateByUserId = "admin";

//            _unitOfWork.courseRepository.Update(existingCourse);

//            // Fetch existing modules for this course
//            var existingModules = await _unitOfWork.courseModuleRepository.GetAllWhere(cm => cm.CourseId == courseDto.Id);

//            // Track modules to be updated or added
//            var updatedOrNewModuleIds = new List<string>();

//            foreach (var moduleDto in courseDto.Modules)
//            {
//                if (moduleDto.IsChecked)
//                {
//                    var existingModule = existingModules.FirstOrDefault(m => m.Id == moduleDto.Id);

//                    if (existingModule != null)
//                    {
//                        // Update existing module
//                        existingModule.ModuleName = moduleDto.ModuleName;
//                        existingModule.Duration = moduleDto.Duration;
//                        existingModule.SerialNo = courseDto.Modules.IndexOf(moduleDto) + 1;
//                        existingModule.CompanyId = comid;
//                        existingModule.CreatedByUserId = userid;

//                        _unitOfWork.courseModuleRepository.Update(existingModule);
//                    }
//                    else
//                    {
//                        // Add new module
//                        var newModule = new CourseModule
//                        {
//                            Id = moduleDto.Id,
//                            CourseId = courseDto.Id,
//                            ModuleName = moduleDto.ModuleName,
//                            Duration = moduleDto.Duration,
//                            SerialNo = courseDto.Modules.IndexOf(moduleDto) + 1,
//                            CompanyId = comid,
//                            CreatedByUserId = userid
//                        };

//                        await _unitOfWork.courseModuleRepository.AddAsync(newModule);

//                        // Assign the new module to all employees assigned to the course
//                        var employeesAssignedToCourse = await _unitOfWork.employeeCourseRepository.GetAllWhere(ec => ec.CourseId == courseDto.Id);
//                        foreach (var employee in employeesAssignedToCourse)
//                        {
//                            var courseModuleStatus = new CourseModuleStatus
//                            {
//                                CourseModuleId = newModule.Id,
//                                EmployeeId = employee.EmployeeId,
//                                Status = "Not Started",
//                                CompanyId = comid,
//                                UpdateByUserId = userid
//                            };
//                            //await _unitOfWork.courseModuleStatusRepository.AddAsync(courseModuleStatus);
//                        }
//                    }

//                    updatedOrNewModuleIds.Add(moduleDto.Id);
//                }
//            }

//            // Delete modules that are not included in the request
//            var modulesToDelete = existingModules.Where(m => !updatedOrNewModuleIds.Contains(m.Id)).ToList();
//            if (modulesToDelete.Any())
//            {
//                foreach (var module in modulesToDelete)
//                {
//                    // Remove related CourseModuleStatus records
//                    var statusesToDelete = await _unitOfWork.courseModuleStatusRepository.GetAllWhere(cms => cms.CourseModuleId == module.Id);
//                    foreach (var status in statusesToDelete)
//                    {
//                        _unitOfWork.courseModuleStatusRepository.Remove(status);
//                    }

//                    // Delete the module itself
//                    _unitOfWork.courseModuleRepository.Remove(module);
//                }
//            }

//            // Save changes to the database
//            await _unitOfWork.Save(cancellationToken);

//            return Ok(new { message = "Course and modules updated successfully" });
//        }



//        private async Task<string> SaveImageAsync(IFormFile image, CancellationToken cancellationToken)
//        {
//            var filePath = Path.Combine("/", image.FileName);
//            using (var stream = new FileStream(filePath, FileMode.Create))
//            {
//                await image.CopyToAsync(stream, cancellationToken);
//            }
//            return filePath;
//        }

//        [HttpGet]
//        public async Task<IActionResult> GetAllCourses(CancellationToken cancellationToken)
//        {
//            var courses = _unitOfWork.courseRepository.GetAll();

//            if (courses == null || !courses.Any())
//                return NotFound(new { message = "No courses found" });


//            var courseTable = courses.Select(course => new
//            {
//                Courseid = course.Id,
//                Course = course.Title,
//                Purpose = course.Purpose,
//                Duration = course.Duration,
//                Organization = course.OrgName,
//                Fee = course.Fee + " Tk",
//                SuggestionLink = course.Resource,
//                Type = course.Type,

//            }).ToList();

//            Console.WriteLine(Json(courseTable));
//            return Json(courseTable);
//        }


//        [HttpGet]
//        public async Task<IActionResult> GetCoursesUpdatedByAdmin(CancellationToken cancellationToken)
//        {
//            try
//            {
//                var comid =  User.GetCompanyId();;
//                var courses = await _unitOfWork.courseRepository.GetCoursesUpdatedByAdminAsync(comid, cancellationToken);

//                //if (courses == null || !courses.Any())
//                //{
//                //    return NotFound("No courses updated by admin were found.");
//                //}

//                return Ok(courses);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
//            }
//        }


//        [HttpGet]
//        public async Task<IActionResult> GetModules(string CourseID, CancellationToken cancellationToken)
//        {
//            if (string.IsNullOrEmpty(CourseID))
//            {
//                return BadRequest(new { message = "Course ID is required." });
//            }

//            try
//            {
//                var modules = await _unitOfWork.courseModuleRepository.GetModulesByCourseIdAsync(CourseID, cancellationToken);

//                if (modules == null || !modules.Any())
//                {
//                    return NotFound(new { message = $"No modules found for the Course ID {CourseID}." });
//                }

//                return Ok(modules);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
//            }
//        }



//        // DTO for incoming request
//        public class AssignCoursesRequest
//        {
//            public List<EmployeeCourseDto> EmployeeCourses { get; set; }
//            public List<CourseModuleStatusDto> CourseModuleStatusData { get; set; }
//        }

//        // DTO for Employee Course
//        public class EmployeeCourseDto
//        {
//            public string CourseId { get; set; }
//            public string EmployeeId { get; set; }
//            public double Progress { get; set; }
//            public string Status { get; set; }
//        }

//        // DTO for Course Module Status
//        public class CourseModuleStatusDto
//        {
//            public string CourseModuleId { get; set; }
//            public string EmployeeId { get; set; }
//            public string Status { get; set; }
//        }



//        //// POST: Learning/AssignCourses
//        //[HttpPost]
//        //public async Task<IActionResult> AssignCourses([FromBody] AssignCoursesRequest request, CancellationToken cancellationToken)
//        //{
//        //    // Retrieve claims with null checks
//        //    var comid =  User.GetCompanyId();;
//        //    var userid = User.GetUserId();

//        //    // Ensure required claims are present
//        //    if (string.IsNullOrEmpty(comid) || string.IsNullOrEmpty(userid))
//        //    {
//        //        return Unauthorized(new { message = "User claims for CompanyId or CreatedByUserId are missing." });
//        //    }

//        //    try
//        //    {
//        //        // Process Employee Course data
//        //        foreach (var empCourse in request.EmployeeCourses)
//        //        {
//        //            var employeeCourse = new EmployeeCourse
//        //            {
//        //                CourseId = empCourse.CourseId,
//        //                EmployeeId = empCourse.EmployeeId,
//        //                Progress = empCourse.Progress,
//        //                Status = empCourse.Status,
//        //                CompletionTime = DateTime.UtcNow,
//        //                RequestStatus = "None",
//        //                Summary = "",
//        //                Certificate = "",
//        //                ProfileLink = "",
//        //                CompanyId = comid,
//        //                CreatedByUserId = userid
//        //            };

//        //            // Serialize for debugging output
//        //            Console.WriteLine(JsonSerializer.Serialize(employeeCourse, new JsonSerializerOptions { WriteIndented = true }));

//        //            // Add and save the employee course
//        //            await _unitOfWork.employeeCourseRepository.AddAsync(employeeCourse);
//        //        }

//        //        // Save employee courses in bulk
//        //        await _unitOfWork.Save(cancellationToken);

//        //        // Process Course Module Status data
//        //        foreach (var courseModuleStatus in request.CourseModuleStatusData)
//        //        {
//        //            var moduleStatus = new CourseModuleStatus
//        //            {
//        //                CourseModuleId = courseModuleStatus.CourseModuleId,
//        //                EmployeeId = courseModuleStatus.EmployeeId,
//        //                Status = courseModuleStatus.Status,
//        //                CompanyId = comid,
//        //                CreatedByUserId = userid
//        //            };

//        //            // Add course module status
//        //            await _unitOfWork.courseModuleStatusRepository.AddAsync(moduleStatus);
//        //        }

//        //        // Save all course module statuses in bulk
//        //        await _unitOfWork.Save(cancellationToken);

//        //        return Ok(new { message = "Courses and modules successfully assigned." });
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        Console.WriteLine($"Error in AssignCourses: {ex.Message} | Inner Exception: {ex.InnerException?.Message}");
//        //        return StatusCode(500, new { message = "An error occurred while assigning courses.", error = ex.Message });
//        //    }

//        //}

//        // POST: Learning/AssignCourses
//        //[HttpPost]
//        //public async Task<IActionResult> AssignCourses([FromBody] AssignCoursesRequest request, CancellationToken cancellationToken)
//        //{
//        //    var comid =  User.GetCompanyId();;
//        //    var userid = User.GetUserId();

//        //    try
//        //    {
//        //        // Create lists to hold the employee courses and module statuses to be added in bulk
//        //        var employeeCourses = new List<EmployeeCourse>();
//        //        var courseModuleStatuses = new List<CourseModuleStatus>();

//        //        // Process Employee Course data and add to the list
//        //        foreach (var empCourse in request.EmployeeCourses)
//        //        {
//        //            employeeCourses.Add(new EmployeeCourse
//        //            {
//        //                CourseId = empCourse.CourseId,
//        //                EmployeeId = empCourse.EmployeeId,
//        //                Progress = empCourse.Progress,
//        //                CompletionTime = DateTime.UtcNow,
//        //                Status = empCourse.Status,
//        //                RequestStatus = "None", // Default status
//        //                CompanyId = comid,
//        //                CreatedByUserId = userid
//        //            });
//        //        }

//        //        // Process Course Module Status data and add to the list
//        //        foreach (var courseModuleStatus in request.CourseModuleStatusData)
//        //        {
//        //            courseModuleStatuses.Add(new CourseModuleStatus
//        //            {
//        //                CourseModuleId = courseModuleStatus.CourseModuleId,
//        //                EmployeeId = courseModuleStatus.EmployeeId,
//        //                Status = courseModuleStatus.Status,
//        //                CompanyId = comid,
//        //                CreatedByUserId = userid
//        //            });
//        //        }

//        //        // Add all employee courses in bulk
//        //        await _unitOfWork.employeeCourseRepository.AddRangeAsync(employeeCourses);

//        //        // Add all course module statuses in bulk
//        //        await _unitOfWork.courseModuleStatusRepository.AddRangeAsync(courseModuleStatuses);

//        //        // Save changes to the database in one go
//        //        await _unitOfWork.Save(cancellationToken);

//        //        return Ok(new { message = "Courses and modules successfully assigned." });
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        // Log and handle the exception
//        //        return StatusCode(500, new { message = "An error occurred while assigning courses.", error = ex.Message });
//        //    }
//        //}





//        [HttpPost]
//        public async Task<IActionResult> AssignCourses([FromBody] AssignCoursesRequest request, CancellationToken cancellationToken)
//        {
//            var companyId =  User.GetCompanyId();;
//            var userId = User.GetUserId();
//            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
//            {
//                return BadRequest(new { message = "Invalid user or company information." });
//            }
//            try
//            {
//                // All EmployeeCourses share the same CourseId
//                var courseId = request.EmployeeCourses.FirstOrDefault()?.CourseId;
//                if (string.IsNullOrEmpty(courseId))
//                {
//                    return BadRequest(new { message = "CourseId is required." });
//                }// Prepare new EmployeeCourses
//                var employeeCourses = request.EmployeeCourses.Select(empCourse => new EmployeeCourse
//                {
//                    CourseId = empCourse.CourseId,
//                    EmployeeId = empCourse.EmployeeId,
//                    Progress = empCourse.Progress,
//                    CompletionTime = DateTime.UtcNow,
//                    Status = empCourse.Status,
//                    RequestStatus = "None",
//                    CompanyId = companyId,
//                    CreatedByUserId = userId
//                }).ToList();

//                // Synchronize EmployeeCourses
//                await _unitOfWork.employeeCourseRepository.SyncEmployeeCoursesAsync(companyId, courseId, employeeCourses, cancellationToken);

//                // Prepare and synchronize CourseModuleStatuses
//                var courseModuleStatuses = request.CourseModuleStatusData.Select(moduleStatus => new CourseModuleStatus
//                {
//                    CourseModuleId = moduleStatus.CourseModuleId,
//                    EmployeeId = moduleStatus.EmployeeId,
//                    Status = moduleStatus.Status,
//                    CompanyId = companyId,
//                    CreatedByUserId = userId
//                }).ToList();

//                await _unitOfWork.courseModuleStatusRepository.SyncCourseModuleStatusesByCourseAsync(companyId, courseId, courseModuleStatuses, cancellationToken);
//                await _unitOfWork.Save(cancellationToken);
//                return Ok(new { message = "Courses and modules successfully synchronized." });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = $"An error occurred while deleting: {ex.Message}" });
//            }

//        }


//        [HttpGet]
//        public async Task<IActionResult> GetEmployeeIdsByCourseId(string courseId)
//        {
//            var employeeIds = await _unitOfWork.employeeCourseRepository.GetEmployeeIdsByCourseIdAsync(courseId);

//            //if (!employeeIds.Any())
//            //{
//            //    return NoContent();
//            //}

//            return Ok(employeeIds);
//        }


//        [HttpGet]
//        public async Task<IActionResult> GetEmployee(CancellationToken cancellationToken)
//        {
//            var companyId =  User.GetCompanyId();;

//            var employees = await _unitOfWork.employeeRepository.GetAllAsync(cancellationToken);
//            var filteredEmployees = employees
//                .Where(e => e.CompanyId == companyId)
//                .Select(e => new
//                {
//                    Id = e.Id.ToString(),
//                    FullName = $"{e.FirstName} {e.LastName}",
//                    DesignationId = e.DesignationId.ToString()
//                })
//                .ToList();

//            return Json(filteredEmployees);
//        }

//        public async Task<IActionResult> GetCoursesByRequestStatus()
//        {
//            var comid =  User.GetCompanyId();;
//            string[] statuses = { "Request", "Approve", "Reject" };
//            var courses = await _unitOfWork.employeeCourseRepository.GetEmployeeCoursesByRequestStatusAsync(statuses, comid);

//            //if (courses == null || !courses.Any())
//            //{
//            //    return NoContent();
//            //}
//            return Ok(courses);
//        }

//        public async Task<IActionResult> GetCoursesByRequestStatusAssigned()
//        {
//            var comid =  User.GetCompanyId();;
//            string[] statuses = { "None" };
//            var courses = await _unitOfWork.employeeCourseRepository.GetEmployeeCoursesByRequestStatusAsync(statuses, comid);

//            //if (courses == null || !courses.Any())
//            //{
//            //    return NoContent();
//            //}
//            return Ok(courses);
//        }


//        public async Task<IActionResult> GetCoursesByStatusCompleted()
//        {
//            var comid =  User.GetCompanyId();;
//            string[] statuses = { "Completed" };
//            var courses = await _unitOfWork.employeeCourseRepository.GetEmployeeCoursesByStatusAsync(statuses, comid);

//            //if (courses == null || !courses.Any())
//            //{
//            //    return NoContent();
//            //}
//            return Ok(courses);
//        }


//        public async Task<IActionResult> GetAllEmployeeCourses()
//        {
//            var employeeCourses = await _unitOfWork.employeeCourseRepository.GetAllEmployeeCoursesAsync();

//            //if (employeeCourses == null || !employeeCourses.Any())
//            //{
//            //    return NoContent();
//            //}

//            return Ok(employeeCourses);
//        }

//        //Done

//        [HttpPost]
//        public async Task<IActionResult> UpdateRequestStatus(string cid, string eid, string newStatus)
//        {
//            bool isUpdated = await _unitOfWork.employeeCourseRepository.UpdateCourseRequestStatusAsync(cid, eid, newStatus);

//            if (isUpdated)
//            {
//                return Ok("Request status updated successfully.");
//            }
//            else
//            {
//                return NotFound("Course or Employee not found.");
//            }
//        }

//        public async Task<IActionResult> GetModuleStatusesByCourseAndEmployee(string courseId, string employeeId)
//        {
//            var moduleStatuses = await _unitOfWork.courseModuleStatusRepository.GetCourseModuleStatusesByCourseIdAndEmployeeIdAsync(courseId, employeeId);

//            if (moduleStatuses == null || !moduleStatuses.Any())
//            {
//                return NoContent(); // or return a 404 Not Found depending on your needs
//            }

//            return Ok(moduleStatuses); // Return the status of the course modules with their related course data
//        }


//        public class UpdateModuleStatusRequest
//        {
//            public string CourseModuleId { get; set; }
//            public string EmployeeId { get; set; }
//            public string NewStatus { get; set; }
//        }

//        //[HttpPut]
//        //public async Task<IActionResult> UpdateModuleStatus([FromBody] UpdateModuleStatusRequest request)
//        //{
//        //    // Validate the request (optional)
//        //    if (string.IsNullOrEmpty(request.CourseModuleId) || string.IsNullOrEmpty(request.EmployeeId) || string.IsNullOrEmpty(request.NewStatus))
//        //    {
//        //        return BadRequest("Invalid request data.");
//        //    }

//        //    // Call the repository method to update the status
//        //    var result = await _unitOfWork.courseModuleStatusRepository.UpdateModuleStatusAsync(request.CourseModuleId, request.EmployeeId, request.NewStatus);

//        //    if (!result)
//        //    {
//        //        return NotFound("Module status not found.");
//        //    }

//        //    return Ok("Module status updated successfully.");
//        //}


//        [HttpGet("course/{courseId}/modules")]
//        public async Task<IActionResult> GetCourseModuleIdsByCourseId(string courseId, CancellationToken cancellationToken)
//        {
//            // Call the repository method to get all CourseModuleIds by CourseId
//            var courseModuleIds = await _unitOfWork.courseModuleRepository.GetModulesByCourseIdAsync(courseId, cancellationToken);

//            if (courseModuleIds == null || !courseModuleIds.Any())
//            {
//                return NotFound("No modules found for the given course.");
//            }

//            //Calculate Progress Code here



//            return Ok(courseModuleIds);
//        }




//        //private async Task<string> SaveDocumentAsync(IFormFile document)
//        //{
//        //    try
//        //    {
//        //        if (document == null || document.Length == 0)
//        //            return string.Empty;
//        //        if (document.Length > 5 * 1024 * 1024)
//        //        {
//        //            throw new InvalidOperationException("File size exceeds the limit of 5 MB.");
//        //        }

//        //        var allowedExtensions = new[] { ".jpg", ".png", ".pdf", ".jpeg" , ".docx" };
//        //        var extension = Path.GetExtension(document.FileName).ToLower();
//        //        if (!allowedExtensions.Contains(extension))
//        //        {
//        //            throw new InvalidOperationException("Invalid file type. Only .jpg, .png, .pdf, and .docx are allowed.");
//        //        }

//        //        var uploadsFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "Media/CourseCovers");
//        //        if (!Directory.Exists(uploadsFolderPath))
//        //        {
//        //            Directory.CreateDirectory(uploadsFolderPath);
//        //            Console.WriteLine("Created uploads directory at " + uploadsFolderPath);
//        //        }

//        //        var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(document.FileName)}";
//        //        var filePath = Path.Combine(uploadsFolderPath, uniqueFileName);

//        //        Console.WriteLine($"Attempting to save file to path: {filePath}");

//        //        using (var stream = new FileStream(filePath, FileMode.Create))
//        //        {
//        //            await document.CopyToAsync(stream);
//        //        }

//        //        Console.WriteLine("File saved successfully at " + filePath);
//        //        return $"/uploads/{uniqueFileName}";
//        //    }
//        //    catch (UnauthorizedAccessException uaEx)
//        //    {
//        //        Console.WriteLine($"Unauthorized access error while saving document: {uaEx.Message}");
//        //        throw;
//        //    }
//        //    catch (PathTooLongException ptEx)
//        //    {
//        //        Console.WriteLine($"File path too long error: {ptEx.Message}");
//        //        throw;
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        Console.WriteLine($"General error saving document: {ex.Message}");
//        //        throw;
//        //    }
//        //}

//        [HttpGet]
//        public async Task<IActionResult> GetImage(string filePath, CancellationToken cancellationToken)
//        {
//            try
//            {
//                var imageFile = await _unitOfWork.courseRepository.GetImageAsIFormFileAsync(filePath, cancellationToken);
//                return File(imageFile.OpenReadStream(), imageFile.ContentType);
//            }
//            catch (FileNotFoundException ex)
//            {
//                return NotFound(ex.Message);
//            }
//            catch (InvalidDataException ex)
//            {
//                return BadRequest(ex.Message);
//            }
//        }


//        //[HttpGet]
//        //public async Task<IActionResult> GetInstructors(CancellationToken cancellationToken)
//        //{
//        //    var comid =  User.GetCompanyId();;

//        //    var employees = await _unitOfWork.employeeRepository.GetAllAsync(cancellationToken);
//        //    var filteredEmployees = employees
//        //        .Where(e => e.CompanyId == comid)
//        //        .Select(e => new
//        //        {
//        //            Id = e.Id.ToString(),
//        //            FullName = $"{e.FirstName} {e.LastName}",
//        //            DesignationId = e.DesignationId.ToString()
//        //        })
//        //        .ToList();

//        //    return Json(filteredEmployees);
//        //}


//        [HttpGet]
//        public async Task<IActionResult> GetDesignationByid(string designationId, CancellationToken cancellationToken)
//        {
//            var designation = await _unitOfWork.designationRepository.GetByIdAsync(designationId, cancellationToken);
//            if (designation == null)
//            {
//                return NotFound();
//            }

//            return Json(new { Designation = designation.DesigName });
//        }

//        //Done
//        [HttpDelete]
//        public async Task<IActionResult> DeleteEmployeeCourse(string employeeId, string courseId, CancellationToken cancellationToken)
//        {
//            try
//            {

//                var result = await _unitOfWork.employeeCourseRepository.DeleteEmployeeCourseAsync(employeeId, courseId);
//                if (result)
//                {
//                    return Ok(new { message = "EmployeeCourse and related CourseModuleStatus deleted successfully." });
//                }
//                else
//                {
//                    return NotFound(new { message = "EmployeeCourse not found for the provided EmployeeId and CourseId." });
//                }
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = $"An error occurred while deleting: {ex.Message}" });
//            }
//        }



//        //Done
//        [HttpDelete]
//        public async Task<IActionResult> DeleteCourse(string courseId)
//        {
//            try
//            {
//                var result = await _unitOfWork.courseRepository.DeleteCourseAsync(courseId);

//                if (result)
//                    return Ok(new { message = "Course and related entities deleted successfully." });
//                else
//                    return NotFound(new { message = "Course not found." });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = $"An error occurred while deleting the course: {ex.Message}" });
//            }

//        }



//        [HttpGet]
//        public async Task<IActionResult> GetEmployeeIds(string courseId, string companyId, CancellationToken cancellationToken)
//        {
//            try
//            {
//                var employeeIds = await _unitOfWork.employeeCourseRepository.GetEmployeeIdsByCourseAndCompanyAsync(courseId, companyId, cancellationToken);

//                if (!employeeIds.Any())
//                {
//                    return NotFound(new { message = "No employees found for the given course and company." });
//                }

//                return Ok(employeeIds);
//            }
//            catch (Exception ex)
//            {
//                // Handle exceptions
//                return StatusCode(500, new { message = "An error occurred while fetching employee IDs.", error = ex.Message });
//            }
//        }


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
//        [Route("Learning/GetTrainingDataById/{id}")]
//        public async Task<IActionResult> GetTrainingDataById(string id) // Accept string id
//        {
//            try
//            {
//                // Retrieve the company ID from claims
//                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;

//                if (string.IsNullOrEmpty(companyId))
//                {
//                    return BadRequest("User session is invalid.");
//                }

//                // Fetch training data by string ID and company ID
//                var training = await _unitOfWork.trainingRepository.Query()
//                    .Where(t => t.Id == id && t.CompanyId == companyId)
//                    .Select(t => new
//                    {
//                        t.Id,
//                        t.TrainingTitle,
//                        t.Purpose,
//                        t.Duration,
//                        t.Date,
//                        t.Instructor,
//                        t.Message,
//                        t.Type,
//                        AssignedEmployees = _unitOfWork.employeeTrainingRepository.Query()
//                            .Where(et => et.TrainingId == t.Id)
//                            .Select(et => new
//                            {
//                                EmployeeId = et.EmployeeId,
//                                EmployeeName = et.Employee.FirstName + " " + et.Employee.LastName,
//                                PhotoPath = et.Employee.PhotoPath ?? "https://via.placeholder.com/40",
//                                Status = et.Status
//                            }).ToList()
//                    })
//                    .FirstOrDefaultAsync();

//                if (training == null)
//                {
//                    return NotFound("Training not found.");
//                }

//                return Ok(training);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"An error occurred: {ex.Message}");
//            }
//        }



//        [HttpGet]
//        [Route("Learning/GetInstructorsUpdate")]
//        public async Task<IActionResult> GetInstructorsUpdate(CancellationToken cancellationToken)
//        {
//            var companyId =  User.GetCompanyId();;

//            if (string.IsNullOrEmpty(companyId))
//            {
//                return BadRequest("Company ID is missing.");
//            }

//            var employees = await _unitOfWork.employeeRepository.GetAllAsync(cancellationToken);

//            //foreach (var employee in employees)
//            //{
//            //    Console.WriteLine($"Employee: {employee.FirstName} {employee.LastName}, CompanyId: {employee.CompanyId}");
//            //}

//            var filteredEmployees = employees
//                .Where(e => e.CompanyId == companyId)
//                .Select(e => new
//                {
//                    Id = e.Id,
//                    FullName = $"{e.FirstName} {e.LastName}"
//                })
//                .ToList();

//            //foreach (var emp in filteredEmployees)
//            //{
//            //    Console.WriteLine($"Id: {emp.Id}, FullName: {emp.FullName}");
//            //}

//            return Json(filteredEmployees);
//        }

//        [HttpGet]
//        [Route("Learning/GetDesignationUpdate")]
//        public async Task<IActionResult> GetDesignationUpdate(string instructorId, CancellationToken cancellationToken)
//        {
//            var companyId =  User.GetCompanyId();;

//            if (string.IsNullOrEmpty(companyId))
//            {
//                return BadRequest("Company ID is missing.");
//            }

//            var employees = await _unitOfWork.employeeRepository.GetAllAsync(cancellationToken);
//            var employee = employees.FirstOrDefault(e => e.Id == instructorId && e.CompanyId == companyId);

//            if (employee == null)
//            {
//                return NotFound("Employee not found.");
//            }

//            var designations = await _unitOfWork.designationRepository.GetAllAsync(cancellationToken);
//            var designation = designations.FirstOrDefault(d => d.Id == employee.DesignationId);

//            if (designation == null)
//            {
//                return NotFound("Designation not found.");
//            }

//            return Json(new { designationName = designation.DesigName });
//        }





//        [HttpGet]
//        [Route("Learning/GetEmployeesUpdate")]
//        public async Task<IActionResult> GetEmployeesUpdate(CancellationToken cancellationToken)
//        {
//            var companyId =  User.GetCompanyId();;

//            if (string.IsNullOrEmpty(companyId))
//            {
//                return BadRequest("Company ID is missing.");
//            }

//            var employees = await _unitOfWork.employeeRepository.GetAllAsync(cancellationToken);
//            var filteredEmployees = employees
//                .Where(e => e.CompanyId == companyId)
//                .Select(e => new
//                {
//                    id = e.Id,
//                    primaryemail = e.PrimaryEmail,
//                    photopath = e.PhotoPath ?? "https://via.placeholder.com/40"
//                })
//                .ToList();

//            return Json(filteredEmployees);
//        }





//        //Done

//        [HttpPost]
//        [Route("Learning/UpdateTrainingStatusByID")]
//        public async Task<IActionResult> UpdateTrainingStatusByID([FromBody] UpdateTrainingStatusDTO model, CancellationToken cancellationToken)
//        {
//            try
//            {
//                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;

//                if (string.IsNullOrEmpty(companyId))
//                {
//                    return BadRequest("User session is invalid.");
//                }

//                if (string.IsNullOrEmpty(model.TrainingId) || string.IsNullOrEmpty(model.Status))
//                {
//                    return BadRequest("Training title and status are required.");
//                }

//                var training = await _unitOfWork.trainingRepository.Query()
//                    .FirstOrDefaultAsync(t => t.Id == model.TrainingId && t.CompanyId == companyId, cancellationToken);

//                if (training == null)
//                {
//                    return NotFound("Training not found.");
//                }

//                var employeeTrainings = await _unitOfWork.employeeTrainingRepository.Query()
//                    .Where(et => et.TrainingId == training.Id)
//                    .ToListAsync(cancellationToken);

//                foreach (var employeeTraining in employeeTrainings)
//                {
//                    employeeTraining.Status = model.Status;
//                    employeeTraining.Progress = model.Status == "Completed" ? 100 : 0;
//                    employeeTraining.CompletionTime = model.Status == "Completed" ? DateTime.UtcNow : (DateTime?)null;
//                    employeeTraining.DateUpdated = DateTime.UtcNow;
//                }

//                await _unitOfWork.SaveAsync(cancellationToken);

//                return Ok("Training status updated successfully.");
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"An error occurred: {ex.Message}");
//            }
//        }


//        public IActionResult DisplayFile(string fileName)
//        {
//            if (string.IsNullOrEmpty(fileName))
//            {
//                return NotFound(); // If no file name is provided
//            }

//            // Construct file path from the wwwroot/uploads directory
//            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", fileName);

//            if (System.IO.File.Exists(filePath))
//            {
//                string fileExtension = Path.GetExtension(fileName).ToLower();

//                // Check the file extension and return the appropriate MIME type
//                if (fileExtension == ".jpg" || fileExtension == ".jpeg")
//                {
//                    return File(System.IO.File.OpenRead(filePath), "image/jpeg");
//                }
//                else if (fileExtension == ".png")
//                {
//                    return File(System.IO.File.OpenRead(filePath), "image/png");
//                }
//                else if (fileExtension == ".pdf")
//                {
//                    return File(System.IO.File.OpenRead(filePath), "application/pdf");
//                }
//            }

//            return NotFound(); // If file is not found
//        }



//        [HttpGet]
//        [Route("Learning/AdminViewUserDashboard")]
//        public async Task<IActionResult> AdminViewUserDashboard(string userId, CancellationToken cancellationToken)
//        {
//            if (string.IsNullOrEmpty(userId))
//            {
//                return BadRequest("User ID is required.");
//            }

//            // Fetch user data to ensure user exists
//            var employee = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(userId, cancellationToken);
//            if (employee == null || string.IsNullOrEmpty(employee.DesignationId))
//            {
//                return NotFound("Employee or Designation not found.");
//            }

//            // Pass only required data to the view
//            ViewBag.CreatedByUserId = employee.Id;
//            ViewBag.DesignationId = employee.DesignationId;

//            return View("AdminViewUserDashboard");
//        }



















































//    }
//}
