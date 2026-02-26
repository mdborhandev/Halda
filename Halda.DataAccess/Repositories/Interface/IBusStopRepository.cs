using Halda.Core.Models.Learning;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IBusStopRepository : IRepository<Busstop, string>
    {
        Task<List<Busstop>> GetBusStopListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalBusStopCountAsync(string searchTerm, string companyId, CancellationToken token);
    }
}
