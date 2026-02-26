using Halda.Core.Models.Payroll;
using Halda.Core.Models.Setting_Configuration;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmployeeAttendanceBonusRepository : IRepository<EmpAttendanceBonus, string>
    {
        IQueryable<EmpAttendanceBonus> GetEmployeeBonusesWithDetailsQuery(string companyId);
    }
}
