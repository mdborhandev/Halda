using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SummaryQuestionnaireTemplateRepository : BaseRepository<SummaryQuestionnaireTemplate, string>, ISummaryQuestionnaireTemplateRepository
    {
        public SummaryQuestionnaireTemplateRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<List<SummaryViewModel>> GetSummaryTemplatesAsync(string appraisalCycleId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(appraisalCycleId))
            {
                return new List<SummaryViewModel>(); // Return empty list if appraisalCycleId is invalid
            }

            var query = _dbContext.summaryQuestionnaireTemplate
                .Include(x => x.Designation) // Include related designation data
                .Include(x => x.Questionnaire) // Include Questionnaire to access x.Questionnaire.QuestionText without null
                .Include(x => x.AppraisalCycle) // Include AppraisalCycle for CycleName
                .AsQueryable();

            // Filter by AppraisalCycleID
            query = query.Where(x => x.AppraisalCycleID == appraisalCycleId);

            // Fetch and map data to SummaryViewModel
            var summaryTemplates = await query
                .Select(x => new SummaryViewModel
                {
                    Id = x.Id, // Use template ID (x.Id) for uniqueness/edit/delete
                    QuestionID = x.QuestionID,
                    QuestionText = x.Questionnaire.QuestionText, // Now safe with Include
                    DisplayOrder = x.DisplayOrder,
                    IsMandatory = x.IsMandatory,
                    IsEmployee = x.IsEmployee,  
                    IsViewer = x.IsViewer,
                    IsFeedback = x.IsFeedback,
                    DesignationId = x.DesignationId,
                    DesignationName = x.Designation != null ? x.Designation.DesigName : null,
                    AppraisalCycleId = x.AppraisalCycleID,
                    AppraisalCycleName = x.AppraisalCycle != null ? x.AppraisalCycle.CycleName : null
                })
                .ToListAsync(token);

            return summaryTemplates;
        }

        public async Task<List<AppraisalCycleSummaryTemplateViewModel>> GetSummaryTemplatesByAppraisalCycleAsync(string searchTerm, string companyId, CancellationToken token, int page, int size)
        {
            var query = _dbContext.summaryQuestionnaireTemplate
                .Include(x => x.Designation)
                .Include(x => x.Questionnaire)
                .Include(x => x.AppraisalCycle)
                .Where(x => x.AppraisalCycle != null)
                .AsQueryable();

            // Apply search filter (optional)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.AppraisalCycle != null && x.AppraisalCycle.CycleName.ToLower().Contains(searchTerm));
            }

            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId);

            // Group data by AppraisalCycle and SummaryTemplate
            var groupedData = query
                .GroupBy(x => x.AppraisalCycle)
                .Select(appraisalCycleGroup => new AppraisalCycleSummaryTemplateViewModel
                {
                    AppraisalCycleId = appraisalCycleGroup.Key.Id,
                    AppraisalCycleName = appraisalCycleGroup.Key.CycleName,
                    SummaryTemplates = appraisalCycleGroup
                        .Select(SummaryQuestionnaireTemplate => new SummaryTemplateViewModel
                        {
                            QuestionID = SummaryQuestionnaireTemplate.QuestionID,
                            Questionnaire = SummaryQuestionnaireTemplate.Questionnaire,
                            QuestionText = SummaryQuestionnaireTemplate.Questionnaire.QuestionText,
                            DisplayOrder = SummaryQuestionnaireTemplate.DisplayOrder,
                            IsMandatory = SummaryQuestionnaireTemplate.IsMandatory,
                            IsEmployee = SummaryQuestionnaireTemplate.IsEmployee,
                            IsViewer = SummaryQuestionnaireTemplate.IsViewer,
                            IsFeedback = SummaryQuestionnaireTemplate.IsFeedback,
                            Designation = SummaryQuestionnaireTemplate.Designation,
                            AppraisalCycle = SummaryQuestionnaireTemplate.AppraisalCycle
                        }).ToList()
                });

            // Apply pagination
            var pagedData = await groupedData
                .OrderBy(x => x.AppraisalCycleName)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return pagedData;
        }

        public async Task<int> GetTotalSummaryRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.summaryQuestionnaireTemplate
                .Include(x => x.AppraisalCycle)
                .Where(x => x.AppraisalCycle != null)
                .AsQueryable();

            // Apply search filter (optional)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.AppraisalCycle != null && x.AppraisalCycle.CycleName.ToLower().Contains(searchTerm));
            }

            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId);

            // Count distinct appraisal cycles
            var totalCount = await query
                .GroupBy(x => x.AppraisalCycle.Id)
                .CountAsync(token);
            Console.WriteLine($"Calculated totalRecordCount: {totalCount}");

            return totalCount;
        }

        public async Task<IEnumerable<SummaryQuestionnaireTemplate>> GetSummaryTemplatesByAppraisalCycleIdAsync(string appraisalCycleId, CancellationToken token)
        {
            return await _dbContext.summaryQuestionnaireTemplate
                .Where(e => e.AppraisalCycleID == appraisalCycleId)
                .ToListAsync(token);
        }

        public async Task<IReadOnlyList<TemplateQuestionDto>> GetEmployeeTemplateQuestionsAsync(
                 string appraisalCycleId, string companyId, CancellationToken token)
        {
            var query = _dbContext.summaryQuestionnaireTemplate
                .AsNoTracking()
                .Include(t => t.Questionnaire)
                .Where(t => t.AppraisalCycleID == appraisalCycleId &&
                            t.CompanyId == companyId &&
                            !t.IsDelete &&
                            t.IsEmployee == true)
                .OrderBy(t => t.DisplayOrder ?? 0)
                .Select(t => new TemplateQuestionDto
                {
                    QuestionId = t.QuestionID,
                    QuestionText = t.Questionnaire.QuestionText,
                    IsMandatory = t.IsMandatory ?? false,
                    DisplayOrder = t.DisplayOrder ?? 0,
                    IsEmployee = t.IsEmployee ?? false
                });

            var questions = await query.ToListAsync(token);

            // Updated default questions
            if (!questions.Any())
            {
                questions = new List<TemplateQuestionDto>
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
            }

            return questions.AsReadOnly();
        }

        public async Task<IReadOnlyList<TemplateQuestionDto>> GetViewerTemplateQuestionsAsync(
    string appraisalCycleId, string companyId, CancellationToken token)
        {
            var query = _dbContext.summaryQuestionnaireTemplate
                .AsNoTracking()
                .Include(t => t.Questionnaire)
                .Where(t => t.AppraisalCycleID == appraisalCycleId &&
                            t.CompanyId == companyId &&
                            !t.IsDelete &&
                            t.IsViewer == true)
                .OrderBy(t => t.DisplayOrder ?? 0)
                .Select(t => new TemplateQuestionDto
                {
                    QuestionId = t.QuestionID,
                    QuestionText = t.Questionnaire.QuestionText,
                    IsMandatory = t.IsMandatory ?? false,
                    DisplayOrder = t.DisplayOrder ?? 0,
                    IsEmployee = t.IsEmployee ?? false
                });

            var questions = await query.ToListAsync(token);

            // Default viewer questions if none found
            if (!questions.Any())
            {
                questions = new List<TemplateQuestionDto>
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
            }

            return questions.AsReadOnly();
        }


        public async Task<(IReadOnlyList<EmployeeSummaryDto> Summaries,
                           EmployeeOverallFeedbackDto? OverallFeedback)>
            GetEmployeeSummaryAndOverallAsync(
                string appraisalCycleId,
                string employeeId,
                string companyId,
                CancellationToken token)
        {
            // 1. Raw employee summaries
            var summaries = await _dbContext.employeeSummaries
                .AsNoTracking()
                .Where(es => es.AppraisalCycleID == appraisalCycleId &&
                             es.EmpID == employeeId && 
                             es.CompanyId == companyId && es.IsEmpSummary == true &&
                             !es.IsDelete )
                .Select(es => new EmployeeSummaryDto
                {
                    QuestionText = es.QuestionText,   // used as key in UI
                    ResponseText = es.ResponseText ?? string.Empty
                })
                .ToListAsync(token);

            // 2. Overall self-feedback
            var overall = await _dbContext.feedbacks
                .AsNoTracking()
                .Where(f => f.AppraisalCycleID == appraisalCycleId &&
                            f.EmpID == employeeId &&
                            f.IsEmpFeedback &&
                            f.CompanyId == companyId &&
                            !f.IsDelete)
                .Select(f => new EmployeeOverallFeedbackDto
                {
                    Comments = f.Comments ?? string.Empty,
                    Rating = f.Rating
                })
                .FirstOrDefaultAsync(token);

            return (summaries.AsReadOnly(), overall);
        }
    }
}
