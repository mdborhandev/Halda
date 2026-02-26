using Halda.Core.DTO.Payroll;
using Halda.Core.Models.Payroll;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SalaryProcessedData_BuyerRepository : BaseRepository2nd<SalaryProcessedData_Buyer, string>, ISalaryProcessedData_BuyerRepository
    {
        public SalaryProcessedData_BuyerRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<string> UpdateChecklistStatus(
                    List<ChecklistCategory> checklistStatuses,
                    string type,
                    string companyId,
                    string userId,
                    CancellationToken token)
        {
            if (checklistStatuses == null || !checklistStatuses.Any())
                return "Invalid checklist data";

            try
            {
                // Flatten the checklistStatuses into individual milestone entries with serial numbers
                var checkList = checklistStatuses
                    .SelectMany(category => category.Milestones
                        .Select((milestone, index) => new PreProcessChecklist
                        {
                            Menu = category.CategoryName, // Category name for each milestone
                            Checklist = milestone.MilestoneName, // Milestone name
                            Skip = milestone.Status == Core.Enums.Status.Pending, // Skip if status is pending
                            Type = type,
                            CompanyId = companyId,
                            CreatedByUserId = userId,
                            Serial = index + 1 
                        }))
                    .ToList();

                if (!checkList.Any())
                    return "No milestones to save";

                // Add all milestone entries to the database
                await _dbContext.PreProcessChecklists.AddRangeAsync(checkList, token);

                return "Success";
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<bool> ChecklistExists( string type, string companyId, DateOnly date, CancellationToken token)
        {
            return await _dbContext.PreProcessChecklists
                .AnyAsync(p => p.CompanyId == companyId &&
                               p.DateAdded.HasValue &&
                               p.Type == type &&
                               p.DateAdded.Value.Month == date.Month &&
                               p.DateAdded.Value.Year == date.Year, token);
        }



    }
}
