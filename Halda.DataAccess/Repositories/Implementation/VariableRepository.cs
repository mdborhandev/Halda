using Halda.Core.DTO;
using Halda.Core.DTO.PreOnboarding;
using Halda.Core.Models;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Linq.Expressions;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class VariableRepository : BaseRepository2nd<VariableData, string>, IVariableRepository

    {
        public VariableRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IList<VariableData>> GetAllForDropDownAsync(CancellationToken token)
        {
            return await _dbContext.VariableData.ToListAsync(token);
        }

        public async Task<List<SelectListdto>> GetAllVariableData(string type, string searchTerm, CancellationToken token)
        {
            var query = _dbContext.VariableData.AsQueryable();

            query = query.Where(d => d.Type == type);

            if (string.IsNullOrEmpty(searchTerm))
            {
                // Apply ordering before taking top 10
                query = query.OrderBy(d => d.Order).Take(30);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(d => d.Type.ToLower().Contains(lowerCaseSearchTerm) ||
                                         d.Value.ToLower().Contains(lowerCaseSearchTerm) ||
                                         d.Order.ToString().ToLower().Contains(lowerCaseSearchTerm));
            }

            var result = await query
                .OrderBy(d => d.Order) // Maintain consistent ordering
                .Select(d => new SelectListdto
                {
                    Id = d.Id,
                    Text = d.Value,
                    Serial = d.Order,
                    Selected = d.Order == 0
                })
                .ToListAsync(token);

            return result;
        }



        public async Task<List<SelectListdto>> GetAllVariableDataByCom(string type, string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.VariableData.AsQueryable();

            query = query.Where(d => d.Type == type && d.CompanyId == companyId);

            if (string.IsNullOrEmpty(searchTerm))
            {
                query = query.OrderBy(d => d.Order).Take(10); // Order by Order and then take 10
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(d => d.Type.ToLower().Contains(lowerCaseSearchTerm) ||
                                         d.Value.ToLower().Contains(lowerCaseSearchTerm) ||
                                         d.Order.ToString().ToLower().Contains(lowerCaseSearchTerm));
            }

            var result = await query
                .OrderBy(d => d.Order) // Maintain ordering for search case
                .Select(d => new SelectListdto
                {
                    Id = d.Id,
                    Text = d.Value,
                    Serial = d.Order,
                    Selected = d.Order == 0
                })
                .ToListAsync(token);

            return result;
        }

        /// <summary>
        /// /for attendance stautus setup
        /// </summary>
        public async Task<List<VariableData>> GetAttendanceStatusDataAsync(string companyId)
        {
            // First try to get data with the specified company ID
            var data = await _dbContext.VariableData
                .Where(v => v.Type == "Attendance Status" && v.CompanyId == companyId)
                .ToListAsync();

            // If no data found, fallback to company ID = null
            if (data == null || data.Count == 0)
            {
                data = await _dbContext.VariableData
                    .Where(v => v.Type == "Attendance Status" && v.CompanyId == null)
                    .ToListAsync();
            }

            return data;
        }

        public async Task<bool> UpdateVariableDataAsync(VariableData model)
        {
            var existingData = await _dbContext.VariableData.FirstOrDefaultAsync(v =>
                v.Type == model.Type &&
                v.Value == model.Value &&
                v.CompanyId == model.CompanyId);
            existingData.Value1 = model.Value1;
            existingData.LocalName = model.LocalName;

            if (existingData == null)
            {
                await _dbContext.VariableData.AddAsync(model);
            }

            // Update the fields


            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AddVariableDataAsync(VariableData model)
        {
            // Check if record already exists
            var existingData = await _dbContext.VariableData.FirstOrDefaultAsync(v =>
                v.Type == model.Type &&
                v.Value == model.Value &&
                v.CompanyId == model.CompanyId);

            if (existingData != null)
            {
                return false;
            }

            // Add new record
            await _dbContext.VariableData.AddAsync(model);
            await _dbContext.SaveChangesAsync();

            return true;
        }



        public async Task<List<SelectListdto>> GetApplicaitonFilter(string jobPostId, string type, string comId, CancellationToken token)
        {
            List<SelectListdto> selectListDtos;

            // Base query with company filter
            var baseQuery = _dbContext.JobApplications.Where(p => p.CompanyId == comId);

            // Add jobPostId filter only if it's not null
            if (!string.IsNullOrEmpty(jobPostId))
            {
                baseQuery = baseQuery.Where(p => p.JobPostId == jobPostId);
            }

            if (type == "Skills")
            {
                // Fetch the skills as a single string and split by commas
                var skills = await baseQuery
                    .Select(p => p.Skills)
                    .ToListAsync(token);

                // Split, trim, and distinct the skills
                var distinctSkills = skills
                    .Where(s => !string.IsNullOrEmpty(s))
                    .SelectMany(s => s.Split(',', StringSplitOptions.RemoveEmptyEntries))
                    .Select(skill => skill.Trim())
                    .Distinct()
                    .ToList();

                // Map to SelectListdto
                selectListDtos = distinctSkills
                    .Select(skill => new SelectListdto
                    {
                        Id = skill,
                        Text = skill,
                        Selected = false
                    })
                    .ToList();
            }
            else
            {
                // Use reflection to dynamically access the property
                var param = Expression.Parameter(typeof(JobApplication), "p");
                var property = Expression.Property(param, type);
                if (property.Type != typeof(string))
                {
                    throw new ArgumentException($"Property '{type}' is not of type string.");
                }
                var lambda = Expression.Lambda<Func<JobApplication, string>>(property, param);

                var result = await baseQuery
                    .Select(lambda)
                    .Distinct()
                    .ToListAsync(token);

                // Map to SelectListdto
                selectListDtos = result
                    .Where(r => !string.IsNullOrEmpty(r))
                    .Select(r => new SelectListdto
                    {
                        Id = r,
                        Text = r,
                        Selected = false
                    })
                    .ToList();
            }

            // Add an empty field as the first entry
            selectListDtos.Insert(0, new SelectListdto
            {
                Id = string.Empty,
                Text = "All",
                Selected = true
            });

            return selectListDtos;
        }


        public async Task<PaginatedResult<JobApplicationWithStatus>> GetApplicants(GetApplicantsDTO request, CancellationToken token)
        {
            try
            {
                string jobPostId = request.JobPostId;
                string companyId = request.ComId;
                Dictionary<string, string> filters = request.Filters;

                // Build the base query with mandatory CompanyId filter
                var query = _dbContext.JobApplications
                    .Include(p => p.Applicant)
                    .Where(p => p.CompanyId == companyId && p.JobPost.IsDelete != true)
                    .AsQueryable();

                // Only apply JobPostId filter if it's not null
                if (!string.IsNullOrEmpty(jobPostId))
                {
                    query = query.Where(p => p.JobPostId == jobPostId);
                }

                // Retrieve milestone if provided
                var milestoneId = request.MilestoneId;
                List<ApplicantApplicationStatus> applicantsWithStatus = null;

                if (milestoneId != null)
                {
                    var shortlist = await _dbContext.RecruitmentVariables.FirstOrDefaultAsync(x => x.Type == "Shortlist", token);
                    var assessment = await _dbContext.RecruitmentVariables.FirstOrDefaultAsync(x => x.Type == "Assessment", token);
                    var shortlistId = shortlist?.Id;
                    var assessmentId = assessment?.Id;

                    // If milestoneId is 76, we need to check JobMilestone status
                    if (milestoneId == assessmentId)
                    {
                        if (!string.IsNullOrEmpty(jobPostId))
                        {
                            // Check if this specific job post has completed milestone 76
                            var isMilestoneCompleted = await _dbContext.JobMileStones
                                .AnyAsync(jm => jm.RecruitmentVarId == assessmentId
                                    && jm.JobPostId == jobPostId
                                    && jm.Status == Core.Enums.Status.Completed,
                                    token);

                            if (!isMilestoneCompleted)
                            {
                                // Return empty result if milestone not completed for this job post
                                return new PaginatedResult<JobApplicationWithStatus>
                                {
                                    Items = new List<JobApplicationWithStatus>(),
                                    TotalCount = 0,
                                    Page = request.Page,
                                    Size = request.Size,
                                    TotalPages = 0
                                };
                            }

                            // Get applicants for this specific job post
                            applicantsWithStatus = await _dbContext.ApplicantApplicationStatus
                                .Where(s => s.RecruitmentVarId == milestoneId
                                    && s.JobPostId == jobPostId
                                    && s.JobPost.CompanyId == companyId
                                    && s.JobPost.IsDelete != true
                                    && s.Status == Core.Enums.Status.Completed
                                    && (milestoneId != shortlistId || s.Status == Core.Enums.Status.NotStarted || s.Status == Core.Enums.Status.Rejected)
                                )
                                .ToListAsync(token);
                        }
                        else
                        {
                            // Get job posts with completed milestone 76
                            var jobPostsWithCompletedMilestone = await _dbContext.JobMileStones
                                .Where(jm => jm.RecruitmentVarId == assessmentId && jm.Status == Core.Enums.Status.Completed)
                                .Select(jm => jm.JobPostId)
                                .ToListAsync(token);

                            // Get applicants for all job posts with completed milestone
                            applicantsWithStatus = await _dbContext.ApplicantApplicationStatus
                                .Where(s => s.RecruitmentVarId == milestoneId
                                    && jobPostsWithCompletedMilestone.Contains(s.JobPostId)
                                    && s.JobPost.CompanyId == companyId
                                    && s.JobPost.IsDelete != true
                                    && s.Status == Core.Enums.Status.Completed
                                    && (milestoneId != shortlistId || s.Status == Core.Enums.Status.NotStarted || s.Status == Core.Enums.Status.Rejected)
                                )
                                .ToListAsync(token);
                        }
                    }
                    else
                    {
                        // Original query for other milestones
                        applicantsWithStatus = await _dbContext.ApplicantApplicationStatus
                            .Where(s => s.RecruitmentVarId == milestoneId
                                && s.JobPost.CompanyId == companyId
                                && s.JobPost.IsDelete != true
                                && (milestoneId == shortlistId || s.Status == Core.Enums.Status.Completed)
                                && (jobPostId == null || s.JobPostId == jobPostId)
                                && (milestoneId != shortlistId || s.Status == Core.Enums.Status.NotStarted || s.Status == Core.Enums.Status.Rejected)
                            )
                            .ToListAsync(token);
                    }

                    // Restrict query to only applicants associated with the milestone
                    var applicantIds = applicantsWithStatus.Select(a => a.ApplicantId).ToList();
                    query = query.Where(app => applicantIds.Contains(app.ApplicantId));
                }

                // Apply filters
                if (filters != null && filters.Any())
                {
                    foreach (var filter in filters)
                    {
                        if (filter.Key == "Skills" && !string.IsNullOrEmpty(filter.Value))
                        {
                            // Handle skills filter as comma-separated values
                            var skillTerms = filter.Value.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                                         .Select(s => s.Trim())
                                                         .ToList();
                            query = query.Where(app => skillTerms.Any(term =>
                                app.Skills != null && app.Skills.ToLower().Contains(term.ToLower())));
                        }
                        else
                        {
                            // Dynamic filtering for other properties
                            var param = Expression.Parameter(typeof(JobApplication), "p");
                            var property = Expression.Property(param, filter.Key);
                            var value = Expression.Constant(filter.Value);
                            var condition = Expression.Equal(property, value);
                            var lambda = Expression.Lambda<Func<JobApplication, bool>>(condition, param);

                            query = query.Where(lambda);
                        }
                    }
                }

                // Fetch total count of filtered applicants (before pagination)
                var totalCount = await query.CountAsync(token);

                // Apply pagination
                var paginatedQuery = query
                    .Skip((request.Page - 1) * request.Size)
                    .Take(request.Size);

                // Fetch paginated applicants
                var filteredApplicants = await paginatedQuery.ToListAsync(token);

                // Map to JobApplicationWithStatus DTOs
                var result = filteredApplicants.Select(app => new JobApplicationWithStatus
                {
                    JobPostId = app.JobPostId,
                    ApplicantId = app.ApplicantId,
                    CompanyId = app.CompanyId,
                    Name = app.Name,
                    University = app.University,
                    PhoneNumber = app.PhoneNumber,
                    Skills = app.Skills,
                    Email = app.Email,
                    CurrentLocation = app.CurrentLocation,
                    ApplyingPosition = app.ApplyingPosition,
                    Experience = app.Experience,
                    LinkedinProfileLink = app.LinkedinProfileLink,
                    PreviousJobCompanyName = app.PreviousJobCompanyName,
                    CurrentSalary = app.CurrentSalary,
                    ExpectedSalary = app.ExpectedSalary,
                    CoverLetter = app.CoverLetter,
                    HowDidYouKnow = app.HowDidYouKnow,
                    ResumeUrl = app.ResumeUrl,
                    DateApplied = app.DateApplied,
                    Id = app.Id,
                    PhotoPath = app.PhotoPath,
                    IsDelete = app.IsDelete,
                    DateAdded = app.DateAdded,
                    DateUpdated = app.DateUpdated,
                    Status = applicantsWithStatus?.FirstOrDefault(a =>
                        a.ApplicantId == app.ApplicantId &&
                        (app.JobPostId == null || a.JobPostId == app.JobPostId)
    )?.Status,
                    Serial = applicantsWithStatus?.FirstOrDefault(a => a.ApplicantId == app.ApplicantId
                    && a.JobPostId == app.JobPostId)?.Serial,
                    Documents = JsonConvert.DeserializeObject<List<DocumentModel>>(app.Documents),
                    OptionalDocs = app.OptionalDocs != null ? JsonConvert.DeserializeObject<List<DocumentModel>>(app.OptionalDocs) : new List<DocumentModel>(),
                })
                    .Where(x => x.CompanyId == companyId && x.Status != null);

                var shorlistId = _dbContext.RecruitmentVariables.FirstOrDefault(x => x.Type == "Shortlist")?.Id;

                // Apply ordering based on milestoneId
                if (milestoneId == shorlistId)
                {
                    result = result
                        .OrderBy(x => x.Status == Core.Enums.Status.NotStarted ? 0 : 1)
                        .ThenByDescending(x => x.DateApplied);
                }
                else
                {
                    result = result.OrderBy(x => x.Serial);
                }

                // Convert to list and return paginated result
                var paginatedResult = new PaginatedResult<JobApplicationWithStatus>
                {
                    Items = result.ToList(),
                    TotalCount = totalCount,
                    Page = request.Page,
                    Size = request.Size,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)request.Size)
                };

                return paginatedResult;
            }
            catch (Exception)
            {
                throw;
            }

        }


        public async Task<List<VariableData>> GetCommonDataListAsync(
            string searchTerm,
            string companyId,
            CancellationToken token,
            int page = 1,
            int size = 5,
            string type = "")
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.VariableData.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.Type.ToLower().Contains(searchTerm) ||
                    (x.Value != null && x.Value.ToLower().Contains(searchTerm))
                );
            }

            // Apply type filter
            if (!string.IsNullOrEmpty(type))
            {
                query = query.Where(x => x.Type == type);
            }

            // Apply company filter
            query = query.Where(x => x.CompanyId == companyId);

            // Order and paginate
            var result = await query
                .OrderBy(x => x.Type)
                .ThenBy(x => x.Order)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return result;
        }

        public async Task<int> GetTotalRecordCountAsync(
            string searchTerm,
            string companyId,
            CancellationToken token,
            string type = "")
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.VariableData.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.Type.ToLower().Contains(searchTerm) ||
                    (x.Value != null && x.Value.ToLower().Contains(searchTerm))
                );
            }

            // Apply type filter
            if (!string.IsNullOrEmpty(type))
            {
                query = query.Where(x => x.Type == type);
            }

            // Apply company filter
            query = query.Where(x => x.CompanyId == companyId);

            return await query.CountAsync(token);
        }

        private readonly List<CommonDataTypeDto> _data = new List<CommonDataTypeDto>
    {
        new CommonDataTypeDto { Id = "Employee Type", Text = "Employee Type" },
        new CommonDataTypeDto { Id = "course", Text = "course" },
        new CommonDataTypeDto { Id = "degree", Text = "degree" },
        new CommonDataTypeDto { Id = "institute", Text = "institute" },
        new CommonDataTypeDto { Id = "subject", Text = "subject" },
        new CommonDataTypeDto { Id = "Mobile Banking", Text = "Mobile Banking" },
        new CommonDataTypeDto { Id = "Marital Status", Text = "Marital Status" },
        new CommonDataTypeDto { Id = "Religion", Text = "Religion" },
        new CommonDataTypeDto { Id = "Gender", Text = "Gender" },
        new CommonDataTypeDto { Id = "Attendance Status", Text = "Attendance Status" },
        new CommonDataTypeDto { Id = "Raw Data Range", Text = "Raw Data Range" },
        new CommonDataTypeDto { Id = "Continuous Late", Text = "Continuous Late" },
        new CommonDataTypeDto { Id = "Continuous Absence", Text = "Continuous Absence" },
        new CommonDataTypeDto { Id = "Overtime Range", Text = "Overtime Range" },
        new CommonDataTypeDto { Id = "Release Type", Text = "Release Type" },
        new CommonDataTypeDto { Id = "FinalSettlement Component", Text = "FinalSettlement Component" },
        new CommonDataTypeDto { Id = "Approval State", Text = "Approval State" },
        new CommonDataTypeDto { Id = "Notice Period", Text = "Notice Period" },
        new CommonDataTypeDto { Id = "Applicable Skill Type", Text = "Applicable Skill Type" },
        new CommonDataTypeDto { Id = "KRA Expectation", Text = "KRA Expectation" },
        new CommonDataTypeDto { Id = "KRA Outcome", Text = "KRA Outcome" },
        // Goal
        new CommonDataTypeDto { Id = "Goal Expectation", Text = "Goal Expectation" },
        new CommonDataTypeDto { Id = "Goal Outcome", Text = "Goal Outcome" },

        // Skill
        new CommonDataTypeDto { Id = "Skill Expectation", Text = "Skill Expectation" },
        new CommonDataTypeDto { Id = "Skill Outcome", Text = "Skill Outcome" },

        // Competency
        new CommonDataTypeDto { Id = "Competency Expectation", Text = "Competency Expectation" },
        new CommonDataTypeDto { Id = "Competency Outcome", Text = "Competency Outcome" },

        // Discipline
        new CommonDataTypeDto { Id = "Discipline Expectation", Text = "Discipline Expectation" },
        //new CommonDataTypeDto { Id = "Discipline Outcome", Text = "Discipline Outcome" }
       
    };

        public List<CommonDataTypeDto> GetAllCommonDataType(string searchTerm = null, string type = null)
        {
            var result = _data;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                result = result
                    .Where(x => x.Text.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Optional: use `type` parameter to filter specific categories if you expand in future

            return result;
        }


        private readonly List<CommonDataTypeDto> _datapms = new List<CommonDataTypeDto>
    {

        new CommonDataTypeDto { Id = "Applicable Skill Type", Text = "Applicable Skill Type" },
        new CommonDataTypeDto { Id = "KRA Expectation", Text = "KRA Expectation" },
        new CommonDataTypeDto { Id = "KRA Outcome", Text = "KRA Outcome" },
        // Goal
        new CommonDataTypeDto { Id = "Goal Expectation", Text = "Goal Expectation" },
        new CommonDataTypeDto { Id = "Goal Outcome", Text = "Goal Outcome" },

        // Skill
        new CommonDataTypeDto { Id = "Skill Expectation", Text = "Skill Expectation" },
        new CommonDataTypeDto { Id = "Skill Outcome", Text = "Skill Outcome" },

        // Competency
        new CommonDataTypeDto { Id = "Competency Expectation", Text = "Competency Expectation" },
        new CommonDataTypeDto { Id = "Competency Outcome", Text = "Competency Outcome" },

        // Discipline
        new CommonDataTypeDto { Id = "Discipline Expectation", Text = "Discipline Expectation" },
        //new CommonDataTypeDto { Id = "Discipline Outcome", Text = "Discipline Outcome" }
       
    };

        public List<CommonDataTypeDto> GetAllCommonDataPMSType(string searchTerm = null, string type = null)
        {
            var result = _datapms;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                result = result
                    .Where(x => x.Text.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Optional: use `type` parameter to filter specific categories if you expand in future

            return result;
        }

        public async Task<string> GetOrCreateVariableValueAsync(string type, string value, string companyId, CancellationToken token)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace(companyId))
            {
                throw new ArgumentException("Type, Value, and CompanyId must not be null or empty.");
            }

            // Normalize inputs for comparison
            string normalizedType = type.Trim().ToLowerInvariant();
            string normalizedValue = value.Trim().ToLowerInvariant();

            // Check if the value already exists for the given type and company
            var existing = await _dbContext.VariableData
                .Where(v => v.CompanyId == companyId &&
                            v.Type.ToLower() == normalizedType &&
                            v.Value.ToLower() == normalizedValue &&
                            v.IsDelete == false)
                .FirstOrDefaultAsync(token);

            if (existing != null)
            {
                return existing.Value; // Return the existing text value
            }

            // Create a new record
            var newVariable = new VariableData
            {
                Id = Guid.NewGuid().ToString(),
                CompanyId = companyId,
                Type = type.Trim(), // Preserve original casing
                Value = value.Trim(), // Preserve original casing
                DateAdded = DateTime.UtcNow,
                IsDelete = false
                // Optionally set: Serial, CreatedByUserId, etc.
            };

            _dbContext.VariableData.Add(newVariable);
            await _dbContext.SaveChangesAsync(token);

            return newVariable.Value; // Return the newly created text value
        }

        public async Task<int?> GetSLNo(string comid, string type, CancellationToken token)
        {
            var maxval = await _dbContext.VariableData
                .Where(x => x.CompanyId == comid && x.Type == type)
                .MaxAsync(x => (int?)x.Order, token);
            return maxval == null ? 1 : maxval + 1;
        }


        public async Task<string[]> GetOrCreateJobTypeAsync(string jobTypeName, string jobSubTypeName, string companyId, CancellationToken token)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(jobTypeName))
                    throw new ArgumentException("Job type name cannot be empty");

                if (string.IsNullOrWhiteSpace(jobSubTypeName))
                    throw new ArgumentException("Job sub-type name cannot be empty");

                string normalizedJobType = jobTypeName.Trim();
                string normalizedJobSubType = jobSubTypeName.Trim();

                // Check JobType in VariableData
                var jobType = await _dbContext.VariableData
                    .Where(j => (j.IsDelete == null || j.IsDelete == false) && j.Type == "JobType")
                    .FirstOrDefaultAsync(j => EF.Functions.Like(j.Value, normalizedJobType), token);

                if (jobType == null)
                {
                    jobType = new VariableData
                    {
                        Id = Guid.NewGuid().ToString(),
                        Type = "JobType",
                        Value = normalizedJobType,
                        CompanyId = companyId,
                        DateAdded = DateTime.UtcNow,
                        IsDelete = false
                    };

                    _dbContext.VariableData.Add(jobType);
                }

                // Check JobSubType in VariableData
                var jobSubType = await _dbContext.VariableData
                    .Where(j => (j.IsDelete == null || j.IsDelete == false) && j.Type == "JobSubType")
                    .FirstOrDefaultAsync(j => EF.Functions.Like(j.Value, normalizedJobSubType), token);

                if (jobSubType == null)
                {
                    jobSubType = new VariableData
                    {
                        Id = Guid.NewGuid().ToString(),
                        Type = "JobSubType",
                        Value = normalizedJobSubType,
                        CompanyId = companyId,
                        DateAdded = DateTime.UtcNow,
                        IsDelete = false
                    };

                    _dbContext.VariableData.Add(jobSubType);
                }

                return new string[] { normalizedJobType, normalizedJobSubType };
            }

            catch (Exception)
            {
                throw;
            }

        }

        public async Task<List<SelectListdto>> GetAllVariableDataWithCom(string type, string searchTerm, string? comId, CancellationToken token)
        {
            var query = _dbContext.VariableData.AsQueryable();

            query = query.Where(d => d.Type == type &&
                                     (d.CompanyId == null || d.CompanyId == comId || d.CompanyId == string.Empty)); // Only no ComId or matching ComId

            if (!string.IsNullOrEmpty(searchTerm))
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(d => d.Type.ToLower().Contains(lowerCaseSearchTerm) ||
                                         d.Value.ToLower().Contains(lowerCaseSearchTerm) ||
                                         d.Order.ToString().ToLower().Contains(lowerCaseSearchTerm));
            }
            else
            {
                query = query.Take(10); // Limit to top 10 if no search
            }

            var result = await query
                .OrderBy(d => d.Order)
                .Select(d => new SelectListdto
                {
                    Id = d.Id,
                    Text = d.Value,
                    Serial = d.Order,
                    Selected = d.Value == "N/A"
                })
                .ToListAsync(token);

            return result;
        }

        public async Task<List<VariableData>> GetPMSCommonDataAsync(
            string searchTerm,
            string companyId,
            CancellationToken token,
            int page = 1,
            int size = 10)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            // Extract PMS type IDs
            var pmsTypes = _datapms.Select(x => x.Id).ToList();

            var query = _dbContext.VariableData.AsQueryable();

            // PMS Type Filter
            query = query.Where(x => pmsTypes.Contains(x.Type));

            // Search Filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.Type.ToLower().Contains(searchTerm) ||
                    (x.Value != null && x.Value.ToLower().Contains(searchTerm)));
            }

            // Company Filter
            query = query.Where(x => x.CompanyId == companyId);

            // Pagination
            return await query
                .OrderBy(x => x.Type)
                .ThenBy(x => x.Order)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);
        }


        public async Task<int> GetPMSRecordCountAsync(
    string searchTerm,
    string companyId,
    CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var pmsTypes = _datapms.Select(x => x.Id).ToList();

            var query = _dbContext.VariableData.AsQueryable();

            query = query.Where(x => pmsTypes.Contains(x.Type));

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.Type.ToLower().Contains(searchTerm) ||
                    (x.Value != null && x.Value.ToLower().Contains(searchTerm)));
            }

            query = query.Where(x => x.CompanyId == companyId);

            return await query.CountAsync(token);
        }


    }
}
