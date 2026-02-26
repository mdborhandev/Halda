using Halda.Core.DTO.Payroll;
using Halda.Core.Models.Payroll;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpSalComponentRepository : IRepository<Emp_Sal_Component, string>
    {

        Task DeactivateExistingComponents(string employeeId);
    }

}
