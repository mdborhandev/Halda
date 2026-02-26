using GTR.Halda.Models.Dto;
using Halda.Core.Models;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class RecruitmentVariableRepository : BaseRepository<RecruitmentVariable, string>, IRecruitmentVariableRepository
    {
        public RecruitmentVariableRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<List<JobMileStone>> PreOnBoardingVar(string jobPostId, CancellationToken token)
        {
            var result = await _dbContext.JobMileStones
                .Where(p => p.JobPostId == jobPostId).OrderBy(p => p.Serial)
                .Select(p => new JobMileStone
                {
                    Id = p.RecruitmentVarId, // Assuming Id is a property in JobMileStones
                    Name = p.Name,
                    Status = p.Status,


                })
                .ToListAsync(token);

            return result;
        }

        public async Task<List<VariableData>> RejectOptions(CancellationToken token)
        {
            var result = await _dbContext.VariableData
                .Where(p => p.Type == "RejectReasons").OrderBy(p => p.Order)
                .Select(p => new VariableData
                {
                    Id = p.Id, // Assuming Id is a property in JobMileStones
                    Value = p.Value,

                })
                .ToListAsync(token);

            return result;
        }

        public async Task<Dictionary<string, List<VariableData>>> SurveyOptions(CancellationToken token)
        {
            var result = await _dbContext.VariableData
                .Where(p => p.Type == "TheInterviewersWere" ||
                            p.Type == "DidYourInterviewStartOnTime" ||
                            p.Type == "TheInterviewProcessWas")
                .OrderBy(p => p.Order)
                .Select(p => new VariableData
                {
                    Id = p.Id,
                    Value = p.Value,
                    Type = p.Type,
                })
                .ToListAsync(token);

            // Group by Type
            var groupedResult = result.GroupBy(v => v.Type)
                .ToDictionary(g => g.Key, g => g.ToList());

            return groupedResult;
        }

        public async Task<List<object>> GetPreProcessChecklistVar(string type, string comId, CancellationToken token)
        {
            try
            {
                // Create the base query filtering by localName
                var baseQuery = _dbContext.VariableData
                    .Where(p => p.LocalName == type);

                if (!string.IsNullOrEmpty(comId))
                {
                    baseQuery = baseQuery.Where(p => p.CompanyId == comId);
                }

                var items = await baseQuery
                    .OrderBy(p => p.Order)
                    .ToListAsync(token);

                if (items.Count == 0 && !string.IsNullOrEmpty(comId))
                {
                    // If no results with CompanyId, try without CompanyId filter
                    baseQuery = _dbContext.VariableData
                        .Where(p => p.LocalName == type);

                    items = await baseQuery
                        .OrderBy(p => p.Order)
                        .ToListAsync(token);
                }

                // Group items by Type and structure the data
                var result = items
                    .GroupBy(p => p.Type)
                    .Select(g => new
                    {
                        name = g.Key,
                        avatarUrl = GetAvatarUrl(g.Key),
                        milestones = g.Select(p => new
                        {
                            id = p.Id,
                            name = p.Value
                        }).ToList()
                    })
                    .ToList<object>();

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Helper method to determine avatar URL based on type
        private string GetAvatarUrl(string type)
        {
            return type switch
            {
                "Earn Leave Setting" => "user.svg",
                "Employee Profile" => "hgi-user",// Bootstrap class used instead of file name "user.svg",
                "Employee Documents" => "user.svg",
                "Transaction Checklist" => "credit-card-change.svg",
                "Attendance Checklist" => "hgi-check-list",// Bootstrap class used instead of file name "card-checklist.svg",
                "Time Recorder" => "hgi-laptop-settings",// Bootstrap class used instead of file name "laptop-settings.svg",
                "Release Employee" => "fluent-mdl2_leave-user.svg",
                "Employee Salary Tax" => "coin.svg",
                _ => "default.svg" // Default avatar for unknown types
            };
        }

        public async Task<string> GetShortlistId(CancellationToken token)
        {
            var shortlist = await _dbContext.RecruitmentVariables.FirstOrDefaultAsync(x => x.Type == "Shortlist", token);
            var shortlistId = shortlist?.Id;
            return shortlistId ?? string.Empty;
        }
    }

}
