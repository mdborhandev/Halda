using Halda.Core.DTO;
using Halda.Core.DTO.PreOnboarding;
using Halda.Core.Enums;
using Halda.Core.Models;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Globalization;



namespace Halda.DataAccess.Repositories.Implementation
{
    public class ApplicantRepository : BaseRepository2nd<Applicant, string>, IApplicantRepository
    {
        public ApplicantRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }


        public async Task<Assignment> GetFilePath(string id, CancellationToken token)
        {
            return await _dbContext.Assignments
                .Where(a => a.Id == id)
                .FirstOrDefaultAsync(token);
        }

        public async Task<ApplicantAssignment> GetSubmittedFilePath(string applicantId, string jobPostId, string assignmentId, int? serial, CancellationToken token)
        {
            return await _dbContext.ApplicantsAssignments
                .Where(a => a.ApplicantId == applicantId && a.AssignmentId == assignmentId && a.Serial == serial && a.JobPostId == jobPostId)
                .Include(a => a.Assignment)
                .FirstOrDefaultAsync(token);
        }

        public async Task<JobApplication> GetJobApplication(string applicantId, string jobPostId, CancellationToken token)
        {
            return await _dbContext.JobApplications
                .Where(a => a.ApplicantId == applicantId && a.JobPostId == jobPostId)
                .Include(a => a.JobPost)  // Includes the JobPost entity
                    .ThenInclude(j => j.Company)  // Includes the Company related to JobPost
                .FirstOrDefaultAsync(token);
        }


        public bool CreateApplicant(ApplicantDTO applicant)
        {
            try
            {
                Applicant obj = new Applicant
                {
                    ApplicantId = applicant.ApplicantId,
                    PrimaryEmail = applicant.PrimaryEmail,
                    FirstName = applicant.FirstName,
                    LastName = applicant.LastName,
                };

                _dbContext.Applicants.Add(obj);
                return true;
            }

            catch (Exception ex)
            {
                return false;
            }

        }


