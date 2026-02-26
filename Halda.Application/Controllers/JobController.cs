using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO;
using Halda.Core.Models;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.Utilities.FileUpload;
using Halda.Utilities.Report;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class JobController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IReportService reportService;
        private readonly IFileService _fileService;
        private readonly IWebHostEnvironment webhost;
        private readonly AuditLogDbContext _auditContext;
        public JobController(IUnitOfWork unitOfWork, IWebHostEnvironment webhost, IReportService reportService, IFileService fileService, AuditLogDbContext auditContext, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, auditContext, httpContextAccessor)

        {
            _unitOfWork = unitOfWork;
          this.webhost = webhost;
           this.reportService = reportService;
            _fileService = fileService;
            _auditContext = auditContext;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> JobDetails(string id, CancellationToken token)
       {
            var jobPost = await _unitOfWork.jobPostRepository.GetByIdAsync(id, token);
            if(jobPost.IsDelete == true)
            {
                throw new CustomException("Job Post is deleted", 400);
            }
            ViewBag.id = id;           
            ViewBag.Title = jobPost.Title;
            ViewBag.Desigation = jobPost.Designation;
            ViewBag.Description = jobPost.JobTypes != null && jobPost.JobTypes.Any()
            ? string.Join(", ", jobPost.JobTypes)
            : "";
            var PhotoUrl = jobPost.MetaImagePath;
            var fullImageUrl = $"{Request.Scheme}://{Request.Host}/{Url.Content(PhotoUrl)}";
            ViewBag.ImageUrl = fullImageUrl;
            return View();
        }
        //JobPostPdfGenerate Action By Fida
        public async Task<IActionResult> GetJobDetailsInPdf(string id, CancellationToken token)
        {

            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    throw new CustomException("Job ID is required.", 400);
                }

                var jobDetails = await _unitOfWork.jobPostRepository.GetJobDetailsById(id, token);


                if (jobDetails != null)
                {
                    var jobDetailsList = new List<JobDetailsDTO> { jobDetails };

       
                    var reportfolder = Path.Combine(webhost.ContentRootPath, "ReportRDLC", "rptJobPostPdfNew.rdlc");
                    var report = await reportService.GenerateReportAsync(reportfolder, RenderType.PDF, "DataSet1", jobDetailsList);
                    return File(report.Report, report.ContentType);

                }
                else
                {
                    throw new CustomException("Job details not found.", 404);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }

        }

        [HttpGet]
        public async Task<IActionResult> GetJobDetails(string id, CancellationToken token)
        {
            try
            {
                // Check if the ID is valid
                if (string.IsNullOrEmpty(id))
                {
                    //return BadRequest(new { success = false, message = "Job ID is required." });
                    throw new CustomException("Job ID is required.", 400);
                }


                var jobDetails = await _unitOfWork.jobPostRepository.GetJobDetailsById(id, token);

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
                // Log the exception for internal purposes (if logging is set up)
                // _logger.LogError(ex, "An error occurred while processing job details.");

                //  return StatusCode(500, new { success = false, message = "An error occurred while processing your request." });

                throw;
            }
        }



        //Byfida
        [HttpGet]
        public async Task<IActionResult> GetJobDetailsForReport(string id, CancellationToken token, RenderType type)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    throw new CustomException("Job ID is required.", 400);
                }

                var jobDetails = await _unitOfWork.jobPostRepository.GetJobDetailsById(id, token);


                if (jobDetails != null)
                {
                    var jobDetailsList = new List<JobDetailsDTO> { jobDetails };

                    var reportfolder = Path.Combine(webhost.ContentRootPath, "ReportRDLC", "rptJobPost.rdlc");
                    var report = await reportService.GenerateReportAsync(reportfolder, type, "DataSet1", jobDetailsList);
                    var file = File(report.Report, report.ContentType);
                    string savePath = Path.Combine(webhost.WebRootPath, "MetaImage");
                    _fileService.SaveFileContentResult(file, savePath);
                    await _unitOfWork.SaveAsync(token);
                    return Ok();
                }
                else
                {
                    throw new CustomException("Job details not found.", 404);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }

        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> JobApplication(string id, CancellationToken token)
        {
            try
            {
                var jobPost = await _unitOfWork.jobPostRepository.GetByIdAsync(id, token);
                if (jobPost == null)
                {
                    // Handle case where the job post is not found
                    throw new Exception(); // You can also return a custom error view if needed
                }

                if (jobPost.IsDelete == true)
                {
    
                    throw new Exception(); // You can also return a custom error view if needed
                }

                DateOnly currentDate = DateOnly.FromDateTime(DateTime.UtcNow);

                if (jobPost.LastDate < currentDate)
                {
                    // Handle case where the job post is expired
                    throw new Exception("Last Date Expired"); // You can also return a custom error view if needed
                }

                var applicantId = User.GetUserId();
                ViewBag.applicantId = applicantId;
                ViewBag.Id = id;
                ViewBag.JobName = jobPost.Title;

                return View();
            }
            catch (Exception)
            {
                throw;
            }
        }


        //[HttpPost]
        //public async Task<bool> DeleteJobPost(string id, CancellationToken token)
        //{
        //    if (string.IsNullOrEmpty(id))
        //    {
        //        throw new CustomException("JobPostId is required", 400);
        //    }

        //    try
        //    {
        //        // Call the repository method to delete the job post
        //        var jobpost = await _unitOfWork.jobPostRepository.GetByIdAsync(id, token);
        //        jobpost.IsDelete = true;
        //        // Save the changes with the cancellation token
        //        await _unitOfWork.SaveAsync(token);

        //        return true;
        //    }
        //    catch (OperationCanceledException ex)
        //    {
        //        // Handle cancellation explicitly
        //        throw new Exception(ex.Message);
        //    }
        //    catch (Exception)
        //    {
        //        // Handle the general exception with logging or additional context if needed
        //        throw;
        //    }
        //}

        [HttpPost]
        public async Task<bool> DeleteJobPost(string id, CancellationToken token)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new CustomException("JobPostId is required", 400);
            }

            try
            {
                // Fetch the existing job post for audit
                var jobpost = await _unitOfWork.jobPostRepository.GetByIdAsync(id, token);
                if (jobpost == null)
                {
                    throw new CustomException($"Job post with ID {id} not found.", 404);
                }

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                
                var oldDetached = JsonSerializer.Deserialize<JobPost>(
                    JsonSerializer.Serialize(jobpost, jsonOptions), jsonOptions
                );

                
                jobpost.IsDelete = true;
                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "JobPost",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"JobPostId: {id} | Title: {jobpost.Title ?? "N/A"} | DesignationId: {jobpost.DesignationId ?? "N/A"}"
                );

                return true;
            }
            catch (OperationCanceledException ex)
            {
                // Handle cancellation explicitly
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                // Handle the general exception with logging or additional context if needed
                throw;
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetDocsList(string jobPostId, CancellationToken token)
        {
            try
            {
                var comId = User.GetCompanyId();
                var result = await _unitOfWork.jobPostRepository.SingleOrDefaultAsync(
                    selector: u => new { u.Documents, u.OptionalDocuments }, // Project both properties
                    token: token,
                    predicate: u => u.Id == jobPostId
                );

                // Access the results
                var documents = result != null && !string.IsNullOrEmpty(result.Documents)
                    ? JsonSerializer.Deserialize<List<DocumentDto>>(result.Documents)
                    : new List<DocumentDto>();
                var optionalDocuments = result != null && !string.IsNullOrEmpty(result.OptionalDocuments)
                    ? JsonSerializer.Deserialize<List<DocumentDto>>(result.OptionalDocuments)
                    : new List<DocumentDto>();
                return Ok(new { documents, optionalDocuments });
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetApplicationInfo(string applicantId, CancellationToken token)
        {
            try
            {
                var applicationInfo = await _unitOfWork.applicantRepository.GetApplicationInfo(applicantId, token);
                return Ok(applicationInfo);
            }
            catch (Exception)
            {
                throw;
            }
        }


    }
}
