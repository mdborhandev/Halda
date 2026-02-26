using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpContactInfoRepository : IRepository<EmpContactInfo, string>
    {
        Task<List<EmpContactInfo>> GetEmpContactInfoListAsync(string searchTerm, string companyId, string employeeId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalEmpContactInfoCountAsync(string searchTerm, string companyId, string employeeId, CancellationToken token);
    }
}
