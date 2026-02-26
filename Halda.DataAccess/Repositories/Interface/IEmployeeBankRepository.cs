using Halda.Core.Models.Onboarding;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmployeeBankRepository : IRepository<EmployeeBank, string>
    {
        Task SaveOrUpdateAsync(EmployeeBank model, CancellationToken token);
    }
}
