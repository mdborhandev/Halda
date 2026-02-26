using Halda.Core.DTO.Onboarding;
using Halda.Core.Models.Onboarding;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpOrganizationRepository : IRepository<EmpContractPeriod, string>
    {
        Task<List<EmpContractPeriod>> GetContractPeriodListAsync(string companyId, string employeeId, CancellationToken token);

        Task<List<EmpContractPeriod>> GetExpiredContractPeriodListAsync(string companyId, string employeeId, CancellationToken token);
        Task<EmpContractPeriodDTO> GetContractPeriodAsync(string employeeId, CancellationToken token);
    }
}
