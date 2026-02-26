using Halda.Core.Models;
using Halda.Core.Models.Payroll;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IIncrementRepository : IRepository<Increment, string>
    {
        Task<List<Increment>> GetIncrementsByEmployeeId(string employeeId);
        Task<List<Increment>> GetAllIncrementsWithEmployee(string companyId);
        Task<List<Increment>> GetIncrementsByType(string employeeId, IncrementType type);
        Task<Increment?> GetRecordByEmployeeAndDate(string employeeId, DateTime date);

    }

}
