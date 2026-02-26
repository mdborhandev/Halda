using Halda.Core.DTO;
using Halda.Core.Enums;
using Halda.Core.Models;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class JobPostRepository : BaseRepository<JobPost, string>, IJobPostRepository
    {
        public JobPostRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public string CreateJobDescriptionWithMilestone(JobDescriptionViewModel jobDescriptionTemplate)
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

                        existingJobDescription.Responsibility = jobDescriptionTemplate.Responsibilities != null ? jobDescriptionTemplate.Responsibilities.ToArray() : null;
                        existingJobDescription.Qulifications = jobDescriptionTemplate.Qualifications != null ? jobDescriptionTemplate.Qualifications.ToArray() : null;
                        existingJobDescription.Benefits = jobDescriptionTemplate.Benefits != null ? jobDescriptionTemplate.Benefits.ToArray() : null;
                        existingJobDescription.OtherInfo = jobDescriptionTemplate.OtherInformation != null ? jobDescriptionTemplate.OtherInformation.ToArray() : null;

                        // Update milestones
                        foreach (var milestone in jobDescriptionTemplate.Milestones)
                        {
                            var existingMilestone = existingJobDescription.Milestones.FirstOrDefault(m => m.Id == milestone.Id);
                            if (existingMilestone != null)
                            {
                                existingMilestone.Name = milestone.Name;
                                //existingMilestone.Name = milestone.Description;
                                //existingMilestone.IsAssignment = milestone.Type;
                                existingMilestone.IsAssignment = milestone.Type == "Assignment";
                                // Update other properties as needed
                            }
                            else
                            {
                                existingJobDescription.Milestones.Add(new Milestone
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    Name = milestone.Name,
                                    Serial = milestone.Serial,
                                    IsAssignment = milestone.Type == "Assignment",
                                    JobDescriptionId = existingJobDescription.Id,
                                });
                            }
                        }

                        // Update other properties like CompanyId, CreatedByUserId, etc.
                        // existingJobDescription.CompanyId = existingMilestone.CompanyId;
                        // existingJobDescription.CreatedByUserId = model.CreatedByUserId;
                        existingJobDescription.UpdateByUserId = jobDescriptionTemplate.UpdateByUserId;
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
                        Description = jobDescriptionTemplate.Description,
                        Responsibility = jobDescriptionTemplate.Responsibilities?.ToArray(),
                        Qulifications = jobDescriptionTemplate.Qualifications?.ToArray(),
                        Benefits = jobDescriptionTemplate.Benefits?.ToArray(),
                        OtherInfo = jobDescriptionTemplate.OtherInformation?.ToArray(),
                        Job_Title = jobDescriptionTemplate.Designation,
                        CompanyId = jobDescriptionTemplate.CompanyId,
                        CreatedByUserId = jobDescriptionTemplate.UserId,
                        UpdateByUserId = jobDescriptionTemplate.UpdateByUserId,
                        //DateAdded = DateTime.Now,
                        Milestones = new List<Milestone>()
                    };

                    if (jobDescriptionTemplate.Milestones != null)
                    {
                        foreach (var milestoneViewModel in jobDescriptionTemplate.Milestones)
                        {
                            var milestone = new Milestone
                            {
                                Id = milestoneViewModel.Id ?? Guid.NewGuid().ToString(),
                                Name = milestoneViewModel.Description,
                                Serial = milestoneViewModel.Serial,
                                // JobDescription_Id = jobDescription.Id,                         
                            };
                            if (milestoneViewModel.Type == "Assignment")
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
                    _dbContext.JobDescriptionTemplates.Add(jobDescription);
                }



                return "Success";
            }
            catch (Exception ex)
            {
                return ex.Message;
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
            var jobDescriptions = await _dbContext.JobDescriptionTemplates
                .Include(j => j.Milestones)
                .ToListAsync(token);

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
                        //Description = m.Description, // assuming Description is available in Milestone model
                        Serial = m.Serial,
                        Type = m.DefaultType.ToString()
                    }).ToList()
                };

                jobDescriptionViewModels.Add(jobDescriptionViewModel);
            }

            return jobDescriptionViewModels;
        }




        public async Task<JobDetailsDTO> GetJobDetailsById(string id, CancellationToken token)
        {
            try
            {
                // Pass the cancellation token to the database query
                var jobPost = await _dbContext.JobPosts
                                              .Where(x => x.Id == id && x.IsDelete != true)
                                              .Include(x => x.JobMileStones) // Correct lambda expression
                                              .Include(X => X.Company)
                                              .FirstOrDefaultAsync(token);
                var shortList = await _dbContext.RecruitmentVariables.FirstOrDefaultAsync(x => x.Type == "Shortlist", token);
                var interview = await _dbContext.RecruitmentVariables.FirstOrDefaultAsync(x => x.Type == "Interview", token);

                // Check if the token is cancelled
                token.ThrowIfCancellationRequested();

                if (jobPost != null)
                {
                    var cleanedLogoPath = jobPost.Company?.LogoImagePath?.Replace("\n", "").Replace("\r", "").Trim();
                    var fullLogoPath = !string.IsNullOrEmpty(cleanedLogoPath) ? Path.Combine(Directory.GetCurrentDirectory(), cleanedLogoPath) : null;
                    var cleanedQrPath = jobPost.QRCodePath;
                    var fullQrPath = !string.IsNullOrEmpty(cleanedQrPath) ? Path.Combine(Directory.GetCurrentDirectory(), cleanedQrPath) : null;

                    JobDetailsDTO jobDetailsDTO = new JobDetailsDTO
                    {
                        Id = jobPost.Id,
                        JobDescriptionId = jobPost.Id,
                        Title = jobPost.Title,
                        DesignationId = jobPost.DesignationId,
                        DesignationName = jobPost.Title,
                        DocumentArray = !string.IsNullOrEmpty(jobPost.Documents)
                            ? JsonSerializer.Deserialize<List<DocumentDto>>(jobPost.Documents)
                            : new List<DocumentDto>(),
                        OptionalDocumentArray = !string.IsNullOrEmpty(jobPost.OptionalDocuments)
                            ? JsonSerializer.Deserialize<List<DocumentDto>>(jobPost.OptionalDocuments)
                            : new List<DocumentDto>(),
                        JobTypes = jobPost.JobTypes,
                        JobId = jobPost.JobID1,
                        RefId = jobPost.RefId,
                        JobTags = jobPost.JobTags,
                        Email = jobPost.Email,
                        CompanyLogoPath = jobPost.Company?.LogoImagePath,
                        // Company Logo
                        CompanyLogos = (!string.IsNullOrEmpty(fullLogoPath) && File.Exists(fullLogoPath))
                            ? File.ReadAllBytes(fullLogoPath)
                            : null,
                        
                        CompanyLogoMimeType = (!string.IsNullOrEmpty(fullLogoPath) && File.Exists(fullLogoPath))
                            ? GetMimeType(fullLogoPath)
                            : "image/png", // Default MIME type
                         // Secondary Logo - Convert IFormFile to Byte Array
                        SecondarycomLogo = (!string.IsNullOrEmpty(jobPost.SecondaryLogo) && File.Exists(jobPost.SecondaryLogo))
                            ? File.ReadAllBytes(jobPost.SecondaryLogo)  // Convert file path to byte array
                            : null,

                        SecondaryLogoMimeType = (!string.IsNullOrEmpty(jobPost.SecondaryLogo) && File.Exists(jobPost.SecondaryLogo))
                            ? GetMimeType(jobPost.SecondaryLogo)  // Get MIME type from file extension
                            : "image/png", // Default MIME type


                        // QR Code
                        QRCode = (!string.IsNullOrEmpty(fullQrPath) && File.Exists(fullQrPath))
                            ? File.ReadAllBytes(fullQrPath)
                            : null,
                        QRCodeMimeType = (!string.IsNullOrEmpty(fullQrPath) && File.Exists(fullQrPath))
                            ? GetMimeType(fullQrPath)
                            : "image/png", // Default MIME type

                        SecondaryLogoPath = jobPost.SecondaryLogo ?? "",
                        LastDate = jobPost.LastDate?.ToString("dd-MMM-yyyy"),
                        last_Date = jobPost.LastDate?.AddDays(1).ToString("dd-MMM-yyyy"),
                        SalaryMin = jobPost.SalaryMin,
                        Documents = jobPost.Documents,
                        OptionalDocs = jobPost.OptionalDocuments,
                        SalaryMax = jobPost.SalaryMax,
                        Location = jobPost.Location,
                        Description = jobPost.Description,
                        PublishDate = jobPost.PublishDate?.ToString("dd-MMM-yyyy"),
                        Responsibilities = jobPost.Responsibilities?.ToList(),
                        Applied = _dbContext.JobApplications.Count(x => x.JobPostId == jobPost.Id),
                        Rejected = _dbContext.ApplicantApplicationStatus.Count(x => x.JobPostId == jobPost.Id &&
                                        x.RecruitmentVarId == shortList.Id && x.Status == Core.Enums.Status.Rejected),
                        Shortlisted = _dbContext.ApplicantApplicationStatus.Count(x => x.JobPostId == jobPost.Id &&
                                        x.RecruitmentVarId == shortList.Id && x.Status == Core.Enums.Status.Completed),
                        Interview = _dbContext.ApplicantApplicationStatus.Count(x => x.JobPostId == jobPost.Id &&
                                        x.RecruitmentVarId == interview.Id && x.Status == Core.Enums.Status.Completed),
                        Benefits = jobPost.Benefits?.ToList(),
                        Qualifications = jobPost.Qualifications?.ToList(),
                        OtherInformation = jobPost.OtherInformation?.ToList(),
                        Milestones = jobPost.JobMileStones?.Select(m => new MilestoneViewModel
                        {
                            Id = m.Id,
                            Name = m.Name,
                            RecruitmentVarId = m.RecruitmentVarId,
                            Serial = m.Serial,
                            Type = m.DefaultType.ToString(),
                        }).OrderBy(p => p.Serial).ToList()
                    };

                    return jobDetailsDTO;
                }


                else
                {
                    throw new ArgumentException($"Job with id {id} not found.");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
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
        //private byte[] ConvertToByteArray(IFormFile file)
        //{
        //    using (var memoryStream = new MemoryStream())
        //    {
        //        file.CopyTo(memoryStream);
        //        return memoryStream.ToArray();
        //    }
        //}

        //private string GetMimeType(string filePath)
        //{
        //    string extension = Path.GetExtension(filePath)?.ToLower();
        //    return extension switch
        //    {
        //        ".jpg" or ".jpeg" => "image/jpeg",
        //        ".png" => "image/png",
        //        _ => "application/octet-stream" // Default MIME type for unknown formats
        //    };
        //}

        //private string GetMimeType(string filePath)
        //{
        //    string extension = Path.GetExtension(filePath)?.ToLower();
        //    return extension switch
        //    {
        //        ".jpg" or ".jpeg" => "image/jpeg",
        //        ".png" => "image/png",
        //        _ => "application/octet-stream" // Default MIME type for unknown formats
        //    };
        //}




        public async Task<List<DesignationViewModel>> GetMilestonesGroupedByDesignationAsync(string companyId, CancellationToken token)
        {
            // Fetch job description templates with milestones for the given company ID
            var jobDescriptionTemplates = await _dbContext.JobDescriptionTemplates
                //.Include(j => j.Designation)
                .Include(j => j.Milestones)
                .Where(j => j.CompanyId == companyId)
                .ToListAsync(token);

            // Map to DesignationViewModel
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


        public async Task<IList<JobDescriptionTemplate>> GetJobDescriptionsTemplateListByComId(string id, CancellationToken token)
        {
            return await _dbContext.JobDescriptionTemplates
                .Where(x => x.CompanyId == id)
                .ToListAsync(token);
        }


        public string CreateJobWithMilestone(JobDetailsDTO model)
        {
            try
            {



                var jobPost = new JobPost
                {
                    Id = Guid.NewGuid().ToString(),
                    Title = model.DesignationName,
                    Description = model.Description,
                    JobTypes = model.JobTypes?.ToArray(),
                    JobTags = model.JobTags?.ToArray(),
                    Email = model.Email,
                    LastDate = model.LastDate != null ? DateOnly.Parse(model.LastDate) : null,
                    SalaryMin = model.SalaryMin,
                    SalaryMax = model.SalaryMax,
                    Location = model.Location,
                    Responsibilities = model.Responsibilities?.ToArray(),
                    Qualifications = model.Qualifications?.ToArray(),
                    Benefits = model.Benefits?.ToArray(),
                    OtherInformation = model.OtherInformation?.ToArray(),
                    StartDate = DateTime.UtcNow,
                    PublishDate = DateTime.UtcNow,
                    IsCompleted = "false",
                    DesignationId = model.DesignationId
                };


                var milestones = _dbContext.MileStones.Where(x => x.JobDescriptionId == model.DesignationId).ToList();


                var jobMileStones = new List<JobMileStone>();
                foreach (var milestone in milestones)
                {
                    var jobMileStone = new JobMileStone
                    {
                        Id = Guid.NewGuid().ToString(),
                        Name = milestone.Name,
                        JobPostId = jobPost.Id,
                        RecruitmentVarId = milestone.Name,
                        Type = milestone.DefaultType.HasValue ? milestone.DefaultType.Value.ToString() : null,
                        DefaultType = milestone.DefaultType,
                        IsAssignment = milestone.IsAssignment,
                        Status = Status.NotStarted
                    };
                    jobMileStones.Add(jobMileStone);
                }

                _dbContext.JobPosts.Add(jobPost);
                _dbContext.JobMileStones.AddRange(jobMileStones);


                return "OK";
            }

            catch (Exception ex)
            {
                return ex.Message;
            }


        }

        public async Task<IList<JobListDTO>> GetJobListByComId(string companyId, CancellationToken token)
        {
            var jobPosts = await _dbContext.JobPosts
                .Where(x => x.CompanyId == companyId && x.IsDelete != true)
                .Include(x => x.Designation)
                .OrderByDescending(x => x.DateAdded)
                .ToListAsync(token);

            var jobListDtos = jobPosts.Select(jobPost => new JobListDTO
            {
                Id = jobPost.Id,
                DesignationId = jobPost.DesignationId,
                DesignationName = jobPost.Designation?.DesigName,
                JobTittel = jobPost.Title,
                JobTypes = jobPost.JobTypes?.ToList(),
                PublishDate = jobPost.PublishDate.HasValue
                ? DateOnly.FromDateTime(jobPost.PublishDate.Value).ToDateTime(TimeOnly.MinValue).ToString("MM-dd-yyyy")
                : string.Empty,
                JobTags = jobPost.JobTags?.ToList(),
                Email = jobPost.Email,
                SecondaryLogo = jobPost?.SecondaryLogo,
                LastDate = jobPost.LastDate?.ToString("dd-MMM-yyyy"),
                last_Date = jobPost.LastDate?.AddDays(1).ToString("yyyy-MM-dd"),
                Location = jobPost.Location,
            })
            .ToList();

            return jobListDtos;
        }
        public bool HasUserAlreadyApplied(string userId, string postId)
        {
            // Replace this with your actual database check
            // Example: return _applicationService.HasApplied(userId, postId);
            return _dbContext.JobApplications.Any(a => a.ApplicantId == userId && a.JobPostId == postId);
        }

        public async Task<bool> MilestoneUpdateAsync(string milestoneId, string jobPostId, string userId, CancellationToken token)
        {
            try
            {
                var milestone = await _dbContext.JobMileStones
                    .FirstOrDefaultAsync(x => x.RecruitmentVarId == milestoneId && x.JobPostId == jobPostId, token)
                    .ConfigureAwait(false);

                if (milestone == null)
                    return false;

                milestone.Status = Status.Completed;
                milestone.UpdateByUserId = userId;
                milestone.DateUpdated = DateTime.UtcNow;

                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<JobPost?> GetLatestJobPostByDesignation(string designationId, string companyId, CancellationToken token)
        {
            return await _dbContext.JobPosts
                .Where(b => b.DesignationId == designationId && b.CompanyId == companyId
                       // && (!b.IsDelete.HasValue || b.IsDelete.Value == false)
                       )
                .OrderByDescending(b => b.DateAdded)
                .FirstOrDefaultAsync(token);
        }

    }
}
