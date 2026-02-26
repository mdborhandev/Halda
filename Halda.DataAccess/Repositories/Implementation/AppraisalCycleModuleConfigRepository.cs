using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface.PerformanceInterface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation.PerformanceRepository
{
    public class AppraisalCycleModuleConfigRepository : BaseRepository<AppraisalCycleModuleConfig, string>, IAppraisalCycleModuleConfigRepository
    {
        public AppraisalCycleModuleConfigRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<AppraisalCycleModuleDto>> GetModuleConfigsByAppraisalCycleIdAsync(
            string appraisalCycleId,
            string companyId,
            CancellationToken token)
        {
            if (string.IsNullOrEmpty(appraisalCycleId))
                throw new ArgumentException("Appraisal Cycle ID cannot be null or empty.", nameof(appraisalCycleId));
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var moduleConfigs = await _dbContext.appraisalCycleModuleConfigs
                .AsNoTracking()
                .Where(mc => mc.AppraisalCycleId == appraisalCycleId
                             && mc.AppraisalCycle.CompanyId == companyId
                             && !mc.IsDelete)
                .Select(mc => new AppraisalCycleModuleDto
                {
                    Id = mc.Id,
                    AppraisalCycleId = mc.AppraisalCycleId,
                    Module = mc.Module,
                    Weightage = mc.Weightage,
                    IsInclude = mc.IsInclude,
                    IsScore = mc.IsScore,
                    DisplayName = mc.DisplayName,
                    DateAdded = mc.DateAdded,
                    DateUpdated = mc.DateUpdated
                })
                .ToListAsync(token);

            return moduleConfigs;
        }

    }
}