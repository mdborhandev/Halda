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
    public interface IPerformanceBoxSetupRepository : IRepository<PerformanceBoxSetup, string>
    {
        Task<List<PerformanceBoxSetupDto>> GetPerformanceBoxSetupListAsync(
    string searchTerm,
    string companyId,
    CancellationToken token,
    int page = 1,
    int size = 6);
        Task<int> GetTotalRecordCountAsync(
           string searchTerm,
           string companyId,
           CancellationToken token);

        Task<PerformanceBoxSetupDto> GetPerformanceBoxSetupByIdAsync(string id, CancellationToken token);

        Task<PerformanceBoxSetupDto> GetDefaultBoxSetupAsync(string companyId, BoxCountType boxCount, CancellationToken token);
    }
}
