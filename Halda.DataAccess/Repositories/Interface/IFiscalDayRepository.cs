using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IFiscalDayRepository : IRepository<FiscalDay, string>
    {
        Task<FiscalDay> GetFiscalDayByCompanyIdAsync(string companyId, CancellationToken token);
    }
}
