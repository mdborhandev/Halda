using Halda.Core.Models.Performance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpCompetencyRepository : IRepository<EmployeeCompetency, string>
    {
        Task<List<CompetencyEmployeeViewModel>> GetEmployeeCompetenciesAsync(
            string appraisalCycleId,
            string empId,
            string comid,
            string userid,
            CancellationToken token);
    }
}
