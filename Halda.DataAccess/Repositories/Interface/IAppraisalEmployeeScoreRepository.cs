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
    public interface IAppraisalEmployeeScoreRepository : IRepository<AppraisalEmployeeScore, string>
    {
        Task<List<EmployeeScoreDto>> GetEmployeeScoresByCycleAsync(string cycleId, string companyId, CancellationToken token);
    }
}
