using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IKpiEmpRepository : IRepository<KPIEmployee, string>
    {
        Task<List<KPIEmployeeViewModel>> GetEmployeeKPIsAsync(
    string appraisalCycleId,
    string empId,
    string comid,
    string userid,
    CancellationToken token);
    }
}
