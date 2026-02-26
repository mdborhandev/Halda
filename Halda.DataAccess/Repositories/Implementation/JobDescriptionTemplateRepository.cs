using Halda.Core.DTO;
using Halda.Core.DTO.PreOnboarding;
using Halda.Core.Enums;
using Halda.Core.Models;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class JobDescriptionTemplateRepository : BaseRepository<JobDescriptionTemplate, string>, IJobDescriptionTemplateRepository
    {
        public JobDescriptionTemplateRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<string> CreateJobDescriptionWithMilestone(JobDescriptionViewModel jobDescriptionTemplate)
        {
            try
            {
                if (jobDescriptionTemplate.Id != null)
                {
                    // var existingJobDescription = _dbContext.JobDescriptionTemplates.FirstOrDefault(j => j.Id == jobDescriptionTemplate.Id);
                    var existingJobDescription = _dbContext.JobDescriptionTemplates
                                                .Include(j => j.Milestones)
                                                .FirstOrDefault(j => j.Id == jobDescriptionTemplate.Id);
                    if (existingJobDescription != null)
                    {
                        //existingJobDescription.Designation_Id = jobDescriptionTemplate.DesignationId;
                        // existingJobDescription.Job_Title = jobDescriptionTemplate.Designation; // Assuming Designation is stored in Job_Title field
                        existingJobDescription.Description = jobDescriptionTemplate.Description;
                        existingJobDescription.DepartmentId = jobDescriptionTemplate.DepartmentId;
                        existingJobDescription.DesignationId = jobDescriptionTemplate.DesignationId;
                        existingJobDescription.Responsibility = jobDescriptionTemplate.Responsibilities != null ? jobDescriptionTemplate.Responsibilities.ToArray() : null;
                        existingJobDescription.Qulifications = jobDescriptionTemplate.Qualifications != null ? jobDescriptionTemplate.Qualifications.ToArray() : null;
                        existingJobDescription.Benefits = jobDescriptionTemplate.Benefits != null ? jobDescriptionTemplate.Benefits.ToArray() : null;
                        existingJobDescription.OtherInfo = jobDescriptionTemplate.OtherInformation != null ? jobDescriptionTemplate.OtherInformation.ToArray() : null;
                        existingJobDescription.Job_Title = jobDescriptionTemplate.Designation;
                        existingJobDescription.SalaryMax = jobDescriptionTemplate.SalaryMax;
                        existingJobDescription.SalaryMin = jobDescriptionTemplate.SalaryMin;
                        existingJobDescription.Location = jobDescriptionTemplate.Location;
                        existingJobDescription.Email = jobDescriptionTemplate.Email;
                        existingJobDescription.JobTags = jobDescriptionTemplate.JobTags;
                        existingJobDescription.JobTypes = jobDescriptionTemplate.JobType;
                        existingJobDescription.Documents = jobDescriptionTemplate.Documents;
                        existingJobDescription.OptionalDocs = jobDescriptionTemplate.optionalDocs;


                        // Update milestones
                        //foreach (var milestone in jobDescriptionTemplate.Milestones)
                        //{
                        //    var existingMilestone = existingJobDescription.Milestones.FirstOrDefault(m => m.Id == milestone.Id);
                        //    if (existingMilestone != null)
                        //    {
                        //        existingMilestone.Name = milestone.Name;
                        //        //existingMilestone.Name = milestone.Description;
                        //        //existingMilestone.IsAssignment = milestone.Type;
                        //        existingMilestone.IsAssignment = milestone.Type == "Assignment";
                        //        // Update other properties as needed
                        //    }
                        //    else
                        //    {
                        //        existingJobDescription.Milestones.Add(new Milestone
                        //        {
                        //            Id = Guid.NewGuid().ToString(),
                        //            Name = milestone.Name,
                        //            Serial = milestone.Serial,
                        //            IsAssignment = milestone.Type == "Assignment",
                        //            JobDescriptionId = existingJobDescription.Id,

                        //        });
                        //    }
                        //}

                        // Update other properties like CompanyId, CreatedByUserId, etc.
                        // existingJobDescription.CompanyId = existingMilestone.CompanyId;
                        // existingJobDescription.CreatedByUserId = model.CreatedByUserId;
                        existingJobDescription.UpdateByUserId = jobDescriptionTemplate.UpdateByUserId;
                        existingJobDescription.DateUpdated = DateTime.UtcNow;
                        // existingJobDescription.IsDelete = model.IsDelete;
                        _dbContext.JobDescriptionTemplates.Update(existingJobDescription);

                    }
                }

                else
                {

                    var jobDescription = new JobDescriptionTemplate
                    {
                        Id = Guid.NewGuid().ToString(),
                        DesignationId = jobDescriptionTemplate.DesignationId,
                        DepartmentId = jobDescriptionTemplate.DepartmentId,
                        Description = jobDescriptionTemplate.Description,
                        Responsibility = jobDescriptionTemplate.Responsibilities?.ToArray(),
                        Qulifications = jobDescriptionTemplate.Qualifications?.ToArray(),
                        Benefits = jobDescriptionTemplate.Benefits?.ToArray(),
                        OtherInfo = jobDescriptionTemplate.OtherInformation?.ToArray(),
                        Job_Title = jobDescriptionTemplate.Designation,
                        CompanyId = jobDescriptionTemplate.CompanyId,
                        CreatedByUserId = jobDescriptionTemplate.UserId,
                        JobTags = jobDescriptionTemplate.JobTags,
                        JobTypes = jobDescriptionTemplate.JobType,
                        Documents = jobDescriptionTemplate.Documents,
                        OptionalDocs = jobDescriptionTemplate.optionalDocs,
                        SalaryMax = jobDescriptionTemplate.SalaryMax,
                        SalaryMin = jobDescriptionTemplate.SalaryMin,
                        Location = jobDescriptionTemplate.Location,
                        Email = jobDescriptionTemplate.Email,
                        UpdateByUserId = jobDescriptionTemplate.UpdateByUserId,
                        DateAdded = DateTime.UtcNow,
                        Milestones = new List<Milestone>()
                    };

                    //if (jobDescriptionTemplate.Milestones != null)

                    //var milestones = await _dbContext.RecruitmentVariables.Where(x => x.CompanyId ==  jobDescriptionTemplate.CompanyId)
                    //    .OrderBy(x => x.Serial)
                    //    .ToListAsync();

                    var milestones = await _dbContext.RecruitmentVariables
                        .OrderBy(x => x.Serial)
                        .ToListAsync();

                    {
                        foreach (var milestoneViewModel in /*jobDescriptionTemplate.Milestones*/ milestones)
                        {
                            var milestone = new Milestone
                            {
                                //Id = milestoneViewModel.Id ?? Guid.NewGuid().ToString(),
                                Id = Guid.NewGuid().ToString(),
                                Name = milestoneViewModel.Description,
                                Serial = milestoneViewModel.Serial,
                                // JobDescription_Id = jobDescription.Id,                         
                            };
                            if (milestoneViewModel.Type == "Assessment")
                            {
                                milestone.IsAssignment = true;
                            }
                            else
                            {
                                milestone.IsAssignment = false;
                            }
                            jobDescription.Milestones.Add(milestone);
                        }
                    }




                    await _dbContext.JobDescriptionTemplates.AddAsync(jobDescription);
                }



                return "Success";
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> DeleteMilestoneById(string Id)
        {
            try
            {
                var data = await _dbContext.MileStones.FirstOrDefaultAsync(x => x.Id == Id);
                if (data != null)
                {
                    _dbContext.MileStones.Remove(data);

                    return true;
                }
            }
            catch (Exception ex)
            {
                //return false;
            }

            return false;
        }

        public async Task<List<JobDescriptionViewModel>> GetAllJobDescriptionsAsync(CancellationToken token)
        {
            // Fetch job descriptions asynchronously with cancellation token
            var jobDescriptions = await _dbContext.JobDescriptionTemplates
                .Include(j => j.Milestones)
                .ToListAsync(token); // Pass the CancellationToken to ToListAsync

            var jobDescriptionViewModels = new List<JobDescriptionViewModel>();

            foreach (var jobDescription in jobDescriptions)
            {
                var jobDescriptionViewModel = new JobDescriptionViewModel
                {
                    DesignationId = jobDescription.DesignationId,
                    Designation = jobDescription.Job_Title,
                    Description = jobDescription.Description,
                    Responsibilities = jobDescription.Responsibility?.ToList(),
                    Qualifications = jobDescription.Qulifications?.ToList(),
                    Benefits = jobDescription.Benefits?.ToList(),
                    OtherInformation = jobDescription.OtherInfo?.ToList(),
                    Milestones = jobDescription.Milestones.Select(m => new MilestoneViewModel
                    {
                        Id = m.Id,
                        Name = m.Name,
                        // Description = m.Description, // Uncomment if needed
                        Serial = m.Serial,
                        Type = m.DefaultType.ToString()
                    }).ToList()
                };

                jobDescriptionViewModels.Add(jobDescriptionViewModel);
            }

            return jobDescriptionViewModels;
        }





        public async Task<JobDescriptionViewModel> GetJobDescriptionsWithMilestoneById(string id, CancellationToken token)
        {
            try
            {
                var jobDescription = await _dbContext.JobDescriptionTemplates
                    .Include(j => j.Milestones)
                    .Include(j => j.Department)
                    .FirstOrDefaultAsync(j => j.Id == id, cancellationToken: token);

                if (jobDescription == null)
                {
                    return null;
                }

                var jobDescriptionViewModel = new JobDescriptionViewModel
                {
                    Id = jobDescription.Id,
                    DesignationId = jobDescription.DesignationId,
                    Description = jobDescription.Description,
                    Responsibilities = jobDescription.Responsibility?.ToList(),
                    Qualifications = jobDescription.Qulifications?.ToList(),
                    Benefits = jobDescription.Benefits?.ToList(),
                    OtherInformation = jobDescription.OtherInfo?.ToList(),
                    Designation = jobDescription.Job_Title,
                    Department = jobDescription.Department?.DeptName,
                    DepartmentId = jobDescription.DepartmentId,
                    Email = jobDescription.Email,
                    SalaryMax = jobDescription.SalaryMax,
                    SalaryMin = jobDescription.SalaryMin,
                    Location = jobDescription.Location,
                    DocumentArray = !string.IsNullOrEmpty(jobDescription.Documents)
    ? JsonSerializer.Deserialize<List<DocumentDto>>(jobDescription.Documents)
    : new List<DocumentDto>(),
                    OptionalDocumentArray = !string.IsNullOrEmpty(jobDescription.OptionalDocs)
    ? JsonSerializer.Deserialize<List<DocumentDto>>(jobDescription.OptionalDocs)
    : new List<DocumentDto>(),
                    JobType = jobDescription.JobTypes,
                    JobTags = jobDescription.JobTags,
                    CompanyId = jobDescription.CompanyId,
                    UserId = jobDescription.CreatedByUserId,
                    UpdateByUserId = jobDescription.UpdateByUserId,
                    Milestones = jobDescription.Milestones?.Select(m => new MilestoneViewModel
                    {
                        Id = m.Id,
                        Name = m.Name,
                        Serial = m.Serial,
                        Type = m.IsAssignment.HasValue && m.IsAssignment.Value ? "Assignment" : "Other",
                    }).OrderBy(p => p.Serial).ToList()
                };

                return jobDescriptionViewModel;
            }
            catch (OperationCanceledException)
            {
                // Handle the operation cancellation
                throw new OperationCanceledException("The operation was canceled.");
            }
            catch (Exception ex)
            {
                // Log the exception as needed
                // _logger.LogError(ex, "An error occurred while retrieving job description with milestones.");

                throw new Exception("An error occurred while retrieving the job description with milestones.", ex);
            }
        }



        public async Task<List<DesignationViewModel>> GetMilestonesGroupedByDesignationAsync(string companyId, CancellationToken token)
        {
            var jobDescriptionTemplates = await _dbContext.JobDescriptionTemplates
                //.Include(j => j.Designation)
                .Include(j => j.Milestones)
                .Where(j => j.CompanyId == companyId)
                .ToListAsync(token);

            var designationViewModels = jobDescriptionTemplates.Select(j => new DesignationViewModel
            {
                Id = j?.Id,
                Name = j?.Job_Title,
                MilestoneViewModels = j.Milestones?
                    .Select(m => new MilestoneViewModel
                    {
                        Id = m.Id,
                        Name = m.Name,
                        Serial = m.Serial,
                        Type = m.DefaultType.ToString()
                    })
                    .OrderBy(m => m.Serial)
                    .ToList() ?? new List<MilestoneViewModel>()
            }).ToList();

            return designationViewModels;
        }


        public async Task<List<DesignationViewModel>> GetMilestonesFilteredByDesignation(string companyId, string desigId, CancellationToken token)
        {
            // Define a variable to hold the fetched job description templates
            List<JobDescriptionTemplate> jobDescriptionTemplates;

            // Fetch job descriptions based on the designation filter
            if (string.IsNullOrEmpty(desigId) || desigId == "0")
            {
                // Fetch all job descriptions if designation filter is not applied
                jobDescriptionTemplates = await _dbContext.JobDescriptionTemplates
                    .Include(j => j.Milestones)
                    .Include(j => j.Department)
                    .Where(j => j.CompanyId == companyId && j.IsDelete != true)
                    .ToListAsync(token);
            }
            else
            {
                // Fetch job descriptions filtered by the designation ID
                jobDescriptionTemplates = await _dbContext.JobDescriptionTemplates
                    .Include(j => j.Milestones)
                    .Include(j => j.Department)
                    .Where(j => j.CompanyId == companyId && j.DesignationId == desigId && j.IsDelete != true)
                    .ToListAsync(token);
            }

            // Transform job descriptions to view models
            var designationViewModels = jobDescriptionTemplates.Select(j => new DesignationViewModel
            {
                Id = j?.Id,
                Name = j?.Job_Title,
                CreateDate = j?.DateAdded?.ToString("dd-MMM-yyyy") ?? null,
                ActivationDate = j?.ActivationDate?.ToString("dd-MMM-yyyy") ?? null,
                EffectiveDate = j?.EffectiveDate?.ToString("dd-MMM-yyyy") ?? null,
                Purpose = j?.Purpose,
                Remarks = j?.Remarks,
                Attachment = j?.Attachment,
                IsActive = j?.IsActive ?? false,
                MilestoneViewModels = j.Milestones?
                    .Select(m => new MilestoneViewModel
                    {
                        Id = m.Id,
                        Name = m.Name,
                        Serial = m.Serial,
                        Type = m.DefaultType.ToString()
                    })
                    .OrderBy(m => m.Serial)
                    .ToList() ?? new List<MilestoneViewModel>()
            })
                .OrderBy(x => x.Name)
                .ToList();

            return designationViewModels;
        }




        public async Task<IList<JobDescriptionTemplate>> GetJobDescriptionsTemplateListByComId(string Id, CancellationToken token)
        {
            var result = await _dbContext.JobDescriptionTemplates
                .Where(x => x.CompanyId == Id &&
                           x.IsDelete != true && x.IsActive != false)
                .Include(x => x.Department)
                .ToListAsync(token);


            // Update Job_Title for each item
            foreach (var item in result)
            {
                item.Job_Title = item?.Job_Title;
                //item.Job_Title = $"{item?.Job_Title ?? "N/A"}({item?.Department?.DeptName ?? "N/A"})";
            }

            return result;
        }

        public async Task<string> CreateJobWithMilestoneAsync(JobDetailsDTO model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            try
            {
                // Always create a new job post
                var jobPost = new JobPost
                {
                    Id = model.Id,
                    StartDate = DateTime.UtcNow,
                    IsCompleted = "false",
                    DateAdded = DateTime.UtcNow,
                    Title = model.DesignationName,
                    Description = model.Description,
                    RefId = model.RefId,
                    JobTypes = model.JobTypes?.ToArray(),
                    JobTags = model.JobTags?.ToArray(),
                    Email = model.Email,
                    LastDate = model.LastDate != null ? DateOnly.Parse(model.LastDate) : null,
                    PublishDate = model.PublishDate != null
                        ? DateTime.SpecifyKind(DateTime.Parse(model.PublishDate), DateTimeKind.Utc)
                        : (DateTime?)null,
                    SalaryMin = model.SalaryMin,
                    SalaryMax = model.SalaryMax,
                    Location = model.Location,
                    JobID1 = model.JobId,
                    QRCodePath = model.QRCodePath,
                    Documents = model.Documents,
                    OptionalDocuments = model.OptionalDocs,
                    SecondaryLogo = model.SecondaryLogoPath,
                    Responsibilities = model.Responsibilities?.ToArray(),
                    Qualifications = model.Qualifications?.ToArray(),
                    Benefits = model.Benefits?.ToArray(),
                    OtherInformation = model.OtherInformation?.ToArray(),
                    DesignationId = model.DesignationId,
                    CompanyId = model.CompanyId,
                    CreatedByUserId = model.UserId,
                    UpdateByUserId = model.UserId,
                    DateUpdated = DateTime.UtcNow
                };

                _dbContext.JobPosts.Add(jobPost);

                var jobMileStones = new List<JobMileStone>();

                if (model.Milestones != null && model.Milestones.Any())
                {
                    jobMileStones.AddRange(model.Milestones.Select(milestone => new JobMileStone
                    {
                        Id = Guid.NewGuid().ToString(),
                        Name = milestone.Description,
                        JobPostId = jobPost.Id,
                        RecruitmentVarId = milestone.Description,
                        Type = milestone.Type,
                        Status = Status.NotStarted,
                        Serial = milestone.Serial
                    }));
                }
                else
                {
                    var milestones = await _dbContext.RecruitmentVariables
                        .OrderBy(x => x.Serial)
                        .ToListAsync();

                    jobMileStones.AddRange(milestones.Select(milestone => new JobMileStone
                    {
                        Id = Guid.NewGuid().ToString(),
                        Name = milestone.Description,
                        JobPostId = jobPost.Id,
                        Serial = milestone.Serial,
                        CompanyId = model.CompanyId,
                        RecruitmentVarId = milestone.Id,
                        Type = milestone.DefaultType.HasValue ? milestone.DefaultType.Value.ToString() : null,
                        DefaultType = milestone.DefaultType,
                        Status = Status.NotStarted
                    }));
                }
                _dbContext.JobMileStones.AddRange(jobMileStones);
                //await _dbContext.SaveChangesAsync();
                return "Success";
            }
            catch (Exception)
            {
                throw;
            }
        }


        public string UpdateJob(JobDetailsDTO model)
        {
            try
            {
                // Check if the job post exists
                var jobPost = _dbContext.JobPosts.Include(x => x.JobMileStones).FirstOrDefault(j => j.Id == model.Id);
                if (jobPost == null)
                {
                    return "Job post not found.";
                }

                // Update job post fields
                jobPost.Title = model.DesignationName;
                jobPost.DesignationId = model.DesignationId;
                jobPost.Description = model.Description;
                jobPost.JobTypes = model.JobTypes?.ToArray();
                jobPost.JobTags = model.JobTags?.ToArray();
                jobPost.Email = model.Email;
                jobPost.RefId = model.RefId;
                jobPost.LastDate = model.LastDate != null ? DateOnly.Parse(model.LastDate) : null;
                jobPost.PublishDate = model.PublishDate != null
                ? DateTime.SpecifyKind(DateTime.Parse(model.PublishDate), DateTimeKind.Utc)
                : (DateTime?)null;
                jobPost.SalaryMin = model.SalaryMin;
                jobPost.SalaryMax = model.SalaryMax;
                jobPost.Location = model.Location;
                jobPost.Documents = model.Documents;
                jobPost.OptionalDocuments = model.OptionalDocs;
                jobPost.Responsibilities = model.Responsibilities?.ToArray();
                jobPost.Qualifications = model.Qualifications?.ToArray();
                jobPost.Benefits = model.Benefits?.ToArray();
                jobPost.MetaImagePath = model.MetaImagePath;
                jobPost.OtherInformation = model.OtherInformation?.ToArray();
                jobPost.UpdateByUserId = model.UserId;
                jobPost.DateUpdated = DateTime.UtcNow;
                jobPost.JobID1 = model.JobId;
                jobPost.Documents = model.Documents;
                jobPost.OptionalDocuments = model.OptionalDocs;
                if (model.LogoRemoved == true)
                {
                    jobPost.SecondaryLogo = model.SecondaryLogoPath;
                }

                // Update milestones
                //if (model.Milestones != null)
                //{
                //    // Clear existing milestones if necessary (optional based on your logic)
                //    jobPost.JobMileStones.Clear();

                //    foreach (var milestoneDto in model.Milestones)
                //    {
                //        // Find the existing milestone or create a new one
                //        var existingMilestone = jobPost.JobMileStones.FirstOrDefault(m => m.Id == milestoneDto.Id);

                //        if (existingMilestone != null)
                //        {
                //            // Update the existing milestone
                //            existingMilestone.Name = milestoneDto.Description;
                //            existingMilestone.Description = milestoneDto.Description;
                //            existingMilestone.Serial = milestoneDto.Serial;
                //            existingMilestone.Type = milestoneDto.Type;
                //        }
                //        else
                //        {
                //            // Create a new milestone
                //            var newMilestone = new JobMileStone
                //            {
                //                Id = Guid.NewGuid().ToString(),
                //                Name = milestoneDto.Description,
                //                Description = milestoneDto.Description,
                //                Serial = milestoneDto.Serial,
                //                Type = milestoneDto.Type,
                //                JobPostId = jobPost.Id // Link to the JobPost
                //            };
                //            jobPost.JobMileStones.Add(newMilestone);
                //        }
                //    }
                //}

                // Save changes to job post and milestones
                _dbContext.JobPosts.Update(jobPost);

                return "OK";
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> DeleteJobTemplate(string id, CancellationToken token)
        {
            try
            {
                var jobTemplate = await _dbContext.JobDescriptionTemplates
                    .FirstOrDefaultAsync(j => j.Id == id && j.IsDelete != true, cancellationToken: token);
                if (jobTemplate != null)
                {
                    jobTemplate.IsDelete = true;
                    jobTemplate.DateDeleted = DateTime.UtcNow;
                    _dbContext.JobDescriptionTemplates.Update(jobTemplate);
                    return true;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return false;


        }

        public async Task<bool> TemplateActivation(TemplateActivationDTO templateActivationDTO, CancellationToken token)
        {
            try
            {
                var template = await _dbContext.JobDescriptionTemplates
                    .FirstOrDefaultAsync(j => j.Id == templateActivationDTO.TemplateId, token);
                template.ActiveToBe = templateActivationDTO.IsActive;
                template.Purpose = templateActivationDTO.Purpose;
                template.Remarks = templateActivationDTO.Remarks;
                template.EffectiveDate = templateActivationDTO.EffectiveFrom;
                template.Attachment = templateActivationDTO.FilePath;


                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> TemplateUpdate(string comId, CancellationToken token)
        {
            var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);

            // Fetch all active, not deleted templates for the company
            var templates = await _dbContext.JobDescriptionTemplates
                .Where(x => x.CompanyId == comId && !x.IsDelete && x.EffectiveDate <= currentDate)
                .ToListAsync(token);

            foreach (var template in templates)
            {
                if (template.ActiveToBe)
                {
                    template.IsActive = true;
                }
                else
                {
                    template.IsActive = false;
                }
                template.ActivationDate = template.EffectiveDate;
                template.EffectiveDate = null;
            }
            return true;
        }

    }
}
