using Halda.Core.DTO;
using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class PmsQuestionnaireTemplateRepository : BaseRepository<PmsQuestionnaireTemplate, string>, IPmsQuestionnaireTemplateRepository
    {
        public PmsQuestionnaireTemplateRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<List<PmsQuestionnaireTemplateListDto>> GetAllTemplatesAsync(
string searchQuery,
string companyId,
int page,
int size,
CancellationToken token)
        {
            var query = _dbContext.PmsQuestionnaireTemplates
                .AsNoTracking()
                .Include(t => t.Questions)
                    .ThenInclude(q => q.Question) // Ensure SummaryQuestionnaire is included
                .Include(t => t.Assignments)
                .Where(t => t.CompanyId == companyId && !t.IsDelete);
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                searchQuery = searchQuery.Trim().ToLower();
                query = query.Where(t =>
                    t.Name.ToLower().Contains(searchQuery) ||
                    t.Code.ToLower().Contains(searchQuery));
            }
            var result = await query
                .OrderBy(t => t.Name)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(t => new PmsQuestionnaireTemplateListDto
                {
                    TemplateId = t.Id,
                    Name = t.Name,
                    Code = t.Code,
                    Description = t.Description,
                    IsDefault = t.IsDefault,
                    QuestionCount = t.Questions.Count(q => !q.IsDelete),
                    AssignmentCount = t.Assignments.Count(a => !a.IsDelete),
                    Questions = t.Questions
                        .Where(q => !q.IsDelete)
                        .OrderBy(q => q.DisplayOrder)
                        .Select(q => new PmsQuestionnaireTemplateQuestionDto
                        {
                            Id = q.Id,
                            QuestionId = q.QuestionId,
                            QuestionText = q.Question != null
                                ? q.Question.QuestionText // Adjust property name if different (e.g., Text, Name)
                                : "Question not found",
                            DisplayOrder = q.DisplayOrder,
                            IsMandatory = q.IsMandatory,
                            IsEmployee = q.IsEmployee,
                            IsViewer = q.IsViewer,
                            IsFeedback = q.IsFeedback
                        })
                        .ToList()
                })
                .ToListAsync(token);
            return result;
        }
        public async Task<int> GetTotalTemplateCountAsync(
            string searchQuery,
            string companyId,
            CancellationToken token)
        {
            var query = _dbContext.PmsQuestionnaireTemplates
                .Where(t => t.CompanyId == companyId && !t.IsDelete);
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                searchQuery = searchQuery.Trim().ToLower();
                query = query.Where(t =>
                    t.Name.ToLower().Contains(searchQuery) ||
                    t.Code.ToLower().Contains(searchQuery));
            }
            return await query.CountAsync(token);
        }
        public async Task<PmsQuestionnaireTemplateDetailDto?> GetTemplateByIdAsync(string templateId, string companyId, CancellationToken token)
        {
            return await _dbContext.PmsQuestionnaireTemplates
                .Where(t => t.Id == templateId && t.CompanyId == companyId && !t.IsDelete)
                .Select(t => new PmsQuestionnaireTemplateDetailDto
                {
                    TemplateId = t.Id,
                    Name = t.Name,
                    Code = t.Code,
                    Description = t.Description,
                    IsDefault = t.IsDefault,
                    Questions = t.Questions.Where(q => !q.IsDelete).OrderBy(q => q.DisplayOrder).Select(q => new PmsQuestionnaireTemplateQuestionDto
                    {
                        Id = q.Id,
                        QuestionId = q.QuestionId,
                        QuestionText = q.Question != null ? q.Question.QuestionText : string.Empty, // Assume QuestionText exists
                        DisplayOrder = q.DisplayOrder,
                        IsMandatory = q.IsMandatory,
                        IsEmployee = q.IsEmployee,
                        IsViewer = q.IsViewer,
                        IsFeedback = q.IsFeedback
                    }).ToList()
                })
                .FirstOrDefaultAsync(token);
        }
        public async Task<string> SaveTemplateAsync(SavePmsQuestionnaireTemplateDto dto, string companyId, string userId, CancellationToken token)
        {
            var isCreate = string.IsNullOrEmpty(dto.Id);
            PmsQuestionnaireTemplate template;
            if (isCreate)
            {
                template = new PmsQuestionnaireTemplate
                {
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = DateTime.UtcNow
                };
                await _dbContext.PmsQuestionnaireTemplates.AddAsync(template, token);
            }
            else
            {
                template = await _dbContext.PmsQuestionnaireTemplates
                    .Include(t => t.Questions)
                    .FirstOrDefaultAsync(t => t.Id == dto.Id && t.CompanyId == companyId && !t.IsDelete, token)
                    ?? throw new Exception("Template not found.");
                template.DateUpdated = DateTime.UtcNow;
                template.UpdateByUserId = userId;
            }
            template.Name = dto.Name;
            template.Code = dto.Code;
            template.Description = dto.Description;
            if (dto.IsDefault && !template.IsDefault)
            {
                var otherDefaults = await _dbContext.PmsQuestionnaireTemplates
                    .Where(t => t.CompanyId == companyId && t.IsDefault && t.Id != template.Id && !t.IsDelete)
                    .ToListAsync(token);
                foreach (var t in otherDefaults)
                {
                    t.IsDefault = false;
                }
            }
            template.IsDefault = dto.IsDefault;
            if (!isCreate)
            {
                var existingQuestionIds = dto.Questions.Where(q => !string.IsNullOrEmpty(q.Id)).Select(q => q.Id).ToList();
                var toRemove = template.Questions.Where(q => !existingQuestionIds.Contains(q.Id)).ToList();
                _dbContext.PmsQuestionnaireTemplateQuestions.RemoveRange(toRemove);
            }
            foreach (var qDto in dto.Questions)
            {
                PmsQuestionnaireTemplateQuestion question;
                if (!string.IsNullOrEmpty(qDto.Id) && template.Questions.Any(q => q.Id == qDto.Id))
                {
                    question = template.Questions.First(q => q.Id == qDto.Id);
                    question.DateUpdated = DateTime.UtcNow;
                    question.UpdateByUserId = userId;
                }
                else
                {
                    question = new PmsQuestionnaireTemplateQuestion
                    {
                        TemplateId = template.Id,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        DateAdded = DateTime.UtcNow
                    };
                    template.Questions.Add(question);
                }
                question.QuestionId = qDto.QuestionId;
                question.DisplayOrder = qDto.DisplayOrder;
                question.IsMandatory = qDto.IsMandatory;
                question.IsEmployee = qDto.IsEmployee;
                question.IsViewer = qDto.IsViewer;
                question.IsFeedback = qDto.IsFeedback;
            }
            return template.Id;
        }
        public async Task DeleteTemplateAsync(string templateId, string companyId, CancellationToken token)
        {
            var template = await _dbContext.PmsQuestionnaireTemplates
                .FirstOrDefaultAsync(t => t.Id == templateId && t.CompanyId == companyId && !t.IsDelete, token);
            if (template != null)
            {
                template.IsDelete = true;
                template.DateUpdated = DateTime.UtcNow;
                _dbContext.PmsQuestionnaireTemplates.Update(template);
            }
        }
        public async Task<List<PmsQuestionnaireTemplateAssignmentListDto>> GetAllAssignmentsAsync(string companyId, string templateId, string searchTerm, int page, int size, CancellationToken token)
        {
            var query = _dbContext.PmsQuestionnaireTemplateAssignments
                .Include(a => a.Template)
                .Include(a => a.AppraisalCycle)
                .Where(a => a.CompanyId == companyId && !a.IsDelete);
            if (!string.IsNullOrWhiteSpace(templateId))
            {
                query = query.Where(a => a.TemplateId == templateId);
            }
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(a =>
                    (a.Template != null && a.Template.Name.ToLower().Contains(searchTerm)) ||
                    (a.Template != null && a.Template.Code.ToLower().Contains(searchTerm)) ||
                    (a.AppraisalCycle != null && a.AppraisalCycle.CycleName.ToLower().Contains(searchTerm)));
            }
            return await query
                .OrderBy(a => a.Template != null ? a.Template.Name : string.Empty)
                .ThenBy(a => a.AppraisalCycle != null ? a.AppraisalCycle.CycleName : string.Empty)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(a => new PmsQuestionnaireTemplateAssignmentListDto
                {
                    AssignmentId = a.Id,
                    TemplateId = a.TemplateId,
                    TemplateName = a.Template != null ? a.Template.Name : "N/A",
                    TemplateCode = a.Template != null ? a.Template.Code : "N/A",
                    AppraisalCycleId = a.AppraisalCycleId,
                    AppraisalCycleName = a.AppraisalCycle != null ? a.AppraisalCycle.CycleName : null
                })
                .ToListAsync(token);
        }
        public async Task<int> GetTotalAssignmentCountAsync(string companyId, string templateId, string searchTerm, CancellationToken token)
        {
            var query = _dbContext.PmsQuestionnaireTemplateAssignments
                .Where(a => a.CompanyId == companyId && !a.IsDelete);
            if (!string.IsNullOrWhiteSpace(templateId))
            {
                query = query.Where(a => a.TemplateId == templateId);
            }
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(a =>
                    (a.Template != null && a.Template.Name.ToLower().Contains(searchTerm)) ||
                    (a.Template != null && a.Template.Code.ToLower().Contains(searchTerm)) ||
                    (a.AppraisalCycle != null && a.AppraisalCycle.CycleName.ToLower().Contains(searchTerm)));
            }
            return await query.CountAsync(token);
        }
        public async Task<string> AssignTemplateAsync(SavePmsQuestionnaireTemplateAssignmentDto dto, string companyId, string userId, CancellationToken token)
        {
            var assignment = new PmsQuestionnaireTemplateAssignment
            {
                TemplateId = dto.TemplateId,
                AppraisalCycleId = dto.AppraisalCycleId,
                CompanyId = companyId,
                CreatedByUserId = userId,
                DateAdded = DateTime.UtcNow,
                IsDelete = false
            };
            await _dbContext.PmsQuestionnaireTemplateAssignments.AddAsync(assignment, token);
            return assignment.Id;
        }
        public async Task DeleteAssignmentAsync(string assignmentId, string companyId, CancellationToken token)
        {
            var assignment = await _dbContext.PmsQuestionnaireTemplateAssignments
                .FirstOrDefaultAsync(a => a.Id == assignmentId && a.CompanyId == companyId && !a.IsDelete, token);
            if (assignment != null)
            {
                assignment.IsDelete = true;
                assignment.DateUpdated = DateTime.UtcNow;
                _dbContext.PmsQuestionnaireTemplateAssignments.Update(assignment);
            }
        }
        public async Task<bool> IsTemplateCodeExistsAsync(string code, string companyId, string? excludedTemplateId, CancellationToken token)
        {
            var query = _dbContext.PmsQuestionnaireTemplates
                .Where(t => t.CompanyId == companyId && !t.IsDelete && t.Code == code);
            if (!string.IsNullOrEmpty(excludedTemplateId))
            {
                query = query.Where(t => t.Id != excludedTemplateId);
            }
            return await query.AnyAsync(token);
        }
        public async Task<bool> IsTemplateNameExistsAsync(string name, string companyId, string? excludedTemplateId, CancellationToken token)
        {
            var query = _dbContext.PmsQuestionnaireTemplates
                .Where(t => t.CompanyId == companyId && !t.IsDelete && t.Name == name);
            if (!string.IsNullOrEmpty(excludedTemplateId))
            {
                query = query.Where(t => t.Id != excludedTemplateId);
            }
            return await query.AnyAsync(token);
        }
        public async Task<bool> IsCycleAssignedToAnotherTemplateAsync(
    string appraisalCycleId,
    string currentTemplateId,
    string companyId,
    CancellationToken token)
        {
            return await _dbContext.PmsQuestionnaireTemplateAssignments
                .AnyAsync(a =>
                    a.CompanyId == companyId &&
                    !a.IsDelete &&
                    a.AppraisalCycleId == appraisalCycleId &&
                    a.TemplateId != currentTemplateId, // Exclude current template (important for future edits if needed)
                    token);
        }
        public async Task<bool> HasDefaultTemplateAsync(string companyId, string? excludedTemplateId, CancellationToken token)
        {
            var query = _dbContext.PmsQuestionnaireTemplates
                .Where(t => t.CompanyId == companyId && !t.IsDelete && t.IsDefault);
            if (!string.IsNullOrEmpty(excludedTemplateId))
            {
                query = query.Where(t => t.Id != excludedTemplateId);
            }
            return await query.AnyAsync(token);
        }
        public async Task<bool> IsDuplicateAssignmentAsync(string templateId, string appraisalCycleId, string companyId, CancellationToken token)
        {
            var query = _dbContext.PmsQuestionnaireTemplateAssignments
                .Where(a => a.CompanyId == companyId && !a.IsDelete && a.TemplateId == templateId);
            query = query.Where(a =>
                (a.AppraisalCycleId == appraisalCycleId));
            return await query.AnyAsync(token);
        }
        public async Task<bool> HasActiveAssignmentsAsync(string templateId, CancellationToken token)
        {
            return await _dbContext.PmsQuestionnaireTemplateAssignments
                .AnyAsync(a => a.TemplateId == templateId && !a.IsDelete, token);
        }
        // Repository Method (inside IPmsQuestionnaireTemplateRepository and PmsQuestionnaireTemplateRepository)
        public async Task<List<SelectListdto>> GetAllQuestionnaireTemplatesAsync(
            string searchTerm,
            string companyId,
            string selectedValue,
            CancellationToken token)
        {
            var query = _dbContext.PmsQuestionnaireTemplates.AsQueryable();
            // Filter by company and non-deleted records
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);
            // If no search term, limit to top 10 for performance (like KRA master)
            if (string.IsNullOrEmpty(searchTerm))
            {
                query = query.Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.Trim().ToLower();
                query = query.Where(t =>
                    t.Name.ToLower().Contains(lowerCaseSearchTerm) ||
                    t.Code.ToLower().Contains(lowerCaseSearchTerm));
            }
            // Optional: If you want to pre-select a value (like in edit mode)
            // You can include it if needed, but usually not required for search dropdowns
            // if (!string.IsNullOrEmpty(selectedValue))
            // {
            // // Logic to ensure selected item is included even if not in search results
            // }
            query = query.OrderBy(t => t.Name);
            var result = await query
                .Select(t => new SelectListdto
                {
                    Id = t.Id,
                    Text = t.Name + " (" + t.Code + ")" // Shows both name and code for clarity
                                                        // Alternative: Text = t.Name // If you want only name
                })
                .ToListAsync(token);
            return result;
        }

        public async Task<IReadOnlyList<TemplateQuestionDto>> GetEmployeeTemplateQuestionsAsync(
    string appraisalCycleId,
    string companyId,
    CancellationToken token)
        {
            // Step 1: Try to find a template assigned to this specific appraisal cycle
            var assignedTemplate = await _dbContext.PmsQuestionnaireTemplateAssignments
                .AsNoTracking()
                .Include(a => a.Template)
                    .ThenInclude(t => t.Questions)
                        .ThenInclude(q => q.Question)
                .Where(a => a.AppraisalCycleId == appraisalCycleId &&
                            a.Template.CompanyId == companyId &&
                            !a.Template.IsDelete &&
                            !a.IsDelete)
                .Select(a => a.Template)
                .FirstOrDefaultAsync(token);

            // Step 2: If no cycle-specific template, fall back to the default template
            var template = assignedTemplate ?? await _dbContext.PmsQuestionnaireTemplates
                .AsNoTracking()
                .Include(t => t.Questions)
                    .ThenInclude(q => q.Question)
                .Where(t => t.CompanyId == companyId &&
                            t.IsDefault &&
                            !t.IsDelete)
                .OrderBy(t => t.DateAdded) // In case multiple defaults exist (shouldn't happen)
                .FirstOrDefaultAsync(token);

            // Step 3: Extract employee questions from the selected template
            if (template != null)
            {
                var questions = template.Questions
                    .Where(q => !q.IsDelete && q.IsEmployee)
                    .OrderBy(q => q.DisplayOrder)
                    .Select(q => new TemplateQuestionDto
                    {
                        QuestionId = q.QuestionId,
                        QuestionText = q.Question != null ? q.Question.QuestionText : "Question not found",
                        IsMandatory = q.IsMandatory,
                        DisplayOrder = q.DisplayOrder,
                        IsEmployee = q.IsEmployee
                    })
                    .ToList();

                if (questions.Any())
                    return questions.AsReadOnly();
            }

            // Step 4: Final fallback - hardcoded default employee questions
            var defaultQuestions = new List<TemplateQuestionDto>
    {
        new TemplateQuestionDto
        {
            QuestionId = "DEFAULT_Q1",
            QuestionText = "Provide a summary of your performance during this appraisal cycle.",
            IsMandatory = true,
            DisplayOrder = 1,
            IsEmployee = true
        },
        new TemplateQuestionDto
        {
            QuestionId = "DEFAULT_Q2",
            QuestionText = "What are your key achievements during this appraisal cycle?",
            IsMandatory = true,
            DisplayOrder = 2,
            IsEmployee = true
        },
        new TemplateQuestionDto
        {
            QuestionId = "DEFAULT_Q3",
            QuestionText = "What challenges did you face, and how did you address them?",
            IsMandatory = false,
            DisplayOrder = 3,
            IsEmployee = true
        }
    };

            return defaultQuestions.AsReadOnly();
        }

        public async Task<IReadOnlyList<TemplateQuestionDto>> GetViewerTemplateQuestionsAsync(
    string appraisalCycleId,
    string companyId,
    CancellationToken token)
        {
            // Step 1: Try to find a template assigned to this specific appraisal cycle
            var assignedTemplate = await _dbContext.PmsQuestionnaireTemplateAssignments
                .AsNoTracking()
                .Include(a => a.Template)
                    .ThenInclude(t => t.Questions)
                        .ThenInclude(q => q.Question)
                .Where(a => a.AppraisalCycleId == appraisalCycleId &&
                            a.Template.CompanyId == companyId &&
                            !a.Template.IsDelete &&
                            !a.IsDelete)
                .Select(a => a.Template)
                .FirstOrDefaultAsync(token);

            // Step 2: If no cycle-specific template, fall back to the default template
            var template = assignedTemplate ?? await _dbContext.PmsQuestionnaireTemplates
                .AsNoTracking()
                .Include(t => t.Questions)
                    .ThenInclude(q => q.Question)
                .Where(t => t.CompanyId == companyId &&
                            t.IsDefault &&
                            !t.IsDelete)
                .OrderBy(t => t.DateAdded)
                .FirstOrDefaultAsync(token);

            // Step 3: Extract viewer questions from the selected template
            if (template != null)
            {
                var questions = template.Questions
                    .Where(q => !q.IsDelete && q.IsViewer)
                    .OrderBy(q => q.DisplayOrder)
                    .Select(q => new TemplateQuestionDto
                    {
                        QuestionId = q.QuestionId,
                        QuestionText = q.Question != null ? q.Question.QuestionText : "Question not found",
                        IsMandatory = q.IsMandatory,
                        DisplayOrder = q.DisplayOrder,
                        IsEmployee = false // Viewer questions
                    })
                    .ToList();

                if (questions.Any())
                    return questions.AsReadOnly();
            }

            // Step 4: Final fallback - hardcoded default viewer questions
            var defaultQuestions = new List<TemplateQuestionDto>
    {
        new TemplateQuestionDto
        {
            QuestionId = "DEFAULT_VQ1",
            QuestionText = "Provide your feedback on the employee's performance during this appraisal cycle.",
            IsMandatory = true,
            DisplayOrder = 1,
            IsEmployee = false
        },
        new TemplateQuestionDto
        {
            QuestionId = "DEFAULT_VQ2",
            QuestionText = "What are the employee's key strengths observed during this cycle?",
            IsMandatory = true,
            DisplayOrder = 2,
            IsEmployee = false
        },
        new TemplateQuestionDto
        {
            QuestionId = "DEFAULT_VQ3",
            QuestionText = "What areas of improvement would you recommend for the employee?",
            IsMandatory = false,
            DisplayOrder = 3,
            IsEmployee = false
        }
    };

            return defaultQuestions.AsReadOnly();
        }
    }
}
