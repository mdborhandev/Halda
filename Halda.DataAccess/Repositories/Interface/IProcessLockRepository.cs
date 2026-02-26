using Halda.Core.Models.Learning;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IProcessLockRepository : IRepository<Processlock, string>
    {
        Task<List<Processlock>> GetProcessLockListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5, string fromDate = "", string toDate = "");
        Task<int> GetTotalProcessLockCountAsync(string searchTerm, string companyId, CancellationToken token, string fromDate = "", string toDate = "");
    }
}
