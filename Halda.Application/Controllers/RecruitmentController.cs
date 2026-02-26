using DocumentFormat.OpenXml.Packaging;
using Halda.Application.AuthorizationAttribute;
using Halda.Application.Email;
using Halda.Application.Handler;
using Halda.Core.DTO;
using Halda.Core.DTO.LearningAdmin;
using Halda.Core.DTO.PreOnboarding;
using Halda.Core.Models;
using Halda.Core.Models.PreOnboarding;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.Utilities.Email;
using Halda.Utilities.FileUpload;
using Halda.Utilities.Report;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using OfficeOpenXml;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf.IO;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IO.Compression;
using System.Linq.Expressions;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using JsonSerializer = System.Text.Json.JsonSerializer;



namespace Halda.Application.Controllers
{

 //   [ChitraAuthorization]
    public class RecruitmentController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService fileService;
        private readonly IEmailService emailService;
        private readonly IEmailComService emailComService;
        private readonly IReportService reportService;
        private readonly IWebHostEnvironment webHost;
        private readonly AuditLogDbContext _auditContext;

        //private readonly string PdfDirectory = @"E:\GTR_Github\Halda_Enterprise\Halda.Application\Media\ApplicantDocFile\";
        //private readonly string HighlightedPdfDirectory = @"E:\GTR_Github\Halda_Enterprise\Halda.Application\Media\";
        private readonly string PdfDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Media", "ApplicantDocFile");
        private readonly string HighlightedPdfDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Media");
        public RecruitmentController(IUnitOfWork unitOfWork, IFileService fileService, IEmailService emailService, IEmailComService emailComService, IReportService reportService, IWebHostEnvironment webHost, AuditLogDbContext auditContext, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, auditContext, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _auditContext = auditContext;
            this.fileService = fileService;
            this.emailService = emailService;
            this.emailComService = emailComService;
            this.reportService = reportService;
            this.webHost = webHost;

            Directory.CreateDirectory(PdfDirectory);
            Directory.CreateDirectory(HighlightedPdfDirectory);
        }
        public ActionResult Index()
        {
            return View();
        }

        public async Task<ActionResult> ApplicationProcess(string Id, CancellationToken token)
        {
            var companyId = User.GetCompanyId();
            ViewBag.id = Id;
            ViewBag.companyId = companyId;
            ViewBag.mailConfig = await _unitOfWork.emailConfigRepository.Exists(predicate: u => u.CompanyId == companyId);
            return View();
        }

        public async Task<IActionResult> Shortlist(CancellationToken token, bool rejected)
        {
            ViewBag.milestoneId = await _unitOfWork.recruitmentVariableRepository.SingleOrDefaultAsync(
                selector: u => u.Id, token, predicate: u => u.Type == "Shortlist");
            ViewBag.Rejected = rejected;
            return View();
        }

        public async Task<IActionResult> Assessment(CancellationToken token)
        {
            ViewBag.milestoneId = await _unitOfWork.recruitmentVariableRepository.SingleOrDefaultAsync(
     selector: u => u.Id, token, predicate: u => u.Type == "Shortlist");
            return View();
        }
        public async Task<IActionResult> Interview(CancellationToken token)
        {
            ViewBag.milestoneId = await _unitOfWork.recruitmentVariableRepository.SingleOrDefaultAsync(
     selector: u => u.Id, token, predicate: u => u.Type == "Assessment");
            return View();
        }
        public async Task<IActionResult> Invitation(CancellationToken token)
        {
            ViewBag.milestoneId = await _unitOfWork.recruitmentVariableRepository.SingleOrDefaultAsync(
    selector: u => u.Id, token, predicate: u => u.Type == "Interview");
            return View();
        }
        public async Task<IActionResult> Offerletter(CancellationToken token)
        {
            ViewBag.invitationId = await _unitOfWork.recruitmentVariableRepository.SingleOrDefaultAsync(
    selector: u => u.Id, token, predicate: u => u.Type == "Invitation");
            ViewBag.offerLetterId = await _unitOfWork.recruitmentVariableRepository.SingleOrDefaultAsync(
selector: u => u.Id, token, predicate: u => u.Type == "Offerletter");
            return View();
        }



