using Halda.Core.Models.Payroll;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SalaryColumnRepository : BaseRepository2nd<SalaryColumn, string>, ISalaryColumnRepository

    {
        public SalaryColumnRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public string GetAvailableColumnName(ComponentType componentType, string[] usedColumnNames)
        {
            return _dbContext.SalaryColumns
                 .Where(x =>
                !usedColumnNames.Contains(x.ColName) &&
                x.ComponentType == componentType && x.IsAllowance == null)
            .Select(x => x.ColName)
            .FirstOrDefault();
        }
    }
}