        public async Task<string> CreateApplicantAsync(JobApplicationDTO jobApplicationDto, CancellationToken token)
        {
            try
            {
                // Retrieve CompanyId for the job post asynchronously
                var comId = await _dbContext.JobPosts
                                           .Where(p => p.Id == jobApplicationDto.JobPostId)
                                           .Select(p => p.CompanyId)
                                           .FirstOrDefaultAsync(token);

                if (comId == string.Empty) // Check for invalid company Id
                {
                    throw new ArgumentException("Invalid JobPostId. CompanyId not found.");
                }

                jobApplicationDto.CompanyId = comId;

                // Map DTO to JobApplication entity
                var jobApplication = jobApplicationDto.Adapt<JobApplication>();

                // Add job application to the context
                await _dbContext.JobApplications.AddAsync(jobApplication, token);

                // Retrieve related milestones for the job post
                var milestones = await _dbContext.JobMileStones
                                                 .Where(p => p.JobPostId == jobApplication.JobPostId)
                                                 .ToListAsync(token);

                // Prepare and add ApplicantApplicationStatus for each milestone
                var applicationStatuses = milestones.Select(milestone => new ApplicantApplicationStatus
                {
                    ApplicantId = jobApplication.ApplicantId,
                    RecruitmentVarId = milestone.RecruitmentVarId,
                    MilestoneId = milestone.Id,
                    JobPostId = jobApplication.JobPostId,
                    Status = Core.Enums.Status.NotStarted
                }).ToList();

                await _dbContext.ApplicantApplicationStatus.AddRangeAsync(applicationStatuses, token);


                return "Success";
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<string> UpdateMilestoneStatus(MilestoneStatusDTO milestoneStatusDTO, CancellationToken token)
        {
            try
            {
                // Retrieve the milestone and its related applicants in a single query
                var milestone = await _dbContext.JobMileStones
                    .Where(m => m.RecruitmentVarId == milestoneStatusDTO.MilestoneId && m.JobPostId == milestoneStatusDTO.JobPostId)
                    .Select(m => new
                    {
                        Milestone = m,
                        Applicants = _dbContext.ApplicantApplicationStatus
                            .Where(a => a.RecruitmentVarId == m.RecruitmentVarId && a.JobPostId == m.JobPostId &&
                                        milestoneStatusDTO.ApplicantId.Contains(a.ApplicantId))
                            .ToList()
                    })
                    .FirstOrDefaultAsync(token);

                int maxSerial = _dbContext.ApplicantApplicationStatus
                    .Where(a => a.JobPostId == milestoneStatusDTO.JobPostId && a.RecruitmentVarId == milestoneStatusDTO.MilestoneId)
                    .Select(a => (int?)a.Serial)
                    .Max() ?? 0;

                // Check if the milestone exists
                if (milestone == null || milestone.Milestone == null)
                {
                    return "Milestone not found";
                }

                // Update the milestone status to Completed if decision is true
                if (milestoneStatusDTO.Decision)
                {
                    milestone.Milestone.Status = Core.Enums.Status.Completed;
                }

                // Update the status of the applicants
                if (milestone.Applicants.Any())
                {
                    foreach (var applicant in milestone.Applicants)
                    {
                        applicant.Status = milestoneStatusDTO.Decision
                            ? Core.Enums.Status.Completed
                            : Core.Enums.Status.Rejected;

                        var otherSteps = _dbContext.ApplicantApplicationStatus
                            .Where(x => x.JobPostId == milestoneStatusDTO.JobPostId && x.ApplicantId == applicant.ApplicantId && x.RecruitmentVarId != milestoneStatusDTO.MilestoneId)
                            .ToList();

                        foreach (var step in otherSteps)
                        {
                            step.Status = Core.Enums.Status.Closed;
                        }

                        applicant.UpdateDate = DateTime.UtcNow;
                        if (milestoneStatusDTO.Reason != null)
                        {
                            applicant.Reason = milestoneStatusDTO.Reason;
                        }

                        // Assign the correct serial number from ApplicantsWithSerial
                        var matchedSerial = milestoneStatusDTO.ApplicantsWithSerial
                            .FirstOrDefault(x => x.ApplicantId == applicant.ApplicantId);

                        if (matchedSerial != null)
                        {
                            applicant.Serial = maxSerial + matchedSerial.Serial;
                        }
                    }
                }

                // If there are applicants with OfferLetter URLs to update
                if (milestoneStatusDTO.Applicants?.Any() == true)
                {
                    var applicantIds = milestoneStatusDTO.Applicants.Select(a => a.ApplicantId).ToList();
                    var jobApplications = await _dbContext.JobApplications
                        .Where(x => applicantIds.Contains(x.ApplicantId) && x.JobPostId == milestoneStatusDTO.JobPostId)
                        .Include(x => x.JobPost) // Include JobPost to get DepartmentId
                        .ToListAsync(token);

                    var offerLetterId = _dbContext.RecruitmentVariables
                        .Where(x => x.Type == "Offerletter")
                        .Select(x => x.Id)
                        .FirstOrDefault();

                    // Check if this is the Offer Letter milestone
                    var isOfferLetterMilestone = await _dbContext.RecruitmentVariables
                        .Where(x => x.Id == milestoneStatusDTO.MilestoneId)
                        .Select(x => x.Type)
                        .FirstOrDefaultAsync(token) == "Offerletter";

                    // Update the OfferLetterUrl for each matched applicant
                    foreach (var jobApplication in jobApplications)
                    {
                        var matchedApplicant = milestoneStatusDTO.Applicants
                            .FirstOrDefault(app => app.ApplicantId == jobApplication.ApplicantId);

                        jobApplication.OfferLetterValidity = milestoneStatusDTO.OfferLetterValidity != null
                            ? DateOnly.Parse(milestoneStatusDTO.OfferLetterValidity)
                            : null;

                        if (matchedApplicant != null)
                        {
                            jobApplication.OfferLetterUrl = matchedApplicant.FilePath;
                            // Set ResponseDate when offer letter is sent/accepted
                            jobApplication.ResponseDate = DateTime.UtcNow;
                        }

                        var offerletter = await _dbContext.ApplicantApplicationStatus
                            .Where(x => x.JobPostId == milestoneStatusDTO.JobPostId &&
                                       x.ApplicantId == jobApplication.ApplicantId &&
                                       x.RecruitmentVarId == offerLetterId)
                            .SingleOrDefaultAsync(token);

                        if (offerletter != null)
                        {
                            offerletter.Status = Core.Enums.Status.NotStarted;
                        }

                        // Handle offer letter acceptance and approval process
                        if (isOfferLetterMilestone && milestoneStatusDTO.Decision)
                        {
                            // Check if approval levels exist for recruitment
                            var hasApprovalLevels = await _dbContext.approvalLevels
                                .AnyAsync(al => al.CompanyId == milestoneStatusDTO.CompanyId &&
                                              al.ApprovalType == "Recruitment" &&
                                              !al.IsDelete,
                                              token);

                            if (hasApprovalLevels)
                            {
                                // Create approval data immediately
                                await CreateApprovalDataForApplicant(jobApplication, milestoneStatusDTO.CompanyId, token);
                            }
                            // Note: We can't set Onboard flag since it doesn't exist in the model
                            // We'll rely on checking for existing approval data to determine pending status
                        }
                    }
                }

                return "Success";
            }
            catch (Exception)
            {
                // Optional: Log exception if needed
                throw;
            }
        }

        private async Task CreateApprovalDataForApplicant(JobApplication jobApplication, string companyId, CancellationToken token)
        {
            // Get the first approval level for this recruitment
            var firstApprovalLevel = await _dbContext.approvalLevels
                .Where(al => al.CompanyId == companyId &&
                           al.ApprovalType == "Recruitment" &&
                           !al.IsDelete &&
                           (al.AssociatedType == "All" ||
                            (al.AssociatedType == "Department" && al.AssociatedId == jobApplication.JobPost.DepartmentId) ||
                            (al.AssociatedType == "Designation" && al.AssociatedId == jobApplication.JobPost.DesignationId)))
                .OrderBy(al => al.LevelOrder)
                .FirstOrDefaultAsync(token);

            if (firstApprovalLevel != null)
            {
                // Create approval data with the existing properties
                var approvalData = new ApprovalData
                {
                    Id = Guid.NewGuid().ToString(),
                    ApprovaerID = jobApplication.ApplicantId,
                    tblvalueid = jobApplication.ApplicantId,
                    ApprovalType = "Recruitment",
                    CompanyId = companyId,
                    Status = Status.Pending,
                    LevelOrder = firstApprovalLevel.LevelOrder,
                    DateAdded = DateTime.UtcNow
                };

                await _dbContext.approvalDatas.AddAsync(approvalData, token);
                await _dbContext.SaveChangesAsync(token);
            }
        }


        public async Task<string> SaveAssignment(AssignmentDTO assignmentDto, string filesJson, CancellationToken token)
        {
            try
            {
                if (string.IsNullOrEmpty(assignmentDto.UserId))
                {
                    // Create the assignment object
                    var assignment = new Assignment
                    {
                        Title = assignmentDto.AssignmentName,
                        AssignBy = assignmentDto.AssignBy,
                        DueDate = assignmentDto.Deadline,
                        Files = filesJson,
                        DesignationId = assignmentDto.DesignationId,
                        CompanyId = assignmentDto.CompanyId,
                        JobPostId = assignmentDto.JobPostId,
                        IsFile = assignmentDto.IsFile,
                    };

                    // Add the assignment to the database
                    await _dbContext.Assignments.AddAsync(assignment);


                }
                else
                {
                    // If CreatedByUserId is present, update the existing UserAssignment entry
                    var existingUserAssignment = await _dbContext.ApplicantsAssignments
                        .Where(ua => ua.ApplicantId == assignmentDto.UserId && ua.JobPostId == assignmentDto.JobPostId
                        && ua.Serial == assignmentDto.Serial && ua.Id == assignmentDto.AssignmentId).FirstOrDefaultAsync(token);

                    if (existingUserAssignment != null)
                    {
                        // Update the existing UserAssignment entry
                        existingUserAssignment.UploadedFilePath = filesJson;
                        existingUserAssignment.IsSubmitted = true;
                        existingUserAssignment.SubmissionDate = DateTime.UtcNow;

                        // Mark the entity as modified
                        _dbContext.ApplicantsAssignments.Update(existingUserAssignment);
                    }
                    else
                    {
                        // Handle the case where the UserAssignment does not exist
                        return "User assignment not found.";
                    }
                }

                return "Success";
            }
            catch (Exception)
            {
                // Log the exception or handle it accordingly
                throw;
            }
        }



        public async Task<IList<AssignmentDto>> GetAssignment(
            string comId,
            string designationId,
            CancellationToken token)
        {
            if (string.IsNullOrEmpty(comId))
            {
                throw new ArgumentException("Company ID is required.", nameof(comId));
            }

            try
            {
                // Build the base query
                var query = _dbContext.Assignments
                    .Where(a => a.CompanyId == comId);

                if (!string.IsNullOrEmpty(designationId))
                {
                    query = query.Where(a => a.DesignationId == designationId);
                }

                // Project into an anonymous type with DateOnly? (nullable)
                var assignmentsWithDate = await query
                    .OrderBy(a => a.Title)
                    .Select(a => new
                    {
                        a.Id,
                        a.Title,
                        a.Notice,
                        a.AssignBy,
                        a.Description,
                        a.Files,
                        a.CompanyId,
                        a.JobPostId,
                        a.DueDate // DateOnly? (nullable)
                    })
                    .ToListAsync(token);

                // Map to DTO and format DueDate (client-side)
                var assignments = assignmentsWithDate
                    .Select(a => new AssignmentDto
                    {
                        Id = a.Id,
                        Title = a.Title,
                        CompanyId = a.CompanyId,
                        Notice = a.Notice,
                        Description = a.Description,
                        AssignBy = a.AssignBy,
                        Files = a.Files,
                        JobPostId = a.JobPostId,
                        // Handle null DateOnly? without using ?. operator
                        DueDate = a.DueDate.HasValue
                            ? a.DueDate.Value.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture)
                            : null // Or "N/A" for a default value
                    })
                    .ToList();

                return assignments;
            }
            catch (Exception)
            {
                throw;
            }
        }




        public async Task<bool> AssignAssignment(ApplicantAssignmentDTO applicantAssignmentDTO)
        {
            // Ensure that applicantAssignmentDTO contains valid data
            if (applicantAssignmentDTO == null ||
                applicantAssignmentDTO.ApplicantId == null || !applicantAssignmentDTO.ApplicantId.Any() ||
                applicantAssignmentDTO.AssignmentId == null || !applicantAssignmentDTO.AssignmentId.Any() ||
                string.IsNullOrEmpty(applicantAssignmentDTO.CompanyId) ||
                string.IsNullOrEmpty(applicantAssignmentDTO.JobPostId))
            {
                throw new ArgumentException("Invalid ApplicantAssignmentDTO data.");
            }

            var newAssignments = new List<ApplicantAssignment>();

            foreach (var applicantId in applicantAssignmentDTO.ApplicantId)
            {
                // Get the current maximum serial for the individual applicant
                var currentMaxSerial = await _dbContext.ApplicantsAssignments
                    .Where(a => a.CompanyId == applicantAssignmentDTO.CompanyId
                                && a.JobPostId == applicantAssignmentDTO.JobPostId
                                && a.ApplicantId == applicantId)
                    .MaxAsync(a => (int?)a.Serial) ?? 0;

                // Increment the serial for this applicant
                currentMaxSerial++;

                foreach (var assignmentId in applicantAssignmentDTO.AssignmentId)
                {
                    var applicantAssignment = new ApplicantAssignment
                    {
                        ApplicantId = applicantId,
                        AssignmentId = assignmentId,
                        CompanyId = applicantAssignmentDTO.CompanyId,
                        DateAdded = DateTime.UtcNow,
                        JobPostId = applicantAssignmentDTO.JobPostId,
                        Serial = currentMaxSerial,
                        IsSubmitted = applicantAssignmentDTO.IsSubmitted,
                        IsStarted = applicantAssignmentDTO.IsStarted,
                        UploadedFilePath = applicantAssignmentDTO.UploadedFilePath,
                        Type = applicantAssignmentDTO.Type
                    };

                    newAssignments.Add(applicantAssignment);
                }
            }

            // Add all new assignments in a single operation
            await _dbContext.ApplicantsAssignments.AddRangeAsync(newAssignments);

            return true;
        }


        public async Task<(List<AssignmentApplicantsDTO> Applicants, int TotalCount)> GetAssignmentApplicants(
            string jobPostId,
            string milestoneId,
            string comId,
            int pageNumber,
            int pageSize,
            CancellationToken token)
        {
            // Step 1: Optimize job post IDs fetch - use conditional query instead of fetching all
            IQueryable<string> jobPostIdsQuery = string.IsNullOrEmpty(jobPostId)
                ? _dbContext.JobPosts
                    .Where(a => a.CompanyId == comId && a.IsDelete != true)
                    .Select(a => a.Id)
                : _dbContext.JobPosts
                    .Where(a => a.Id == jobPostId && a.CompanyId == comId && a.IsDelete != true)
                    .Select(a => a.Id);

            var jobPostIds = await jobPostIdsQuery.ToListAsync(token);

            // Return early if no job posts found
            if (!jobPostIds.Any())
            {
                return (new List<AssignmentApplicantsDTO>(), 0);
            }

            // Step 2: Query total count of applicants
            var totalApplicantsCount = await _dbContext.ApplicantApplicationStatus
                .Where(a => a.RecruitmentVarId == milestoneId &&
                           jobPostIds.Contains(a.JobPostId) &&
                           a.Status == Core.Enums.Status.Completed)
                .CountAsync(token);

            // Step 3: Fetch paginated applicants with their assignments
            var applicantsQuery = from appStatus in _dbContext.ApplicantApplicationStatus
                                  join jobApp in _dbContext.JobApplications on new { appStatus.ApplicantId, appStatus.JobPostId, CompanyId = comId }
                                      equals new { jobApp.ApplicantId, jobApp.JobPostId, jobApp.CompanyId }
                                  where appStatus.RecruitmentVarId == milestoneId &&
                                        jobPostIds.Contains(appStatus.JobPostId) &&
                                        appStatus.Status == Core.Enums.Status.Completed
                                  orderby appStatus.Serial == null ? 1 : 0, appStatus.Serial, jobApp.DateApplied descending
                                  select new
                                  {
                                      ApplicantId = appStatus.ApplicantId,
                                      JobPostId = appStatus.JobPostId,
                                      Name = jobApp.Name,
                                      Email = jobApp.Email,
                                      Docs = jobApp.Documents,
                                      Position = jobApp.ApplyingPosition,
                                      DateApplied = jobApp.DateApplied,
                                      PhotoPath = jobApp.PhotoPath,
                                      Serial = appStatus.Serial
                                  };

            var paginatedApplicants = await applicantsQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(token);

            // Return early if no applicants found
            if (!paginatedApplicants.Any())
            {
                return (new List<AssignmentApplicantsDTO>(), totalApplicantsCount);
            }

            // Step 4: Prepare data for efficient lookup
            var applicantIds = paginatedApplicants.Select(a => a.ApplicantId).Distinct().ToList();
            var relevantJobPostIds = paginatedApplicants.Select(a => a.JobPostId).Distinct().ToList();

            // Step 5: Fetch assignments with improved query combining conditions
            var assignments = await _dbContext.ApplicantsAssignments
                .Where(a => applicantIds.Contains(a.ApplicantId) &&
                            relevantJobPostIds.Contains(a.JobPostId) &&
                            a.CompanyId == comId)
                .ToListAsync(token);

            // Step 6: Group assignments by applicant, job post, and serial
            var groupedAssignments = assignments
                .GroupBy(a => new { a.ApplicantId, a.JobPostId, a.Serial })
                .ToDictionary(
                    g => new { g.Key.ApplicantId, g.Key.JobPostId, g.Key.Serial },
                    g => new AssignmentStatusDTO
                    {
                        ApplicantId = g.Key.ApplicantId,
                        JobPostId = g.Key.JobPostId,
                        Serial = g.Key.Serial,
                        Obtained = g.FirstOrDefault()?.Obtained,
                        Total = g.FirstOrDefault()?.Total,
                        IsSubmitted = g.All(a => a.IsSubmitted),
                        IsStarted = g.Any(a => a.IsStarted),
                        IsApproved = g.All(a => a.IsApproved),
                        Assignments = g.Select(a => new Assignment1DTO
                        {
                            AssignmentId = a.AssignmentId,
                            IsSubmitted = a.IsSubmitted,
                            IsApproved = a.IsApproved,
                            SubmissionDate = a.SubmissionDate?.ToString("dd-MMM-yyyy") ?? string.Empty,
                            Serial = a.Serial
                        }).ToList()
                    }
                );

            // Step 7: Fetch the assignment ID for status lookup
            var assignmentId = await _dbContext.RecruitmentVariables
                .Where(x => x.Type == "Assessment")
                .Select(x => x.Id)
                .FirstOrDefaultAsync(token);

            // Optimized status lookup query with included reason
            var statusLookup = await _dbContext.ApplicantApplicationStatus
                .Where(x => applicantIds.Contains(x.ApplicantId) &&
                           relevantJobPostIds.Contains(x.JobPostId) &&
                           x.RecruitmentVarId == assignmentId)
                .Select(x => new
                {
                    x.ApplicantId,
                    x.JobPostId,
                    x.Status,
                    x.Reason
                })
                .ToDictionaryAsync(
                    x => new { x.ApplicantId, x.JobPostId },
                    x => (x.Status, x.Reason),
                    token
                );

            // Step 8: Map the results with improved performance
            var result = paginatedApplicants.Select(a =>
            {
                // Get relevant assignments for this applicant and job post
                var relevantAssignments = groupedAssignments
                    .Where(g => g.Key.ApplicantId == a.ApplicantId && g.Key.JobPostId == a.JobPostId)
                    .Select(g => g.Value)
                    .ToList();

                // Calculate mark directly in the mapping
                int obtainedSum = relevantAssignments.Sum(g => g.Obtained ?? 0);
                int totalSum = relevantAssignments.Sum(g => g.Total ?? 0);
                string mark = $"{obtainedSum} out of {totalSum}";

                // Try to get the status and reason from the lookup dictionary
                statusLookup.TryGetValue(new { a.ApplicantId, a.JobPostId }, out var statusInfo);
                var status = statusInfo.Status;
                var statusReason = statusInfo.Reason;

                return new AssignmentApplicantsDTO
                {
                    ApplicantId = a.ApplicantId,
                    Name = a.Name,
                    Email = a.Email,
                    Serial = a.Serial,
                    Status = status,
                    Documents =JsonConvert.DeserializeObject<List<DocumentModel>>(a.Docs),
                    Comments = statusReason,
                    PhotoPath = a.PhotoPath,
                    DateApplied = a.DateApplied,
                    JobPostId = a.JobPostId,
                    Position = a.Position,
                    Mark = mark,
                    GroupAssignments = relevantAssignments
                        .OrderBy(g => g.Serial)
                        .ToList()
                };
            }).ToList();

            return (result, totalApplicantsCount);
        }


        public async Task AssignmentApprove(List<string> assignmentIds, string applicantId, int serial, bool status, CancellationToken token)
        {
            // Retrieve the assignments matching the specified criteria
            var assignments = await _dbContext.ApplicantsAssignments
                .Where(a => a.ApplicantId == applicantId &&
                            assignmentIds.Contains(a.AssignmentId) &&
                            a.Serial == serial)
                .ToListAsync(token);

            // If no assignments are found, throw an exception
            if (!assignments.Any())
                throw new InvalidOperationException("No assignments found for the provided criteria.");

            // Update the IsApproved property for all matching assignments
            foreach (var assignment in assignments)
            {
                assignment.IsApproved = status;
            }


        }




        public async Task<List<JobDashboardDTO>> GetApplicantJobApplicationsAsync(string applicantId)
        {
            // Ensure applicantId is not null or empty
            if (string.IsNullOrEmpty(applicantId))
            {
                throw new ArgumentException("Applicant ID cannot be null or empty.", nameof(applicantId));
            }

            // Query the database to get job applications, milestones, and statuses for the given applicant, ordered by Serial
            var jobApplications = await _dbContext.JobApplications
                .Where(ja => ja.ApplicantId == applicantId)
                .Select(ja => new JobDashboardDTO
                {
                    JobApplicationId = ja.Id,
                    JobPostId = ja.JobPostId,
                    ApplyingPosition = ja.JobPost.Title,
                    CompanyName = ja.Company.CompanyName, // Assuming Company has a 'Name' property
                    JobStatuses = _dbContext.ApplicantApplicationStatus
                        .Where(aas => aas.ApplicantId == applicantId && aas.JobPostId == ja.JobPostId)
                        .OrderBy(aas => aas.JobMileStone.Serial) // Ordering by Serial (assumed field)
                        .Select(aas => new JobStatusDTO
                        {
                            MilestoneName = aas.JobMileStone.Name,
                            Reason = aas.Reason,
                            MilestoneStatus = aas.JobMileStone.Status,
                            ApplicationStatus = aas.Status,
                            Serial = aas.JobMileStone.Serial // Assuming Serial exists in JobMileStone
                        }).ToList()
                })
                .OrderBy(ja => ja.ApplyingPosition) // Ordering by the first serial in the statuses
                .ToListAsync();

            return jobApplications;
        }

        public async Task<JobDetailsViewModel> GetJobDetailsById(string jobPostId, string applicantId, CancellationToken token)
        {
            var jobPost = await _dbContext.JobPosts
                .Include(j => j.Company)
                .FirstOrDefaultAsync(a => a.Id == jobPostId);

            // Fetch assignments
            var assignments = await _dbContext.ApplicantsAssignments
                .Where(a => a.JobPostId == jobPostId && a.ApplicantId == applicantId)
                .Include(a => a.Assignment)
                .ToListAsync(token);

            // Fetch milestones
            var milestones = await _dbContext.ApplicantApplicationStatus
                .Where(a => a.JobPostId == jobPostId && a.ApplicantId == applicantId)
                .Include(a => a.JobMileStone)
                    .ThenInclude(m => m.Company)
                    .ThenInclude(c => c.JobPosts)
                .OrderBy(a => a.JobMileStone.Serial)
                .ToListAsync(token);

            // Group assignments by serial, with a default value for null Serial
            var groupedAssignments = assignments
                .GroupBy(a => a.Serial ?? 0) // Use default value (e.g., 0) for null Serial
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.ToList());



            // Initialize job details view model
            var jobDetails = new JobDetailsViewModel
            {
                JobId = jobPostId,
                JobName = jobPost?.Title ?? "Unknown Title",
                CompanyName = jobPost?.Company?.CompanyName ?? "Unknown Company",
                JobInfo = new JobInfo
                {
                    GroupedAssignments = groupedAssignments.Select(g => new GroupedAssignmentViewModel
                    {
                        Serial = g.Key,

                        DateAdded = g.Value.FirstOrDefault()?.DateAdded != null
    ? DateOnly.FromDateTime(g.Value.FirstOrDefault().DateAdded.Value).ToString("dd-MMM-yyyy")
    : (string)null,



                        Assignments = g.Value.Select(a => new AssignmentViewModel
                        {
                            Id = a.Id,
                            assignmentId = a.Assignment?.Id ?? string.Empty,
                            Title = a.Assignment?.Title ?? "Unknown Title",
                            Type = "Task",
                            Serial = g.Key,
                            isSubmitted = a.IsSubmitted,
                            isStarted = a.IsStarted,
                            Description = a.Assignment?.Description ?? "No Description",
                            Notice = a.Assignment?.Notice,
                            AssignedDate = a.Assignment?.DateAdded != null
    ? DateOnly.FromDateTime(a.Assignment.DateAdded.Value).ToString("dd-MMM-yyyy")
    : (string)null,

                            DueDate = a.Assignment?.DueDate?.ToString("dd-MMM-yyyy") ?? string.Empty,
                            AssignBy = a.Assignment?.AssignBy,
                            Files = string.IsNullOrEmpty(a.Assignment?.Files)
                                ? new List<FilesInfo>()
                                : System.Text.Json.JsonSerializer.Deserialize<List<FilesInfo>>(a.Assignment.Files) ?? new List<FilesInfo>()
                        }).ToList(),

                    }).ToList(),
                    Milestones = milestones.Select(m => new MilestonesViewModel
                    {
                        Id = m.JobMileStone?.Id ?? string.Empty,
                        Title = m.JobMileStone?.Name ?? "Unknown Milestone",
                        Description = m.JobMileStone?.RecruitmentVarId ?? "No Description",
                        Status = m.Status,
                        CompletionDate = m.UpdateDate.HasValue ? DateOnly.FromDateTime(m.UpdateDate.Value).ToString("dd-MMM-yyyy") : string.Empty
                    }).ToList()


                }


            };

            jobDetails.JobInfo.Milestones.Add(new MilestonesViewModel
            {
                Title = "InterviewSurvey",
                Status = await _dbContext.JobApplications
                    .Where(x => x.JobPostId == jobPostId && x.ApplicantId == applicantId)
                    .Select(x => x.InterviewSurvey)
                    .FirstOrDefaultAsync(token) ? Core.Enums.Status.Completed : Core.Enums.Status.Rejected
            });


            return jobDetails;
        }
        //DONE BY Fida

