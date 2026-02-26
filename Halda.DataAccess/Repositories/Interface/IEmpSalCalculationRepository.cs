using Halda.Core.DTO.Payroll;
using Halda.Core.Models.Payroll;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpSalCalculationRepository : IBaseRepository<Emp_Sal_Calculation, string>
    {
        Task<Dictionary<string, double>> CalculateEmployeeSalaryAsync(
             string employeeId,
             double baseValue,
             List<ComponentCalculation> components,
              List<FixedComponent> fixedComponents,
             string companyId);


    }

}
