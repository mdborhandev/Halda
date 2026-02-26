using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO.PreOnboarding;
using Halda.Core.Enums;
using Halda.Core.Models.Attendance;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Halda.Utilities.FileUpload;
using Halda.Utilities.Report;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.IO.Compression;


namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class JobApplicationController : BaseController
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IFileService fileService;
        private readonly IReportService reportService;
        private readonly IWebHostEnvironment webhost;

        public JobApplicationController(IUnitOfWork _unitOfWork, IFileService fileService, IReportService reportService, IWebHostEnvironment webhost, IHttpContextAccessor httpContextAccessor) : base(_unitOfWork, httpContextAccessor)
        {
            unitOfWork = _unitOfWork;
            this.fileService = fileService;
            this.reportService = reportService;
            this.webhost = webhost;
        }


        public async Task<IActionResult> JobDetails(string jobPostId, string userId, CancellationToken token)
        {
            var applicaion = await unitOfWork.applicantRepository.GetJobApplication(userId, jobPostId, token);

            ViewBag.date = applicaion.DateApplied?.ToString("yyyy-MM-dd") ?? string.Empty;
            ViewBag.JobPostId = jobPostId;
            ViewBag.userId = userId;
            return View();
        }

        public IActionResult JobDashboard()
        {
            var userId = User.GetUserId();
            // var userId = "838c9aea-ee7c-4dc9-9a18-fc4800d66c4d";
            // var userId = "70252bac-10c3-4514-b1a9-433b4a8b8760";
            ViewBag.userId = userId;
            return View();
        }
        public async Task<List<JobDashboardDTO>> GetAppliedJobsByUserId(string userId, CancellationToken token)
        {


            var result = await unitOfWork.applicantRepository.GetApplicantJobApplicationsAsync(userId);

            return result;
        }

        [HttpPost]
        public async Task<IActionResult> AddApplicant([FromForm] JobApplicationDTO model, CancellationToken token)
        {
            try
            {
                // Check if the applicant has already applied for this job
                if (!string.IsNullOrEmpty(model.ApplicantId) && !string.IsNullOrEmpty(model.JobPostId))
                {
                    var existingApplication = await unitOfWork.applicantRepository.GetJobApplication(model.ApplicantId, model.JobPostId, token);
                    if (existingApplication != null)
                    {
                        throw new Exception("You have already applied for this job.");
                    }
                }

                token.ThrowIfCancellationRequested();

                if (model.DocumentsFile != null && model.DocumentsFile.Any())
                {
                    var documentsList = new List<DocumentModel>();
                    foreach (var document in model.DocumentsFile)
                    {
                        if (document.File != null)
                        {
                            string savedFilePath;
                            if (document.Type?.ToLower().Trim() == "resume")
                            {
                                var fileName = $"{model.JobPostId}_{model.ApplicantId}_{Guid.NewGuid()}";
                                savedFilePath = fileService.FileUploadProcessing(document.File, "Media/ApplicantDocFile", fileName);
                                model.ResumeUrl = savedFilePath;
                            }
                            else
                            {
                                savedFilePath = fileService.FileUploadProcessing(document.File, "Media/ApplicantDocFile");
                            }

                            documentsList.Add(new DocumentModel
                            {
                                Type = document.Type,
                                FilePath = savedFilePath
                            });

                        }
                    }
                    // Convert the entire list to JSON string
                    model.Documents = JsonConvert.SerializeObject(documentsList);
                }

                // Process and save files for OptionalDocs
                if (model.OptionalDocsFile != null && model.OptionalDocsFile.Any())
                {
                    var optionalDocsList = new List<DocumentModel>();
                    foreach (var document in model.OptionalDocsFile)
                    {
                        if (document.File != null)
                        {
                            string savedFilePath = fileService.FileUploadProcessing(document.File, "Media/ApplicantDocFile");
                            optionalDocsList.Add(new DocumentModel
                            {
                                Type = document.Type,
                                FilePath = savedFilePath
                            });
                        }
                    }
                    // Convert the entire list to JSON string
                    model.OptionalDocs = JsonConvert.SerializeObject(optionalDocsList);
                }

                // Process profile photo
                if (model.Photo != null)
                {
                    var photoPath = fileService.FileUploadProcessing(model.Photo, "Media/ApplicantPhoto");
                    model.PhotoPath = photoPath;
                }

                // Set the DateApplied if it's not already set
                if (model.DateApplied == null)
                {
                    model.DateApplied = DateTime.UtcNow;
                }

                // Pass the processed data to the repository
                var response = await unitOfWork.applicantRepository.CreateApplicantAsync(model, token);
                await unitOfWork.SaveAsync(token);

                return Ok(new { success = true, message = "Application submitted successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        public async Task<JobDetailsViewModel> GetJobDetailsById(string jobPostId, string userId, CancellationToken token)
        {
            // Fetch job details and applicant details concurrently to reduce wait time
            var result = await unitOfWork.applicantRepository.GetJobDetailsById(jobPostId, userId, token);
            var applicant = await unitOfWork.applicantRepository.GetJobApplication(userId, jobPostId, token);


            if (result != null && applicant != null)
            {
                result.OfferLetter = applicant.OfferLetter;
                result.OfferLetterURL = !string.IsNullOrEmpty(applicant.OfferLetterUrl);
                result.ValidTill = applicant.OfferLetterValidity?.ToString("dd-MMM-yyyy");
                result.InterviewDate = applicant.InterviewDate?.ToString("dd-MMM-yyyy");
            }

            return result ?? new JobDetailsViewModel(); // Return a default instance if result is null
        }


        //DONE BY FIDA 
        public async Task<IActionResult> GetJobApplicantReport(string jobPostId, string userId, CancellationToken token, RenderType type)
        {
            try
            {
                // Fetch job details and applicant details concurrently
                var result = await unitOfWork.applicantRepository.GetJobApplicantsById(jobPostId, userId, token);
                var applicant = await unitOfWork.applicantRepository.GetJobApplication(userId, jobPostId, token);
                var companyheaderpath = applicant?.Company?.HeaderImagePath;
                var CompanyLogo = (!string.IsNullOrEmpty(companyheaderpath) && System.IO.File.Exists(companyheaderpath))
                     ? System.IO.File.ReadAllBytes(companyheaderpath)
                     : null;

                if (result == null || applicant == null)
                {
                    return NotFound(new { Message = "Job post or applicant not found." });
                }

                // Assign applicant-specific details
                result.OfferLetter = applicant.OfferLetter;
                result.OfferLetterURL = !string.IsNullOrEmpty(applicant.OfferLetterUrl);
                result.ValidTill = applicant.OfferLetterValidity?.ToString("dd-MMM-yyyy");
                result.CompanyHeader = CompanyLogo;
                var jobDetailsList = new List<JobDetailsViewModel> { result };

                // Generate RDLC Report
                var reportFolder = Path.Combine(webhost.ContentRootPath, "ReportRDLC", "rptJobApplicant.rdlc");
                var report = await reportService.GenerateReportAsync(reportFolder, type, "DataSet1", jobDetailsList);

                return File(report.Report, report.ContentType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while processing the request.", Error = ex.Message });
            }
        }



        [HttpPost]
        public async Task<IActionResult> DownloadAssignment([FromBody] List<string> assignmentIds, CancellationToken token)
        {
            try
            {
                if (assignmentIds == null || !assignmentIds.Any())
                {
                    throw new Exception();
                }

                int fileCount = 0; // Track number of files added

                // Create a memory stream to hold the zip file
                using var memoryStream = new MemoryStream();
                using (var zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var assignmentId in assignmentIds)
                    {
                        // Get the filepath from the database using the assignmentId
                        var assignment = await unitOfWork.applicantRepository.GetFilePath(assignmentId, token);
                        if (assignment == null)
                        {
                            throw new CustomException($"Assignment {assignmentId} not found.", 404);
                        }

                        // Skip if this assignment contains URLs (IsFile = false)
                        if (!assignment.IsFile)
                        {
                            continue; // Skip to the next assignment
                        }

                        // Deserialize the filepath only if IsFile is true
                        var files = JsonConvert.DeserializeObject<List<FilesInfo>>(assignment.Files);

                        // Create a folder for the current assignment
                        var assignmentFolder = zipArchive.CreateEntry(assignment.Title + "/", CompressionLevel.Optimal);

                        foreach (var file in files)
                        {
                            try
                            {
                                // Prepare the file stream for the specified file path
                                using var fileStream = fileService.PrepareFileDownload(file.FilePath);

                                // Create a new zip entry for the file in the assignment folder
                                var zipEntry = zipArchive.CreateEntry(Path.Combine(assignment.Title, file.FileName), CompressionLevel.Optimal);

                                using (var entryStream = zipEntry.Open())
                                {
                                    await fileStream.CopyToAsync(entryStream, token);
                                }

                                fileStream.Close();
                                fileCount++; // Increment file count for each file successfully added
                            }
                            catch (Exception ex)
                            {
                                // You might want to log the error or handle it in a specific way
                                throw new CustomException($"Error processing file {file.FileName}: {ex.Message}", 500);
                            }
                        }
                    }
                }

                // Check if any files were added
                if (fileCount == 0)
                {
                    return BadRequest("No files found to download. The selected assignments may contain only URLs.");
                }

                // Reset the memory stream position to the beginning
                memoryStream.Position = 0;

                // Return the zip file as a FileContentResult
                return File(memoryStream.ToArray(), "application/zip", $"Assignments_{string.Join("_", assignmentIds)}.zip");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [HttpPost]
        public async Task<IActionResult> UploadAssignment([FromForm] AssignmentDTO assignmentDto, CancellationToken token)
        {
            try
            {

                if (assignmentDto == null)
                {
                    throw new Exception("Assignment data is required.");
                }


                // Initialize list to store file information
                var filesList = new List<Dictionary<string, string>>();

                // Save uploaded files and populate the files list
                var files = Request.Form.Files; // Get the uploaded files from the request
                if (files != null && files.Count > 0)
                {
                    foreach (var file in files)
                    {
                        // Check for cancellation request before processing each file
                        token.ThrowIfCancellationRequested();

                        if (file.Length > 0)
                        {
                            // Process each file and get its path
                            string filePath = fileService.FileUploadProcessing(file, "Media/SubmittedAssignments");

                            // Add file details to the list as a dictionary
                            filesList.Add(new Dictionary<string, string>
                    {
                        { "FileName", file.FileName },
                        { "FilePath", filePath }
                    });
                        }
                    }
                }

                // Serialize the files list to JSON
                var filesJson = JsonConvert.SerializeObject(filesList);

                // Check for cancellation request before saving to the database
                token.ThrowIfCancellationRequested();

                // Save assignment to the database, including the serialized files
                var result = await unitOfWork.applicantRepository.SaveAssignment(assignmentDto, filesJson, token);

                if (result != "Success")
                {
                    throw new Exception();
                }
                await unitOfWork.SaveAsync(token);
                // Return success response
                return Ok(new { message = "Assignment saved successfully!" });
            }

            catch (Exception)
            {
                throw;
            }
        }


        [HttpPost]
        public async Task<IActionResult> OfferLetter([FromBody] OfferLetterDTO offerLetterDTO, CancellationToken token)
        {
            if (offerLetterDTO == null)
            {
                throw new Exception("Invalid offer letter data.");
            }

            try
            {
                var comId = User.GetCompanyId();
                offerLetterDTO.ComId = comId;

                var result = await unitOfWork.applicantRepository.OfferLetter(offerLetterDTO, token);

                if (offerLetterDTO.Decision)
                {
                    var designationId = await unitOfWork.jobPostRepository.SingleOrDefaultAsync(
                        selector: u => u.DesignationId,
                        token,
                        predicate: u => u.Id == offerLetterDTO.JobPostId);

                    var application = await unitOfWork.applicantRepository.GetJobApplication(
                        offerLetterDTO.ApplicantId,
                        offerLetterDTO.JobPostId,
                        token);

                    var model = new EmpLeaveAvailDto
                    {
                        DesignationId = designationId,
                        DepartmentId = await unitOfWork.designationRepository.SingleOrDefaultAsync(
                            selector: u => u.DepartmentId,
                            token,
                            predicate: u => u.Id == designationId),
                        ApplicationId = application?.Id
                    };

                    // Always call SetForApproval - it handles the check internally
                    await SetForApproval(model, application?.CompanyId, token);
                }

                await unitOfWork.SaveAsync(token);
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> RejectReason([FromBody] OfferLetterDTO offerLetterDTO, CancellationToken token)
        {


            try
            {
                var result = await unitOfWork.applicantRepository.RejectReason(offerLetterDTO, token);
                await unitOfWork.SaveAsync(token);
                return Ok(result); // Return the result for better feedback
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpPost]
        public async Task<IActionResult> InterviewSurvey([FromBody] InterviewSurveyDTO interviewSurveyDTO, CancellationToken token)
        {


            try
            {
                var result = await unitOfWork.applicantRepository.InterviewSurvey(interviewSurveyDTO, token);
                unitOfWork.SaveAsync(token);
                return Ok(result); // Return the result for better feedback
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [HttpPost]
        public async Task<IActionResult> DownloadOfferLetter([FromBody] string jobPostId, CancellationToken token)
        {
            try
            {
                // Validate jobPostId
                if (string.IsNullOrEmpty(jobPostId))
                {
                    return BadRequest("Job post ID cannot be null or empty.");
                }

                // Get user and company information
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized("User information is missing.");
                }



                // Fetch job application details
                var jobApplication = await unitOfWork.applicantRepository.GetJobApplication(userId, jobPostId, token);
                if (jobApplication == null)
                {
                    return NotFound("Offer letter not found.");
                }

                var jobPost = await unitOfWork.jobPostRepository.SingleOrDefaultAsync(
                    selector: u => new
                    {
                        u.Title,
                        CompanyName = u.Company != null ? u.Company.CompanyName : "N/A"
                    },
                    predicate: u => u.Id == jobPostId && u.CompanyId == jobApplication.CompanyId,
                    token: token
                );

                // Validate offer letter URL
                if (string.IsNullOrEmpty(jobApplication.OfferLetterUrl))
                {
                    return NotFound("Offer letter URL is missing.");
                }

                // Prepare the file for download
                using var fileStream = fileService.PrepareFileDownload(jobApplication.OfferLetterUrl);
                if (fileStream == null)
                {
                    return NotFound("Offer letter file could not be retrieved.");
                }

                // Create a zip archive
                using var memoryStream = new MemoryStream();
                using (var zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    // Create a zip entry for the offer letter
                    var extension = Path.GetExtension(jobApplication.OfferLetterUrl);
                    var fileName = $"{jobPost.Title}_{jobPost.CompanyName}_OfferLetter{extension}";
                    var zipEntry = zipArchive.CreateEntry(fileName, CompressionLevel.Optimal);

                    using (var entryStream = zipEntry.Open())
                    {
                        await fileStream.CopyToAsync(entryStream, token); // Copy file stream to zip entry
                    }
                }

                // Reset the memory stream position to the beginning
                memoryStream.Position = 0;

                // Return the zip file as a FileContentResult
                return File(memoryStream.ToArray(), "application/zip", $"OfferLetter.zip");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IActionResult> GetApplicationDetails(string jobApplicationId, CancellationToken token)
        {
            try
            {
                var applicantId = User.GetUserId();
                //var applicantId = "3c4ddf6f-d7b7-466f-af1f-782bc8d5fbb8";
                //jobApplicationId = "6b0b1bd8-476b-422f-855c-6d178e06bbdf";
                var data = await unitOfWork.applicantRepository.GetJobApplication(applicantId, jobApplicationId, token);

                var result = new JobApplicationWithStatus();
                result.HowDidYouKnow = data.HowDidYouKnow;
                result.ApplyingPosition = data.ApplyingPosition;
                result.Name = data.Name;
                result.Email = data.Email;
                result.PhoneNumber = data.PhoneNumber;
                result.Skills = data.Skills;
                result.CurrentLocation = data.CurrentLocation;
                result.Experience = data.Experience;
                result.LinkedinProfileLink = data.LinkedinProfileLink;
                result.PreviousJobCompanyName = data.PreviousJobCompanyName;
                result.CurrentSalary = data.CurrentSalary;
                result.ExpectedSalary = data.ExpectedSalary;
                result.CoverLetter = data.CoverLetter;
                result.University = data.University;
                return Ok(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAssignmentStarted([FromBody] AssignmentStatusUpdateModel model, CancellationToken token)
        {
            try
            {
                model.ApplicantId = User.GetUserId();
                if (model == null || string.IsNullOrEmpty(model.Id) || string.IsNullOrEmpty(model.ApplicantId))
                {
                    return BadRequest(new { message = "Invalid request data" });
                }

                bool isUpdated = await unitOfWork.applicantRepository.UpdateAssignmentStartedStatusAsync(model.Id, model.ApplicantId, model.IsStarted, token);

                if (!isUpdated)
                    return NotFound(new { message = "Assignment not found" });

                return Ok(new { message = "Assignment started status updated successfully" });
            }
            catch (Exception)
            {
                throw;
            }

        }


        private async Task SetForApproval(EmpLeaveAvailDto model, string comId, CancellationToken token)
        {
            try
            {
                var userId = User.GetUserId();

                // Fetch approval levels for Recruitment
                var approvalLevels = await unitOfWork.approvalLevelRepository
                    .GetApprovalLevelsByTypeAndCompanyId("Recruitment", comId, token);

                // Check if approval levels exist
                if (approvalLevels == null || !approvalLevels.Any())
                {
                    // No approval levels configured - create pending record
                    var pendingApproval = new ApprovalData
                    {
                        Id = Guid.NewGuid().ToString(),
                        ApprovaerID = "PENDING",
                        tblvalueid = model.ApplicationId,
                        ApprovalType = "Recruitment",
                        CompanyId = comId,
                        Status = Status.Pending,
                        LevelOrder = 0,
                        DateAdded = DateTime.UtcNow
                    };

                    await unitOfWork.approvalDataReposiotry.AddAsync(pendingApproval);
                    return; // Exit early
                }

                // Process Approval Levels (approval levels exist)
                List<ApprovalData> approvalDataList = new();

                foreach (var level in approvalLevels.Where(l => l.ApprovalType == "Recruitment"))
                {
                    var associatedType = level.AssociatedType ?? string.Empty;
                    bool isMatching = false;

                    switch (associatedType)
                    {
                        case "All":
                            isMatching = true;
                            break;

                        case "Designation":
                            isMatching = level.AssociatedId == model.DesignationId;
                            break;

                        case "Department":
                            isMatching = level.AssociatedId == model.DepartmentId;
                            break;

                        default:
                            isMatching = false;
                            break;
                    }

                    if (isMatching)
                    {
                        approvalDataList.Add(new ApprovalData
                        {
                            Id = Guid.NewGuid().ToString(),
                            ApprovalType = level.ApprovalType,
                            ApprovaerID = level.ApproverId,
                            Status = Status.Pending,
                            tblvalueid = model.ApplicationId,
                            CompanyId = comId,
                            LevelOrder = level.LevelOrder,
                            CreatedByUserId = userId
                        });
                    }
                }

                // Save Approval Data if available
                if (approvalDataList.Any())
                {
                    await unitOfWork.approvalDataReposiotry.AddRangeAsync(approvalDataList);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
