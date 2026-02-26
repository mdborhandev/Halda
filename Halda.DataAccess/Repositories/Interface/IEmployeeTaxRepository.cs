using Halda.Core.Models.Onboarding;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmployeeTaxRepository : IRepository<EmployeeTax, string>
    {
        Task SaveOrUpdateAsync(EmployeeTax model, CancellationToken token);
    }
}