        [HttpGet]
        public async Task<ActionResult> JobTemplate(CancellationToken token, bool template = false)
        {
            // Retrieve company ID from cookies
            var companyId = User.GetCompanyId();
            ViewBag.Template = template; // Store the template state for the view

            try
            {
                // Fetch job list based on company ID with cancellation token
                var jobListDtos = await _unitOfWork.jobPostRepository.GetJobListByComId(companyId, token);

                // Return the populated view models to the view
                return View(jobListDtos);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ActionResult> Template(CancellationToken token, bool template = true)
        {
            // Retrieve company ID from cookies
            var companyId = User.GetCompanyId();
            ViewBag.Template = template; // Store the template state for the view

            try
            {
                await _unitOfWork.jobDescriptionTemplateRepository.TemplateUpdate(companyId, token);
                // Fetch job list based on company ID with cancellation token
                var jobListDtos = await _unitOfWork.jobPostRepository.GetJobListByComId(companyId, token);
                await _unitOfWork.SaveAsync(token);

                // Return the populated view models to the view
                return View(jobListDtos);
            }
            catch (Exception)
            {
                throw;
            }
        }



        [HttpGet]
        public async Task<IActionResult> GetAllTemplate(string designation, CancellationToken token)
        {
            // Retrieve company ID from cookies
            var companyId = User.GetCompanyId();

            try
            {
                // Fetch designations filtered by designation with cancellation token
                var designations = await _unitOfWork.jobDescriptionTemplateRepository.GetMilestonesFilteredByDesignation(companyId, designation, token);

                // Return the data as JSON
                return Json(designations);
            }

            catch (Exception)
            {
                throw;
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetJobDetails(string Id, CancellationToken token)
        {
            try
            {
                // Validate the input
                if (string.IsNullOrEmpty(Id))
                {
                    //  return BadRequest(new { success = false, message = "Job ID is required." });
                    throw new CustomException("Job ID is required.", 400);

                }


                // Fetch job details
                var jobDetails = await _unitOfWork.jobPostRepository.GetJobDetailsById(Id, token);
                if (jobDetails != null)
                {
                    return Ok(new { success = true, data = jobDetails });
                }
                else
                {
                    // return NotFound(new { success = false, message = "Job details not found." });
                    throw new CustomException("Job details not found.", 404);
                }
            }

            catch (Exception)
            {
                throw;
            }
        }






        [HttpGet]
        public ActionResult CreateJobDescription()
        {
            return View();
        }

        [HttpGet]
        public async Task<ActionResult> CreateScratchJob(CancellationToken token)
        {
            var comLogo = await GetCompanyLogoPath(token);
            var comId = User.GetCompanyId();

            ViewBag.comLogo = comLogo;

            return View();
        }


        [HttpGet]
        public ActionResult ViewJobDescription(string id)
        {
            ViewBag.id = id;
            return View();
        }

        

        [HttpGet]
        public async Task<ActionResult> CreateJob(string? id, CancellationToken token)
        {
            var temp = await _unitOfWork.jobDescriptionTemplateRepository.GetByIdAsync(id, token);
            ViewBag.desig = temp.DesignationId;
            ViewBag.id = id;
            var comLogo = await GetCompanyLogoPath(token);
            ViewBag.comLogo = comLogo;
            var comId = User.GetCompanyId();

            // Audit logging setup 
            var jsonOptions = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            object? oldDetached = null;

            if (!string.IsNullOrEmpty(id))
            {
                var existingTemplate = temp; 

                if (existingTemplate != null)
                {
                    oldDetached = JsonSerializer.Deserialize<object>(
                        JsonSerializer.Serialize(existingTemplate, jsonOptions), jsonOptions
                    );
                }

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "JobDescriptionTemplate",
                    action: "View",  
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"TemplateId: {id} | DesignationId: {temp?.DesignationId ?? "N/A"} | CompanyId: {comId ?? "N/A"}"
                );
            }
            else
            {
                
                await InsertIntoAuditLog(
                    tableName: "JobDescriptionTemplate",
                    action: "CreatePageLoad",
                    oldValues: null,
                    newValues: null,
                    changedColumns: $"New Job Template | CompanyId: {comId ?? "N/A"}"
                );
            }

            return View();
        }

        [HttpGet]
        public async Task<JsonResult> GetDetailsById(string id, CancellationToken token)
        {
            try
            {
                // Fetch job description with milestones by ID, using the cancellation token
                var jobDescriptionViewModel = await _unitOfWork.jobDescriptionTemplateRepository.GetJobDescriptionsWithMilestoneById(id, token);

                if (jobDescriptionViewModel != null)
                {
                    return Json(new { success = true, data = jobDescriptionViewModel });
                }
                else
                {
                    return Json(new { success = false, message = "Job description not found." });
                }
            }

            catch (Exception)
            {
                throw;
            }
        }



        //[HttpPost]
        //public async Task<IActionResult> CreateJobDescription([FromBody] JobDescriptionViewModel model, CancellationToken token)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        throw new ValidationException();
        //    }

        //    try
        //    {
        //        var companyId = User.GetCompanyId();
        //        var userId = User.GetUserId();

        //        //if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(userId))
        //        //{
        //        //   // return Unauthorized("Company ID or User ID is missing");
        //        //   throw new UnauthorizedAccessException("Company ID or User ID is missing");
        //        //}

        //        model.CompanyId = companyId;
        //        model.UserId = userId;

        //        model.Documents = JsonConvert.SerializeObject(model.DocumentArray);

        //        model.optionalDocs = JsonConvert.SerializeObject(model.OptionalDocumentArray);

        //        // Create job description with milestone
        //        var result = await _unitOfWork.jobDescriptionTemplateRepository.CreateJobDescriptionWithMilestone(model);

        //        if (result != "Success")
        //        {
        //            // return BadRequest(result);
        //            throw new BadHttpRequestException(result);
        //        }

        //        // Save changes with cancellation token
        //        await _unitOfWork.SaveAsync(token);

        //        return Ok("Job Template created successfully");
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> CreateJobDescription([FromBody] JobDescriptionViewModel model, CancellationToken token)
        {
            if (!ModelState.IsValid)
            {
                throw new ValidationException();
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                model.CompanyId = companyId;
                model.UserId = userId;

                model.Documents = JsonConvert.SerializeObject(model.DocumentArray);
                model.optionalDocs = JsonConvert.SerializeObject(model.OptionalDocumentArray);

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

               
                var newDetached = JsonSerializer.Deserialize<JobDescriptionViewModel>(
                    JsonSerializer.Serialize(model, jsonOptions), jsonOptions
                );

                // Create job description with milestone
                var result = await _unitOfWork.jobDescriptionTemplateRepository.CreateJobDescriptionWithMilestone(model);

                if (result != "Success")
                {
                    throw new BadHttpRequestException(result);
                }

                // Save changes with cancellation token
                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "JobDescriptionTemplate",
                    action: "Create",
                    oldValues: null,
                    newValues: newDetached,
                    changedColumns: $"CompanyId: {companyId ?? "N/A"} | DesignationId: {model.DesignationId ?? "N/A"}"
                );

                return Ok("Job Template created successfully");
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ActionResult Edit(int id)
        {
            return View();
        }


        public ActionResult Delete(string id)
        {
            return View();
        }


        public async Task<IList<Designation>> GetDesignations(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId(); ;
                var desig = await _unitOfWork.designationRepository.GetByConditionAsync(predicate: u => u.CompanyId == companyId, token);
                return desig;
            }

            catch (Exception)
            {
                // Handle other exceptions
                throw;
            }
        }


        [HttpGet]
        public async Task<IActionResult> CreateJobPost(string id)
        {
            return View();
        }
        public async Task<IList<JobDescriptionTemplate>> GetJobDescriptionTemplatesList(CancellationToken token)
        {
            try
            {

                var companyId = User.GetCompanyId();

                if (string.IsNullOrEmpty(companyId))
                {
                    throw new CustomException("Company ID is missing from the cookies.", 400);

                }
                // token.ThrowIfCancellationRequested();
                await _unitOfWork.jobDescriptionTemplateRepository.TemplateUpdate(companyId, token);
                var templatesList = await _unitOfWork.jobDescriptionTemplateRepository.GetJobDescriptionsTemplateListByComId(companyId, token);
                await _unitOfWork.SaveAsync(token);

                return templatesList;
            }

            catch (Exception)
            {

                // throw new Exception("Error fetching job description templates list.", ex);
                throw;
            }
        }

        public async Task<ActionResult<IEnumerable<RecruitmentVariable>>> GetRecruitmentVariables(CancellationToken cancellationToken)
        {
            try
            {

                var comId = User.GetCompanyId(); ;
                // Define the selector for mapping to DTO
                Expression<Func<RecruitmentVariable, RecruitmentVariable>> selector = rv => new RecruitmentVariable
                {
                    Id = rv.Id,
                    Name = rv.Name,
                    Serial = rv.Serial,
                    DefaultType = rv.DefaultType,
                    Type = rv.Type,
                    CompanyId = rv.CompanyId
                    // Add other properties as needed
                };

                // Define the predicate
                Expression<Func<RecruitmentVariable, bool>> predicate = rv => rv.Name == "Milestone" && rv.DefaultType == 0
               /* && rv.CompanyId == comId*/;

                // Define the ordering
                Func<IQueryable<RecruitmentVariable>, IOrderedQueryable<RecruitmentVariable>> orderBy =
                    query => query.OrderBy(rv => rv.Serial);

                var result = await _unitOfWork.recruitmentVariableRepository.GetAsync(
                    selector: selector,
                    predicate: predicate,
                    orderBy: orderBy,
                    include: null,
                    disableTracking: true,
                    cancellationToken: cancellationToken);

                if (!result.Any())
                {
                    throw new Exception("No recruitment variables found.");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IActionResult> ViewJobDetails(string id, CancellationToken token)
        {
            bool applicants = await _unitOfWork.applicantApplicationRepository.GetCountAsync(filter: u => u.JobPostId == id) > 0;
            var jobPost = await _unitOfWork.jobPostRepository.GetByIdAsync(id, token);
            ViewBag.DesignationId = jobPost.DesignationId;
            ViewBag.Designation = jobPost.Designation?.DesigName;
            ViewBag.Applicants = applicants;
            ViewBag.id = id;
            return View();
        }

        public async Task<bool> DeleteMilestone(string? id, CancellationToken token)
        {
            if (string.IsNullOrEmpty(id))
            {
                return true;
            }

            try
            {
                // Call the repository method to delete the milestone
                bool deletionResult = await _unitOfWork.jobDescriptionTemplateRepository.DeleteMilestoneById(id);

                if (deletionResult)
                {
                    // Save changes with the cancellation token
                    await _unitOfWork.SaveAsync(token);


                    return true;
                }

                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }



        [HttpPost]
        public async Task<IActionResult> CreateJob([FromForm] JobDetailsDTO model, CancellationToken token)
        {
            if (!ModelState.IsValid)
            {
                throw new Exception();
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                model.CompanyId = companyId;
                model.UserId = userId;
                model.Id = Guid.NewGuid().ToString();

                if (model.SecondaryLogo != null)
                {
                    model.SecondaryLogoPath = fileService.FileUploadProcessing(model.SecondaryLogo, "Media/CompanyLogo");
                }

                model.QRCodePath = GenerateQRCode(model.Id);

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                
                var newDetached = JsonSerializer.Deserialize<JobDetailsDTO>(
                    JsonSerializer.Serialize(model, jsonOptions), jsonOptions
                );

                // Create job with milestones
                await _unitOfWork.jobDescriptionTemplateRepository.CreateJobWithMilestoneAsync(model);
                await _unitOfWork.SaveAsync(token);

                // Fetch job details and generate report
                var job = await _unitOfWork.jobPostRepository.GetJobDetailsById(model.Id, token);
                if (job == null)
                {
                    return NotFound(new { success = false, message = "Job not found after creation." });
                }

                var jobList = new List<JobDetailsDTO> { job };
                var reportPath = Path.Combine(webHost.ContentRootPath, "ReportRDLC", "rptJobPost.rdlc");
                var report = await reportService.GenerateJPGAsync(reportPath, RenderType.JPEG, "DataSet1", jobList);
                var file = File(report.Report, report.ContentType);

                // Save generated report image as meta image
                string savePath = Path.Combine(webHost.WebRootPath, "MetaImage");
                job.MetaImagePath = fileService.SaveFileContentResult(file, savePath);

                _unitOfWork.jobDescriptionTemplateRepository.UpdateJob(job);
                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "JobPost",
                    action: "Create",
                    oldValues: null,
                    newValues: newDetached,
                    changedColumns: $"CompanyId: {companyId ?? "N/A"} | DesignationId: {model.DesignationId ?? "N/A"} | JobId: {model.Id}"
                );

                return Ok(new { success = true, message = "Job post created successfully!" });
            }
            catch (Exception)
            {
                throw;
            }
        }
        //[HttpPost]
        //public async Task<IActionResult> UpdateJob([FromForm] JobDetailsDTO model, CancellationToken token)
        //{
        //    //var companyId =  User.GetCompanyId();
        //    var userId = User.GetUserId();
        //    //model.CompanyId = companyId;
        //    model.UserId = userId;


        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            if (model.LogoRemoved == true)
        //            {
        //                var existingLogoPath = await _unitOfWork.jobPostRepository.SingleOrDefaultAsync(
        //                    selector: u => u.SecondaryLogo,
        //                    token: token,
        //                    predicate: u => u.Id == model.Id && u.CompanyId == model.CompanyId
        //                );
        //                if (existingLogoPath != null)
        //                {
        //                    fileService.DeleteFile(existingLogoPath);
        //                }
        //                if (model.SecondaryLogo != null)
        //                {
        //                    model.SecondaryLogoPath = fileService.FileUploadProcessing(model.SecondaryLogo, "Media/CompanyLogo");
        //                }

        //            }
        //            // Pass the cancellation token to your repository method
        //            var response = _unitOfWork.jobDescriptionTemplateRepository.UpdateJob(model);

        //            // Save changes with the cancellation token
        //            await _unitOfWork.SaveAsync(token);

        //            if (!string.IsNullOrEmpty(model.Id))
        //            {
        //                var job = await _unitOfWork.jobPostRepository.GetJobDetailsById(model.Id, token);
        //                if (job == null)
        //                {
        //                    return NotFound(new { success = false, message = "Job not found after creation." });
        //                }
        //                if (!string.IsNullOrEmpty(job.MetaImagePath))
        //                {
        //                    fileService.DeleteFile(job.MetaImagePath);
        //                }
        //                var jobList = new List<JobDetailsDTO> { job };
        //                var reportPath = Path.Combine(webHost.ContentRootPath, "ReportRDLC", "rptJobPost.rdlc");
        //                var report = await reportService.GenerateJPGAsync(reportPath, RenderType.JPEG, "DataSet1", jobList);
        //                var file = File(report.Report, report.ContentType);

        //                // Save generated report image as meta image
        //                string savePath = Path.Combine(webHost.WebRootPath, "MetaImage");
        //                job.MetaImagePath = fileService.SaveFileContentResult(file, savePath);
        //                _unitOfWork.jobDescriptionTemplateRepository.UpdateJob(job);
        //                await _unitOfWork.SaveAsync(token);
        //            }

        //            return Ok(new { success = true, message = "Job post updated successfully!" });
        //        }

        //        catch (Exception)
        //        {
        //            throw;
        //        }
        //    }

        //    // return BadRequest(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors) });
        //    throw new CustomException("Error", 400);

        //}

        [HttpPost]
        public async Task<IActionResult> UpdateJob([FromForm] JobDetailsDTO model, CancellationToken token)
        {
            //var companyId =  User.GetCompanyId();
            var userId = User.GetUserId();
            //model.CompanyId = companyId;
            model.UserId = userId;

            if (ModelState.IsValid)
            {
                try
                {
                    // Audit logging setup 
                    var jsonOptions = new JsonSerializerOptions
                    {
                        ReferenceHandler = ReferenceHandler.Preserve,
                        WriteIndented = true,
                        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                    };

                    object? oldDetached = null;

                    // Existing job
                    var existingJob = await _unitOfWork.jobDescriptionTemplateRepository.GetByIdAsync(model.Id, token);
                    if (existingJob != null)
                    {
                        oldDetached = JsonSerializer.Deserialize<JobDetailsDTO>(
                            JsonSerializer.Serialize(existingJob, jsonOptions), jsonOptions
                        );
                    }

                    if (model.LogoRemoved == true)
                    {
                        var existingLogoPath = await _unitOfWork.jobPostRepository.SingleOrDefaultAsync(
                            selector: u => u.SecondaryLogo,
                            token: token,
                            predicate: u => u.Id == model.Id && u.CompanyId == model.CompanyId
                        );
                        if (existingLogoPath != null)
                        {
                            fileService.DeleteFile(existingLogoPath);
                        }
                        if (model.SecondaryLogo != null)
                        {
                            model.SecondaryLogoPath = fileService.FileUploadProcessing(model.SecondaryLogo, "Media/CompanyLogo");
                        }
                    }

                    // Pass the cancellation token to your repository method
                    var response = _unitOfWork.jobDescriptionTemplateRepository.UpdateJob(model);

                    // Save changes with the cancellation token
                    await _unitOfWork.SaveAsync(token);

                    if (!string.IsNullOrEmpty(model.Id))
                    {
                        var job = await _unitOfWork.jobPostRepository.GetJobDetailsById(model.Id, token);
                        if (job == null)
                        {
                            return NotFound(new { success = false, message = "Job not found after creation." });
                        }
                        if (!string.IsNullOrEmpty(job.MetaImagePath))
                        {
                            fileService.DeleteFile(job.MetaImagePath);
                        }
                        var jobList = new List<JobDetailsDTO> { job };
                        var reportPath = Path.Combine(webHost.ContentRootPath, "ReportRDLC", "rptJobPost.rdlc");
                        var report = await reportService.GenerateJPGAsync(reportPath, RenderType.JPEG, "DataSet1", jobList);
                        var file = File(report.Report, report.ContentType);

                        // Save generated report image as meta image
                        string savePath = Path.Combine(webHost.WebRootPath, "MetaImage");
                        job.MetaImagePath = fileService.SaveFileContentResult(file, savePath);
                        _unitOfWork.jobDescriptionTemplateRepository.UpdateJob(job);
                        await _unitOfWork.SaveAsync(token);
                    }

                    
                    var newDetached = JsonSerializer.Deserialize<JobDetailsDTO>(
                        JsonSerializer.Serialize(model, jsonOptions), jsonOptions
                    );

                    // Audit log insert
                    await InsertIntoAuditLog(
                        tableName: "JobPost",
                        action: "Update",
                        oldValues: oldDetached,
                        newValues: newDetached,
                        changedColumns: $"JobId: {model.Id ?? "N/A"} | DesignationId: {model.DesignationId ?? "N/A"} | CompanyId: {model.CompanyId ?? "N/A"}"
                    );

                    return Ok(new { success = true, message = "Job post updated successfully!" });
                }
                catch (Exception)
                {
                    throw;
                }
            }

            throw new CustomException("Error", 400);
        }
        public async Task<IActionResult> Assignment([FromForm] List<string> applicantIds, string jobpostId, CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    throw new Exception("Company ID not found in cookies.");
                }

                ViewBag.CompanyId = companyId;
                ViewBag.ApplicantIds = applicantIds;
                ViewBag.mailConfig = await _unitOfWork.emailConfigRepository.Exists(predicate: u => u.CompanyId == companyId);
                ViewBag.jobPostId = jobpostId;
                if (!string.IsNullOrEmpty(jobpostId))
                {
                    var jobpost = await _unitOfWork.jobPostRepository.SingleOrDefaultAsync(
                        selector: u => u,  // This selects the entire entity
                        token: token,
                        predicate: u => u.Id == jobpostId
                    );
                    ViewBag.DesignationId = jobpost?.DesignationId;
                    ViewBag.Designation = jobpost?.Title;

                }

                return View();
            }
            catch (Exception)
            {
                throw;
            }


        }



        [HttpPost]
        public async Task<IActionResult> UpdateMilestoneStatus([FromBody] MilestoneStatusDTO model, CancellationToken token)
        {
            try
            {
                // Check for cancellation request
                token.ThrowIfCancellationRequested();

                if (model == null)
                    return BadRequest(new { success = false, message = "Invalid data provided." });

                if (string.IsNullOrEmpty(model.JobPostId))
                    return BadRequest(new { success = false, message = "Missing jobpostid fields." });

                var comId = User.GetCompanyId(); ;
                if (string.IsNullOrEmpty(comId))
                    return Unauthorized(new { success = false, message = "Company ID is missing." });

                // Send emails if a message is provided
                if (!string.IsNullOrEmpty(model.Message) && model.RecruitmentVariable != "Offer Letter")
                {
                    foreach (var applicantId in model?.ApplicantId)
                    {
                        var application = await _unitOfWork.applicantRepository.GetJobApplication(applicantId, model.JobPostId, token);

                        if (application == null || string.IsNullOrEmpty(application.Email))
                            continue;

                        await emailComService.SendEmailFromCompanyAsync(
                           comId,
                           application.Email,
                           "Notice",
                           model.Message);
                    }
                }

                // Pass the processed data to the repository
                var response = await _unitOfWork.applicantRepository.UpdateMilestoneStatus(model, token);

                // Ensure the repository response indicates success
                if (response != "Success")
                    return StatusCode(500, new { success = false, message = "Failed to update milestone status." });


                await _unitOfWork.SaveAsync(token);
                return Ok(new { success = true, message = "Milestone status updated successfully!" });
            }

            catch (Exception)
            {
                throw;
            }
        }


        //[HttpPost]
        //public async Task<IActionResult> SaveAssignment([FromForm] AssignmentDTO assignmentDto, CancellationToken token)
        //{
        //    try
        //    {
        //        if (assignmentDto == null)
        //        {
        //            throw new Exception("Assignment data is required.");
        //        }

        //        // Determine if the assignment contains files
        //        assignmentDto.IsFile = false;

        //        // Initialize list to store file and link information
        //        var filesList = new List<Dictionary<string, string>>();

        //        // Handle File Uploads
        //        var files = Request.Form.Files;
        //        if (files != null && files.Count > 0)
        //        {
        //            assignmentDto.IsFile = true; // Since files exist, mark as true

        //            foreach (var file in files)
        //            {
        //                token.ThrowIfCancellationRequested();

        //                if (file.Length > 0)
        //                {
        //                    string filePath = fileService.FileUploadProcessing(file, "Media/Assignments");

        //                    filesList.Add(new Dictionary<string, string>
        //            {
        //                { "FileName", file.FileName },
        //                { "FilePath", filePath }
        //            });
        //                }
        //            }
        //        }

        //        // Handle Multiple Links (using assignmentDto.UploadLinks)
        //        if (assignmentDto.UploadLinks != null && assignmentDto.UploadLinks.Count > 0)
        //        {
        //            assignmentDto.IsFile = false; // Since links exist, mark as false

        //            foreach (var link in assignmentDto.UploadLinks)
        //            {
        //                if (!string.IsNullOrWhiteSpace(link))
        //                {
        //                    filesList.Add(new Dictionary<string, string>
        //            {
        //                { "FileName", "External Link" },
        //                { "FilePath", link.Trim() } // Store the link as "FilePath"
        //            });
        //                }
        //            }
        //        }

        //        // Serialize the files list (includes both files & links)
        //        var filesJson = JsonConvert.SerializeObject(filesList);

        //        // Save to the database with the isFile flag
        //        var result = await _unitOfWork.applicantRepository.SaveAssignment(assignmentDto, filesJson, token);
        //        await _unitOfWork.SaveAsync(token);

        //        if (result != "Success")
        //        {
        //            throw new Exception("Failed to save assignment.");
        //        }

        //        return Ok(new { message = "Assignment saved successfully!" });
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> SaveAssignment([FromForm] AssignmentDTO assignmentDto, CancellationToken token)
        {
            try
            {
                if (assignmentDto == null)
                {
                    throw new Exception("Assignment data is required.");
                }

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;
                bool isUpdate = !string.IsNullOrEmpty(assignmentDto.AssignmentId); 


                if (isUpdate)
                {
                    oldDetached = null; 
                }

                
                assignmentDto.IsFile = false;
                var filesList = new List<Dictionary<string, string>>();

                var files = Request.Form.Files;
                if (files != null && files.Count > 0)
                {
                    assignmentDto.IsFile = true;
                    foreach (var file in files)
                    {
                        token.ThrowIfCancellationRequested();
                        if (file.Length > 0)
                        {
                            string filePath = fileService.FileUploadProcessing(file, "Media/Assignments");
                            filesList.Add(new Dictionary<string, string>
                    {
                        { "FileName", file.FileName },
                        { "FilePath", filePath }
                    });
                        }
                    }
                }

                if (assignmentDto.UploadLinks != null && assignmentDto.UploadLinks.Count > 0)
                {
                    assignmentDto.IsFile = false;
                    foreach (var link in assignmentDto.UploadLinks)
                    {
                        if (!string.IsNullOrWhiteSpace(link))
                        {
                            filesList.Add(new Dictionary<string, string>
                    {
                        { "FileName", "External Link" },
                        { "FilePath", link.Trim() }
                    });
                        }
                    }
                }

                var filesJson = JsonConvert.SerializeObject(filesList);

                var result = await _unitOfWork.applicantRepository.SaveAssignment(assignmentDto, filesJson, token);
                await _unitOfWork.SaveAsync(token);

                if (result != "Success")
                {
                    throw new Exception("Failed to save assignment.");
                }

                
                var newDetached = JsonSerializer.Deserialize<object>(
                    JsonSerializer.Serialize(assignmentDto, jsonOptions), jsonOptions
                );

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "Assignment",
                    action: isUpdate ? "Update" : "Create",
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"AssignmentId: {assignmentDto.AssignmentId ?? "N/A"} | ApplicantIds Count: {assignmentDto.ApplicantIds?.Count ?? 0}"
                );

                return Ok(new { message = "Assignment saved successfully!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        public async Task<IActionResult> LoadAssignment(string designationId, CancellationToken token)

        {
            try
            {
                var comId = User.GetCompanyId();
                // Get assignments asynchronously and await the result
                var assignments = await _unitOfWork.applicantRepository.GetAssignment(comId, designationId, token);

                // Return the assignments as an Ok response
                return Ok(assignments);
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpPost]
        public async Task<IActionResult> AssignAssignment([FromBody] ApplicantAssignmentDTO applicantAssignmentDTO, CancellationToken token)
        {
            try
            {
                // Retrieve the company ID from the cookie
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    throw new Exception("Company ID is missing.");
                }

                // Set the CompanyId in the DTO
                applicantAssignmentDTO.CompanyId = companyId;

                // Check for cancellation request
                token.ThrowIfCancellationRequested();

                // Ensure the DTO has valid data before processing
                if (applicantAssignmentDTO.ApplicantId == null || !applicantAssignmentDTO.ApplicantId.Any())
                {
                    throw new Exception("ApplicantId is required.");
                }

                if (applicantAssignmentDTO.AssignmentId == null || !applicantAssignmentDTO.AssignmentId.Any())
                {
                    throw new Exception("AssignmentId is required.");
                }

                // Call the repository to assign the applicant assignments
                var result = await _unitOfWork.applicantRepository.AssignAssignment(applicantAssignmentDTO);
                // Send emails if a message is provided
                if (!string.IsNullOrEmpty(applicantAssignmentDTO.Message) && applicantAssignmentDTO.ApplicantId.Count() > 0)
                {
                    foreach (var applicantId in applicantAssignmentDTO?.ApplicantId)
                    {
                        var application = await _unitOfWork.applicantRepository.GetJobApplication(applicantId, applicantAssignmentDTO.JobPostId, token);

                        if (application == null || string.IsNullOrEmpty(application.Email))
                            continue;

                        await emailComService.SendEmailFromCompanyAsync(
                           companyId,
                           application.Email,
                           "Notice",
                           applicantAssignmentDTO.Message);
                    }
                }

                // Save changes using the _unitOfWork pattern
                await _unitOfWork.SaveAsync(token);

                // Return a success response
                return Ok(new { Success = true, Message = "Assignment successfully saved." });
            }

            catch (Exception)
            {
                throw;
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetAssignmentApplicants(
    string jobpostId,
    string milestoneId,
    CancellationToken token,
    [FromQuery] int pageNumber = 1, // Default to page 1
    [FromQuery] int pageSize = 10)
        {
            try
            {
                var comId = User.GetCompanyId();

                // Call the repository method with pagination parametersf
                var (applicants, totalCount) = await _unitOfWork.applicantRepository.GetAssignmentApplicants(
                    jobpostId,
                    milestoneId,
                    comId,
                    pageNumber,
                    pageSize,
                    token);

                // Return the paginated result along with the total count
                var response = new
                {
                    Applicants = applicants,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };

                return Ok(response);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> AssignmentApprove(List<string> assignmentIds, string applicantId, int serial, bool status, CancellationToken token)
        {
            // Await the repository method call
            await _unitOfWork.applicantRepository.AssignmentApprove(assignmentIds, applicantId, serial, status, token);
            await _unitOfWork.SaveAsync(token);
            // Return a success response
            return Ok(new { message = "Assignment approved successfully." });
        }




        [HttpPost]
        public async Task<IActionResult> GetApplicantDataWithFiles([FromBody] List<DocumentModel> documents, CancellationToken token)
        {
            try
            {
                if (documents == null || !documents.Any())
                {
                    return BadRequest(new { success = false, message = "No documents provided." });
                }

                // Filter out invalid entries
                var validDocuments = documents
                    .Where(d => !string.IsNullOrEmpty(d?.Type) && !string.IsNullOrEmpty(d?.FilePath))
                    .ToList();

                if (!validDocuments.Any())
                {
                    return BadRequest(new { success = false, message = "No valid documents found." });
                }

                using (var memoryStream = new MemoryStream())
                {
                    using (var zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
                    {
                        foreach (var document in validDocuments)
                        {
                            try
                            {
                                // **FIX: Construct the full path correctly**
                                string fullPath;

                                // Remove leading slashes and backslashes
                                var cleanPath = document.FilePath.TrimStart('/', '\\');

                                // Try WebRootPath first (for files in wwwroot)
                                fullPath = Path.Combine(webHost.WebRootPath, cleanPath);

                                // If not found in wwwroot, try ContentRootPath (for files outside wwwroot)
                                if (!System.IO.File.Exists(fullPath))
                                {
                                    fullPath = Path.Combine(webHost.ContentRootPath, cleanPath);
                                }

                                // If still not found, log and skip
                                if (!System.IO.File.Exists(fullPath))
                                {
                                    Console.WriteLine($"File not found: {fullPath}");
                                    Console.WriteLine($"Tried paths:");
                                    Console.WriteLine($"  - {Path.Combine(webHost.WebRootPath, cleanPath)}");
                                    Console.WriteLine($"  - {Path.Combine(webHost.ContentRootPath, cleanPath)}");
                                    continue;
                                }

                                using (var fileStream = System.IO.File.OpenRead(fullPath))
                                {
                                    if (fileStream == null || fileStream.Length == 0)
                                    {
                                        continue;
                                    }

                                    var fileName = $"{document.Type}{Path.GetExtension(document.FilePath)}";
                                    var zipEntry = zipArchive.CreateEntry(fileName, System.IO.Compression.CompressionLevel.Fastest);

                                    using (var entryStream = zipEntry.Open())
                                    {
                                        await fileStream.CopyToAsync(entryStream, token);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error processing file {document.FilePath}: {ex.Message}");
                                continue;
                            }
                        }
                    }

                    if (memoryStream.Length == 0)
                    {
                        return NotFound(new { success = false, message = "No valid files could be added to the archive." });
                    }

                    memoryStream.Position = 0;
                    return File(memoryStream.ToArray(), "application/zip", "files.zip");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetApplicantDataWithFiles: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return StatusCode(500, new { success = false, message = "An error occurred while creating the download.", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DownloadAssignments([FromBody] List<string> assignmentIds, CancellationToken token)
        {
            try
            {
                using var memoryStream = new MemoryStream();
                using (var zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var assignmentId in assignmentIds)
                    {
                        var assignment = await _unitOfWork.applicantRepository.GetFilePath(assignmentId, token);
                        if (assignment == null)
                        {
                            // Optionally log this or continue
                            continue;
                        }

                        var files = JsonConvert.DeserializeObject<List<FilesInfo>>(assignment.Files);
                        foreach (var file in files)
                        {
                            try
                            {
                                using var fileStream = fileService.PrepareFileDownload(file.FilePath);
                                var zipEntry = zipArchive.CreateEntry($"{assignment.Title}/{file.FileName}");
                                using var entryStream = zipEntry.Open();
                                await fileStream.CopyToAsync(entryStream, token);
                            }
                            catch (FileNotFoundException)
                            {
                                // Skip missing files
                                continue;
                            }
                            catch (Exception ex)
                            {
                                // Optionally log other errors and skip
                                continue;
                            }
                        }
                    }
                }

                memoryStream.Position = 0;
                return File(memoryStream.ToArray(), "application/zip", "Assignments.zip");
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpPost]
        public async Task<IActionResult> DownloadSubmittedAssignment([FromBody] ApplicantAssignmentDTO applicantAssignmentDTO, CancellationToken token)
        {
            try
            {
                // Validate input DTO
                if (applicantAssignmentDTO == null)
                {
                    return BadRequest("Invalid request: ApplicantAssignmentDTO is null.");
                }

                if (applicantAssignmentDTO.AssignmentId == null || !applicantAssignmentDTO.AssignmentId.Any())
                {
                    return BadRequest("Invalid request: No assignment IDs provided.");
                }

                using var memoryStream = new MemoryStream();
                using (var zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var assignmentId in applicantAssignmentDTO.AssignmentId)
                    {
                        // Get the filepath from the database using the assignmentId
                        var assignment = await _unitOfWork.applicantRepository
                            .GetSubmittedFilePath(applicantAssignmentDTO.ApplicantId1,
                            applicantAssignmentDTO.JobPostId, assignmentId, applicantAssignmentDTO.Serial, token);

                        if (assignment == null)
                        {
                            continue; // Skip if assignment is not found
                        }

                        if (string.IsNullOrEmpty(assignment.UploadedFilePath))
                        {
                            continue; // Skip if no uploaded file paths
                        }

                        // Deserialize the uploaded file paths
                        var files = JsonConvert.DeserializeObject<List<FilesInfo>>(assignment.UploadedFilePath);
                        if (files == null || !files.Any())
                        {
                            continue; // Skip if no files exist
                        }

                        // Create a folder for the current assignment
                        var assignmentFolder = zipArchive.CreateEntry($"{assignment.Assignment?.Title ?? "Unknown_Assignment"}/", System.IO.Compression.CompressionLevel.Optimal);

                        // Process each file
                        foreach (var file in files)
                        {
                            try
                            {
                                if (string.IsNullOrEmpty(file?.FilePath))
                                {
                                    continue; // Skip files with no valid path
                                }

                                using var fileStream = fileService.PrepareFileDownload(file.FilePath);
                                var zipEntry = zipArchive.CreateEntry($"{assignment.Assignment?.Title ?? "Unknown_Assignment"}/{file.FileName}", System.IO.Compression.CompressionLevel.Optimal);

                                using (var entryStream = zipEntry.Open())
                                {
                                    await fileStream.CopyToAsync(entryStream, token);
                                }
                            }
                            catch (Exception ex)
                            {
                                // Log the error or continue processing other files
                                Console.WriteLine($"Error processing file {file?.FileName}: {ex.Message}");
                            }
                        }
                    }
                }

                // If no valid assignments were processed, return a meaningful response
                if (memoryStream.Length == 0)
                {
                    return NotFound("No valid files found to download.");
                }

                // Reset stream position and return the zip file
                memoryStream.Position = 0;
                return File(memoryStream.ToArray(), "application/zip", $"Assignments_{string.Join("_", applicantAssignmentDTO.Serial)}.zip");
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<List<SubmissionDTO>> GetSubmissionList(string assignmentId, CancellationToken token)
        {
            var comId = User.GetCompanyId();
            var result = await _unitOfWork.applicantRepository.GetSubmissionList(assignmentId, comId, token);
            return result;
        }


        [HttpPost]
        public async Task<IActionResult> DownloadSubmission([FromBody] List<SubmissionDTO> applicantAssignmentDTO, CancellationToken token)
        {
            try
            {
                // Create a memory stream to hold the zip file
                using var memoryStream = new MemoryStream();
                using (var zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var app in applicantAssignmentDTO)
                    {
                        // Get the file path from the database using the assignmentId
                        var assignment = await _unitOfWork.applicantRepository
                            .GetSubmittedFilePath(app.ApplicantId, app.JobPostId, app.AssignmentId, app.Serial, token);
                        var applicant = await _unitOfWork.applicantRepository.GetJobApplication(app.ApplicantId, app.JobPostId, token);
                        if (assignment == null)
                        {
                            throw new Exception($"Assignment not found for Applicant ID: {app.ApplicantId}, JobPost ID: {app.JobPostId}.");
                        }
                        // Deserialize the file path information
                        var files = JsonConvert.DeserializeObject<List<FilesInfo>>(assignment.UploadedFilePath);
                        if (files == null || !files.Any())
                        {
                            throw new Exception($"No files found for the assignment ID: {app.AssignmentId}.");
                        }

                        // Create a new folder for each applicant, including the serial number
                        string applicantFolder = $"{applicant.Name}_Assignment_No_{app.Serial}";

                        // Create folder structure and add files for each applicant
                        foreach (var file in files)
                        {
                            try
                            {
                                // Prepare the file stream for the file to be downloaded
                                using var fileStream = fileService.PrepareFileDownload(file.FilePath);
                                if (fileStream == null)
                                {
                                    throw new Exception($"File not found at path: {file.FilePath}");
                                }
                                // Create a zip entry for the file within the applicant's folder
                                var zipEntry = zipArchive.CreateEntry($"{applicantFolder}/{file.FileName}", System.IO.Compression.CompressionLevel.Fastest);
                                using var entryStream = zipEntry.Open();
                                await fileStream.CopyToAsync(entryStream, token);  // Efficient async copying of file stream to zip entry
                            }
                            catch (Exception ex)
                            {
                                // Log the error or handle it
                                throw new CustomException($"Error processing file {file.FileName}: {ex.Message}", 500);
                            }
                        }
                    }
                }
                // Reset the memory stream position for the response
                memoryStream.Position = 0;
                // Return the zip file as a FileContentResult
                return File(memoryStream.ToArray(), "application/zip", "Submissions.zip");
            }
            catch (Exception ex)
            {
                // Return an appropriate error response
                throw ex;
            }
        }


        public async Task<IActionResult> AssignmentEdit(string assignmentId, CancellationToken token)
        {
            // Fetch the assignment object
            var assignment = await _unitOfWork.assignmentRepository.GetByIdAsync(assignmentId, token);
            var lastDate = assignment.DueDate?.ToString("dd-MMM-yyyy");
            var desig = await _unitOfWork.designationRepository.GetByIdAsync(assignment.DesignationId, token);
            assignment.Description = desig.DesigName;

            var result = new
            {
                assignment,
                lastDate
            };

            if (assignment == null || string.IsNullOrWhiteSpace(assignment.Files))
            {
                return Ok(result);
            }

            return Ok(result);
        }




        [HttpPost]
        public async Task<IActionResult> UpdateAssignment([FromForm] AssignmentDTO assignmentDto, CancellationToken token)
        {
            try
            {
                if (assignmentDto == null)
                {
                    return BadRequest(new { message = "Assignment data is required." });
                }

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;

                // Fetch the existing assignment for audit (old values)
                var assignment = await _unitOfWork.assignmentRepository.GetByIdAsync(assignmentDto.AssignmentId, token);
                if (assignment == null)
                {
                    return NotFound(new { message = "Assignment not found." });
                }

                // old values capture 
                oldDetached = JsonSerializer.Deserialize<object>(
                    JsonSerializer.Serialize(assignment, jsonOptions), jsonOptions
                );

                
                var updatedFilesList = new List<Dictionary<string, string>>();

                // ✅ Handle Existing Files - Manually parse if needed
                var existingFilesJson = Request.Form["ExistingFiles"];
                if (!string.IsNullOrEmpty(existingFilesJson))
                {
                    assignmentDto.ExistingFiles = JsonConvert.DeserializeObject<List<FilesInfos>>(existingFilesJson);
                }

                if (assignmentDto.ExistingFiles != null && assignmentDto.ExistingFiles.Any())
                {
                    foreach (var fileInfo in assignmentDto.ExistingFiles)
                    {
                        updatedFilesList.Add(new Dictionary<string, string>
                        {
                            ["FileName"] = fileInfo.FileName,
                            ["FilePath"] = fileInfo.FilePath
                        });
                    }
                }

                // ✅ Handle New File Uploads
                if (assignmentDto.Files != null)
                {
                    string filePath = fileService.FileUploadProcessing(assignmentDto.Files, "Media/Assignments");
                    updatedFilesList.Add(new Dictionary<string, string>
                    {
                        ["FileName"] = assignmentDto.Files.FileName,
                        ["FilePath"] = filePath
                    });
                }

                // ✅ Handle Upload Links (Keep your existing logic)
                if (!assignmentDto.IsFile)
                {
                    if (assignmentDto.UploadLinks == null || !assignmentDto.UploadLinks.Any())
                    {
                        return BadRequest(new { message = "At least one link is required." });
                    }
                    foreach (var link in assignmentDto.UploadLinks)
                    {
                        updatedFilesList.Add(new Dictionary<string, string>
                        {
                            ["FileName"] = link,
                            ["FilePath"] = link
                        });
                    }
                }

                // ✅ Remove Old Files Not in Updated List (Only if assignment was file-based)
                if (assignmentDto.IsFile && !string.IsNullOrEmpty(assignment.Files))
                {
                    var existingFilesList = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(assignment.Files);
                    if (existingFilesList != null)
                    {
                        foreach (var existingFile in existingFilesList)
                        {
                            if (!updatedFilesList.Any(f => f["FilePath"] == existingFile["FilePath"]))
                            {
                                fileService.DeleteFile(existingFile["FilePath"]);
                            }
                        }
                    }
                }

                // ✅ Update the Assignment Record
                assignment.Files = JsonConvert.SerializeObject(updatedFilesList);
                assignment.Title = assignmentDto.AssignmentName;
                assignment.AssignBy = assignmentDto.AssignBy;
                assignment.DueDate = assignmentDto.Deadline;
                assignment.DesignationId = assignmentDto.DesignationId;
                assignment.DateUpdated = DateTime.UtcNow;
                assignment.IsFile = assignmentDto.IsFile;

                await _unitOfWork.assignmentRepository.EditAsync(assignment);
                await _unitOfWork.SaveAsync(token);

                // নতুন values capture
                var newDetached = JsonSerializer.Deserialize<object>(
                    JsonSerializer.Serialize(assignmentDto, jsonOptions), jsonOptions
                );

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "Assignment",
                    action: "Update",
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"AssignmentId: {assignmentDto.AssignmentId ?? "N/A"} | Title: {assignmentDto.AssignmentName ?? "N/A"}"
                );

                return Ok(new { message = "Assignment updated successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the assignment.", error = ex.Message });
            }
        }


        [HttpPost]
        public async Task<IActionResult> DeleteAssignment(string id, CancellationToken token)
        {
            try
            {
                // Get the assignment from the database
                var assignment = await _unitOfWork.assignmentRepository.GetByIdAsync(id, token);
                if (assignment == null)
                {
                    throw new Exception("Assignment not found.");
                }

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // old values capture (deep copy)
                var oldDetached = JsonSerializer.Deserialize<object>(
                    JsonSerializer.Serialize(assignment, jsonOptions), jsonOptions
                );

                // Extract file paths from the assignment
                var filePaths = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(assignment.Files);
                if (filePaths != null)
                {
                    // Delete each file
                    foreach (var fileInfo in filePaths)
                    {
                        if (fileInfo.TryGetValue("FilePath", out string filePath))
                        {
                            try
                            {
                                // Delete the file
                                fileService.DeleteFile(filePath);
                            }
                            catch (IOException ex)
                            {
                                Console.WriteLine($"Error deleting file {filePath}: {ex.Message}");
                            }
                        }
                    }
                }

                // Remove the assignment from the database
                await _unitOfWork.assignmentRepository.RemoveAsync(assignment);
                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "Assignment",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"AssignmentId: {id} | Title: {assignment.Title ?? "N/A"}"
                );

                return Ok(new { success = true, message = "Assignment and associated files deleted successfully." });
            }
            catch (Exception ex)
            {
                // Log the exception
                throw ex;
            }
        }

        [HttpPost]
        public async Task<IActionResult> SendOfferLetter([FromForm] MilestoneStatusDTO milestoneStatusDTO, CancellationToken token)
        {
            try
            {

                var comId = User.GetCompanyId(); ;

                milestoneStatusDTO.CompanyId = comId;
                // Handle file uploads if Applicants is not null
                if (milestoneStatusDTO.Applicants != null && milestoneStatusDTO.Applicants.Any())
                {
                    foreach (var applicant in milestoneStatusDTO.Applicants)
                    {
                        if (applicant.File != null)
                        {
                            // Save the file and get the file path
                            string filePath = fileService.FileUploadProcessing(applicant.File, "Media/OfferLetters");
                            applicant.FilePath = filePath;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(milestoneStatusDTO.Message))
                {
                    foreach (var applicantId in milestoneStatusDTO.ApplicantId)
                    {
                        var application = await _unitOfWork.applicantRepository.GetJobApplication(applicantId, milestoneStatusDTO.JobPostId, token);

                        if (application == null || string.IsNullOrEmpty(application.Email))
                            continue;

                        await emailComService.SendEmailFromCompanyAsync(
                           comId,
                           application.Email,
                           "Notice",
                           milestoneStatusDTO.Message);
                    }
                }


                // Update milestone status
                string result = await _unitOfWork.applicantRepository.UpdateMilestoneStatus(milestoneStatusDTO, token);
                await _unitOfWork.SaveAsync(token);

                if (result != "Success")
                {
                    throw new Exception();
                }

                return Ok("Success");
            }
            catch (Exception)
            {
                // Log the exception
                throw;
            }
        }


        [HttpPost]
        public async Task<IActionResult> GetOfferLetterApplicants([FromBody] OfferLetterApplicantsDTO offerLetterApplicantsDTO, CancellationToken token)
        {
            try
            {
                offerLetterApplicantsDTO.ComId = User.GetCompanyId();
                var result = await _unitOfWork.applicantRepository.GetOfferLetterApplicants(offerLetterApplicantsDTO, token);

                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IActionResult> GetUsersByJobPost(string jobPostId, CancellationToken token)
        {
            var comId = User.GetCompanyId(); ;
            var result = await _unitOfWork.applicantRepository.GetUsersByJobPost(jobPostId, comId, token);
            return Ok(result);
        }


        //[HttpPost]
        //public async Task<IActionResult> DeleteTemplate(string templateId, CancellationToken token)
        //{
        //    try
        //    {
        //        await _unitOfWork.jobDescriptionTemplateRepository.DeleteJobTemplate(templateId, token);
        //        await _unitOfWork.SaveAsync(token);
        //        return Ok(new { message = "Template deleted successfully." });
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> DeleteTemplate(string templateId, CancellationToken token)
        {
            try
            {
                // Fetch the existing template for audit
                var existingTemplate = await _unitOfWork.jobDescriptionTemplateRepository.GetByIdAsync(templateId, token);

                if (existingTemplate == null)
                {
                    return NotFound(new { message = "Template not found." });
                }

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                
                var oldDetached = JsonSerializer.Deserialize<object>(
                    JsonSerializer.Serialize(existingTemplate, jsonOptions), jsonOptions
                );

                
                await _unitOfWork.jobDescriptionTemplateRepository.DeleteJobTemplate(templateId, token);
                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "JobDescriptionTemplate",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"TemplateId: {templateId} | DesignationId: {existingTemplate.DesignationId ?? "N/A"}"
                );

                return Ok(new { message = "Template deleted successfully." });
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpPost]
        public async Task<IActionResult> SendInterviewEmail([FromBody] EmailRequest emailRequest, CancellationToken token)
        {
            if (emailRequest == null || emailRequest.EmailRecipients == null || !emailRequest.EmailRecipients.Any())
            {
                throw new BadHttpRequestException("Email recipients are required.");
            }

            try
            {
                token.ThrowIfCancellationRequested();
                foreach (var applicant in emailRequest.EmailRecipients)
                {
                    var applicantDetails = await _unitOfWork.applicantRepository.GetJobApplication(applicant, emailRequest.JobPostId, token);
                    if (applicantDetails == null)
                    {
                        throw new Exception($"Applicant ID: {applicant} - Details not found");
                    }
                    // Customize the message
                    var customizedMessage = emailRequest.HtmlMessage
                        .Replace("@@Candidate@@", applicantDetails.Prefix + " " + applicantDetails.Name);

                    // Regex pattern to match different date formats
                    string pattern = @"\b(\d{1,2}[-/.]\d{1,2}[-/.]\d{4}|\d{4}[-/.]\d{2}[-/.]\d{2}|\d{1,2}-[A-Za-z]{3}-\d{4}|\b[A-Za-z]{3} \d{1,2}, \d{4}|\d{1,2} [A-Za-z]+ \d{4})\b";

                    MatchCollection matches = Regex.Matches(customizedMessage, pattern);

                    foreach (Match match in matches)
                    {
                        string dateStr = match.Value;
                        DateTime extractedDate;

                        // Try parsing the date with multiple formats
                        string[] formats = {
                "dd/MM/yyyy", "MM/dd/yyyy", "yyyy-MM-dd", "dd-MMM-yyyy", "MMM dd, yyyy",
                "dd.MM.yyyy", "dd MMM yyyy", "yyyy/MM/dd", "dd-MMMM-yyyy"
            };

                        if (DateTime.TryParseExact(dateStr, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out extractedDate) ||
     DateTime.TryParse(dateStr, out extractedDate))
                        {
                            applicantDetails.InterviewDate = DateOnly.FromDateTime(extractedDate);
                            await _unitOfWork.SaveAsync(token);

                        }
                        else
                        {
                            Console.WriteLine($"Failed to parse: {dateStr}");
                        }
                    }
                    // Add <p> tags to paragraphs
                    customizedMessage = AddParagraphTags(customizedMessage);

                    // Send email to the applicant
                    await emailService.SendEmailAsync(applicantDetails.Email, emailRequest.Subject, customizedMessage);

                }
                return Ok(new { success = true, message = "Email sent successfully" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> SendOfferletterEmail([FromForm] EmailRequest emailRequest)
        {
            if (emailRequest == null || emailRequest.EmailRecipients == null || !emailRequest.EmailRecipients.Any())
            {
                return BadRequest("Invalid email request or no recipients provided.");
            }

            var comId = User.GetCompanyId();
            if (string.IsNullOrEmpty(comId))
            {
                return BadRequest("Company ID not found in user claims.");
            }
            var date = DateTime.UtcNow.ToString("dd-MMM-yy");
            var company = await _unitOfWork.companyRepository.GetByIdAsync(comId, CancellationToken.None);
            var companyheaderpath = company?.HeaderImagePath;
            var CompanyLogo = (!string.IsNullOrEmpty(companyheaderpath) && System.IO.File.Exists(companyheaderpath))
                 ? System.IO.File.ReadAllBytes(companyheaderpath)
                 : null;
            //var Signature = emailRequest.Signature;
            //Done By Fida


            var failedEmails = new List<string>();

            try
            {
                foreach (var applicant in emailRequest.EmailRecipients)
                {
                    try
                    {
                        var applicantDetails = await _unitOfWork.applicantRepository
                            .GetJobApplication(applicant, emailRequest?.JobPostId, CancellationToken.None);

                        if (applicantDetails == null)
                        {
                            failedEmails.Add($"Applicant ID: {applicant} - Details not found");
                            continue;
                        }

                        // Customize the message
                        var customizedMessage = emailRequest?.HtmlMessage?
                            .Replace("@@Candidate@@", applicantDetails.Prefix + " " + applicantDetails.Name)
                            .Replace("@@Position@@", applicantDetails?.JobPost?.Title)
                            .Replace("@@Location@@", applicantDetails?.CurrentLocation)
                            .Replace("@@Deadline@@", applicantDetails?.OfferLetterValidity?.ToString("dd-MMM-yyyy",
                                                                    CultureInfo.InvariantCulture) ?? string.Empty)
                            .Replace("@@Company@@", applicantDetails?.JobPost?.Company?.CompanyName);

                        // Save the offer letter content to the applicant's record
                        applicantDetails.OfferLetter = customizedMessage;
                        await _unitOfWork.SaveAsync(CancellationToken.None);


                        // Fetch job details and applicant details concurrently
                        var result = await _unitOfWork.applicantRepository.GetJobApplicantsById(emailRequest.JobPostId, applicant, CancellationToken.None);
                        var applicantUpdated = await _unitOfWork.applicantRepository.GetJobApplication(applicant, emailRequest.JobPostId, CancellationToken.None);
                        if (result == null || applicantUpdated == null)
                        {
                            return NotFound(new { Message = "Job post or applicant not found." });
                        }
                        if (!string.IsNullOrEmpty(applicantUpdated.OfferLetterUrl))
                        {
                            fileService.DeleteFile(applicantUpdated.OfferLetterUrl);
                        }

                        // Assign applicant-specific details
                        result.OfferLetter = applicantUpdated.OfferLetter;
                        result.OfferLetterURL = !string.IsNullOrEmpty(applicantUpdated.OfferLetterUrl);
                        result.ValidTill = applicantUpdated.OfferLetterValidity?.ToString("dd-MMM-yyyy");
                        result.CompanyHeader = CompanyLogo;
                        var jobDetailsList = new List<JobDetailsViewModel> { result };
                        byte[]? signatureBytes = null;
                        string? signatureMimeType = null;
                        if (emailRequest.Signature != null && emailRequest.Signature.Length > 0)
                        {
                            using (var ms = new MemoryStream())
                            {
                                await emailRequest.Signature.CopyToAsync(ms);
                                signatureBytes = ms.ToArray();
                                result.Signatures = signatureBytes;
                            }
                            signatureMimeType = emailRequest.Signature.ContentType; // Get MIME type (e.g., "image/png")
                        }
                        result.Date = date;

                        // Generate RDLC Report
                        var reportFolder = Path.Combine(webHost.ContentRootPath, "ReportRDLC", "rptJobApplicant.rdlc");
                        var report = await reportService.GenerateReportAsync(reportFolder, RenderType.PDF, "DataSet1", jobDetailsList);
                        var file = File(report.Report, report.ContentType);

                        // Save generated report image as meta image
                        string savePath = Path.Combine(webHost.ContentRootPath, "Media/OfferLetters");
                        applicantUpdated.OfferLetterUrl = fileService.SaveFileContentResult(file, savePath);
                        await _unitOfWork.SaveAsync(CancellationToken.None);



                        // Handle file preparation and email sending
                        FileStream offerLetter = null;
                        try
                        {
                            if (!string.IsNullOrEmpty(applicantDetails.OfferLetterUrl))
                            {
                                offerLetter = fileService.PrepareFileDownload(applicantDetails.OfferLetterUrl);

                                // Extract the file extension and prepare a sanitized file name
                                string fileExtension = Path.GetExtension(applicantDetails.OfferLetterUrl) ?? ".pdf";
                                string sanitizedName = string.Join("_", applicantDetails.Name.Split(Path.GetInvalidFileNameChars()));
                                string fileName = $"Offer_Letter_{sanitizedName}{fileExtension}";

                                await emailComService.SendEmailFromCompanyAsync(
                                    comId,
                                    applicantDetails.Email,
                                    emailRequest.Subject,
                                    "Offer Letter",
                                    offerLetter,
                                    fileName
                                );
                            }
                            else
                            {
                                // Send email without attachment if no offer letter URL
                                await emailComService.SendEmailFromCompanyAsync(
                                    comId,
                                    applicantDetails.Email,
                                    emailRequest.Subject,
                                    "Offer Letter"
                                );
                            }
                        }
                        finally
                        {
                            offerLetter?.Dispose();
                        }
                    }
                    catch (Exception ex)
                    {
                        failedEmails.Add($"Applicant ID: {applicant} - Error: {ex.Message}");
                    }
                }

                // Handle partial failures
                if (failedEmails.Any())
                {
                    return StatusCode(207, new
                    {
                        Message = "Some emails failed to send",
                        FailedEmails = failedEmails
                    });
                }

                return Ok("All emails sent successfully.");
            }
            catch (Exception)
            {
                throw;
            }
        }



        public async Task<string> GetCompanyLogoPath(CancellationToken token)
        {
            try
            {
                var comId = User.GetCompanyId(); ;

                if (string.IsNullOrEmpty(comId))
                {
                    throw new Exception("N/A"); // Default value if company ID is not available
                }

                var companyLogoPath = await _unitOfWork.companyRepository.SingleOrDefaultAsync(
                    selector: u => u.LogoImagePath,
                    predicate: u => u.Id == comId,
                    token: token
                );

                return companyLogoPath ?? "N/A"; // Return default value if logo path is null
            }
            catch (Exception ex)
            {
                throw;
            }
        }



        //highlight pdf or doc

        private List<XRect> GetWordPositions(UglyToad.PdfPig.PdfDocument pdfDocument, int pageIndex, string searchWord)
        {
            var positions = new List<XRect>();
            var page = pdfDocument.GetPage(pageIndex);
            var words = page.GetWords();

            foreach (var word in words)
            {
                if (word.Text.Contains(searchWord, StringComparison.OrdinalIgnoreCase))
                {
                    var rect = new XRect(
                        word.BoundingBox.Left,
                        word.BoundingBox.Top,
                        word.BoundingBox.Width,
                        word.BoundingBox.Height);

                    positions.Add(rect);
                }
            }

            return positions;
        }


        private bool SearchWordsInWordDocument(string filePath, List<string> searchWords, string searchType)
        {
            // Validate file existence and size
            var fileInfo = new FileInfo(filePath);
            if (!fileInfo.Exists || fileInfo.Length == 0)
            {
                throw new FileFormatException($"The file {filePath} is empty or does not exist.");
            }

            try
            {
                using (WordprocessingDocument doc = WordprocessingDocument.Open(filePath, false))
                {
                    var body = doc.MainDocumentPart?.Document.Body;
                    if (body == null) return false;

                    var text = body.InnerText ?? string.Empty;
                    var matchedWords = new HashSet<string>();

                    foreach (var word in searchWords)
                    {
                        var pattern = $@"\b{Regex.Escape(word)}\b";
                        var regex = new Regex(pattern, RegexOptions.IgnoreCase);
                        if (regex.IsMatch(text))
                        {
                            matchedWords.Add(word);
                        }
                    }

                    return searchType.Equals("all", StringComparison.OrdinalIgnoreCase)
                        ? matchedWords.Count > 0
                        : matchedWords.IsSupersetOf(searchWords);
                }
            }
            catch (Exception ex)
            {
                throw new FileFormatException($"Error processing Word document {filePath}: {ex.Message}");
            }
        }





        private bool HighlightWordsInPdf(string inputPath, string outputPath, List<string> searchWords, string searchType)
        {
            bool wordFoundInAnyPage = false;
            var matchedWords = new HashSet<string>();

            using (var pdfDocument = PdfReader.Open(inputPath, PdfDocumentOpenMode.Modify))
            using (var pdfPigDocument = UglyToad.PdfPig.PdfDocument.Open(inputPath))
            {
                int pageCount = pdfPigDocument.NumberOfPages;

                for (int i = 1; i <= pageCount; i++)
                {
                    var page = pdfPigDocument.GetPage(i);
                    var text = page.Text;
                    var matchesOnPage = new HashSet<string>();

                    foreach (var word in searchWords)
                    {
                        var pattern = $@"\b{Regex.Escape(word)}\b";
                        var regex = new Regex(pattern, RegexOptions.IgnoreCase);
                        if (regex.IsMatch(text))
                        {
                            matchesOnPage.Add(word);
                        }
                    }

                    matchedWords.UnionWith(matchesOnPage);

                    if (matchesOnPage.Count > 0)
                    {
                        wordFoundInAnyPage = true;
                        var pdfSharpPage = pdfDocument.Pages[i - 1];
                        var gfx = XGraphics.FromPdfPage(pdfSharpPage);

                        foreach (var match in matchesOnPage)
                        {
                            var positions = GetWordPositions(pdfPigDocument, i, match);
                            foreach (var position in positions)
                            {
                                var rect = new XRect(
                                    position.X,
                                    pdfSharpPage.Height - position.Y - position.Height,
                                    position.Width,
                                    position.Height);

                                if (rect.Width > 0 && rect.Height > 0)
                                {
                                    gfx.DrawRectangle(
                                        new XSolidBrush(XColor.FromArgb(128, 255, 255, 0)), rect);
                                }
                            }
                        }
                    }
                }

                if (wordFoundInAnyPage)
                {
                    pdfDocument.Save(outputPath);
                }

                return wordFoundInAnyPage;
            }
        }

        // Somewhere in your solution, e.g. in a DTOs folder:
        public class JobApplicantPair
        {
            public string JobPostId { get; set; }
            public string ApplicantId { get; set; }
        }


        [HttpPost]
        [ActionName("SearchAndHighlightDocuments")]
        public async Task<IActionResult> SearchAndHighlightDocuments(
        [FromForm] List<string> searchWords,
        [FromForm] string searchType,
        CancellationToken token = default)
        {

            var matchedFiles = new List<string>();
            var highlightedPdfs = new List<string>();

            var shortlistId = await _unitOfWork.recruitmentVariableRepository.GetShortlistId(token);

            var applicants = await _unitOfWork.variableRepository.GetApplicants(
                new GetApplicantsDTO { ComId = User.GetCompanyId(), MilestoneId = shortlistId },
                token);

            var jobApplicantPairs = applicants.Items.Select(a => new
            {
                JobPostId = a.JobPostId.ToString(),
                ApplicantId = a.ApplicantId.ToString()
            }).ToList();

            searchWords = searchWords?.Where(word => !string.IsNullOrWhiteSpace(word)).ToList() ?? new List<string>();

            foreach (var file in Directory.GetFiles(PdfDirectory))
            {
                var fileName = Path.GetFileName(file);
                var extension = Path.GetExtension(file).ToLower();
                var parts = fileName.Split('_');

                if (parts.Length < 2) continue;
                var jobpostid = parts[0];
                var applicantid = parts[1];

                if (!jobApplicantPairs.Any(pair =>
                    pair.JobPostId == jobpostid && pair.ApplicantId == applicantid))
                {
                    continue;
                }
                bool isMatch = false;
                try
                {
                    switch (extension)
                    {
                        case ".pdf":
                            var highlightedPdfPath = Path.Combine(
                                HighlightedPdfDirectory,
                                $"{Path.GetFileNameWithoutExtension(fileName)}_highlighted.pdf");

                            if (searchType == "all" && searchWords.Any())
                            {
                                isMatch = searchWords.All(word =>
                                    HighlightWordsInPdf(file, highlightedPdfPath, new List<string> { word }, "any"));
                            }
                            else if (searchType == "any" && searchWords.Any())
                            {
                                isMatch = searchWords.Any(word =>
                                    HighlightWordsInPdf(file, highlightedPdfPath, new List<string> { word }, "any"));
                            }

                            if (isMatch)
                            {
                                highlightedPdfs.Add(Path.GetFileName(highlightedPdfPath));
                                matchedFiles.Add(fileName);
                            }
                            break;

                        case ".doc":
                        case ".docx":
                            if (searchType == "all" && searchWords.Any())
                            {
                                isMatch = searchWords.All(word =>
                                    SearchWordsInWordDocument(file, new List<string> { word }, "any"));
                            }
                            else if (searchType == "any" && searchWords.Any())
                            {
                                isMatch = searchWords.Any(word =>
                                    SearchWordsInWordDocument(file, new List<string> { word }, "any"));
                            }

                            if (isMatch)
                            {
                                matchedFiles.Add(fileName);
                            }
                            break;
                    }
                }
                catch
                {

                }
            }

            return Ok(new { matchedFiles, highlightedPdfs });
        }

        public async Task<IActionResult> CheckDesignation([FromQuery] string designationId, [FromQuery] string departmentId, CancellationToken token)
        {
            var comId = User.GetCompanyId(); // Assuming you have a method to get the company ID
            var result = await _unitOfWork.jobDescriptionTemplateRepository.GetByConditionAsync(
                predicate: u => u.DesignationId == designationId &&
                                u.DepartmentId == departmentId &&
                                u.CompanyId == comId, token);

            return Ok(new { exists = result.Any() });
        }

        //public async Task<IActionResult> CheckJobId([FromQuery] double jobId, CancellationToken token)
        //{
        //    var comId = User.GetCompanyId(); // Assuming you have a method to get the company ID
        //    var result = await _unitOfWork.jobPostRepository.GetByConditionAsync(
        //        predicate: u => u.JobID == jobId && u.IsDelete != true &&
        //                        u.CompanyId == comId, token);

        //    return Ok(new { exists = result.Any() });
        //}

        public string GenerateQRCode(string jobId)
        {
            try
            {
                // Validate the job ID
                if (string.IsNullOrWhiteSpace(jobId))
                {
                    return "Invalid job ID provided.";
                }
                // Get the base URL dynamically from the current request
                string domain = $"{Request.Scheme}://{Request.Host}";

                // Use the dynamic domain to build the job URL
                string jobUrl = $"{domain}/Job/JobDetails?id={jobId}";

                // Save the QR code to the file system
                string savedFilePath = fileService.SaveQRCodeToFile(jobUrl, "Media/QRCodes");

                // Optionally, return the saved file path, or serve the file
                return savedFilePath;
            }
            catch (Exception)
            {
                throw;

            }



        }

        public async Task<IActionResult> GetQRCodePath(string jobPostId, CancellationToken token)
        {
            var comId = User.GetCompanyId(); // Assuming you have a method to get the company ID
            var result = await _unitOfWork.jobPostRepository.SingleOrDefaultAsync(selector: u => u.QRCodePath, token,
                predicate: u => u.Id == jobPostId && u.CompanyId == comId);
            return Ok(result);
        }

        public async Task<IActionResult> GetMailTemplate(string type, string jobPostId, CancellationToken token)
        {
            var employeeId = Request.GetEmployeeId(); // Assuming you have a method to get the user ID
            var comId = User.GetCompanyId(); // Assuming you have a method to get the company ID
            var VariableData = await _unitOfWork.variableRepository.SingleOrDefaultAsync(
                selector: u => u.Value, token,
                predicate: u => u.Type == type);
            var jobPost = await _unitOfWork.jobPostRepository.SingleOrDefaultAsync(
                selector: u => new { u.Title, CompanyName = u.Company != null ? u.Company.CompanyName : null },
                predicate: u => u.Id == jobPostId && u.CompanyId == comId,
            token: token
            );

            var employee = await _unitOfWork.employeeRepository.SingleOrDefaultAsync(
                selector: u => new
                {
                    u.FirstName,
                    u.LastName,
                    DesigName = u.Designation != null ? u.Designation.DesigName : null,
                    DeptName = u.Department != null ? u.Department.DeptName : null,
                    u.PrimaryEmail,
                    u.PrimaryMNo
                },
                predicate: u => u.Id == employeeId && u.CompanyId == comId,
                token: token);

            var result = VariableData
                .Replace("@@Position@@", jobPost?.Title ?? null)
                .Replace("@@Company@@", jobPost?.CompanyName ?? null)
                .Replace("@@Mail@@", employee?.PrimaryEmail ?? null)
                .Replace("@@No@@", employee?.PrimaryMNo ?? null)
                .Replace("@@Name@@", $"{employee?.FirstName ?? null} {employee?.LastName ?? null}")
                .Replace("@@Designation@@", employee?.DesigName ?? null)
                .Replace("@@Department@@", employee?.DeptName ?? null);


            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> SaveMarks([FromBody] AssignmentStatusDTO marks, CancellationToken token)
        {
            try
            {
                await _unitOfWork.assignmentRepository.SaveMarks(marks, token);
                await _unitOfWork.SaveAsync(token);
                return Ok("Success");
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAssessmentApplicant([FromBody] OfferLetterDTO dTO, CancellationToken token)
        {
            try
            {
                await _unitOfWork.applicantRepository.UpdateAssessmentApplicant(dTO, token);
                await _unitOfWork.SaveAsync(token);
                return Ok("Success");
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IActionResult> GetSourcesData(string jobPostId, CancellationToken token)
        {
            try
            {
                var comId = User.GetCompanyId(); // Assuming you have a method to get the company ID

                // Set the license context for non-commercial use
                ExcelPackage.License.SetNonCommercialOrganization("GTR");

                // Fetch the data from the repository
                var jobApplications = await _unitOfWork.applicantRepository.GetSourcesData(comId, jobPostId, token);

                // Ensure jobApplications is not null or empty
                if (jobApplications == null || !jobApplications.Any())
                {
                    return NotFound("No job applications found for the specified job post.");
                }

                // Create an Excel package using EPPlus
                using (var package = new ExcelPackage())
                {
                    // Create a worksheet
                    var worksheet = package.Workbook.Worksheets.Add("JobApplications");

                    // Add headers for job details
                    worksheet.Cells[1, 1].Value = "Job ID";
                    worksheet.Cells[1, 2].Value = "Job Name";

                    // Add job application details
                    for (int i = 0; i < jobApplications.Count; i++)
                    {
                        worksheet.Cells[i + 2, 1].Value = jobApplications[i].JobId;
                        worksheet.Cells[i + 2, 2].Value = jobApplications[i].Name;
                        worksheet.Cells[i + 2, 3].Value = jobApplications[i].HowDidYouKnow;
                    }

                    // Add a blank row before the sources summary
                    int lastRow = jobApplications.Count + 3;
                    worksheet.Cells[lastRow, 1].Value = "Sources Summary";
                    worksheet.Cells[lastRow, 1].Style.Font.Bold = true;

                    // Add headers for sources summary
                    worksheet.Cells[lastRow + 1, 1].Value = "Source";
                    worksheet.Cells[lastRow + 1, 2].Value = "Count";
                    worksheet.Cells[lastRow + 1, 3].Value = "Percentage";

                    // Get the first job application's HowDidYouKnowGroup dictionary
                    var howDidYouKnowGroup = jobApplications.FirstOrDefault()?.HowDidYouKnowGroup;

                    if (howDidYouKnowGroup != null)
                    {
                        // Add sources summary data
                        int rowIndex = 0;
                        foreach (var kvp in howDidYouKnowGroup)
                        {
                            worksheet.Cells[lastRow + 2 + rowIndex, 1].Value = kvp.Key; // Source
                            worksheet.Cells[lastRow + 2 + rowIndex, 2].Value = kvp.Value; // Count
                            worksheet.Cells[lastRow + 2 + rowIndex, 3].Value = (double)kvp.Value / howDidYouKnowGroup.Count * 100; // Percentage
                            rowIndex++;
                        }
                    }

                    // Auto-fit columns for better readability
                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                    // Convert the package to a byte array
                    var fileBytes = package.GetAsByteArray();

                    // Return the Excel file as a downloadable file
                    return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "JobApplications.xlsx");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private string AddParagraphTags(string input)
        {
            // Split the input by blank lines (paragraphs)
            string[] paragraphs = Regex.Split(input.Trim(), @"\n\s*\n");
            StringBuilder result = new StringBuilder();

            foreach (string paragraph in paragraphs)
            {
                // Trim the paragraph and check if it's not empty
                string trimmedParagraph = paragraph.Trim();
                if (!string.IsNullOrWhiteSpace(trimmedParagraph))
                {
                    // Check if the paragraph is the "Interview Details" section
                    if (trimmedParagraph.StartsWith("Interview Details:"))
                    {
                        // Split the section by single newlines and wrap each line in <p> tags
                        string[] lines = trimmedParagraph.Split('\n', StringSplitOptions.RemoveEmptyEntries);
                        foreach (string line in lines)
                        {
                            string trimmedLine = line.Trim();
                            if (!string.IsNullOrWhiteSpace(trimmedLine))
                            {
                                result.AppendLine($"<p>{trimmedLine}</p>");
                            }
                        }
                    }
                    else
                    {
                        // Wrap regular paragraphs in <p> tags
                        result.AppendLine($"<p>{trimmedParagraph}</p>");
                    }
                }
            }

            return result.ToString();
        }

        //public async Task<IActionResult> TemplateActivationUpdate([FromForm] TemplateActivationDTO templateActivationDTO, CancellationToken token)
        //{
        //    try
        //    {
        //        var comId = User.GetCompanyId(); // Assuming you have a method to get the company ID
        //        if (templateActivationDTO?.File != null && templateActivationDTO.File.Length != 0)
        //        {
        //            var existingFile = await _unitOfWork.jobDescriptionTemplateRepository.SingleOrDefaultAsync(selector: u => u.Attachment, token, predicate: u => u.Id == templateActivationDTO.TemplateId);
        //            if (!string.IsNullOrEmpty(existingFile))
        //            {
        //                fileService.DeleteFile(existingFile);
        //            }
        //            var filePath = fileService.FileUploadProcessing(templateActivationDTO?.File, "Media/JobTemplate");
        //            templateActivationDTO.FilePath = filePath;
        //        }
        //        var result = await _unitOfWork.jobDescriptionTemplateRepository.TemplateActivation(templateActivationDTO, token);
        //        await _unitOfWork.SaveAsync(token);
        //        return Ok();
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}


        [HttpPost]
        public async Task<IActionResult> TemplateActivationUpdate([FromForm] TemplateActivationDTO templateActivationDTO, CancellationToken token)
        {
            try
            {
                var comId = User.GetCompanyId(); // Assuming you have a method to get the company ID

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;

                // Existing template 
                var existingTemplate = await _unitOfWork.jobDescriptionTemplateRepository.GetByIdAsync(templateActivationDTO.TemplateId, token);
                if (existingTemplate != null)
                {
                    oldDetached = JsonSerializer.Deserialize<object>(
                        JsonSerializer.Serialize(existingTemplate, jsonOptions), jsonOptions
                    );
                }

                if (templateActivationDTO?.File != null && templateActivationDTO.File.Length != 0)
                {
                    var existingFile = await _unitOfWork.jobDescriptionTemplateRepository.SingleOrDefaultAsync(selector: u => u.Attachment, token, predicate: u => u.Id == templateActivationDTO.TemplateId);
                    if (!string.IsNullOrEmpty(existingFile))
                    {
                        fileService.DeleteFile(existingFile);
                    }
                    var filePath = fileService.FileUploadProcessing(templateActivationDTO?.File, "Media/JobTemplate");
                    templateActivationDTO.FilePath = filePath;
                }

                var result = await _unitOfWork.jobDescriptionTemplateRepository.TemplateActivation(templateActivationDTO, token);
                await _unitOfWork.SaveAsync(token);

                
                var newDetached = JsonSerializer.Deserialize<object>(
                    JsonSerializer.Serialize(templateActivationDTO, jsonOptions), jsonOptions
                );

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "JobDescriptionTemplate",
                    action: "Update",
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"TemplateId: {templateActivationDTO.TemplateId ?? "N/A"} | CompanyId: {comId ?? "N/A"}"
                );

                return Ok();
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        public async Task<IActionResult> SkipMilestone([FromBody] MilestoneStatusDTO milestoneStatusDTO, CancellationToken token)
        {
            try
            {
                var comId = User.GetCompanyId(); // Get Company ID
                var userId = User.GetUserId();   // Get User ID

                // Validate request
                if (milestoneStatusDTO == null ||
                    string.IsNullOrEmpty(milestoneStatusDTO.JobPostId) ||
                    string.IsNullOrEmpty(milestoneStatusDTO.RecruitmentVariable))
                {
                    return BadRequest("Invalid data provided.");
                }

                // Fetch applicant statuses
                var applicantStatuses = await _unitOfWork.applicantApplicationRepository
                    .GetByConditionAsync(
                        predicate: u => u.JobPostId == milestoneStatusDTO.JobPostId &&
                                        u.RecruitmentVarId == milestoneStatusDTO.MilestoneId,
                        token);

                var otherSteps = await _unitOfWork.applicantApplicationRepository
    .GetByConditionAsync(predicate: x => x.JobPostId == milestoneStatusDTO.JobPostId && x.RecruitmentVarId != milestoneStatusDTO.MilestoneId, token);

                foreach (var step in otherSteps)
                {
                    step.Status = Core.Enums.Status.Closed;
                }

                if (applicantStatuses != null && applicantStatuses.Any())
                {
                    foreach (var applicantStatus in applicantStatuses)
                    {
                        applicantStatus.Status = Core.Enums.Status.Completed;
                        applicantStatus.UpdateDate = DateTime.UtcNow;
                    }
                }

                // Update milestone
                var milestoneUpdated = await _unitOfWork.jobPostRepository
                    .MilestoneUpdateAsync(milestoneStatusDTO.MilestoneId, milestoneStatusDTO.JobPostId, userId, token);

                if (!milestoneUpdated)
                {
                    return StatusCode(500, "Failed to update milestone.");
                }

                await _unitOfWork.SaveAsync(token);

                return Ok("Milestone skipped and applicant statuses updated.");
            }
            catch (Exception ex)
            {
                // You can replace this with actual logging (e.g., _logger.LogError)
                throw new CustomException($"An error occurred while skipping the milestone: {ex.Message}", 500);
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveQuiz([FromForm] AssessmentDto quizDto, CancellationToken token)
        {
            try
            {
                if (quizDto == null)
                    return BadRequest("Invalid quiz data");


                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();
                var passmark = quizDto.PassMark;
                var CourseId = quizDto.CourseId;
                int sr = 0;
                foreach (var question in quizDto.Questions)
                {
                    PreonboardingQuiz assessment = null;

                    if (question.Type == "MCQ")
                    {
                        assessment = new PreonboardingQuiz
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
                            QuestionType = question.Type,
                            Question = question.Text,
                            Option_1 = "None",
                            Option_2 = "None",
                            Option_3 = "None",
                            Option_4 = "None",
                            QuestionImage = question.File,
                            AnswerImage1 = "None",
                            AnswerImage2 = "None",
                            AnswerImage3 = "None",
                            AnswerImage4 = "None",
                            Point = int.Parse(question.Marks),
                            PassMark = int.Parse(quizDto.PassMark),
                            QuestionSerial = sr,
                            Time = 0
                        };

                        for (int i = 0; i < question.Options.Count; i++)
                        {
                            switch (i)
                            {
                                case 0:
                                    assessment.Option_1 = question.Options[i].OptionText;
                                    assessment.AnswerImage1 = question.Options[i].File ?? "None";
                                    break;
                                case 1:
                                    assessment.Option_2 = question.Options[i].OptionText;
                                    assessment.AnswerImage2 = question.Options[i].File ?? "None";
                                    break;
                                case 2:
                                    assessment.Option_3 = question.Options[i].OptionText;
                                    assessment.AnswerImage3 = question.Options[i].File ?? "None";
                                    break;
                                case 3:
                                    assessment.Option_4 = question.Options[i].OptionText;
                                    assessment.AnswerImage4 = question.Options[i].File ?? "None";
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

                        assessment.CorrectAns = new string(correctCode);
                    }
                    else if (question.Type == "Checkbox")
                    {
                        assessment = new PreonboardingQuiz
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
                            QuestionType = question.Type,
                            Question = question.Text,
                            Option_1 = "None",
                            Option_2 = "None",
                            Option_3 = "None",
                            Option_4 = "None",
                            QuestionImage = question.File,
                            AnswerImage1 = "None",
                            AnswerImage2 = "None",
                            AnswerImage3 = "None",
                            AnswerImage4 = "None",
                            Point = int.Parse(question.Marks),
                            PassMark = int.Parse(quizDto.PassMark),
                            QuestionSerial = sr,
                            Time = 0
                        };
                        for (int i = 0; i < question.Options.Count; i++)
                        {
                            switch (i)
                            {
                                case 0:
                                    assessment.Option_1 = question.Options[i].OptionText;
                                    assessment.AnswerImage1 = question.Options[i].File ?? "None";
                                    break;
                                case 1:
                                    assessment.Option_2 = question.Options[i].OptionText;
                                    assessment.AnswerImage2 = question.Options[i].File ?? "None";
                                    break;
                                case 2:
                                    assessment.Option_3 = question.Options[i].OptionText;
                                    assessment.AnswerImage3 = question.Options[i].File ?? "None";
                                    break;
                                case 3:
                                    assessment.Option_4 = question.Options[i].OptionText;
                                    assessment.AnswerImage4 = question.Options[i].File ?? "None";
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

                        assessment.CorrectAns = new string(correctCode);
                    }
                    else if (question.Type == "Short")
                    {
                        assessment = new PreonboardingQuiz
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
                            QuestionType = question.Type,
                            Question = question.Text,
                            Option_1 = "None",
                            Option_2 = "None",
                            Option_3 = "None",
                            Option_4 = "None",
                            CorrectAns = question.Answer,
                            QuestionImage = question.File,
                            AnswerImage1 = "None",
                            AnswerImage2 = "None",
                            AnswerImage3 = "None",
                            AnswerImage4 = "None",
                            Point = int.Parse(question.Marks),
                            PassMark = int.Parse(quizDto.PassMark),
                            QuestionSerial = sr,
                            Time = 0
                        };
                    }
                    else if (question.Type == "Descriptive")
                    {
                        assessment = new PreonboardingQuiz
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
                            QuestionType = question.Type,
                            Question = question.Text,
                            Option_1 = "None",
                            Option_2 = "None",
                            Option_3 = "None",
                            Option_4 = "None",
                            CorrectAns = question.Answer,
                            QuestionImage = question.File,
                            AnswerImage1 = "None",
                            AnswerImage2 = "None",
                            AnswerImage3 = "None",
                            AnswerImage4 = "None",
                            Point = int.Parse(question.Marks),
                            PassMark = int.Parse(quizDto.PassMark),
                            QuestionSerial = sr,
                            Time = 0
                        };

                    }

                    await _unitOfWork.preonboardingQuizRepository.AddAsync(assessment);
                    await _unitOfWork.SaveAsync(token);
                    sr += 1;
                }

                return Ok(new { message = "Assessment data received successfully!", data = quizDto });
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateJobFromExcel([FromForm] IFormFile excelFile, CancellationToken token)
        {
            if (excelFile == null || excelFile.Length == 0)
            {
                return BadRequest(new { success = false, message = "Excel file is required." });
            }

            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();

                ExcelPackage.License.SetNonCommercialOrganization("GTR");

                var jobs = new List<JobDetailsDTO>();

                using (var stream = new MemoryStream())
                {
                    await excelFile.CopyToAsync(stream, token);
                    stream.Position = 0;

                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets[0]; // First sheet

                        // ----------------------------
                        // Read headers from row 1
                        // ----------------------------
                        var headers = new Dictionary<string, int>();
                        int col = 1;
                        while (!string.IsNullOrEmpty(worksheet.Cells[1, col].Text))
                        {
                            headers[worksheet.Cells[1, col].Text.Trim()] = col;
                            col++;
                        }

                        string GetValue(string header, int row) =>
                            headers.ContainsKey(header) ? worksheet.Cells[row, headers[header]].Text : null;

                        // ----------------------------
                        // Loop through job rows (row 2+)
                        // ----------------------------
                        int row = 2;
                        while (!string.IsNullOrEmpty(GetValue("DesignationName", row)))
                        {
                            var job = new JobDetailsDTO
                            {
                                Id = Guid.NewGuid().ToString(),
                                CompanyId = companyId,
                                UserId = userId,
                                DepartmentId = GetValue("DepartmentId", row),
                                DesignationName = GetValue("DesignationName", row) +
                                " (" + (string.IsNullOrEmpty(GetValue("DepartmentName", row))
                                        ? "No Department"
                                        : GetValue("DepartmentName", row)) + ")",
                                DesignationId = await _unitOfWork.designationRepository.GetOrCreateDesignationIdAsync(GetValue("DesignationName", row), GetValue("DepartmentId", row), companyId, userId, token),
                                Description = GetValue("Description", row),
                                RefId = GetValue("RefId", row),
                                JobTypes = await _unitOfWork.variableRepository.GetOrCreateJobTypeAsync(GetValue("JobType", row), GetValue("JobSubType", row), companyId, token),

                                JobTags = GetValue("JobTag", row)?
                                            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                            .Select(t => t.TrimStart('#'))
                                            .ToArray(),
                                Email = GetValue("E-mail", row),
                                LastDate = GetValue("LastDate", row),
                                PublishDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
                                SalaryMin = GetValue("MinimumSalary", row),
                                SalaryMax = GetValue("MaximumSalary", row),

                                Location = GetValue("Location", row),
                                JobId = GenerateJobId(GetValue("DesignationName", row) +
                                " (" + (string.IsNullOrEmpty(GetValue("DepartmentName", row))
                                        ? ""
                                        : GetValue("DepartmentName", row)) + ")"),

                                Responsibilities = GetValue("Responsibilities", row) != null
                                                                             ? SplitByBullets(GetValue("Responsibilities", row)).ToList()
                                                                             : new List<string>(),

                                Qualifications = GetValue("Qualifications", row) != null
                                                                             ? SplitByBullets(GetValue("Qualifications", row)).ToList()
                                                                             : new List<string>(),
                                Benefits = GetValue("Benefits", row) != null
                                                                             ? SplitByBullets(GetValue("Benefits", row)).ToList()
                                                                             : new List<string>(),
                                OtherInformation = GetValue("OtherInformation", row) != null
                                                                             ? SplitByBullets(GetValue("OtherInformation", row)).ToList()
                                                                             : new List<string>(),

                            };

                            // Generate QR code
                            job.QRCodePath = GenerateQRCode(job.Id);

                            jobs.Add(job);
                            row++;
                        }
                    }
                }

                // ----------------------------
                // Save jobs one by one
                // ----------------------------
                foreach (var jobModel in jobs)
                {
                    // Create job with milestones fetched from DB
                    await _unitOfWork.jobDescriptionTemplateRepository.CreateJobWithMilestoneAsync(jobModel);
                    await _unitOfWork.SaveAsync(token);

                    // Fetch job details
                    var job = await _unitOfWork.jobPostRepository.GetJobDetailsById(jobModel.Id, token);
                    if (job == null) continue;

                    // Generate RDLC report
                    var jobList = new List<JobDetailsDTO> { job };
                    var reportPath = Path.Combine(webHost.ContentRootPath, "ReportRDLC", "rptJobPost.rdlc");
                    var report = await reportService.GenerateJPGAsync(reportPath, RenderType.JPEG, "DataSet1", jobList);
                    var file = File(report.Report, report.ContentType);

                    // Save report as meta image
                    string savePath = Path.Combine(webHost.WebRootPath, "MetaImage");
                    job.MetaImagePath = fileService.SaveFileContentResult(file, savePath);

                    _unitOfWork.jobDescriptionTemplateRepository.UpdateJob(job);
                    await _unitOfWork.SaveAsync(token);
                }

                return Ok(new { success = true, message = $"{jobs.Count} job(s) created successfully from Excel!" });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static string GenerateJobId(string designationName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(designationName))
                    return null;

                string mainPart = Regex.Replace(designationName, @"\(.*?\)", "").Trim();
                string[] words = mainPart.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string abbreviation = string.Concat(Array.ConvertAll(words, w => w[0].ToString())).ToUpper();

                Match match = Regex.Match(designationName, @"\((\w)");
                abbreviation += match.Success ? $"({match.Groups[1].Value.ToUpper()}" : "(";

                string formattedDateTime = DateTime.Now.ToString("dd-MMM-yyyy-HH_mm_ss", CultureInfo.InvariantCulture);
                return $"{abbreviation}-{formattedDateTime})";
            }
            catch (Exception)
            {
                throw;
            }

        }

        public static string[] SplitByBullets(string text)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(text))
                    return Array.Empty<string>();

                // Define common bullet symbols
                char[] bullets = new char[] { '•', '', '*' };

                // Split by any bullet symbol
                var parts = text
                    .Split(bullets, StringSplitOptions.RemoveEmptyEntries)
                    .Select(p => p.Trim()) // remove leading/trailing spaces and newlines
                    .Where(p => !string.IsNullOrWhiteSpace(p)) // remove empty entries
                    .ToArray();

                return parts;
            }
            catch (Exception)
            {
                throw;
            }

        }


        public IActionResult DownloadJobPostExcelTemplate()
        {
            try
            {
                var uploads = Path.Combine(webHost.WebRootPath, "templates");
                var filePath = Path.Combine(uploads, "JobPost_Template.xlsx");

                if (!System.IO.File.Exists(filePath))
                    return NotFound(new { error = true, message = "Template not found. Please contact admin." });

                var fileBytes = System.IO.File.ReadAllBytes(filePath);
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "JobPost_Template.xlsx");
            }
            catch (Exception)
            {
                throw;
            }

        }

        [HttpGet]
        public async Task<IActionResult> GetJobPostCompany(string jobPostId, CancellationToken token)
        {
            var jobPost = await _unitOfWork.jobPostRepository.GetByIdAsync(jobPostId, token);
            return Ok(new { companyId = jobPost?.CompanyId });
        }



    }
}