        public async Task<JobDetailsViewModel> GetJobApplicantsById(string jobPostId, string applicantId, CancellationToken token)
        {
            var jobPost = await _dbContext.JobPosts
                .Include(j => j.Company)
                .FirstOrDefaultAsync(a => a.Id == jobPostId);

            // Fetch assignments
            var assignments = await _dbContext.ApplicantsAssignments
                .Where(a => a.JobPostId == jobPostId && a.ApplicantId == applicantId)
                .Include(a => a.Assignment)
                .ToListAsync(token);

            // Fetch milestones
            var milestones = await _dbContext.ApplicantApplicationStatus
                .Where(a => a.JobPostId == jobPostId && a.ApplicantId == applicantId)
                .Include(a => a.JobMileStone)
                    .ThenInclude(m => m.Company)
                    .ThenInclude(c => c.JobPosts)
                .OrderBy(a => a.JobMileStone.Serial)
                .ToListAsync(token);

            // Group assignments by serial, with a default value for null Serial
            var groupedAssignments = assignments
                .GroupBy(a => a.Serial ?? 0) // Use default value (e.g., 0) for null Serial
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.ToList());



            // Initialize job details view model
            var cleanedLogoPath = jobPost.Company?.LogoImagePath?.Replace("\n", "").Replace("\r", "").Trim();
            var fullLogoPath = !string.IsNullOrEmpty(cleanedLogoPath) ? Path.Combine(Directory.GetCurrentDirectory(), cleanedLogoPath) : null;
            var jobDetails = new JobDetailsViewModel
            {
                JobId = jobPostId,
                // Company Logo
                CompanyLogo = (!string.IsNullOrEmpty(fullLogoPath) && File.Exists(fullLogoPath))
                      ? File.ReadAllBytes(fullLogoPath)
                      : null,
                CompanyLogoMimeType = (!string.IsNullOrEmpty(fullLogoPath) && File.Exists(fullLogoPath))
                      ? GetMimeType(fullLogoPath)
                      : "image/png", // Default MIME type
                ComSign = (!string.IsNullOrEmpty(fullLogoPath) && File.Exists(fullLogoPath))
                      ? File.ReadAllBytes(fullLogoPath)
                      : null,
                ComSignMimeType = (!string.IsNullOrEmpty(fullLogoPath) && File.Exists(fullLogoPath))
                      ? GetMimeType(fullLogoPath)
                      : "image/png", // Default MIME type

                JobName = jobPost?.Title ?? "Unknown Title",
                CompanyName = jobPost?.Company?.CompanyName ?? "Unknown Company",
                SecoundaryAddress = jobPost?.Company?.SecoundaryAddress ?? "Unknown Company",
                JobInfo = new JobInfo
                {
                    GroupedAssignments = groupedAssignments.Select(g => new GroupedAssignmentViewModel
                    {
                        Serial = g.Key,

                        DateAdded = g.Value.FirstOrDefault()?.DateAdded != null
    ? DateOnly.FromDateTime(g.Value.FirstOrDefault().DateAdded.Value).ToString("dd-MMM-yyyy")
    : (string)null,



                        Assignments = g.Value.Select(a => new AssignmentViewModel
                        {
                            Id = a.Assignment?.Id ?? string.Empty,
                            Title = a.Assignment?.Title ?? "Unknown Title",
                            Type = "Task",
                            Serial = g.Key,
                            isSubmitted = a.IsSubmitted,
                            Description = a.Assignment?.Description ?? "No Description",
                            Notice = a.Assignment?.Notice,
                            AssignedDate = a.Assignment?.DateAdded != null
    ? DateOnly.FromDateTime(a.Assignment.DateAdded.Value).ToString("dd-MMM-yyyy")
    : (string)null,

                            DueDate = a.Assignment?.DueDate?.ToString("dd-MMM-yyyy") ?? string.Empty,
                            AssignBy = a.Assignment?.AssignBy,
                            Files = string.IsNullOrEmpty(a.Assignment?.Files)
                                ? new List<FilesInfo>()
                                : System.Text.Json.JsonSerializer.Deserialize<List<FilesInfo>>(a.Assignment.Files) ?? new List<FilesInfo>()
                        }).ToList(),

                    }).ToList(),
                    Milestones = milestones.Select(m => new MilestonesViewModel
                    {
                        Id = m.JobMileStone?.Id ?? string.Empty,
                        Title = m.JobMileStone?.Name ?? "Unknown Milestone",
                        Description = m.JobMileStone?.RecruitmentVarId ?? "No Description",
                        Status = m.Status,
                        CompletionDate = m.UpdateDate.HasValue ? DateOnly.FromDateTime(m.UpdateDate.Value).ToString("dd-MMM-yyyy") : string.Empty
                    }).ToList()


                }


            };

