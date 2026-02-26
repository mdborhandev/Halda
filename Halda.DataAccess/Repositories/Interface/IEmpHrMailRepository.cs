using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpHrMailRepository : IRepository<EmpHrEmail, string>
    {
        Task<IEnumerable<EmpHrEmail>> GetByEmployeeIdAsync(string employeeId, CancellationToken token);
    }
}
