using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office.SpreadSheetML.Y2023.MsForms;
using DocumentFormat.OpenXml.Office2010.Excel;
using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO.Learning;
using Halda.Core.DTO.LearningAdmin;
using Halda.Core.Models.Learning;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.VisualBasic.Syntax;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Newtonsoft.Json;
using NuGet.Protocol.Core.Types;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Globalization;
using System.Net.NetworkInformation;
using System.Security.Claims;
using System.Text;
using System.Threading;
using CourseDto = Halda.Core.DTO.LearningAdmin.CourseDto;
using ModuleDto = Halda.Core.DTO.LearningAdmin.ModuleDto;

namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class LearningAdminController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _env;

        public LearningAdminController(IUnitOfWork unitOfWork, IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _env = env;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Index2()
        {
            return View();
        }
        public IActionResult Course(string courseId, string task)
        {
            ViewBag.courseId = courseId;
            ViewBag.task = task;
            return View();
        }
        public IActionResult Assesment()
        {
            return View();
        }
        public IActionResult Card()
        {
            return View();
        }

        public IActionResult Expertreview()
        {
            return View();
        }
        public IActionResult LoadTrainingViewCard()
        {
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            return PartialView("_TrainingViewCard");
        }


        public async Task<IActionResult> Faq(string courseId)
        {
            var faqs = await _unitOfWork.fAQRepository.GetFAQsByCourseId(courseId);
         
            return Json(faqs);
        }

        // POST: FAQ/Save
        [HttpPost]
        public async Task<IActionResult> SaveFAQ(string question, string answer, string courseId,string faqId)
        {

            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var userId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            
            FAQ faq = new FAQ
            {
                Id = Guid.NewGuid().ToString(),
                Guid = Guid.NewGuid().ToString(),
                L_id = 111,
                Short_id = 1234,
                Course_id = courseId,
                Question = question,
                Answer = answer,
                CompanyId = companyId,
                CreatedByUserId = userId,
                DateAdded = DateTime.UtcNow,
                DateUpdated = null,
                IsDelete = false,
                Serial = null,
                UpdateByUserId = null
            };
            if (faqId != null)
            {
                faq.Id = faqId;
            }
           
            try
            {
                var savedFAQ = await _unitOfWork.fAQRepository.SaveFAQ(faq);
                return Json(new { success = true, faq = faq });
            }
            catch
            {
                return BadRequest(new { message = "Faild to ADD or Update." });
            }
  
        }

        // POST: FAQ/Delete/{id}
        [HttpPost]
        public async Task<IActionResult> DeleteFAQ(string id)
        {
            var success = await _unitOfWork.fAQRepository.DeleteFAQ(id);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> SetId(string demoid,string courseId)
        {
            try
            {
                var updatedFAQs = await _unitOfWork.fAQRepository.SetId(demoid,courseId);
                return Json(new { success = true, message = "FAQs updated successfully.", data = updatedFAQs });
            }
            catch
            {
                return BadRequest(new { message = "Failed to update FAQs." });
            }
        }

        public static int GenerateInt(int length)
        {
            if (length <= 0)
            {
                throw new ArgumentException("Length must be greater than zero.", nameof(length));
            }
            int min = (int)Math.Pow(10, length - 1);
            int max = (int)Math.Pow(10, length);
            Random random = new Random();
            return random.Next(min, max);
        }


        public class AddCourseRequest
        {
            public CourseDto Course { get; set; }
            public List<ModuleDto> Modules { get; set; }

        }

        [HttpPost("submit-course")]
        public async Task<IActionResult> SubmitCourse([FromForm] AddCourseRequest addCourseRequest,CancellationToken cancellationToken)
        {
            
            if (addCourseRequest == null)
                return BadRequest("Invalid course data");

            if (string.IsNullOrEmpty(addCourseRequest.Course.SelectedDesignation) || addCourseRequest.Course.SelectedDesignation == "null")
            {
                return BadRequest(new { message = "Please select designation" });
            }
            if (addCourseRequest.Course.Instructors == null || addCourseRequest.Course.Instructors.Count == 0)
            {
                return BadRequest(new { message = "Please select instructor" });
            }
            foreach (var module in addCourseRequest.Modules)
            {
                if (module.Materials == null || module.Materials.Count == 0)
                {
                    return BadRequest(new { message = $"Module '{module.ModuleTitle}' must contain at least one material." });
                }

                foreach (var material in module.Materials)
                {
                    if (material.MaterialType == "Reading" && material.AttachmentFile == null)
                    {
                        return BadRequest(new { message = $"Please select a file for reading material in module '{material.MaterialTitle}'." });
                    }
                }
            }

            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            var userId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            var courseDto = addCourseRequest.Course;
            List<ModuleDto> modules = addCourseRequest.Modules;
            List<EmployeeCourse> employeecourseIds = null;
            bool exists = false;
            Course course = new Course
            {
                // BaseModel Properties
                //Id = Guid.NewGuid().ToString(),
                CompanyId = companyId,
                //Serial = 1001,
                CreatedByUserId = userId,
                UpdateByUserId = userId,
                IsDelete = false,
                DateAdded = DateTime.UtcNow,
                DateUpdated = DateTime.UtcNow,

                // Course Properties
                Guid = Guid.NewGuid().ToString(),
                //L_id = 101,
                //Short_id = 1,
                Course_id = "CSE101",

                Designation_id = courseDto.SelectedDesignation,
                Title = courseDto.CourseTitle,
                Main_description = courseDto.CourseDescription,
                Completed = 0,
                Course_Type = "Internal",
                Fee = 0,
                Number_of_module = modules.Count,
                Rating = 0,
                Number_of_review = 0,
                Assessment = courseDto.AssessmentText,
                Number_of_assessment = modules.Aggregate(0, (count, module) =>
                {
                    return count + module.Materials.Count(material => material.MaterialType == "Quiz");
                })+1,
                Duration = courseDto.Duration.Value, // in hours
                Duration_unit  = courseDto.Duration?.Unit ?? "Days",
                About = courseDto.CourseDescription,
                Course_outline = courseDto.CourseContent,
                Purpose = "None",
                Platform_type = "None",
                Resource = "None",
                Link = "None",
                Course_image = courseDto.File != null ? courseDto.File : "None",
                requested = false,
                Certificate="None"
            };
            if (courseDto.courseId == "None")
            {
                course.Id = Guid.NewGuid().ToString();
            }
            else
            {
                course.Id = courseDto.courseId;
                var courseId = courseDto.courseId;
                exists = await _unitOfWork.courseRepository.CourseExistsAsync(courseDto.courseId);

                if (exists)
                {
                    var coursex = await _unitOfWork.courseRepository.GetByIdAsync(courseId, cancellationToken);
                    employeecourseIds = await _unitOfWork.employeeCourseRepository.GetEmployeeIdsByCourseIdAsync(courseId);
                    if (coursex == null)
                    {
                        return NotFound(new { message = "Course not found." });
                    }

                    // Step 2: Delete all related data (EmployeeCourse → CourseModule → CourseMaterial)
       
                    var employeeCoursesToDelete = await _unitOfWork.employeeCourseRepository.GetEmployeeIdsByCourseIdAsync(courseId);
                
                    foreach (var empCourse in employeeCoursesToDelete)
                    {
                        _unitOfWork.employeeCourseRepository.Delete(empCourse);
                    }

                    // Get Module IDs associated with the Course
               
                    var moduleIds = (await _unitOfWork.courseModuleRepository
                    .FindByCourseIdAsync(courseId, cancellationToken))
                    .Select(cm => cm.Id)
    .               ToList();

                    // Delete CourseMaterial where ModuleId matches
                    var courseMaterialsToDelete = await _unitOfWork.course_MaterialRepository
                    .FindByModuleIdsAsync(moduleIds, cancellationToken);
                    foreach (var materialx in courseMaterialsToDelete)
                    {
                        
                            await _unitOfWork.employee_Course_MaterialRepository.DeleteByEmployeeAndMaterialIdAsync(employeeId, materialx.Id);
                       
                        
                    }
                    foreach (var material in courseMaterialsToDelete)
                    {
                        _unitOfWork.course_MaterialRepository.Delete(material);
                    }

                    // Delete CourseModules related to the Course
                    var courseModulesToDelete = await _unitOfWork.courseModuleRepository.FindByCourseIdAsync(courseId, cancellationToken);
                    foreach (var module in courseModulesToDelete)
                    {
                        _unitOfWork.courseModuleRepository.Delete(module);
                    }

                    // Step 3: Delete the course itself
                    _unitOfWork.courseRepository.Delete(coursex);

                    // Save all changes
                    await _unitOfWork.SaveAsync(cancellationToken);
                }
               
            }

            //if (courseDto.File != null)
            //{
            //    Console.WriteLine("File here");
            //    course.Course_image = await UploadImage(courseDto.File); ;
            //}
            foreach(var instruct in courseDto.Instructors)
            {


                if (instruct.Contains("External#"))
                {
                    string[] parts = instruct.Split('#');

                    if (parts.Length == 3)
                    {
                        string external = parts[0];  
                        string name = parts[1];     
                        string email = parts[2];

                        CourseInstructor instructor = new CourseInstructor
                        {
                            // BaseModel Properties
                            Id = instruct,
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
                            Course_id = course.Id,
                            Instructor_id = instruct,
                            Name = name,
                            Email = email,
                            Type = "External",
                            ProfileLink = "None"
                        };

                        await _unitOfWork.courseInstructorRepository.DeleteIfExistsbymail(instructor.Course_id, email);
                        await _unitOfWork.courseInstructorRepository.AddAsync(instructor);

                    }
                }
                else
                {
                    var instructordata = await _unitOfWork.employeeRepository.GetByIdAsync(instruct,cancellationToken);
                    CourseInstructor instructor = new CourseInstructor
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
                        Course_id = course.Id,
                        Instructor_id = instruct,
                        Name = instructordata.FirstName + " " + instructordata.LastName,
                        Type = "Internal",
                        Email = "None",
                        ProfileLink ="None"
                    };
                    await _unitOfWork.courseInstructorRepository.DeleteIfExists(instructor.Course_id, instructor.Instructor_id);
                    await _unitOfWork.courseInstructorRepository.AddAsync(instructor);
                }

                
                
            }

            await _unitOfWork.courseRepository.AddAsync(course);
           // await _unitOfWork.SaveAsync(cancellationToken);

            Console.WriteLine(course);
            try
            {
                if (modules == null || !modules.Any())
                {
                    return BadRequest("Invalid module data");
                }

                var i = 0;
                foreach (var module in modules)
                {
                    CourseModule courseModule = new CourseModule
                    {

                        // BaseModel Properties
                        Id = module.Id,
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

                        Course_id = course.Id,
                        Title = module.ModuleTitle,
                        Description = module.ModuleDescription,
                        Serial = i,
                        //Duration = 60,
                        Number_of_video = module.Materials.Count(material => material.MaterialType == "Video"),
                        Number_of_Reading = module.Materials.Count(material => material.MaterialType == "Reading"),
                        Number_of_Quizze = module.Materials.Count(material => material.MaterialType == "Quiz"),
                        Number_of_Assignment = module.Materials.Count(material => material.MaterialType == "Assignment"),
                    };

                    var duration = 0;
                    foreach (var material in module.Materials)
                    {
                        CourseMaterial courseMaterial = new CourseMaterial
                        {
                            // BaseModel Properties
                            Id = material.MaterialId,
                            CompanyId = companyId,
                            //Serial = 1001,
                            CreatedByUserId = userId,
                            UpdateByUserId = userId,
                            IsDelete = false,
                            DateAdded = DateTime.UtcNow,
                            DateUpdated = DateTime.UtcNow,

                            Guid = Guid.NewGuid().ToString(),
                            I_id = 1,
                            Short_id = 100,

                            Title = material.MaterialTitle,
                            Material_type = material.MaterialType,
                            Module_id = module.Id,
                            Material_duration_in_minute = (int)material.Duration.Value,
                            
                        };

                        duration += courseMaterial.Material_duration_in_minute;

                        if (material.MaterialType == "Video")
                        {
                            courseMaterial.Video_link = material.Attachment;
                            courseMaterial.File = "None";

                        }
                        else if (material.MaterialType == "Reading")
                        {
                            courseMaterial.Video_link = "None";
                            courseMaterial.File = await UploadPdf(material.AttachmentFile);
                        }
                        else
                        {
                            courseMaterial.Video_link = "None";
                            courseMaterial.File = "None";
                        }
                        await _unitOfWork.course_MaterialRepository.AddAsync(courseMaterial);
                        //await _unitOfWork.SaveAsync(cancellationToken);
                    }

                    courseModule.Duration = duration;
                    await _unitOfWork.courseModuleRepository.AddAsync(courseModule);
                    await _unitOfWork.SaveAsync(cancellationToken);
                    i += 1;

                }
                await _unitOfWork.SaveAsync(cancellationToken);
                if (exists)
                {
                    //Assigning
                    foreach (EmployeeCourse em in employeecourseIds)
                    {
                        try
                        {
                            var moduleMaterialsList = await _unitOfWork.courseRepository.GetModuleMaterialIds(course.Id);

                            var employeeCourse = new EmployeeCourse
                            {

                                // BaseModel Properties
                                Id = em.Id,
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
                                Employee_id = em.Employee_id,
                                Course_id = course.Id,
                                Progress = em.Progress,
                                Certificate_file = em.Certificate_file,
                                Final_assessment_result = em.Final_assessment_result,
                                Rating = em.Rating,
                                Review = em.Review,
                                Profile_link = em.Profile_link,
                                Completion_Date = DateTime.UtcNow,
                                Request_status = em.Request_status,
                                Status = em.Status,
                                Remark="None",
                                qrPath="None"
                            };


                            bool existse = await _unitOfWork.employeeCourseRepository.EmployeeCourseIfNotExists(course.Id, em.Employee_id);
                            if (!existse)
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
                                        Employee_id = em.Employee_id,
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

                            //return Ok(new { moduleMaterialsList, message = "Course assigned to employee successfully." });
                        }
                        catch (Exception ex)
                        {
                            return BadRequest($"Error: {ex.Message}");
                        }
                    }
                }
                
                return Ok(new { message = "Course data saved successfully!", courseId = course.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while processing your request");
            }
           
        }


        [HttpPost("submit-assessment")]
        public async Task<IActionResult> SubmitAssessment([FromForm] AssessmentDto quizDto,CancellationToken cancellationToken)
        {
            if (quizDto == null)
                return BadRequest("Invalid quiz data");


            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            var userId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            var passmark = quizDto.PassMark;
            var CourseId = quizDto.CourseId;
            await _unitOfWork.assessmentRepository.DeleteAssessmentByCourseIdAsync(CourseId);
            int sr = 0;
            foreach (var question in quizDto.Questions)
            {
                Assessment assessment = null;

                if (question.Type == "MCQ")
                {
                    assessment = new Assessment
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
                        L_id = 1,
                        Guid = Guid.NewGuid().ToString(),
                        Short_id = 101,


                        Course_id = CourseId,
                        Module_id = "None",
                        Material_id="None",
                        Question_type = question.Type,
                        Question = question.Text,
                        Option_1 = "None",
                        Option_2 = "None",
                        Option_3 = "None",
                        Option_4 = "None",
                        Question_image = question.File,
                        Answer_image_1 = "None",
                        Answer_image_2 = "None",
                        Answer_image_3 = "None",
                        Answer_image_4 = "None",
                        point = int.Parse(question.Marks),
                        Pass_Mark = int.Parse(quizDto.PassMark),
                        Question_serial = sr,
                        time = 0
                    };

                    for (int i = 0; i < question.Options.Count; i++)
                    {
                        switch (i)
                            {
                                case 0:
                                    assessment.Option_1 = question.Options[i].OptionText;
                                    assessment.Answer_image_1 = question.Options[i].File ?? "None";
                                    break;
                                case 1:
                                    assessment.Option_2 = question.Options[i].OptionText;
                                    assessment.Answer_image_2 = question.Options[i].File ?? "None";
                                    break;
                                case 2:
                                    assessment.Option_3 = question.Options[i].OptionText;
                                    assessment.Answer_image_3 = question.Options[i].File ?? "None";
                                    break;
                                case 3:
                                    assessment.Option_4 = question.Options[i].OptionText;
                                    assessment.Answer_image_4 = question.Options[i].File ?? "None";  
                                    break;
                            }
                    }

                    // Generate the correct answer code
                    var correctCode = new char[] { '0', '0', '0', '0' };
                    for (int i = 0; i < question.Options.Count; i++)
                    {
                        if (question.Options[i].IsCorrect)
                        {
                            correctCode[i] = '1';
                        }
                    }

                    assessment.Correct_ans = new string(correctCode);
                }
                else if (question.Type == "Checkbox")
                {
                    assessment = new Assessment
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

                        L_id = 1,
                        Guid = Guid.NewGuid().ToString(),
                        Short_id = 101,


                        Course_id = CourseId,
                        Module_id = "None",
                        Material_id = "None",
                        Question_type = question.Type,
                        Question = question.Text,
                        Option_1 = "None",
                        Option_2 = "None",
                        Option_3 = "None",
                        Option_4 = "None",
                        Question_image = question.File,
                        Answer_image_1 = "None",
                        Answer_image_2 = "None",
                        Answer_image_3 = "None",
                        Answer_image_4 = "None",
                        point = int.Parse(question.Marks),
                        Pass_Mark = int.Parse(quizDto.PassMark),
                        Question_serial = sr,
                        time = 0
                    };
                    for (int i = 0; i < question.Options.Count; i++)
                    {
                        switch (i)
                        {
                            case 0:
                                assessment.Option_1 = question.Options[i].OptionText;
                                assessment.Answer_image_1 = question.Options[i].File ?? "None";
                                break;
                            case 1:
                                assessment.Option_2 = question.Options[i].OptionText;
                                assessment.Answer_image_2 = question.Options[i].File ?? "None";
                                break;
                            case 2:
                                assessment.Option_3 = question.Options[i].OptionText;
                                assessment.Answer_image_3 = question.Options[i].File ?? "None";
                                break;
                            case 3:
                                assessment.Option_4 = question.Options[i].OptionText;
                                assessment.Answer_image_4 = question.Options[i].File ?? "None";
                                break;
                        }
                    }

                    // Generate the correct answer code
                    var correctCode = new char[] { '0', '0', '0', '0' };
                    for (int i = 0; i < question.Options.Count; i++)
                    {
                        if (question.Options[i].IsCorrect)
                        {
                            correctCode[i] = '1';
                        }
                    }

                    assessment.Correct_ans = new string(correctCode);
                }
                else if (question.Type == "Short")
                {
                    assessment = new Assessment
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

                        L_id = 1,
                        Guid = Guid.NewGuid().ToString(),
                        Short_id = 101,


                        Course_id = CourseId,
                        Module_id = "None",
                        Material_id = "None",
                        Question_type = question.Type,
                        Question = question.Text,
                        Option_1 = "None",
                        Option_2 = "None",
                        Option_3 = "None",
                        Option_4 = "None",
                        Correct_ans = question.Answer,
                        Question_image = question.File,
                        Answer_image_1 = "None",
                        Answer_image_2 = "None",
                        Answer_image_3 = "None",
                        Answer_image_4 = "None",
                        point = int.Parse(question.Marks),
                        Pass_Mark = int.Parse(quizDto.PassMark),
                        Question_serial = sr,
                        time = 0
                    };
                }
                else if (question.Type == "Descriptive")
                {
                    assessment = new Assessment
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

                        L_id = 1,
                        Guid = Guid.NewGuid().ToString(),
                        Short_id = 101,


                        Course_id = CourseId,
                        Module_id = "None",
                        Material_id = "None",
                        Question_type = question.Type,
                        Question = question.Text,
                        Option_1 = "None",
                        Option_2 = "None",
                        Option_3 = "None",
                        Option_4 = "None",
                        Correct_ans = question.Answer,
                        Question_image = question.File,
                        Answer_image_1 = "None",
                        Answer_image_2 = "None",
                        Answer_image_3 = "None",
                        Answer_image_4 = "None",
                        point = int.Parse(question.Marks),
                        Pass_Mark = int.Parse(quizDto.PassMark),
                        Question_serial = sr,
                        time = 0
                    };

                }
      
                await _unitOfWork.assessmentRepository.AddAsync(assessment);
                await _unitOfWork.SaveAsync(cancellationToken);
                sr += 1;
            }

            return Ok(new { message = "Assessment data received successfully!", data = quizDto });
        }

        [HttpPost("submit-quiz")]
        public async Task<IActionResult> SubmitQuiz([FromForm] List<QuizDto> quizDtos, CancellationToken cancellationToken)
        {

            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();
            var userId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;

            if (quizDtos == null)
                return BadRequest("Invalid quiz data");

            

            foreach (var quizDto in quizDtos)
            {




                var passmark = quizDto.PassMark;
                var ModuleId = quizDto.ModuleId;
                var MaterialId = quizDto.MaterialId;

                await _unitOfWork.assessmentRepository.DeleteAssessmentByMaterialIdAsync(MaterialId);



                int sr = 0;
                foreach (var question in quizDto.Questions)
                {
                    Assessment assessment = null;
                    if (question.Type == "MCQ")
                    {
                        assessment = new Assessment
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
                            L_id = 1,
                            Guid = Guid.NewGuid().ToString(),
                            Short_id = 101,


                            Course_id = "None",
                            Module_id = ModuleId,
                            Material_id= MaterialId,
                            Question_type = question.Type,
                            Question = question.Text,
                            Option_1 = "None",
                            Option_2 = "None",
                            Option_3 = "None",
                            Option_4 = "None",
                            Question_image = question.File,
                            Answer_image_1 = "None",
                            Answer_image_2 = "None",
                            Answer_image_3 = "None",
                            Answer_image_4 = "None",
                            point = int.Parse(question.Marks),
                            Pass_Mark = int.Parse(quizDto.PassMark),
                            Question_serial = sr,
                            time = 0
                        };

                        for (int i = 0; i < question.Options.Count; i++)
                        {
                            switch (i)
                            {
                                case 0:
                                    assessment.Option_1 = question.Options[i].OptionText;
                                    assessment.Answer_image_1 = question.Options[i].File ?? "None";
                                    break;
                                case 1:
                                    assessment.Option_2 = question.Options[i].OptionText;
                                    assessment.Answer_image_2 = question.Options[i].File ?? "None";
                                    break;
                                case 2:
                                    assessment.Option_3 = question.Options[i].OptionText;
                                    assessment.Answer_image_3 = question.Options[i].File ?? "None";
                                    break;
                                case 3:
                                    assessment.Option_4 = question.Options[i].OptionText;
                                    assessment.Answer_image_4 = question.Options[i].File ?? "None";  
                                    break;
                            }
                        }

                        // Generate the correct answer code
                        var correctCode = new char[] { '0', '0', '0', '0' };
                        for (int i = 0; i < question.Options.Count; i++)
                        {
                            if (question.Options[i].IsCorrect)
                            {
                                correctCode[i] = '1';
                            }
                        }

                        assessment.Correct_ans = new string(correctCode);
                    }
                    else if (question.Type == "Checkbox")
                    {
                        assessment = new Assessment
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

                            L_id = 1,
                            Guid = Guid.NewGuid().ToString(),
                            Short_id = 101,


                            Course_id = "None",
                            Module_id = ModuleId,
                            Material_id = MaterialId,
                            Question_type = question.Type,
                            Question = question.Text,
                            Option_1 = "None",
                            Option_2 = "None",
                            Option_3 = "None",
                            Option_4 = "None",
                            Question_image = question.File,
                            Answer_image_1 = "None",
                            Answer_image_2 = "None",
                            Answer_image_3 = "None",
                            Answer_image_4 = "None",
                            point = int.Parse(question.Marks),
                            Pass_Mark = int.Parse(quizDto.PassMark),
                            Question_serial = sr,
                            time = 0
                        };
                        for (int i = 0; i < question.Options.Count; i++)
                        {
                            switch (i)
                            {
                                case 0:
                                    assessment.Option_1 = question.Options[i].OptionText;
                                    assessment.Answer_image_1 = question.Options[i].File ?? "None";
                                    break;
                                case 1:
                                    assessment.Option_2 = question.Options[i].OptionText;
                                    assessment.Answer_image_2 = question.Options[i].File ?? "None";
                                    break;
                                case 2:
                                    assessment.Option_3 = question.Options[i].OptionText;
                                    assessment.Answer_image_3 = question.Options[i].File ?? "None";
                                    break;
                                case 3:
                                    assessment.Option_4 = question.Options[i].OptionText;
                                    assessment.Answer_image_4 = question.Options[i].File ?? "None";
                                    break;
                            }
                        }

                        // Generate the correct answer code
                        var correctCode = new char[] { '0', '0', '0', '0' };
                        for (int i = 0; i < question.Options.Count; i++)
                        {
                            if (question.Options[i].IsCorrect)
                            {
                                correctCode[i] = '1';
                            }
                        }

                        assessment.Correct_ans = new string(correctCode);
                    }
                    else if (question.Type == "Short")
                    {
                        assessment = new Assessment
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

                            L_id = 1,
                            Guid = Guid.NewGuid().ToString(),
                            Short_id = 101,


                            Course_id = "None",
                            Module_id = ModuleId,
                            Material_id = MaterialId,
                            Question_type = question.Type,
                            Question = question.Text,
                            Option_1 = "None",
                            Option_2 = "None",
                            Option_3 = "None",
                            Option_4 = "None",
                            Correct_ans = question.Answer,
                            Question_image = question.File,
                            Answer_image_1 = "None",
                            Answer_image_2 = "None",
                            Answer_image_3 = "None",
                            Answer_image_4 = "None",
                            point = int.Parse(question.Marks),
                            Pass_Mark = int.Parse(quizDto.PassMark),
                            Question_serial = sr,
                            time = 0
                        };
                    }
                    else if (question.Type == "Descriptive")
                    {
                        assessment = new Assessment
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

                            L_id = 1,
                            Guid = Guid.NewGuid().ToString(),
                            Short_id = 101,


                            Course_id = "None",
                            Module_id = ModuleId,
                            Material_id = MaterialId,
                            Question_type = question.Type,
                            Question = question.Text,
                            Option_1 = "None",
                            Option_2 = "None",
                            Option_3 = "None",
                            Option_4 = "None",
                            Correct_ans = question.Answer,
                            Question_image = question.File,
                            Answer_image_1 = "None",
                            Answer_image_2 = "None",
                            Answer_image_3 = "None",
                            Answer_image_4 = "None",
                            point = int.Parse(question.Marks),
                            Pass_Mark = int.Parse(quizDto.PassMark),
                            Question_serial = sr,
                            time = 0
                        };

                    }
                    await _unitOfWork.assessmentRepository.AddAsync(assessment);
                    await _unitOfWork.SaveAsync(cancellationToken);
                    sr += 1;
                }
            }

            return Ok(new { message = "Quiz data received successfully!", data = quizDtos });
        }





        [HttpPost("submit-modules")]
        public async Task<IActionResult> SubmitModules([FromForm] List<ModuleDto> modules,CancellationToken cancellationToken)
        {
            try
            {
                if (modules == null || !modules.Any())
                {
                    return BadRequest("Invalid module data");
                }

                var i = 0;
                foreach (var module in modules)
                {
                    CourseModule courseModule = new CourseModule
                    {

                        // BaseModel Properties
                        Id = module.Id,
                        CompanyId = "2221de81-4db1-4dda-92ee-ce44dc45af83",
                        //Serial = 1001,
                        CreatedByUserId = "USER456",
                        UpdateByUserId = "USER789",
                        IsDelete = false,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,


                        Guid = Guid.NewGuid().ToString(),
                        L_id = 1,
                        Short_id = 101,
                        Course_id = "3713554f-ead8-4292-b47a-0136879eba35",
                        Title = module.ModuleTitle,
                        Description = module.ModuleDescription,
                        Serial = i,
                        Duration = 60,
                        Number_of_video = 3,
                        Number_of_Reading = 2,
                        Number_of_Quizze = 1,
                        Number_of_Assignment = 1
                    };

                    foreach(var material in module.Materials)
                    {
                        CourseMaterial courseMaterial = new CourseMaterial
                        {
                            // BaseModel Properties
                            Id = Guid.NewGuid().ToString(),
                            CompanyId = "2221de81-4db1-4dda-92ee-ce44dc45af83",
                            //Serial = 1001,
                            CreatedByUserId = "USER456",
                            UpdateByUserId = "USER789",
                            IsDelete = false,
                            DateAdded = DateTime.UtcNow,
                            DateUpdated = DateTime.UtcNow,

                            Guid = Guid.NewGuid().ToString(),
                            I_id = 1,
                            Short_id = 100,

                            Title = material.MaterialTitle,
                            Material_type = material.MaterialType,
                            Module_id = module.Id,
                            Material_duration_in_minute = 5,
                            Video_link = "http",
                            File = "filename.pdf"
                        };
                        await _unitOfWork.course_MaterialRepository.AddAsync(courseMaterial);
                        await _unitOfWork.SaveAsync(cancellationToken);
                    }

                    await _unitOfWork.courseModuleRepository.AddAsync(courseModule);
                    await _unitOfWork.SaveAsync(cancellationToken);
                    i += 1;

                }

                


                return Ok(new
                {
                    message = "Modules received successfully!",
                    data = modules
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while processing your request");
            }
        }


        [HttpGet("getdesignationdata/{designationId}")]
        public async Task<IActionResult> GetDesignationWithDepartment(string designationId)
        {
            var designation = await _unitOfWork.designationRepository.GetDesignationWithDepartmentNameById(designationId);

            if (designation == null)
            {
                return NotFound(new { message = "Designation not found." });
            }

            return Json(designation);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTimeByCourseId(string courseId,int newTime)
        {
            var isUpdated = await _unitOfWork.assessmentRepository.UpdateTimeByCourseIdAsync(courseId, newTime);

            if (!isUpdated)
            {
                return NotFound(new { message = "No assessments found for the specified Course ID." });
            }

            return Ok(new { message = "Time updated successfully." });
        }




        [HttpGet("GetAllEmployeeCourses")]
        public async Task<IActionResult> GetEmployeeCourses()
        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var result = await _unitOfWork.employeeCourseRepository.GetEmployeeCourseDetailsAsync(companyId);
            return Ok(result);
        }


        [HttpGet("GetAllEmployeeCoursesCompleted")]
        public async Task<IActionResult> GetEmployeeCoursesCompleted()
        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var result = await _unitOfWork.employeeCourseRepository.GetEmployeeCourseDetailsCompleteAsync(companyId);
            return Ok(result);
        }




        [HttpPost("upload-pdf")]
        public async Task<string> UploadPdf(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("No file provided.");
            }

            if (!Path.GetExtension(file.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Invalid file format. Only pdf files are allowed.");
            }

            var folderName = "Media/Course/Pdfs/";
            var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

            if (!Directory.Exists(pathToSave))
            {
                Directory.CreateDirectory(pathToSave);
            }

            var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(pathToSave, uniqueFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relativePath = Path.Combine(folderName, uniqueFileName);

            return relativePath;
        }



        [HttpPost("upload-image")]
        public async Task<string> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("No file provided.");
            }

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            string[] permittedExtensions = { ".jpg", ".jpeg", ".png" };

            if (string.IsNullOrEmpty(ext) || !permittedExtensions.Contains(ext))
            {
                throw new ArgumentException("Invalid file format. Only image files are allowed.");
            }

            var folderName = "Media/Course/Imgs/";
            var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

            if (!Directory.Exists(pathToSave))
            {
                Directory.CreateDirectory(pathToSave);
            }

            var uniqueFileName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(pathToSave, uniqueFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relativePath = Path.Combine(folderName, uniqueFileName);

            return relativePath;
        }




        [HttpGet("test")]
        public async Task<IActionResult> tests(IFormFile file)
        {
            return Ok(new { filePath = "Hi" });
        }







        //khaled start
        public IActionResult GetImagproduct(string fileName)
        {
            // Remove "Media/Photos/" prefix if present
            const string prefix = "Media/Photos/";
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

        [HttpGet]
        [Route("LearningAdmin/GetTrainingData")]
        public async Task<IActionResult> GetTrainingData(
    string searchQuery = "",
    int page = 1,
    int pageSize = 2000,
    CancellationToken cancellationToken = default
)
        {
            try
            {
                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
                if (companyId == null)
                    return BadRequest("User session is invalid.");

                // Build your base query (same as before)…
                var query = _unitOfWork.employeeTrainingRepository.Query()
                    .Include(et => et.Employee).ThenInclude(e => e.Designation)
                    .Include(et => et.Training)
                    .Join(_unitOfWork.employeeRepository.Query(),
                          et => et.EmployeeId,
                          e => e.Id,
                          (et, e) => new { et, e })
                    .Where(x => x.e.IsActive
                             && x.et.Training.CompanyId == companyId
                             && !x.et.IsDelete);
                // apply searchTerms filter…

                // total count
                var totalCount = await query.CountAsync(cancellationToken);

                // 1) pull recurrences for this company
                var allRecs = (await _unitOfWork.reocurrenceRepository
                    .GetReocurrencesByCompanyIdAsync(companyId))
                    .ToList();

                // 2) fetch *just* this page into memory
                var pageList = await query
                    .OrderBy(x => x.et.Training.Date)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(x => new {
                        x.et.EmployeeId,
                        x.et.TrainingId,
                        FirstName = x.e.FirstName,
                        LastName = x.e.LastName,
                        x.e.PrimaryEmail,
                        PhotoPath = x.e.PhotoPath,
                        Designation = x.e.Designation.DesigName,
                        Department = x.e.Department.DeptName,
                        TrainingTitle = x.et.Training.TrainingTitle,
                        Purpose = x.et.Training.Purpose,
                        InstructorName = _unitOfWork.employeeRepository.Query()
                           .Where(emp => emp.Id == x.et.Training.Instructor)
                           .Select(emp => $"{emp.FirstName} {emp.LastName}")
                           .FirstOrDefault()
                           ?? x.et.Training.Instructor,
                        Duration = x.et.Training.Duration,
                        Type = x.et.Training.Type,
                        Date = x.et.Training.Date,
                        Status = x.et.Status,
                        CompletionTime = x.et.CompletionTime,
                        EmployeeCode = x.e.EmployeeCode
                    })
                    .ToListAsync(cancellationToken);

                // 3) project into your final shape, joining in-memory
                var data = pageList
                    .Select(x => new {
                        x.EmployeeId,
                        x.TrainingId,
                        EmployeeName = $"{x.FirstName} {x.LastName}",
                        x.PrimaryEmail,
                        PhotoPath = x.PhotoPath ?? "/User/img/default - profile.jpg",
                        x.Designation,
                        x.Department,
                        x.TrainingTitle,
                        x.Purpose,
                        x.InstructorName,
                        x.Duration,
                        x.Type,
                        x.Date,
                        x.Status,
                        CompletionTime = x.CompletionTime ?? DateTime.MinValue,
                        x.EmployeeCode,
                        // this is now pure in-memory lookup
                        Recurrence = allRecs.FirstOrDefault(r => r.RefId == x.TrainingId)
                    })
                    .ToList();

                return Ok(new { data, count = totalCount });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while fetching training data.");
            }
        }





        [HttpGet]
        [Route("LearningAdmin/GetInstructors")]
        public async Task<IActionResult> GetInstructors(CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId(); ;

            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest("Company ID is missing.");
            }

            var employees = await _unitOfWork.employeeRepository.GetAllAsync(cancellationToken);

            //foreach (var employee in employees)
            //{
            //    Console.WriteLine($"Employee: {employee.FirstName} {employee.LastName}, CompanyId: {employee.CompanyId}");
            //}

            var filteredEmployees = employees
                .Where(e => e.CompanyId == companyId && e.IsActive)
                .Select(e => new
                {
                    Id = e.Id,
                    EmpCode=e.EmployeeCode,
                    FullName = $"{e.FirstName} {e.LastName}"
                })
                .ToList();

            //foreach (var emp in filteredEmployees)
            //{
            //    Console.WriteLine($"Id: {emp.Id}, FullName: {emp.FullName}");
            //}

            return Json(filteredEmployees);
        }

        [HttpGet]
        [Route("LearningAdmin/GetDesignation")]
        public async Task<IActionResult> GetDesignation(string instructorId, CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId(); ;

            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest("Company ID is missing.");
            }

            var employees = await _unitOfWork.employeeRepository.GetAllAsync(cancellationToken);
            var employee = employees.FirstOrDefault(e => e.Id == instructorId && e.CompanyId == companyId);

            if (employee == null)
            {
                return NotFound("Employee not found.");
            }

            var designations = await _unitOfWork.designationRepository.GetAllAsync(cancellationToken);
            var designation = designations.FirstOrDefault(d => d.Id == employee.DesignationId);

            if (designation == null)
            {
                return NotFound("Designation not found.");
            }

            return Json(new { designationName = designation.DesigName });
        }

        [HttpGet]
        [Route("LearningAdmin/GetEmployees")]
        public async Task<IActionResult> GetEmployees(CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId(); ;

            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest("Company ID is missing.");
            }

            var employees = await _unitOfWork.employeeRepository.GetAllAsync(cancellationToken);
            var designations = await _unitOfWork.designationRepository.GetAllAsync(cancellationToken);
            var department = await _unitOfWork.departmentRepository.GetAllAsync(cancellationToken);
            var filteredEmployees = employees
                .Where(e => e.CompanyId == companyId && e.IsActive)
                .Select(e => new
                {
                    id = e.Id,
                    fullName = $"{e.FirstName} {e.LastName}",
                    photopath = !string.IsNullOrEmpty(e.PhotoPath) ? e.PhotoPath : "/User/img/default - profile.jpg",
                    email = e.PrimaryEmail,
                    ecode=e.EmployeeCode,
                    department=department.FirstOrDefault(de=>de.Id==e.DepartmentId)?.DeptName??"N/A",
                    designation = designations.FirstOrDefault(d => d.Id == e.DesignationId)?.DesigName ?? "N/A"
                })
                .ToList();

            return Json(filteredEmployees);
        }

        [HttpGet]
        [Route("LearningAdmin/SearchEmployees")]
        public async Task<IActionResult> SearchEmployees(string searchText, CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest("Company ID is missing.");
            }

            // Load all employees and designations
            var employees = await _unitOfWork.employeeRepository.GetAllAsync(cancellationToken);
            var designations = await _unitOfWork.designationRepository.GetAllAsync(cancellationToken);

            // Filter employees based on search text (case-insensitive check on several fields)
            var filteredEmployees = employees
                .Where(e => e.CompanyId == companyId && e.IsActive &&
                       ((e.FirstName?.ToLower().Contains(searchText) ?? false) ||
                        (e.LastName?.ToLower().Contains(searchText) ?? false) ||
                        (e.PrimaryEmail?.ToLower().Contains(searchText) ?? false) ||
                        (e.EmployeeCode?.ToLower().Contains(searchText) ?? false) ||
                        (e.Department?.DeptName?.ToLower().Contains(searchText) ?? false) ||
                        (e.Designation?.DesigName?.ToLower().Contains(searchText) ?? false)))
                .Select(e => new
                {
                    id = e.Id,
                    fullName = $"{e.FirstName} {e.LastName}",
                    photopath = !string.IsNullOrEmpty(e.PhotoPath) ? e.PhotoPath : "/User/img/default - profile.jpg",
                    email = e.PrimaryEmail,
                    ecode = e.EmployeeCode, 
                    department = e.Department?.DeptName?? "N/A", 
                    designation = designations.FirstOrDefault(d => d.Id == e.DesignationId)?.DesigName ?? "N/A"
                })
                .ToList();

            return Json(filteredEmployees);
        }



        [HttpPost]
        [Route("LearningAdmin/CreateTraining")]
        public async Task<IActionResult> CreateTraining([FromForm] AddTrainingDTO model, CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();
            var employeeId = Request.Cookies["EmployeeId"]?.Trim();

            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(employeeId))
            {
                return BadRequest("User session is invalid.");
            }

            // Save the training image/document.
            string imgPath = string.Empty;
            if (model.Document != null)
            {
                try
                {
                    imgPath = await SaveDocumentAsyncs(model.Document);
                }
                catch (Exception ex)
                {
                    return BadRequest($"Error saving document: {ex.Message}");
                }
            }

            // Process external instructor image if provided.
            string externalInstructorImgPath = string.Empty;
            if (model.ExternalInstructorImage != null)
            {
                try
                {
                    externalInstructorImgPath = await SaveExternalInstructorImage(model.ExternalInstructorImage, cancellationToken);
                }
                catch (Exception ex)
                {
                    return BadRequest($"Error saving external instructor image: {ex.Message}");
                }
            }

            // Convert duration to hours based on the given unit.
            int durationInHours = 0;
            switch (model.DurationUnit?.ToLower())
            {
                case "minute":
                    durationInHours = (int)Math.Round(model.Duration / 60.0);
                    break;
                case "hour":
                    durationInHours = model.Duration;
                    break;
                case "day":
                    durationInHours = model.Duration * 24;
                    break;
                case "week":
                    durationInHours = model.Duration * 24 * 7;
                    break;
                case "months":
                    durationInHours = model.Duration * 24 * 30;
                    break;
                default:
                    durationInHours = model.Duration; // Default assume hour if none provided
                    break;
            }

            // If the Instructor string indicates an external instructor and an image was uploaded,
            // then update the instructor string to append the external image file name.
            if (!string.IsNullOrEmpty(model.Instructor) && model.Instructor.StartsWith("OUT_") &&
                !string.IsNullOrEmpty(externalInstructorImgPath))
            {
                // It might already include the file name from the client, but you can replace it
                // with the file name generated/stored by the server if needed.
                string externalImageName = Path.GetFileName(externalInstructorImgPath);
                // Here we assume that the original string did not include an underscore for image.
                model.Instructor = model.Instructor + "_" + externalImageName;
            }

            var training = new Training
            {
                CompanyId = companyId,
                CreatedByUserId = employeeId,
                TrainingTitle = model.TrainingTitle,
                Purpose = model.Purpose,
                Duration = durationInHours,
                Date = model.Date.ToUniversalTime(),
                Message = model.Message,
                Instructor = model.Instructor,
                Designation = model.Designation,
                Type = model.Type,
                ImgPath = imgPath,
                DateAdded = DateTime.UtcNow,
                DateUpdated = DateTime.UtcNow,
            };

            await _unitOfWork.trainingRepository.AddAsync(training, cancellationToken);

            if (model.SelectedEmployeeIds != null && model.SelectedEmployeeIds.Any())
            {
                var employeeTrainings = model.SelectedEmployeeIds.Select(empId => new EmployeeTraining
                {
                    EmployeeId = empId,
                    TrainingId = training.Id,
                    Progress = 5,
                    Status = "Ongoing",
                    //Summary = model.Message,
                    Rating = 0,
                    Certificate = null,
                    CompletionTime = null,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = DateTime.UtcNow,
                }).ToList();

                await _unitOfWork.employeeTrainingRepository.AddRangeAsync(employeeTrainings, cancellationToken);
                await _unitOfWork.SaveAsync(cancellationToken);
            }

            if (!string.IsNullOrWhiteSpace(model.RecurrenceDataJson))
            {
                // 1) Deserialize into your Reocurrence entity
                var rec = JsonConvert.DeserializeObject<Reocurrence>(model.RecurrenceDataJson)!;

                // 2) Ensure any dates from the client are marked as UTC
                rec.StartFrom = DateTime.SpecifyKind(rec.StartFrom, DateTimeKind.Utc);
                if (rec.OnDate != default)
                    rec.OnDate = DateTime.SpecifyKind(rec.OnDate, DateTimeKind.Utc);

                // 3) Stamp your metadata
                rec.DateAdded = DateTime.UtcNow;
                rec.DateUpdated = DateTime.UtcNow;
                rec.Typefor = "training";
                rec.RefId = training.Id;
                rec.CompanyId = companyId;

                // 4) Persist via your AddOrUpdate
                await _unitOfWork.reocurrenceRepository.AddOrUpdateRecurrenceAsync(rec);
            }



            return Ok("Training created successfully!");
        }

        private async Task<string> SaveExternalInstructorImage(IFormFile file, CancellationToken cancellationToken)
        {
            // Determine the folder path (adjust as necessary for your project structure)
            string folderName = Path.Combine("Media", "Photos");
            string folderPath = Path.Combine(_env.ContentRootPath, folderName);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // You can either use the original file name or generate a unique one.
            // For now we use the original file name.
            string fileName = Path.GetFileName(file.FileName);
            string filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }

            // Return the relative path or file name as needed.
            return Path.Combine(folderName, fileName);
        }





        [HttpGet]
        public async Task<IActionResult> GetCoureseInstructors(string courseId)
        {
            var instructors = await _unitOfWork.courseInstructorRepository.GetInstructorsByCourseId(courseId);

            if (instructors == null || !instructors.Any())
            {
                return NotFound("No external instructors found for the given course ID.");
            }

            return Json(instructors); // Assuming you want to return a View
        }



        private async Task<string> SaveDocumentAsyncs(IFormFile document)
        {
            if (document == null || document.Length == 0)
                throw new Exception("Invalid document.");

            var uploadFolder = Path.Combine(_env.ContentRootPath, "Media", "Training");
            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            var fileName = Guid.NewGuid() + Path.GetExtension(document.FileName);
            var filePath = Path.Combine(uploadFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await document.CopyToAsync(stream);
            }

            // Return relative path for database storage
            return Path.Combine("Media", "Training", fileName).Replace("\\", "/");
        }

        public IActionResult GetImagproductCourse(string fileName)
        {
            // Remove "Media/Photos/" prefix if present
            const string prefix = "Media/Course/Imgs/";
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
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Media", "Course", "Imgs", fileName);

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

                var allowedExtensions = new[] { ".jpg", ".png", ".pdf", ".docx" };
                var extension = Path.GetExtension(document.FileName).ToLower();
                if (!allowedExtensions.Contains(extension))
                {
                    throw new InvalidOperationException("Invalid file type. Only .jpg, .png, .pdf, and .docx are allowed.");
                }

                var uploadsFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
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
        [Route("LearningAdmin/UpdateTraining")]
        public async Task<IActionResult> UpdateTraining([FromForm] UpdateTrainingDTO model, CancellationToken cancellationToken)
        {
            try
            {
                // 1) Get company context
                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
                if (string.IsNullOrEmpty(companyId))
                    return BadRequest("User session is invalid.");

                // 2) Load the existing training
                var training = await _unitOfWork.trainingRepository.Query()
                    .FirstOrDefaultAsync(t => t.Id == model.Id && t.CompanyId == companyId, cancellationToken);
                if (training == null)
                    return NotFound("Training not found.");

                // 3) Must have at least one employee assigned
                if (model.AssignedEmployeeIds == null || !model.AssignedEmployeeIds.Any())
                    return BadRequest("Need to reconfirm the employees selected");

                // 4) Convert raw duration + unit into total hours
                int raw = model.Duration;
                string unit = model.DurationUnit.ToLower();
                int durationInHours;
                switch (unit)
                {
                    case "minute":
                        durationInHours = (int)Math.Ceiling(raw / 60.0);
                        break;
                    case "day":
                        durationInHours = raw * 24;
                        break;
                    case "week":
                        durationInHours = raw * 7 * 24;
                        break;
                    case "month":
                        durationInHours = raw * 30 * 24;
                        break;
                    default: // "hour"
                        durationInHours = raw;
                        break;
                }

                // 5) Update training fields
                training.TrainingTitle = model.TrainingTitle;
                training.Purpose = model.Purpose;
                training.Duration = durationInHours;
                training.Date = model.Date.ToUniversalTime();
                training.Message = model.Message;
                training.Type = model.Type;
                training.DateUpdated = DateTime.UtcNow;

                // 6) Instructor logic (external vs internal)
                if (!string.IsNullOrEmpty(model.Instructor) && model.Instructor.StartsWith("OUT_"))
                {
                    // Build external-instructor string if you have extra fields
                    training.Instructor = $"OUT_{model.ExternalInstructorName}_{model.ExternalInstructorEmail}_{model.ExternalInstructorLinkedIn}";
                    if (model.ExternalInstructorPhoto != null)
                    {
                        // Save new photo and append filename
                        var photoPath = await SaveExternalInstructorImage(model.ExternalInstructorPhoto, cancellationToken);
                        training.Instructor += $"_{Path.GetFileName(photoPath)}";
                    }
                }
                else
                {
                    training.Instructor = model.Instructor;
                }

                // 7) Sync EmployeeTraining assignments
                var existing = await _unitOfWork.employeeTrainingRepository.Query()
                    .Where(et => et.TrainingId == training.Id && et.CompanyId == companyId)
                    .ToListAsync(cancellationToken);

                var existingIds = existing.Select(e => e.EmployeeId).ToHashSet();
                // to add:
                var toAdd = model.AssignedEmployeeIds
                    .Where(id => !existingIds.Contains(id))
                    .Select(id => new EmployeeTraining
                    {
                        TrainingId = training.Id,
                        EmployeeId = id,
                        CompanyId = companyId,
                        Status = "Ongoing",
                        Progress = 0,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow
                    }).ToList();
                // to remove:
                var toRemove = existing.Where(e => !model.AssignedEmployeeIds.Contains(e.EmployeeId)).ToList();

                if (toAdd.Any())
                    await _unitOfWork.employeeTrainingRepository.AddRangeAsync(toAdd, cancellationToken);
                if (toRemove.Any())
                    _unitOfWork.employeeTrainingRepository.RemoveRange(toRemove);

                // 8) Persist all changes
                _unitOfWork.trainingRepository.Update(training);


                await _unitOfWork.SaveAsync(cancellationToken);

                if (!string.IsNullOrWhiteSpace(model.RecurrenceDataJson))
                {
                    // Deserialize directly into your entity class
                    var rec = JsonConvert.DeserializeObject<Reocurrence>(model.RecurrenceDataJson)!;

                    // Ensure UTC kinds
                    rec.StartFrom = DateTime.SpecifyKind(rec.StartFrom, DateTimeKind.Utc);
                    if (rec.OnDate != default)
                        rec.OnDate = DateTime.SpecifyKind(rec.OnDate, DateTimeKind.Utc);

                    // Link metadata
                    rec.RefId = training.Id;
                    rec.CompanyId = companyId;
                    rec.Typefor = "training";
                    rec.DateUpdated = DateTime.UtcNow;

                    // Use your repository helper to add or update
                    await _unitOfWork.reocurrenceRepository.AddOrUpdateRecurrenceAsync(rec);
                    await _unitOfWork.SaveAsync(cancellationToken);
                }

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }


        [HttpGet]
        [Route("LearningAdmin/GetAssignedEmployees/{trainingId}")]
        public async Task<IActionResult> GetAssignedEmployees(string trainingId, CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest("User session is invalid.");
                }

                var assignedEmployees = await _unitOfWork.employeeTrainingRepository.Query()
                    .Where(et => et.TrainingId == trainingId && et.CompanyId == companyId && !et.IsDelete)
                    .Select(et => new
                    {
                        et.EmployeeId,
                        et.Status,
                        et.Progress
                    })
                    .ToListAsync(cancellationToken);

                return Ok(assignedEmployees);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpPost]
        [Route("LearningAdmin/UpdateEmployeeAssignments")]
        public async Task<IActionResult> UpdateEmployeeAssignments([FromBody] UpdateEmployeeAssignmentsDTO model, CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest("User session is invalid.");
                }

                if (string.IsNullOrEmpty(model.TrainingId) || model.AssignedEmployeeIds == null)
                {
                    return BadRequest("Training ID and assigned employees are required.");
                }

                // Fetch existing assignments for the training
                var existingAssignments = await _unitOfWork.employeeTrainingRepository.Query()
                    .Where(et => et.TrainingId == model.TrainingId && et.CompanyId == companyId)
                    .ToListAsync(cancellationToken);

                var existingEmployeeIds = existingAssignments.Select(ea => ea.EmployeeId).ToHashSet();

                // Determine new assignments to add
                var toAdd = new List<EmployeeTraining>();

                foreach (var empId in model.AssignedEmployeeIds)
                {
                    var existing = existingAssignments.FirstOrDefault(x => x.EmployeeId == empId);
                    if (existing == null)
                    {
                        toAdd.Add(new EmployeeTraining
                        {
                            TrainingId = model.TrainingId,
                            EmployeeId = empId,
                            CompanyId = companyId,
                            Progress = 0,
                            Status = "Ongoing",
                            IsDelete = false,
                            DateAdded = DateTime.UtcNow,
                            DateUpdated = DateTime.UtcNow
                        });
                    }
                    else if (existing.IsDelete) // 🔁 previously deleted
                    {
                        existing.IsDelete = false;
                        existing.DateUpdated = DateTime.UtcNow;
                    }
                }


                // Determine assignments to remove
                var toRemove = existingAssignments
                    .Where(ea => !model.AssignedEmployeeIds.Contains(ea.EmployeeId))
                    .ToList();

                if (toAdd.Any())
                {
                    await _unitOfWork.employeeTrainingRepository.AddRangeAsync(toAdd, cancellationToken);
                }

                if (toRemove.Any())
                {
                    _unitOfWork.employeeTrainingRepository.RemoveRange(toRemove);
                }

                // Save changes
                await _unitOfWork.SaveAsync(cancellationToken);

                return Ok("Employee assignments updated successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        

        [HttpPost]
        [Route("LearningAdmin/DeleteEmployeeTraining")]
        public async Task<IActionResult> DeleteEmployeeTraining([FromBody] DeleteEmployeeTrainingDTO payload, CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;

                if (string.IsNullOrEmpty(payload.EmployeeId) || string.IsNullOrEmpty(payload.TrainingId) || string.IsNullOrEmpty(companyId))
                {
                    return BadRequest("Invalid Employee ID, Training ID, or Company session.");
                }

                // Fetch the EmployeeTraining record
                var employeeTraining = await _unitOfWork.employeeTrainingRepository.Query()
                    .FirstOrDefaultAsync(et => et.EmployeeId == payload.EmployeeId
                                                && et.TrainingId == payload.TrainingId
                                                && et.Training.CompanyId == companyId,
                                          cancellationToken);

                if (employeeTraining == null)
                {
                    return NotFound("Employee training record not found.");
                }

                // Update the record's IsDelete flag instead of deleting it
                employeeTraining.IsDelete = true;
                _unitOfWork.employeeTrainingRepository.Update(employeeTraining);
                await _unitOfWork.SaveAsync(cancellationToken);

                return Ok("Employee training record updated successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }



        private async Task<string> SaveImageAsync(IFormFile image, CancellationToken cancellationToken)
        {
            var filePath = Path.Combine("/", image.FileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(stream, cancellationToken);
            }
            return filePath;
        }

        // DTO for Employee Course
        public class EmployeeCourseDto
        {
            public string CourseId { get; set; }
            public string EmployeeId { get; set; }
            public double Progress { get; set; }
            public string Status { get; set; }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployee(CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId(); ;

            var employees = await _unitOfWork.employeeRepository.GetAllAsync(cancellationToken);
            var filteredEmployees = employees
                .Where(e => e.CompanyId == companyId)
                .Select(e => new
                {
                    Id = e.Id.ToString(),
                    FullName = $"{e.FirstName} {e.LastName}",
                    DesignationId = e.DesignationId.ToString()
                })
                .ToList();

            return Json(filteredEmployees);
        }

        [HttpGet]
        public async Task<IActionResult> GetDesignationByid(string designationId, CancellationToken cancellationToken)
        {
            var designation = await _unitOfWork.designationRepository.GetByIdAsync(designationId, cancellationToken);
            if (designation == null)
            {
                return NotFound();
            }

            return Json(new { Designation = designation.DesigName });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateRequestStatus(string cid, string eid, string newStatus,string Remark)
        {
            if (Remark == null)
            {
                Remark = "None";
            }
            bool isUpdated = await _unitOfWork.employeeCourseRepository.UpdateCourseRequestStatusAsync(cid, eid, newStatus,Remark);

            if (isUpdated)
            {
                return Ok("Request status updated successfully.");
            }
            else
            {
                return NotFound("Course or Employee not found.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCoursesByRequestStatus(string searchQuery = "")
        {
            var comid = User.GetCompanyId();
            if (string.IsNullOrEmpty(comid))
            {
                return BadRequest("Invalid Company ID.");
            }

            string[] statuses = { "None" };

            // **Pass the searchQuery to the repository**
            var courses = await _unitOfWork.employeeCourseRepository.GetEmployeeCoursesByRequestStatusAsync(statuses, comid, searchQuery);

            if (courses == null || !courses.Any())
            {
                return Ok(new List<object>());
            }

            return Ok(courses);
        }


        public async Task<IActionResult> GetEmployeeByCourse(string courseId)
        {
            if (string.IsNullOrEmpty(courseId))
            {
                return BadRequest("Course ID and Employee ID must be provided.");
            }

            var employee = await _unitOfWork.employeeRepository.GetEmployeesByCourseIdAsync(courseId);

            if (employee == null)
            {
                return NotFound("Employee or Course not found.");
            }

            return Json(employee); // Pass employee data to the view
        }


        [HttpGet]
        [Route("LearningAdmin/GetTrainingDataById/{id}")]
        public async Task<IActionResult> GetTrainingDataById(string id, CancellationToken cancellationToken)
        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            if (string.IsNullOrEmpty(companyId))
                return BadRequest("User session is invalid.");

            // 1) Load the training + assigned employees
            var training = await _unitOfWork.trainingRepository.Query()
                .Where(t => t.Id == id && t.CompanyId == companyId)
                .Select(t => new
                {
                    t.Id,
                    t.TrainingTitle,
                    t.Purpose,
                    t.Duration,
                    t.Date,
                    t.Instructor,
                    t.Message,
                    t.Type,
                    AssignedEmployees = _unitOfWork.employeeTrainingRepository.Query()
                        .Where(et => et.TrainingId == t.Id && !et.IsDelete)
                        .Select(et => new
                        {
                            et.EmployeeId,
                            EmployeeName = et.Employee.FirstName + " " + et.Employee.LastName,
                            PhotoPath = et.Employee.PhotoPath ?? "/User/img/default - profile.jpg",
                            et.IsDelete,
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (training == null)
                return NotFound("Training not found.");

            // 2) Now fetch any matching recurrence row from your separate table
            //    using the repo method you already have (GetAllAsync)
            var allRecs = await _unitOfWork.reocurrenceRepository.GetAllAsync(cancellationToken);
            var recEntity = allRecs
                .FirstOrDefault(r => r.RefId == id && r.CompanyId == companyId);

            // 3) Project into the same shape your JS expects
            var recurrence = recEntity == null
                ? null
                : new
                {
                    recEntity.EveryValue,
                    recEntity.EveryUnit,
                    recEntity.RepeatOn,
                    recEntity.RepeatDate,
                    recEntity.RepeatDay,
                    recEntity.Repeatvalue,
                    // ensure yyyy-MM-dd format so your $('#startFrom').val() works
                    StartFrom = recEntity.StartFrom.ToString("yyyy-MM-dd"),
                    recEntity.EndType,
                    OnDate = recEntity.OnDate.ToString("yyyy-MM-dd"),
                    recEntity.AfterTimes
                };

            // 4) Return the merged object
            return Ok(new
            {
                training.Id,
                training.TrainingTitle,
                training.Purpose,
                training.Duration,
                training.Date,
                training.Instructor,
                training.Message,
                training.Type,
                assignedEmployees = training.AssignedEmployees,
                recurrence
            });
        }

        [HttpGet]
        [Route("LearningAdmin/GetInstructorsUpdate")]
        public async Task<IActionResult> GetInstructorsUpdate(CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId(); ;

            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest("Company ID is missing.");
            }

            var employees = await _unitOfWork.employeeRepository.GetAllAsync(cancellationToken);

            //foreach (var employee in employees)
            //{
            //    Console.WriteLine($"Employee: {employee.FirstName} {employee.LastName}, CompanyId: {employee.CompanyId}");
            //}

            var filteredEmployees = employees
                .Where(e => e.CompanyId == companyId)
                .Select(e => new
                {
                    Id = e.Id,
                    EmpCode=e.EmployeeCode,
                    FullName = $"{e.FirstName} {e.LastName}"
                })
                .ToList();

            //foreach (var emp in filteredEmployees)
            //{
            //    Console.WriteLine($"Id: {emp.Id}, FullName: {emp.FullName}");
            //}

            return Json(filteredEmployees);
        }

        [HttpGet]
        [Route("LearningAdmin/GetDesignationUpdate")]
        public async Task<IActionResult> GetDesignationUpdate(string instructorId, CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId(); ;

            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest("Company ID is missing.");
            }

            var employees = await _unitOfWork.employeeRepository.GetAllAsync(cancellationToken);
            var employee = employees.FirstOrDefault(e => e.Id == instructorId && e.CompanyId == companyId);

            if (employee == null)
            {
                return NotFound("Employee not found.");
            }

            var designations = await _unitOfWork.designationRepository.GetAllAsync(cancellationToken);
            var designation = designations.FirstOrDefault(d => d.Id == employee.DesignationId);

            if (designation == null)
            {
                return NotFound("Designation not found.");
            }

            return Json(new { designationName = designation.DesigName });
        }

        [HttpGet]
        [Route("LearningAdmin/GetEmployeesUpdate")]
        public async Task<IActionResult> GetEmployeesUpdate(CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId(); ;

            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest("Company ID is missing.");
            }

            var employees = await _unitOfWork.employeeRepository.GetAllAsync(cancellationToken);
            var filteredEmployees = employees
                .Where(e => e.CompanyId == companyId)
                .Select(e => new
                {
                    id = e.Id,
                    primaryemail = e.PrimaryEmail,
                    photopath = e.PhotoPath ?? "/User/img/default - profile.jpg"
                })
                .ToList();

            return Json(filteredEmployees);
        }

        [HttpPost]
        [Route("LearningAdmin/UpdateTrainingStatusByID")]
        public async Task<IActionResult> UpdateTrainingStatusByID([FromBody] UpdateTrainingStatusDTO model, CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest("User session is invalid.");
                }

                if (string.IsNullOrEmpty(model.TrainingId) || string.IsNullOrEmpty(model.Status))
                {
                    return BadRequest("Training title and status are required.");
                }

                var training = await _unitOfWork.trainingRepository.Query()
                    .FirstOrDefaultAsync(t => t.Id == model.TrainingId && t.CompanyId == companyId, cancellationToken);

                if (training == null)
                {
                    return NotFound("Training not found.");
                }

                var employeeTrainings = await _unitOfWork.employeeTrainingRepository.Query()
                    .Where(et => et.TrainingId == training.Id)
                    .ToListAsync(cancellationToken);

                foreach (var employeeTraining in employeeTrainings)
                {
                    employeeTraining.Status = model.Status;
                    employeeTraining.Progress = model.Status == "Completed" ? 100 : 0;
                    employeeTraining.CompletionTime = model.Status == "Completed" ? DateTime.UtcNow : (DateTime?)null;
                    employeeTraining.DateUpdated = DateTime.UtcNow;
                }

                await _unitOfWork.SaveAsync(cancellationToken);

                return Ok("Training status updated successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        public IActionResult DisplayFile(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return NotFound(); // If no file name is provided
            }

            // Construct file path from the wwwroot/uploads directory
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "", "", fileName);

            if (System.IO.File.Exists(filePath))
            {
                string fileExtension = Path.GetExtension(fileName).ToLower();

                // Check the file extension and return the appropriate MIME type
                if (fileExtension == ".jpg" || fileExtension == ".jpeg")
                {
                    return File(System.IO.File.OpenRead(filePath), "image/jpeg");
                }
                else if (fileExtension == ".png")
                {
                    return File(System.IO.File.OpenRead(filePath), "image/png");
                }
                else if (fileExtension == ".pdf")
                {
                    return File(System.IO.File.OpenRead(filePath), "application/pdf");
                }
            }

            return NotFound(); // If file is not found
        }

        [HttpGet]
        [Route("LearningAdmin/AdminViewUserDashboard")]
        public async Task<IActionResult> AdminViewUserDashboard(string userId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return BadRequest("User ID is required.");
            }

            // Fetch user data to ensure user exists
            var employee = await _unitOfWork.employeeRepository.GetEmployeeDataAsync(userId, cancellationToken);
            if (employee == null || string.IsNullOrEmpty(employee.DesignationId))
            {
                return NotFound("Employee or Designation not found.");
            }

            // Pass only required data to the view
            ViewBag.UserId = employee.Id;
            ViewBag.DesignationId = employee.DesignationId;

            return View("AdminViewUserDashboard");
        }

        [HttpGet]
        [Route("/LearningAdmin/GetAllCourses")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllCourses(string? designationId = null, CancellationToken cancellationToken = default)
        {

            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            try
            {
                var courses = await _unitOfWork.courseRepository.GetAllCoursesAsync(companyId,cancellationToken);

                if (courses == null || !courses.Any())
                {
                    return NotFound(new { message = "No courses found in the database." });
                }

                courses = courses.Where(c => !c.IsDelete).ToList();

                // Filter by Designation ID if provided
                if (!string.IsNullOrEmpty(designationId))
                {
                    courses = courses.Where(c => c.Designation_id == designationId).ToList();
                }

                var result = courses.Select(c => new
                {
                    Id = c.Id,
                    Title = c.Title,
                    Course_Type = c.Course_Type,
                    Purpose = c.Purpose,
                    Description = c.Main_description,
                    Designation_id = c.Designation_id,
                    Outline = c.Course_outline,
                    Link = c.Link,

                    Rating = c.Rating,
                    Reviews = c.Number_of_review,
                    Number_of_module = c.Number_of_module,
                    Duration = c.Duration,
                    Duration_unit = c.Duration_unit,
                    Course_image = !string.IsNullOrEmpty(c.Course_image) && c.Course_image.Trim() != ""
                        ? c.Course_image
                        : "/User/img/defaultcourse.jpg",

                    Assessment = c.Assessment ?? "N/A",
                    About = c.About ?? "N/A"
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching courses: {ex.Message}");
                return StatusCode(500, new { message = "An error occurred while fetching courses.", error = ex.Message });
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

        [HttpGet]
        [Route("Media/Course/{filename}")]
        public IActionResult GetCourseImage(string filename)
        {
            var imagePath = Path.Combine(_env.ContentRootPath, "Media", "Course", "Imgs", filename);

            if (!System.IO.File.Exists(imagePath))
            {
                return NotFound();
            }

            return PhysicalFile(imagePath, "image/jpeg");
        }

        [HttpGet]
        [Route("LearningAdmin/GetDesignations/{departmentId}")]
        public async Task<IActionResult> GetDesignations(string departmentId)
        {
            var companyId = User.GetCompanyId();

            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest("Company ID is required.");
            }

            if (string.IsNullOrEmpty(departmentId))
            {
                return BadRequest("Department ID is required.");
            }

            var designations = await _unitOfWork.designationRepository.Query()
                .Where(d => d.CompanyId == companyId && d.DepartmentId == departmentId)
                .Select(d => new { Id = d.Id, Name = d.DesigName })
                .ToListAsync();

            return Ok(designations);
        }


        [HttpGet]
        [Route("LearningAdmin/GetDepartments")]
        public async Task<IActionResult> GetDepartments(CancellationToken cancellationToken)
        {
            var companyId = User.GetCompanyId();

            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest("Company ID is required.");
            }

            var departments = await _unitOfWork.departmentRepository.GetAllAsync(companyId, cancellationToken);

            var result = departments.Select(d => new { Id = d.Id, Name = d.DeptName }).ToList();

            return Ok(result);
        }



        [HttpPost]
        public async Task<IActionResult> DeleteCourse([FromBody] string courseId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(courseId))
            {
                return BadRequest(new { message = "Invalid Course ID." });
            }

            // Step 1: Find the course
            var course = await _unitOfWork.courseRepository.GetByIdAsync(courseId, cancellationToken);
            if (course == null)
            {
                return NotFound(new { message = "Course not found." });
            }


            // Delete EmployeeCourse entries related to the Course
            var employeeCoursesToDelete = await _unitOfWork.employeeCourseRepository.GetEmployeeIdsByCourseIdAsync(courseId);
            foreach (var empCourse in employeeCoursesToDelete)
            {
                empCourse.IsDelete = true;
                //_unitOfWork.employeeCourseRepository.Delete(empCourse);
            }

            // Get Module IDs associated with the Course
            var moduleIds = (await _unitOfWork.courseModuleRepository
                    .FindByCourseIdAsync(courseId, cancellationToken))
                    .Select(cm => cm.Id)
                    .ToList();

            // Delete CourseMaterial where ModuleId matches
            var courseMaterialsToDelete = await _unitOfWork.course_MaterialRepository
                    .FindByModuleIdsAsync(moduleIds, cancellationToken);
            foreach (var material in courseMaterialsToDelete)
            {
                material.IsDelete = true;
                //_unitOfWork.course_MaterialRepository.Delete(material);
            }

            // Delete CourseModules related to the Course
            var courseModulesToDelete = await _unitOfWork.courseModuleRepository.FindByCourseIdAsync(courseId, cancellationToken);
            foreach (var module in courseModulesToDelete)
            {
                module.IsDelete = true;
                //_unitOfWork.courseModuleRepository.Delete(module);
            }

            // Step 3: Delete the course itself
            course.IsDelete = true;
            //_unitOfWork.courseRepository.Delete(course);

            // Save all changes
            await _unitOfWork.SaveAsync(cancellationToken);

            return Ok(new { message = "Course deleted successfully." });
        }



        [HttpGet]
        public async Task<IActionResult> GetTrainingStatusCounts()
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest("Invalid Company ID.");
            }

            // Fetch all non-deleted training IDs for the company.
            var trainingIds = await _unitOfWork.trainingRepository.GetTrainingIdsByCompanyAsync(companyId);
            var totalCourses = await _unitOfWork.courseRepository.Query()
                .AsNoTracking()                                      // ← don’t track these entities
                .CountAsync(c => c.CompanyId == companyId            // ← you can even pass the predicate here
                          && !c.IsDelete && c.requested==false);
            
            // Get distinct counts for the specified statuses
            var ongoingCount = await _unitOfWork.employeeTrainingRepository.CountByStatusAsync(trainingIds, "Ongoing");
            var completedCount = await _unitOfWork.employeeTrainingRepository.CountByStatusAsync(trainingIds, "Completed");

            var allEnrollments = await _unitOfWork.employeeCourseRepository
                .GetEmployeeCoursesByStatusAsync(companyId);

            var enrolledDistinctCount = allEnrollments
                .Where(ec => ec.Status == "Ongoing" || ec.Status == "Completed")
                .Select(ec => ec.Course_id)
                .Distinct()
                .Count();

            return Ok(new { ongoing = ongoingCount, completed = completedCount, totalCourses, enrolledCourses= enrolledDistinctCount });
        }



        public async Task<IActionResult> GetCoursesByStatusCompleted()
        {
            var comid = User.GetCompanyId(); ;
            string[] statuses = { "Completed" };
            var courses = await _unitOfWork.employeeCourseRepository.GetEmployeeCoursesByStatusAsync(statuses, comid);

            //if (courses == null || !courses.Any())
            //{
            //    return NoContent();
            //}
            return Ok(courses);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteEmployeeCourse(string employeeId, string courseId, CancellationToken cancellationToken)
        {
            try
            {
                employeeId = Request.Cookies["EmployeeId"]?.Trim();
                var result = await _unitOfWork.employeeCourseRepository.DeleteEmployeeCourseAsync(employeeId, courseId);
                if (result)
                {
                    return Ok(new { message = "EmployeeCourse and related CourseModuleStatus deleted successfully." });
                }
                else
                {
                    return NotFound(new { message = "EmployeeCourse not found for the provided EmployeeId and CourseId." });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"An error occurred while deleting: {ex.Message}" });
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
                currency = country?.CurrencySymbol ?? "Tk"
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetCompanyLogo()
        {
            // Retrieve the current user's claims identity.
            var identity = User.Identity as ClaimsIdentity;
            var companyId = identity?.FindFirst("CompanyId")?.Value;

            if (string.IsNullOrEmpty(companyId))
                return NotFound("Company ID not found");

            // Retrieve company information based on the company ID.
            var company = await _unitOfWork.companyRepository.GetCompanyByIdAsync(companyId, CancellationToken.None);
            if (company == null || string.IsNullOrEmpty(company.LogoImagePath))
                return NotFound("Logo not found");

            // Avoid duplication issues by extracting just the filename.
            var logoFileName = Path.GetFileName(company.LogoImagePath);
            var logoRelativePath = Path.Combine("Media", "CompanyLogos", logoFileName);
            var logoFullPath = Path.Combine(_env.WebRootPath, logoRelativePath);

            if (!System.IO.File.Exists(logoFullPath))
                return NotFound("Logo file not found");

            // Convert the image file to a byte array.
            byte[] imageBytes = await System.IO.File.ReadAllBytesAsync(logoFullPath);
            // Convert the byte array to a Base64 string.
            var base64Image = Convert.ToBase64String(imageBytes);

            return Json(new { base64Image });
        }

        [HttpPost]
        public async Task<IActionResult> SaveCertificateImages(IFormFile signature, IFormFile background, IFormFile seal)
        {
            try
            {
                // Retrieve the company ID from the authenticated user's claims.
                var identity = User.Identity as ClaimsIdentity;
                var companyId = identity?.FindFirst("CompanyId")?.Value;
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID not found in identity." });
                }

                var uploadPath = Path.Combine(_env.WebRootPath, "User");
                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                if (signature != null && signature.Length > 0)
                {
                    var signatureFileName = $"signature_{companyId}.png";
                    var signaturePath = Path.Combine(uploadPath, signatureFileName);
                    using (var stream = new FileStream(signaturePath, FileMode.Create))
                    {
                        await signature.CopyToAsync(stream);
                    }
                }

                if (background != null && background.Length > 0)
                {
                    var backgroundFileName = $"certificate_{companyId}.png";
                    var backgroundPath = Path.Combine(uploadPath, backgroundFileName);
                    using (var stream = new FileStream(backgroundPath, FileMode.Create))
                    {
                        await background.CopyToAsync(stream);
                    }
                }

                if (seal != null && seal.Length > 0)
                {
                    var sealFileName = $"seal_{companyId}.png";
                    var sealPath = Path.Combine(uploadPath, sealFileName);
                    using (var stream = new FileStream(sealPath, FileMode.Create))
                    {
                        await seal.CopyToAsync(stream);
                    }
                }

                return Json(new { success = true, message = "Images saved successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("GetCourses")]
        [Route("LearningAdmin/GetCourses")]
        public async Task<IActionResult> GetCourses()
        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var courses = await _unitOfWork.courseRepository.Query()
                             .Where(c => c.CompanyId == companyId && c.IsDelete == false && c.requested == false)
                             .Select(c => new { c.Id, c.Title })
                             .ToListAsync();
            return Json(courses);
        }


        [HttpGet("GetCertificateBackgrounds")]
        [Route("LearningAdmin/GetCertificateBackgrounds")]
        public IActionResult GetCertificateBackgrounds()
        {
            // Construct the path to the backgrounds folder.
            var backgroundsPath = Path.Combine(_env.WebRootPath, "Media", "Background");
            if (!Directory.Exists(backgroundsPath))
            {
                return NotFound("Background folder not found.");
            }
            // Get all PNG files.
            var backgroundFiles = Directory.GetFiles(backgroundsPath, "*.png")
                                           .Select(Path.GetFileName)
                                           .ToList();
            return Json(backgroundFiles);
        }

        [HttpPost("UpdateCertificateBackground")]
        [Route("LearningAdmin/UpdateCertificateBackground")]
        public async Task<IActionResult> UpdateCertificateBackground(string courseId, string backgroundFileName)
        {
            // Pass CancellationToken.None if you are not using a token from the caller
            var course = await _unitOfWork.courseRepository.GetByIdAsync(courseId, CancellationToken.None);
            if (course == null)
                return NotFound("Course not found.");

            course.Certificate = backgroundFileName; // e.g., "background1.png"
            _unitOfWork.courseRepository.Update(course);
            await _unitOfWork.SaveAsync(CancellationToken.None);
            return Ok(new { message = "Certificate background updated successfully." });
        }

        [HttpGet]
        [Route("LearningAdmin/GetTrainings")]
        public async Task<IActionResult> GetTrainings()
        {
            try
            {
                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest("User session is invalid.");
                }

                // Assume _unitOfWork.trainingRepository.Query() returns IQueryable<Training> 
                var trainings = await _unitOfWork.trainingRepository.Query()
                    .Where(t => t.CompanyId == companyId && !t.IsDelete)
                    .Select(t => new
                    {
                        t.Id,
                        Title = t.TrainingTitle,
                        Status = _unitOfWork.employeeTrainingRepository.Query()
                                   .Where(et => et.TrainingId == t.Id && !et.IsDelete)
                                   .Select(et => et.Status)
                                   .FirstOrDefault() ?? "No Status",
                        Date = t.Date
                    }).ToListAsync();


                return Ok(trainings);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while fetching trainings: {ex.Message}");
            }
        }

        [HttpPost]
        [Route("LearningAdmin/DeleteTrainings")]
        public async Task<IActionResult> DeleteTrainings([FromBody] List<string> trainingIds, CancellationToken cancellationToken)
        {
            if (trainingIds == null || !trainingIds.Any())
            {
                return BadRequest("No training IDs were provided.");
            }

            try
            {
                var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest("User session is invalid.");
                }

                // Get trainings that match the provided IDs for the current company
                var trainingsToDelete = await _unitOfWork.trainingRepository.Query()
                    .Where(t => trainingIds.Contains(t.Id) && t.CompanyId == companyId && !t.IsDelete)
                    .ToListAsync(cancellationToken);

                if (!trainingsToDelete.Any())
                {
                    return NotFound("No matching trainings found to delete.");
                }

                foreach (var training in trainingsToDelete)
                {
                    training.IsDelete = true;
                    training.DateUpdated = DateTime.UtcNow;
                    _unitOfWork.trainingRepository.Update(training);
                }

                // Get employee trainings associated with the provided training IDs
                var employeeTrainingsToDelete = await _unitOfWork.employeeTrainingRepository.Query()
                    .Where(et => trainingIds.Contains(et.TrainingId) && !et.IsDelete)
                    .ToListAsync(cancellationToken);

                // Mark each employee training as deleted
                foreach (var empTraining in employeeTrainingsToDelete)
                {
                    empTraining.IsDelete = true;
                    empTraining.DateUpdated = DateTime.UtcNow;
                    _unitOfWork.employeeTrainingRepository.Update(empTraining);
                }
                await _unitOfWork.SaveAsync(cancellationToken);

                return Ok("Selected trainings were successfully marked as deleted.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while deleting trainings: {ex.Message}");
            }
        }










        [HttpGet("is-course-assigned")]
        public async Task<IActionResult> IsCourseAssigned(string courseId)
        {
            if (string.IsNullOrEmpty(courseId))
                return BadRequest(" CourseId are required.");

            bool isAssigned = await _unitOfWork.employeeCourseRepository.IsCourseAssignedToEmployeeAsync(courseId);

            return Ok(isAssigned);
        }


        [HttpPost]
        public async Task<IActionResult> BulkDeleteEmployeeTraining([FromBody] List<Dictionary<string, string>> items, CancellationToken cancellationToken)
        {
            if (items == null || !items.Any())
                return BadRequest("No employees selected.");

            var companyId = User.GetCompanyId();

            var allTrainings = await _unitOfWork.employeeTrainingRepository.GetAllAsync(cancellationToken);

            var trainings = allTrainings
                .Where(c => items.Any(p =>
                    p.ContainsKey("employeeId") && p.ContainsKey("trainingId") &&
                    p["employeeId"] == c.EmployeeId && p["trainingId"] == c.TrainingId) &&
                    c.CompanyId == companyId)
                .ToList();

            foreach (var training in trainings)
            {
                training.IsDelete = true;
            }

            await _unitOfWork.SaveAsync(cancellationToken);

            return Ok(new { message = "Selected employee-training records deleted successfully." });
        }



        [HttpPost]
        public async Task<IActionResult> BulkChangeTrainingStatus([FromBody] BulkStatusUpdateDto payload, CancellationToken cancellationToken)
        {
            if (payload == null || payload.EmployeeIds == null || payload.TrainingIds == null ||
                payload.EmployeeIds.Count != payload.TrainingIds.Count)
                return BadRequest("Invalid payload. Employee and training ID counts must match.");

            var companyId = User.GetCompanyId();

            var allTrainings = await _unitOfWork.employeeTrainingRepository.GetAllAsync(cancellationToken);

            var trainingsToUpdate = allTrainings
                .Where(et => payload.EmployeeIds.Contains(et.EmployeeId) &&
                             payload.TrainingIds.Contains(et.TrainingId) &&
                             et.CompanyId == companyId)
                .ToList();

            for (int i = 0; i < payload.EmployeeIds.Count; i++)
            {
                var empId = payload.EmployeeIds[i];
                var trainingId = payload.TrainingIds[i];

                var match = trainingsToUpdate.FirstOrDefault(et => et.EmployeeId == empId && et.TrainingId == trainingId);
                if (match != null)
                {
                    match.Status = payload.NewStatus;
                }
            }

            await _unitOfWork.SaveAsync(cancellationToken);

            return Ok(new { message = "Status updated successfully." });
        }



        public class BulkStatusUpdateDto
        {
            public List<string> EmployeeIds { get; set; }
            public List<string> TrainingIds { get; set; }
            public string NewStatus { get; set; }
        }




        public async Task<IActionResult> SoftDeleteEmployeeCourseAndCourse(string employeeId, string courseId)
        {
            var result = await _unitOfWork.employeeCourseRepository
                .DeleteEmployeeCourseAndCourseAsync(employeeId, courseId);

            if (!result)
                return NotFound("EmployeeCourse or Course not found.");

            return Ok("Soft delete successful.");
        }

        [HttpPost]
        public async Task<IActionResult> ReceiveRecurrenceAsync([FromBody] RecurrenceDto config,string courseid)
        {

            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
    
            var userId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            //if (!ModelState.IsValid)
            //{
            //    return BadRequest(new { message = "Validation failed" });
            //}
            var recurrence = new Reocurrence
            {
                CompanyId = companyId,
                CreatedByUserId = userId,
                UpdateByUserId = userId,
                IsDelete = false,
                DateAdded = DateTime.UtcNow,
                DateUpdated = DateTime.UtcNow,

                EveryValue = config?.Pattern?.Interval ?? 0,
                EveryUnit = config?.Pattern?.Type ?? "None",
                RepeatOn = (config?.Pattern?.RepeatOn != null && config.Pattern.RepeatOn.Any())
             ? string.Join(",", config.Pattern.RepeatOn)
             : "None",
                RepeatDate = config?.Pattern?.DayOfMonth?.ToString() ?? "0",
                RepeatDay = config?.Pattern?.DayOfWeek ?? "None",
                Repeatvalue = !string.IsNullOrEmpty(config?.Pattern?.WeekNumber)
             ? int.TryParse(config.Pattern.WeekNumber, out var val) ? val : 0
             : 1,

                StartFrom = DateTime.TryParse(config?.Pattern?.StartDate, out var start)
             ? DateTime.SpecifyKind(start, DateTimeKind.Utc)
             : DateTime.UtcNow,

                EndType = config?.EndCondition?.Type ?? "never",
                OnDate = DateTime.TryParse(config?.EndCondition?.Date, out var endDate)
             ? DateTime.SpecifyKind(endDate, DateTimeKind.Utc)
             : DateTime.UtcNow.AddYears(1),

                AfterTimes = (config?.EndCondition?.Occurrences ?? 0).ToString(),

                Typefor = "Course",
                RefId = courseid
            };



            try
            {
                 await _unitOfWork.reocurrenceRepository.AddOrUpdateRecurrenceAsync(recurrence);
                return Ok(new { success = true, message = "Recurrence saved successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }




        [HttpGet]
        public async Task<IActionResult> GetCoursesByCompanyId()

        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var courses = await _unitOfWork.courseRepository.GetCoursesByCompanyIdAsync(companyId);

            if (courses == null || !courses.Any())
            {
                return NotFound($"No courses found for Company ID {companyId}");
            }

            return Json(courses);
        }

        [HttpGet]
        public async Task<IActionResult> GetTrainingsByCompanyId()

        {
            var companyId = User.Claims.FirstOrDefault(x => x.Type == "CompanyId")?.Value;
            var Training = await _unitOfWork.trainingRepository.GetTrainingsByCompanyIdAsync(companyId);

            if (Training == null || !Training.Any())
            {
                return NotFound($"No courses found for Company ID {companyId}");
            }

            return Json(Training);
        }



        [HttpGet]
        public async Task<IActionResult> GetReocurrenceByCompanyId()
        {
            var companyId = User.Claims.FirstOrDefault(c => c.Type == "CompanyId")?.Value;
            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest("CompanyId claim not found.");
            }

            var reocurrences = await _unitOfWork.reocurrenceRepository.GetReocurrencesByCompanyIdAsync(companyId);
            if (reocurrences == null || !reocurrences.Any())
            {
                reocurrences ??= new List<Reocurrence>();

                return Json(reocurrences);
            }

            return Json(reocurrences);
        }

        [HttpGet]
        public async Task<IActionResult> GetReocurrenceByCourseId(string courseId)
        {
            if (string.IsNullOrEmpty(courseId))
            {
                return BadRequest("Course ID is required.");
            }

            var reocurrence = await _unitOfWork.reocurrenceRepository.GetReocurrencesByCourseIdAsync(courseId);
            if (reocurrence == null)
            {
                return NotFound($"No reocurrence found for Course ID {courseId}.");
            }

            return Json(reocurrence);
        }



    }

}
