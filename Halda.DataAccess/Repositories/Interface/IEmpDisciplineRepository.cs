using Halda.Core.Models.Performance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpDisciplineRepository : IRepository<EmployeeDiscipline, string>
    {
        Task<List<DisciplineEmployeeViewModel>> GetEmployeeDisciplinesAsync(
            string appraisalCycleId,
            string empId,
            string comid,
            string userid,
            CancellationToken token);
    }
}