            jobDetails.JobInfo.Milestones.Add(new MilestonesViewModel
            {
                Title = "InterviewSurvey",
                Status = await _dbContext.JobApplications
                    .Where(x => x.JobPostId == jobPostId && x.ApplicantId == applicantId)
                    .Select(x => x.InterviewSurvey)
                    .FirstOrDefaultAsync(token) ? Core.Enums.Status.Completed : Core.Enums.Status.Rejected
            });


            return jobDetails;
        }
        //Done By fida
        private string GetMimeType(string filePath)
        {
            string extension = Path.GetExtension(filePath)?.ToLower();
            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".tiff" => "image/tiff",
                ".svg" => "image/svg+xml",
                _ => "application/octet-stream" // Default for unknown file types
            };
        }
        public async Task<List<SubmissionDTO>> GetSubmissionList(string assignmentId, string comId, CancellationToken token)
        {
            // Retrieve the list of ApplicantsAssignments based on assignmentId and companyId
            var applicantsAssignments = await _dbContext.ApplicantsAssignments
                .Where(a => a.AssignmentId == assignmentId && a.CompanyId == comId)
                .ToListAsync(token);

            // Retrieve JobApplications using a single database query with the IDs from applicantsAssignments
            var applicantIds = applicantsAssignments.Select(aa => aa.ApplicantId).ToList();
            var jobPostIds = applicantsAssignments.Select(aa => aa.JobPostId).Distinct().ToList();

            var jobApplications = await _dbContext.JobApplications
                .Where(ja => applicantIds.Contains(ja.ApplicantId) &&
                             jobPostIds.Contains(ja.JobPostId))
                .ToListAsync(token);

            // Map the result into SubmissionDTO
            var result = applicantsAssignments
                .Select(aa => new SubmissionDTO
                {
                    UploadedFilePath = aa.UploadedFilePath,
                    SubmissionDate = aa.SubmissionDate?.ToString("dd-MMM-yyyy"),
                    Serial = aa.Serial,
                    JobPostId = aa.JobPostId,
                    ApplicantId = aa.ApplicantId,
                    Name = jobApplications.FirstOrDefault(ja => ja.ApplicantId == aa.ApplicantId)?.Name,
                    AssignmentId = assignmentId,
                    Email = jobApplications.FirstOrDefault(ja => ja.ApplicantId == aa.ApplicantId)?.Email
                })
                .ToList();

            return result;
        }

        public async Task<string> OfferLetter(OfferLetterDTO offerLetterDTO, CancellationToken token)
        {
            // Retrieve the latest RecruitmentVariable ID
            var offerLetterId = await _dbContext.RecruitmentVariables
                                                .Where(u => u.Type == "Offerletter")
                                                .Select(u => u.Id) // adjust to your actual ID property name
                                                .FirstOrDefaultAsync();


            // Retrieve the corresponding milestone
            var milestone = await _dbContext.JobMileStones
                .Where(x => x.JobPostId == offerLetterDTO.JobPostId &&
                            (x.Name == "Offer Letter" || x.RecruitmentVarId == offerLetterId))
                .FirstOrDefaultAsync(token);

            if (milestone == null)
                return "Milestone not found";

            // Retrieve application status and job application data in a single query
            var applicationStatus = await _dbContext.ApplicantApplicationStatus
                .Where(x => x.JobPostId == offerLetterDTO.JobPostId &&
                            x.MilestoneId == milestone.Id &&
                            x.ApplicantId == offerLetterDTO.ApplicantId)
                .FirstOrDefaultAsync(token);

            if (applicationStatus == null)
                return "Application status not found";

            var jobApplication = await _dbContext.JobApplications
                .Where(j => j.JobPostId == offerLetterDTO.JobPostId &&
                            j.ApplicantId == offerLetterDTO.ApplicantId)
                .FirstOrDefaultAsync(token);

            if (jobApplication == null)
                return "Job Application not found";

            // Update status and response date
            applicationStatus.Status = offerLetterDTO.Decision
                ? Core.Enums.Status.Request
                : Core.Enums.Status.Rejected;
            applicationStatus.UpdateDate = DateTime.UtcNow;

            jobApplication.ResponseDate = DateTime.UtcNow;

            // Save changes in a single transaction
            //  await _dbContext.SaveChangesAsync(token);

            return "Success";
        }




        public async Task<string> RejectReason(OfferLetterDTO offerLetterDTO, CancellationToken token)
        {
            var result = await _dbContext.JobApplications.SingleOrDefaultAsync(x => x.JobPostId == offerLetterDTO.JobPostId && x.ApplicantId == offerLetterDTO.ApplicantId);
            result.ReasonForRejecting = offerLetterDTO.FilePath;
            return "Success";

        }

        public async Task<PaginatedResult<OfferLetterApplicantsDTO>> GetOfferLetterApplicants(
    OfferLetterApplicantsDTO offerLetterApplicantsDTO, CancellationToken token)
        {
            try
            {
                string invMilestoneId = offerLetterApplicantsDTO.InvMilestoneId;
                if (string.IsNullOrEmpty(invMilestoneId))
                {
                    invMilestoneId = await _dbContext.RecruitmentVariables
                        .Where(m => m.Type.ToLower().Contains("invitation"))
                        .Select(m => m.Id)
                        .FirstOrDefaultAsync(token);
                }

                List<string> jobPostIds;
                if (string.IsNullOrEmpty(offerLetterApplicantsDTO.JobPostId))
                {
                    jobPostIds = await _dbContext.ApplicantApplicationStatus
                        .Where(s => s.RecruitmentVarId == invMilestoneId && s.JobPost.CompanyId == offerLetterApplicantsDTO.ComId && s.JobPost.IsDelete != true)
                        .Select(s => s.JobPostId)
                        .Distinct()
                        .ToListAsync(token);
                }
                else
                {
                    jobPostIds = new List<string> { offerLetterApplicantsDTO.JobPostId };
                }

                var applicantsQuery = _dbContext.ApplicantApplicationStatus
                    .Where(s => s.RecruitmentVarId == invMilestoneId &&
                                jobPostIds.Contains(s.JobPostId) &&
                                s.Status == Core.Enums.Status.Completed)
                    .AsQueryable();

                int totalCount = await applicantsQuery.CountAsync(token);

                var applicants = await applicantsQuery
                    .Skip((offerLetterApplicantsDTO.Page - 1) * offerLetterApplicantsDTO.Size)
                    .Take(offerLetterApplicantsDTO.Size)
                    .ToListAsync(token);

                var applicantIds = applicants.Select(a => a.ApplicantId).ToList();

                var offerLetterStatuses = await _dbContext.ApplicantApplicationStatus
                    .Where(x => applicantIds.Contains(x.ApplicantId) &&
                                jobPostIds.Contains(x.JobPostId) &&
                                x.RecruitmentVarId == offerLetterApplicantsDTO.OffLetterMilestoneId)
                    .ToDictionaryAsync(s => (s.ApplicantId, s.JobPostId), s => s.Status, token);

                var jobApplications = await _dbContext.JobApplications
                    .Where(j => applicantIds.Contains(j.ApplicantId) &&
                                jobPostIds.Contains(j.JobPostId) &&
                                j.CompanyId == offerLetterApplicantsDTO.ComId)
                    .ToDictionaryAsync(j => (j.ApplicantId, j.JobPostId), j => j, token);

                var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);
                var result = new List<OfferLetterApplicantsDTO>();

                foreach (var applicant in applicants)
                {
                    jobApplications.TryGetValue((applicant.ApplicantId, applicant.JobPostId), out var jobApplication);
                    offerLetterStatuses.TryGetValue((applicant.ApplicantId, applicant.JobPostId), out var offLetterStatus);

                    if (jobApplication != null)
                    {
                        if (jobApplication.OfferLetterValidity.HasValue && currentDate > jobApplication.OfferLetterValidity.Value)
                        {
                            offLetterStatus = Core.Enums.Status.Closed;
                        }

                        // Check if the applicant has any approval data (either pending or actual)
                        var hasApprovalData = await _dbContext.approvalDatas
                            .AnyAsync(ad => ad.tblvalueid == jobApplication.Id &&
                                           ad.ApprovalType == "Recruitment" &&
                                           ad.CompanyId == offerLetterApplicantsDTO.ComId, token);

                        // Get the current approval status if exists
                        var approvalStatus = await _dbContext.approvalDatas
                            .Where(ad => ad.tblvalueid == jobApplication.Id &&
                                           ad.ApprovalType == "Recruitment" &&
                                           ad.CompanyId == offerLetterApplicantsDTO.ComId)
                            .OrderByDescending(ad => ad.LevelOrder)
                            .Select(ad => ad.Status)
                            .FirstOrDefaultAsync(token);

                        result.Add(new OfferLetterApplicantsDTO
                        {
                            ApplicantId = applicant.ApplicantId,
                            JobPostId = applicant.JobPostId,
                            Name = jobApplication.Name,
                            Email = jobApplication.Email,
                            Documents = Newtonsoft.Json.JsonConvert.DeserializeObject<List<DocumentModel>>(jobApplication.Documents),
                            PhotoPath = jobApplication.PhotoPath,
                            ApplyingPosition = jobApplication.ApplyingPosition,
                            Date = jobApplication.ResponseDate.HasValue
                                ? DateOnly.FromDateTime(jobApplication.ResponseDate.Value)
                                : null,
                            Reason = jobApplication.ReasonForRejecting,
                            Status = offLetterStatus,
                            HasApprovalData = hasApprovalData,
                            ApprovalStatus = approvalStatus
                        });
                    }
                }

                result = result.OrderBy(r => r.Status == Core.Enums.Status.Completed)
                    .ThenBy(r => r.Status == Core.Enums.Status.Rejected)
                    .ToList();

                return new PaginatedResult<OfferLetterApplicantsDTO>
                {
                    Items = result,
                    TotalCount = totalCount,
                    Page = offerLetterApplicantsDTO.Page,
                    Size = offerLetterApplicantsDTO.Size,
                    TotalPages = (int)Math.Ceiling((double)totalCount / offerLetterApplicantsDTO.Size)
                };
            }
            catch (Exception)
            {
                throw;
            }
        }



        //public async Task<string> InterviewSurvey(InterviewSurveyDTO interviewSurveyDTO, CancellationToken token)
        //{
        //    var result = await _dbContext.JobApplications
        //        .FirstOrDefaultAsync(x => x.JobPostId == interviewSurveyDTO.JobPostId && x.ApplicantId == interviewSurveyDTO.ApplicantId, token);

        //    if (result == null)
        //    {
        //        return "Job application not found.";
        //    }

        //    result.TheInterviewProcessWas = interviewSurveyDTO.TheInterviewProcessWas;
        //    result.DidYourInterviewStartOnTime = interviewSurveyDTO.DidYourInterviewStartOnTime;
        //    result.TheInterviewersWere = interviewSurveyDTO.TheInterviewersWere;
        //    result.AnySuggestion = interviewSurveyDTO.AnySuggestion;
        //    result.Rating = interviewSurveyDTO.Rating;
        //    result.InterviewSurvey = true;


        //    return "Success";
        //}

        public async Task<string> InterviewSurvey(InterviewSurveyDTO interviewSurveyDTO, CancellationToken token)
        {
            var result = await _dbContext.JobApplications
                .FirstOrDefaultAsync(x => x.JobPostId == interviewSurveyDTO.JobPostId && x.ApplicantId == interviewSurveyDTO.ApplicantId, token);

            if (result == null)
            {
                return "Job application not found.";
            }

            // Map properties from InterviewSurveyDTO to the JobApplication entity
            interviewSurveyDTO.Adapt(result);
            result.InterviewSurvey = true;

            return "Success";
        }


        public async Task<List<JobApplicationViewModel>> GetUsersByJobPost(string jobPostId, string comId, CancellationToken token)
        {
            // Get relevant JobPostIds
            List<string> jobPostIds;
            if (string.IsNullOrEmpty(jobPostId))
            {
                jobPostIds = await _dbContext.JobApplications
                    .Where(a => a.CompanyId == comId)
                    .Select(a => a.JobPostId)
                    .Distinct()
                    .ToListAsync(token);
            }
            else
            {
                jobPostIds = new List<string> { jobPostId };
            }

            var result = await _dbContext.JobApplications
                .AsNoTracking()
                .Where(applicant => applicant.CompanyId == comId &&
                                   jobPostIds.Contains(applicant.JobPostId))
                .Select(applicant => new JobApplicationViewModel
                {
                    JobPostId = applicant.JobPostId,
                    ApplicantId = applicant.ApplicantId,
                    ApplyingPosition = applicant.ApplyingPosition,
                    InterviewSurvey = applicant.InterviewSurvey,
                    TheInterviewProcessWas = applicant.TheInterviewProcessWas,
                    DidYourInterviewStartOnTime = applicant.DidYourInterviewStartOnTime,
                    TheInterviewersWere = applicant.TheInterviewersWere,
                    AnySuggestion = applicant.AnySuggestion,
                    Rating = applicant.Rating,
                    Name = applicant.Name,
                    ApplicantApplicationStatuses = _dbContext.ApplicantApplicationStatus
                        .Where(status =>
                            status.JobPostId == applicant.JobPostId &&
                            status.ApplicantId == applicant.ApplicantId)
                        .Select(status => new ApplicantApplicationStatus
                        {
                            Id = status.Id,
                            JobPostId = status.JobPostId,
                            ApplicantId = status.ApplicantId,
                            Status = status.Status,
                            JobMileStone = new JobMileStone
                            {
                                Id = status.JobMileStone.Id,
                                Name = status.JobMileStone.Name,
                                Serial = status.JobMileStone.Serial
                            }
                        })
                        .OrderBy(x => x.JobMileStone.Serial)
                        .ToList()
                })
                .OrderBy(x => x.Name)
                .ToListAsync(token);

            return result;
        }

        public async Task<JobApplication> GetApplicationInfo(string applicantId, CancellationToken token)
        {
            try
            {
                var result = await _dbContext.JobApplications
                                  .Where(j => j.ApplicantId == applicantId) // Filter by ApplicantId
                                  .OrderByDescending(j => j.DateApplied)               // Order by CreateDate in ascending order
                                  .FirstOrDefaultAsync(token);              // Get the first record (or null if none exists)
                if (result == null)
                {
                    var data = await _dbContext.Applicants.Where(x => x.ApplicantId == applicantId).FirstOrDefaultAsync(token);
                    if (data != null)
                    {
                        result = new JobApplication();
                        result.ApplicantId = data.ApplicantId;
                        result.Name = data.FirstName;
                        result.Email = data.PrimaryEmail;
                        result.PhoneNumber = data.PrimaryMNo;
                        result.PrefixId = "0d84c5cc-5e9f-4487-807b-e07a755ec4e7";
                        result.Prefix = "Mr./Mrs.";
                    }
                }
                return result!;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> UpdateAssignmentStartedStatusAsync(string assignmentId, string applicantId, bool isStarted, CancellationToken token)
        {
            try
            {
                var assignment = await _dbContext.ApplicantsAssignments
                    .FirstOrDefaultAsync(a => a.Id == assignmentId && a.ApplicantId == applicantId, token);
                if (assignment == null)
                    return false; // Assignment not found
                assignment.IsStarted = isStarted;
                await _dbContext.SaveChangesAsync();
                return true; // Successfully updated
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task UpdateAssessmentApplicant(OfferLetterDTO dTO, CancellationToken token)
        {
            var assessment = await _dbContext.RecruitmentVariables.FirstOrDefaultAsync(x => x.Type == "Assessment", token);
            var assessmentId = assessment?.Id;
            var status = await _dbContext.ApplicantApplicationStatus
                .Where(a => a.JobPostId == dTO.JobPostId && a.ApplicantId == dTO.ApplicantId
                && a.RecruitmentVarId == assessmentId)
                .FirstOrDefaultAsync(token);

            var maxSerial = _dbContext.ApplicantApplicationStatus
                .Where(a => a.JobPostId == dTO.JobPostId && a.RecruitmentVarId == assessmentId)
                .Select(a => (int?)a.Serial)
                .Max() ?? 0;

            if (status == null)
            {
                throw new Exception("data not found");
            }
            status.Serial = maxSerial++;
            status.Reason = dTO.Reason;
            status.UpdateDate = DateTime.UtcNow;
            if (dTO.Decision == true)
            {
                status.Status = Core.Enums.Status.Completed;
                var otherSteps = _dbContext.ApplicantApplicationStatus
.Where(x => x.JobPostId == dTO.JobPostId && x.ApplicantId == dTO.ApplicantId && x.RecruitmentVarId != assessmentId)
.ToList();

                foreach (var step in otherSteps)
                {
                    step.Status = Core.Enums.Status.Closed;
                }
            }
            else
            {
                status.Status = Core.Enums.Status.Rejected;
            }

             await Task.CompletedTask;
        }


        public async Task<List<JobApplicationViewModel>> GetSourcesData(string comId, string jobPostId, CancellationToken token)
        {
            try
            {
                // First, fetch the job posts from the database
                var jobPosts = await _dbContext.JobPosts
                    .Where(s => s.CompanyId == comId && s.Id == jobPostId && s.IsDelete != true)
                    .ToListAsync(token);

                // Then, for each job post, fetch the job applications and group them in memory
                var result = jobPosts.Select(s => new JobApplicationViewModel
                {
                    Id = s.Id,
                    Name = s.Title,
                    //JobId = s.JobID,
                    HowDidYouKnowGroup = _dbContext.JobApplications
                        .Where(j => j.CompanyId == comId && j.JobPostId == s.Id && j.JobPost != null && j.JobPost.IsDelete != true)
                        .AsEnumerable() // Switch to in-memory processing
                        .GroupBy(j => j.HowDidYouKnow) // Group by HowDidYouKnow
                        .Where(g => g.Key != null) // Filter out null keys
                        .ToDictionary( // Convert the grouped results into a dictionary
                            g => g.Key!, // Key: HowDidYouKnow value, using null-forgiving operator
                            g => g.Count() // Value: Count of occurrences
                        )
                }).ToList();

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<JobApplication?> GetJobApplicationById(string id, CancellationToken token)
        {
            return await _dbContext.JobApplications
                .Where(x => x.Id == id)
                .Include(x => x.JobPost)
                .ThenInclude(y => y.Designation)
                .FirstOrDefaultAsync(token);
        }


    }
}