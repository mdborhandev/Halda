using Halda.Core.DTO.Onboarding;
using Halda.Core.Models.Onboarding;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IBankDetailsRepository : IRepository<EmployeeBank, string>
    {
        Task<EmployeeBankDTO> GetBankDetailData(string employeeId, CancellationToken token);
        Task<EmployeeBankDTO> GetBankDetailDataOnChange(string employeeId, int accType, CancellationToken token);
    }
}
