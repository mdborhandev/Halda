using Halda.Core.DTO.Performance;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Performance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmployeeSkillRepository : IRepository<EmpSkillPerformance, string>
    {
        Task<List<EmpSkillPerformanceViewModel>> GetEmployeeSkillsAsync(
    string appraisalCycleId,
    string empId,
    string comid,
    string userid,
    CancellationToken token);
    }
}
