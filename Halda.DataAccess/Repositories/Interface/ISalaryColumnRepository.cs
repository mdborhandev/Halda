using Halda.Core.Models.Payroll;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ISalaryColumnRepository : IRepository2nd<SalaryColumn, string>
    {
        string GetAvailableColumnName(ComponentType componentType, string[] usedColumnNames);
    }
}
