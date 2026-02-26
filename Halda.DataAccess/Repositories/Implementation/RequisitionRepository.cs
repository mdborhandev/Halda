using Halda.Core.DTO.Budgeting;
using Halda.Core.DTO.Requisitions;
using Halda.Core.Enums;
using Halda.Core.Models.Budgeting;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class RequisitionRepository : BaseRepository<Requisition, string>, IRequisitionRepository
    {
        public RequisitionRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
        // Method to get new requisition data
        public async Task<IEnumerable<object>> GetNewRequisitionDataAsync(string? companyId, CancellationToken token)
        {
            return await _dbContext.Requisitions
                .Where(r => r.CompanyId == companyId && r.IsDelete == false)
                .OrderBy(r => r.Status) // First order by Status
                .ThenBy(r => r.DateAdded) // Then by DateAdded
                .Select(r => new
                {
                    Id = r.Id,
                    JobTitle = r.JobTitle,
                    ContractType = r.ContractType,
                    Position = r.Position,
                    Department = r.Department,
                    HiringProcess = r.HiringProcess,
                    DateRange = $"{r.DateAdded:dd MMM yyyy} - {r.EstimatedEndDate:dd MMM yyyy}",
                    SalaryRange = $"{(r.MinimumSalary <= 0 ? (r.SalaryEstimate ?? 0) : Math.Min(r.MinimumSalary, r.SalaryEstimate ?? 0))} - {Math.Max(r.MaximumSalary, r.SalaryEstimate ?? 0)}",
                    Status = r.Status.ToString()
                })
                .ToListAsync(token);
        }

        // Method to get requisition approval data
        public async Task<IEnumerable<object>> GetRequisitionApprovalDataAsync(string? companyId, CancellationToken token)
        {
            return await _dbContext.Requisitions
                .Where(r => r.CompanyId == companyId && r.IsDelete == false)
                .OrderBy(r => r.Status) // First, order by Status
                .ThenBy(r => r.DateAdded) // Then, order by DateAdded
                .Select(r => new
                {
                    r.Id,
                    r.JobTitle,
                    r.Department,
                    r.HiringProcess,
                    Details = "<a href='#'>View</a>",
                    // Render the status from enum data to string
                    Status = r.Status.ToString(),
                })
                .ToListAsync(token);
        }

        // Method to update the approval status of a requisition
        public async Task UpdateApprovalStatusAsync(string id, Status status, string companyId, string userId)
        {
            var requisition = await _dbContext.Requisitions.FindAsync(id);
            if (requisition == null)
            {
                throw new Exception("Requisition not found");
            }

            requisition.Status = status;

            if (status == Status.Approved)
            {
                int currentManpower = 0;

                // Check if requisition has a forecast ID
                if (!string.IsNullOrEmpty(requisition.ForecastId))
                {
                    // Get current manpower from forecast
                    var forecast = await _dbContext.Forecastings
                        .FirstOrDefaultAsync(f => f.Id == requisition.ForecastId);

                    currentManpower = forecast?.CurrentManPower ?? 0;
                }
                else
                {
                    // Get current manpower by counting employees with active salary records
                    // for the specific designation
                    currentManpower = await _dbContext.Emp_Sals
                        .Join(_dbContext.Employees,
                              es => es.EmployeeId,
                              e => e.Id,
                              (es, e) => new { es, e })
                        .Where(x => x.e.IsActive == true &&
                                   (x.es.IsActive == null || x.es.IsActive == true) &&
                                   x.e.DesignationId == requisition.PositionId &&
                                   x.e.DepartmentId == requisition.DepartmentId &&
                                   x.e.CompanyId == companyId)
                        .CountAsync();
                }

                var currentDateUtc = DateTime.UtcNow;
                var estimatedEndDateUtc = requisition.EstimatedEndDate?.ToUniversalTime() ?? currentDateUtc.AddYears(1);

                var budget = new Budget
                {
                    Id = Guid.NewGuid().ToString(),
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DeptId = requisition.DepartmentId,
                    DesgId = requisition.PositionId,
                    FiscalYear = requisition.FiscalYear,
                    StartDate = currentDateUtc,
                    EndDate = estimatedEndDateUtc,
                    CurrentManPower = currentManpower,
                    ManPowerRequested = requisition.Vacancy,
                    EstimatedCost = (double)(requisition.BudgetEstimate ?? 0),
                    RealCost = null,
                    RequisitionId = requisition.Id,
                    Duration = ShortenDurationFormat(requisition.Duration)
                };

                // Check for existing budget in the same month-year range
                var existingBudget = await _dbContext.Budgets
                    .AnyAsync(b =>
                        b.CompanyId == companyId &&
                        b.DeptId == budget.DeptId &&
                        b.DesgId == budget.DesgId &&
                        b.StartDate.Year == budget.StartDate.Year &&
                        b.StartDate.Month == budget.StartDate.Month &&
                        b.EndDate.Year == budget.EndDate.Year &&
                        b.EndDate.Month == budget.EndDate.Month);

                if (existingBudget)
                {
                    throw new DbUpdateException("Duplicate budget entry",
                        new Exception("A budget for this designation with the same month-year range already exists"));
                }

                await _dbContext.Budgets.AddAsync(budget);
            }

            // Save changes to the database
            await _dbContext.SaveChangesAsync();
        }

        // Method to shorten the duration format from "Month-Month" to "Mon-Mon"
        string ShortenDurationFormat(string duration)
        {
            if (string.IsNullOrEmpty(duration)) return string.Empty;

            var months = duration.Split('-');
            if (months.Length == 2)
            {
                return $"{months[0].Substring(0, 3)}-{months[1].Substring(0, 3)}"; // Shortens each month name to first 3 letters
            }
            return duration; // Return as-is if format is invalid
        }

        // Method to get question templates for requisitions
        public async Task<IEnumerable<RequisitionQuestionTemplate>> GetQuestionTemplatesAsync(string? companyId)
        {
            return await _dbContext.RequisitionQuestionTemplates
                .Where(t => t.CompanyId == companyId)
                .Include(t => t.Questions)
                .ToListAsync();
        }

        // Method to get a specific question template by ID
        public async Task<RequisitionQuestionTemplate> GetQuestionTemplateByIdAsync(string id, string? companyId)
        {
            return await _dbContext.RequisitionQuestionTemplates
                .Include(t => t.Questions)
                .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == companyId);
        }

        // Method to save a new question template
        public async Task SaveQuestionTemplateAsync(string? companyId, QuestionTemplateDTO templateDto)
        {
            var template = new RequisitionQuestionTemplate
            {
                Id = Guid.NewGuid().ToString(),
                TemplateName = templateDto.TemplateName,
                Description = templateDto.Description,
                IsActive = templateDto.IsActive,
                CompanyId = companyId
            };

            var questions = templateDto.Questions.Select(q => new RequisitionTemplateQuestion
            {
                Id = Guid.NewGuid().ToString(),
                TemplateId = template.Id,
                Question = q.Question,
                Answer = q.Answer,
                DefaultType = q.DefaultType,
                SerialNo = q.SerialNo,
                CompanyId = companyId
            }).ToList();

            template.Questions = questions;
            await _dbContext.RequisitionQuestionTemplates.AddAsync(template);
        }

        // Method to update an existing question template
        public async Task UpdateQuestionTemplateAsync(string? companyId, QuestionTemplateDTO templateDto)
        {
            var existingTemplate = await _dbContext.RequisitionQuestionTemplates
                .Include(t => t.Questions)
                .FirstOrDefaultAsync(t => t.Id == templateDto.Id && t.CompanyId == companyId);

            if (existingTemplate == null)
                throw new Exception($"Template with ID {templateDto.Id} not found.");

            // Update template properties
            existingTemplate.TemplateName = templateDto.TemplateName;
            existingTemplate.Description = templateDto.Description;
            existingTemplate.IsActive = templateDto.IsActive;
            existingTemplate.DateUpdated = DateTime.UtcNow;

            // Remove questions that are not in the updated template
            var questionsToRemove = existingTemplate.Questions
                .Where(q => !templateDto.Questions.Any(dq => dq.Id == q.Id) && q.CompanyId == companyId)
                .ToList();

            foreach (var question in questionsToRemove)
            {
                _dbContext.Entry(question).State = EntityState.Deleted;
            }

            // Update or add questions
            foreach (var questionDto in templateDto.Questions)
            {
                var existingQuestion = existingTemplate.Questions
                    .FirstOrDefault(q => q.Id == questionDto.Id && q.CompanyId == companyId);

                if (existingQuestion != null)
                {
                    // Update existing question
                    existingQuestion.Question = questionDto.Question;
                    existingQuestion.Answer = questionDto.Answer;
                    existingQuestion.DefaultType = questionDto.DefaultType;
                    existingQuestion.SerialNo = questionDto.SerialNo;
                    existingQuestion.DateUpdated = DateTime.UtcNow;
                }
                else
                {
                    // Add new question
                    var newQuestion = new RequisitionTemplateQuestion
                    {
                        Id = Guid.NewGuid().ToString(),
                        TemplateId = existingTemplate.Id,
                        Question = questionDto.Question,
                        Answer = questionDto.Answer,
                        DefaultType = questionDto.DefaultType,
                        SerialNo = questionDto.SerialNo,
                        DateUpdated = DateTime.UtcNow,
                        CompanyId = companyId
                    };
                    existingTemplate.Questions.Add(newQuestion);
                }
            }
        }

        // Method to delete a question template by ID
        public async Task DeleteQuestionTemplateAsync(string? companyId, string templateId)
        {
            var template = await _dbContext.RequisitionQuestionTemplates
                .FirstOrDefaultAsync(t => t.Id == templateId && t.CompanyId == companyId);

            if (template != null)
            {
                _dbContext.RequisitionQuestionTemplates.Remove(template);
            }
            else
            {
                throw new Exception("Template not found");
            }
        }

        // Method to update the active status of a question template
        public async Task UpdateQuestionTemplateActiveStatusAsync(string id, bool isActive, string? companyId)
        {
            var requisitionQuestionTemplate = await _dbContext.RequisitionQuestionTemplates
                .Where(t => t.Id == id && t.CompanyId == companyId)
                .FirstOrDefaultAsync();
            if (requisitionQuestionTemplate == null)
            {
                throw new Exception();
            }
            requisitionQuestionTemplate.IsActive = isActive;
        }

        // Method to get active questions from requisition templates
        public async Task<IEnumerable<RequisitionTemplateQuestion>> GetActiveQuestionsAsync(string? companyId)
        {
            return await _dbContext.RequisitionTemplateQuestions
                .Join(_dbContext.RequisitionQuestionTemplates,
                    tq => tq.TemplateId,
                    t => t.Id,
                    (tq, t) => new { tq, t })
                .Where(joined => joined.t.IsActive && joined.t.CompanyId == companyId)
                .Select(joined => joined.tq)
                .ToListAsync();
        }

        // Method to save a new hiring budget
        public async Task SaveHiringBudgetAsync(HiringBudget hiringBudget)
        {
            await _dbContext.HiringBudget.AddAsync(hiringBudget);
        }

        // Method to save a new requisition question
        public async Task SaveRequisitionQuestionAsync(RequisitionQuestion requisitionQuestion)
        {
            await _dbContext.RequisitionQuestions.AddAsync(requisitionQuestion);
        }

        // Method to get an associated question by ID
        public async Task<RequisitionTemplateQuestion> GetAssociatedQuestionByIdAsync(string id, string? companyId)
        {
            return await _dbContext.RequisitionTemplateQuestions
                .FirstOrDefaultAsync(q => q.Id == id && q.CompanyId == companyId);
        }

        // Method to get requisition details by ID
        public async Task<Requisition> GetRequisitionDetailsByIdAsync(string id, string? companyId)
        {
            var result = await _dbContext.Requisitions
                .Include(r => r.HiringBudget)
                //.Include(r => r.Approvers)
                .Include(r => r.Questions)
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId);
            return result;
        }

        // Method to get department names for a specific company
        public async Task<List<DepartmentViewModel>> GetDepartmentNamesAsync(string companyId)
        {
            return await _dbContext.Departments
                .Where(d => d.CompanyId == companyId)
                .Select(d => new DepartmentViewModel
                {
                    Id = d.Id,
                    DeptName = d.DeptName
                })
                .ToListAsync();
        }

        // Method to get forecasting data for a specific company and forecast ID
        public async Task<ForecastingViewModel> GetForecastDataAsync(string? companyId, string forecastId)
        {
            string? companyName = _dbContext.Companys
                .Where(c => c.Id == companyId)
                .Select(ca => ca.CompanyName)
                .FirstOrDefault();

            var result = _dbContext.Forecastings
                .Where(f => f.Id == forecastId && f.CompanyId == companyId)
                .Join(_dbContext.Designations,
                      f => f.DesgId,
                      d => d.Id,
                      (f, d) => new { f, d })
                .Join(_dbContext.Departments,
                      fd => fd.f.DeptId,
                      d2 => d2.Id,
                      (fd, d2) => new ForecastingViewModel
                      {
                          Id = fd.f.Id,
                          DeptId = fd.f.DeptId,
                          DesgId = fd.f.DesgId,
                          CompanyId = fd.f.CompanyId,
                          Growth = fd.f.Growth,
                          FiscalYear = fd.f.FiscalYear,
                          frequency = fd.f.frequency,
                          StartDate = fd.f.StartDate,
                          EndDate = fd.f.EndDate,
                          dept_type = fd.f.dept_type,
                          chart_type = fd.f.chart_type,
                          ForecastedManPower = fd.f.ForecastedManPower,
                          ForecastedSalary = fd.f.ForecastedSalary,
                          IsNew = false,
                          DepartmentName = d2.DeptName,
                          DesignationName = fd.d.DesigName,
                          CompanyName = companyName,
                          CurrentManpower = fd.f.CurrentManPower,
                          CurrentSalary = fd.f.CurrentSalary
                      })
                .FirstOrDefault();
            return result;
        }

        // Method to get minimum and maximum salary by designation for a specific company
        public async Task<IEnumerable<MinMaxSalaryViewModel>> GetMinMaxSalaryByDesignationAsync(
            string companyId,
            string designation,
            CancellationToken token)
        {
            var data = await _dbContext.Designations
                .Join(_dbContext.Employees,
                    designation => designation.Id,
                    employee => employee.DesignationId,
                    (designation, employee) => new { designation, employee })
                .Join(_dbContext.Emp_Sals,
                    de => de.employee.Id,
                    empSal => empSal.EmployeeId,
                    (de, empSal) => new { de.designation, de.employee, empSal })
                .Join(_dbContext.Companys,
                    des => des.designation.CompanyId,
                    company => company.Id,
                    (des, company) => new
                    {
                        company.Id,
                        company.CompanyName,
                        des.designation.DesigName,
                        des.empSal.Base
                    })
                .GroupBy(x => new { x.Id, x.CompanyName, x.DesigName })
                .Select(g => new
                {
                    CompanyId = g.Key.Id,
                    CompanyName = g.Key.CompanyName,
                    DesignationName = g.Key.DesigName,
                    ManpowerCurrent = g.Count(),
                    AverageSalary = g.Average(x => x.Base),
                    MaximumSalary = g.Max(x => x.Base),
                    MinimumSalary = g.Min(x => x.Base)
                })
                .Where(x => x.CompanyId == companyId && x.DesignationName == designation)
                .Select(x => new MinMaxSalaryViewModel
                {
                    MinimumSalary = (decimal)x.MinimumSalary,
                    MaximumSalary = (decimal)x.MaximumSalary
                })
                .ToListAsync(token);

            return data;
        }

        // Method to get designation IDs and names for a specific company
        public async Task<List<DesignationViewModel>> GetDesignationIdsAsync(string companyId)
        {
            return await _dbContext.Designations
                .Where(d => d.CompanyId == companyId)
                .OrderBy(d => d.Order)
                .Select(d => new DesignationViewModel
                {
                    Id = d.Id,
                    DesigName = d.DesigName
                })
                .ToListAsync();
        }

        // Method to get the latest requisition by designation ID and company ID
        public async Task<Requisition?> GetLatestRequisitionByDesignation(string designationId, string companyId, CancellationToken token)
        {
            return await _dbContext.Requisitions
                .Where(r => r.PositionId == designationId && r.CompanyId == companyId
                //&&(!r.IsDelete.HasValue || r.IsDelete.Value == false)
                )
                .OrderByDescending(r => r.DateAdded)
                .FirstOrDefaultAsync(token);
        }

        // Method to get hiring budget by requisition ID and company ID
        public async Task<HiringBudget> GetHiringBudgetByRequisitionIdAsync(string requisitionId, string companyId)
        {
            return await _dbContext.HiringBudget
                .FirstOrDefaultAsync(hb => hb.RequisitionId == requisitionId && hb.CompanyId == companyId);
        }

        // Method to update hiring budget
        public async Task UpdateHiringBudgetAsync(HiringBudget hiringBudget)
        {
            var existingBudget = await _dbContext.HiringBudget
                .FirstOrDefaultAsync(hb => hb.Id == hiringBudget.Id);

            if (existingBudget != null)
            {
                // Update specific properties
                existingBudget.InternalBudget = hiringBudget.InternalBudget;
                existingBudget.ExternalBudget = hiringBudget.ExternalBudget;
                existingBudget.EventBudget = hiringBudget.EventBudget;

                _dbContext.HiringBudget.Update(existingBudget);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Method to remove questions by requisition ID and company ID
        public async Task RemoveQuestionsByRequisitionIdAsync(string requisitionId, string companyId)
        {
            var existingQuestions = await _dbContext.RequisitionQuestions
                .Where(rq => rq.RequisitionId == requisitionId && rq.CompanyId == companyId)
                .ToListAsync();

            if (existingQuestions.Any())
            {
                _dbContext.RequisitionQuestions.RemoveRange(existingQuestions);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Method to update a requisition
        public void Update(Requisition requisition)
        {
            try
            {
                // Validate template
                if (requisition == null)
                    throw new ArgumentNullException(nameof(requisition));

                //// Set update timestamp
                //requisition.UpdatedAt = DateTime.UtcNow;
                _dbContext.Requisitions.Update(requisition);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating requisition with ID {requisition?.Id}", ex);
            }
        }

        // Method to get the start date of a requisition by ID and company ID
        public async Task<DateTime?> GetStartDateByIdAsync(string id, string? companyId, CancellationToken token)
        {
            return await _dbContext.Requisitions
                .Where(r => r.Id == id && r.CompanyId == companyId)
                .Select(r => r.DateAdded)
                .FirstOrDefaultAsync(token);
        }

        // Method to get questions by requisition ID and company ID
        public async Task<List<RequisitionQuestion>> GetQuestionsByRequisitionIdAsync(string requisitionId, string companyId)
        {
            var existingQuestions = await _dbContext.RequisitionQuestions
                .Where(rq => rq.RequisitionId == requisitionId && rq.CompanyId == companyId)
                .ToListAsync();
            return existingQuestions;
        }

        // Method to update a requisition question
        public async Task UpdateRequisitionQuestionAsync(RequisitionQuestion requisitionQuestion)
        {
            _dbContext.RequisitionQuestions.Update(requisitionQuestion);
        }

        // Method to get the first requisition with the same requisition code and company ID
        public async Task<Requisition?> GetTheFirstRequisitionWithTheSameRequisitionCodeAndCompanyIdAsync(string requisitionCode, string companyId)
        {
            IQueryable<Requisition?> query = _dbContext.Requisitions.Where(req => req.RequisitionCode == requisitionCode && req.CompanyId == companyId).AsQueryable();
            return query.FirstOrDefaultAsync().Result;
        }
    }
}
