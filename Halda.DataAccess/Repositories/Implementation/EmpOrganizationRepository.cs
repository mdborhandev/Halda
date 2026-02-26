using Halda.Core.DTO.Onboarding;
using Halda.Core.Models.Onboarding;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmpOrganizationRepository : BaseRepository<EmpContractPeriod, string>, IEmpOrganizationRepository
    {
        public EmpOrganizationRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        public async Task<List<EmpContractPeriod>> GetContractPeriodListAsync(string companyId, string employeeId, CancellationToken token)
        {
            var currentDate = DateTime.UtcNow; // Use UTC to avoid timezone issues

            var query = _dbContext.EmpContractPeriod.AsQueryable();

            query = query.Where(x =>
                x.CompanyId == companyId &&
                x.EmployeeId == employeeId && !x.IsDelete &&
                x.ContractEndDate >= currentDate // Ensure the contract is not expired
            );

            // Paginate the results
            var contractPeriods = await query
                .OrderByDescending(x => x.Id)
                .ToListAsync(token);

            return contractPeriods;
        }

        public async Task<List<EmpContractPeriod>> GetExpiredContractPeriodListAsync(string companyId, string employeeId, CancellationToken token)
        {
            var currentDate = DateTime.UtcNow; // Ensure that you are using UTC to avoid timezone issues

            var query = _dbContext.EmpContractPeriod.AsQueryable();

            // Check for expired contracts (ContractEndDate < current date)
            query = query.Where(x =>
                x.CompanyId == companyId &&
                x.EmployeeId == employeeId && !x.IsDelete &&
                x.ContractEndDate.HasValue &&  // Ensure there is an end date to check
                x.ContractEndDate < currentDate // Filter for expired contracts
            );

            // Optionally, order by ContractEndDate to prioritize the most recent expired ones
            var expiredContractPeriods = await query
                .OrderByDescending(x => x.ContractEndDate) // Optionally order by end date
                .ToListAsync(token);

            return expiredContractPeriods;
        }

        public async Task<EmpContractPeriodDTO> GetContractPeriodAsync(string employeeId, CancellationToken token)
        {
            // Get the current UTC date for comparison
            var currentDateUtc = DateTime.UtcNow;

            // Fetch the employee contract that is not expired
            var employeeData = await _dbContext.EmpContractPeriod
                .Where(x => x.EmployeeId == employeeId &&
                            x.ContractEndDate.HasValue && !x.IsDelete &&
                            x.ContractEndDate.Value >= currentDateUtc) // Compare non-expired contracts
                .OrderBy(x => x.ContractEndDate) // Optional: Order by end date if needed
                .Select(x => new EmpContractPeriodDTO
                {
                    Id = x.Id,
                    ContractPeriod = x.ContractPeriod,
                    Status = x.Status,
                    ContractStartDate = x.ContractStartDate.HasValue
                        ? x.ContractStartDate.Value.AddDays(1).ToString("dd MMM yyyy")
                        : null,
                    ContractEndDate = x.ContractEndDate.HasValue
                        ? x.ContractEndDate.Value.AddDays(1).ToString("dd MMM yyyy")
                        : null,
                    Attachments = x.Attachments,
                })
                .FirstOrDefaultAsync(token);

            return employeeData;
        }



    }
}
