using Halda.Core.DTO.Payroll;
using Halda.Core.Models.Payroll;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ISalaryProcessedData_BuyerRepository : IRepository2nd<SalaryProcessedData_Buyer, string>
    {
        Task<string> UpdateChecklistStatus( List<ChecklistCategory> checklistStatuses,string type, string companyId, string userId, CancellationToken token);
        Task<bool> ChecklistExists(string type, string companyId, DateOnly date, CancellationToken token);
    }
}
