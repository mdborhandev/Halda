using Halda.Core.DTO.Onboarding;
using Halda.Core.Models.Onboarding;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ITaxDetailsRepository : IRepository<EmployeeTax, string>
    {
        Task<EmployeeTaxsDTO> GetTaxDetailData(string employeeId, CancellationToken token);
    }
}
