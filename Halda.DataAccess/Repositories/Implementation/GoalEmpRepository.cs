using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface.PerformanceInterface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation.PerformanceRepository
{
    public class GoalEmpRepository : BaseRepository<GoalEmp, string>, IGoalEmpRepository
    {
        public GoalEmpRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }


        public async Task AddOrUpdateRangeAsync(List<GoalEmpDto> models, string companyId, string userId, CancellationToken token)
        {
            foreach (var model in models)
            {
                if (string.IsNullOrEmpty(model.TaskName))
                {
                    throw new InvalidOperationException($"TaskName is required for goal with ID {model.Id ?? "new"}");
                }

                if (string.IsNullOrEmpty(model.AppraisalCycleId))
                {
                    throw new InvalidOperationException($"AppraisalCycleId is required for goal with ID {model.Id ?? "new"}");
                }

                if (string.IsNullOrEmpty(model.EmpId))
                {
                    throw new InvalidOperationException($"EmpId is required for goal with ID {model.Id ?? "new"}");
                }

                // Check for duplicate goals
                var goalExists = await AnyAsync(
                    x => x.TaskName == model.TaskName && x.AppraisalCycleId == model.AppraisalCycleId && x.EmpId == model.EmpId && !x.IsDelete && x.Id != model.Id,
                    token);
                if (goalExists)
                {
                    throw new InvalidOperationException($"A goal with TaskName '{model.TaskName}' for Employee '{model.EmpId}' in Appraisal Cycle '{model.AppraisalCycleId}' already exists");
                }

                if (string.IsNullOrEmpty(model.Id))
                {
                    var goal = new GoalEmp
                    {
                        Id = Guid.NewGuid().ToString(),
                        TaskName = model.TaskName,
                        StartDate = model.StartDate?.ToUniversalTime(),
                        EndDate = model.EndDate?.ToUniversalTime(),
                        Weightage = model.Weightage,
                        AppraisalCycleId = model.AppraisalCycleId,
                        EmpId = model.EmpId,
                        AdminDocument = model.AdminDocument,
                        AdminExpectation = model.AdminExpectation,
                        UserDocument = null,
                        Progress = 0,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        IsDelete = false
                    };

                    await AddAsync(goal);
                }
                else
                {
                    var existingGoal = await GetByIdAsync(model.Id, token);
                    if (existingGoal == null)
                    {
                        throw new InvalidOperationException($"Goal with ID {model.Id} not found");
                    }

                    existingGoal.TaskName = model.TaskName;
                    existingGoal.StartDate = model.StartDate?.ToUniversalTime();
                    existingGoal.EndDate = model.EndDate?.ToUniversalTime();
                    existingGoal.Weightage = model.Weightage;
                    existingGoal.AppraisalCycleId = model.AppraisalCycleId;
                    existingGoal.EmpId = model.EmpId;
                    existingGoal.AdminDocument = model.AdminDocument;
                    existingGoal.AdminExpectation = model.AdminExpectation;
                    existingGoal.Progress = model.Progress ?? 0;
                    existingGoal.Status = model.Status;
                    existingGoal.UserDocument = null;
                    existingGoal.CreatedByUserId = userId;
                    existingGoal.DateUpdated = DateTime.UtcNow;

                    await EditAsync(existingGoal);
                }
            }

            await SaveAsync();
        }


        public async Task<List<GoalEmpDto>> GetGoalsByAppraisalCycleAndEmpAsync(
            string appraisalCycleId,
            string empId,
            string companyId,
            CancellationToken token)
        {
            if (string.IsNullOrEmpty(appraisalCycleId))
                throw new ArgumentException("Appraisal Cycle ID cannot be null or empty.", nameof(appraisalCycleId));
            if (string.IsNullOrEmpty(empId))
                throw new ArgumentException("Employee ID cannot be null or empty.", nameof(empId));
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var goals = await (
                from goal in _dbContext.goalEmps
                join cycle in _dbContext.appraisalCycles on goal.AppraisalCycleId equals cycle.Id

                // LEFT JOIN: AdminExpectation → VariableData (Type = "Goal Expectation")
                join adminVar in _dbContext.VariableData
                    on new { Id = goal.AdminExpectation, Type = "Goal Expectation" } equals
                       new { Id = adminVar.Id, Type = adminVar.Type } into adminGj
                from adminVar in adminGj.DefaultIfEmpty()

                    // LEFT JOIN: EmployeeOutcome → VariableData (Type = "Goal Outcome")
                join empOutcomeVar in _dbContext.VariableData
                    on new { Id = goal.EmployeeOutcome, Type = "Goal Outcome" } equals
                       new { Id = empOutcomeVar.Id, Type = empOutcomeVar.Type } into outcomeGj
                from empOutcomeVar in outcomeGj.DefaultIfEmpty()

                where goal.AppraisalCycleId == appraisalCycleId
                      && goal.EmpId == empId
                      && cycle.CompanyId == companyId
                      && !goal.IsDelete

                select new GoalEmpDto
                {
                    Id = goal.Id,
                    TaskName = goal.TaskName,
                    AdminExpectation = goal.AdminExpectation,
                    EmployeeOutcome = goal.EmployeeOutcome,

                    // TEXT FROM VariableData
                    AdminExpectationText = adminVar != null ? adminVar.Value : null,
                    EmployeeOutcomeText = empOutcomeVar != null ? empOutcomeVar.Value : null,

                    StartDate = goal.StartDate,
                    EndDate = goal.EndDate,
                    Weightage = goal.Weightage,
                    Progress = goal.Progress,
                    EmpId = goal.EmpId,
                    AppraisalCycleId = goal.AppraisalCycleId,
                    AdminDocument = goal.AdminDocument,
                    Empscore = goal.Empscore,
                    GapAnalysis = goal.GapAnalysis,
                    UserDocument = goal.UserDocument,
                    DateAdded = goal.DateAdded,
                    Status = goal.Status,
                    EmployeeComments = goal.EmployeeComments,
                    DateUpdated = goal.DateUpdated,

                    // Formatted dates
                    StartDateFormatted = goal.StartDate.HasValue
                        ? goal.StartDate.Value.ToLocalTime().ToString("dd MMM yyyy")
                        : null,
                    EndDateFormatted = goal.EndDate.HasValue
                        ? goal.EndDate.Value.ToLocalTime().ToString("dd MMM yyyy")
                        : null,
                    DateAddedFormatted = goal.DateAdded.HasValue
                        ? goal.DateAdded.Value.ToLocalTime().ToString("dd MMM yyyy")
                        : null,
                    DateUpdatedFormatted = goal.DateUpdated.HasValue
                        ? goal.DateUpdated.Value.ToLocalTime().ToString("dd MMM yyyy")
                        : null,
                })
                .AsNoTracking()
                .ToListAsync(token);

            return goals;
        }


    }
}