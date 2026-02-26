using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IFiscalMonthRepository : IRepository<FiscalMonth, string>
    {
         Task<FiscalMonth> GetFiscalMonthByCompanyIdAsync(string companyId, CancellationToken token);
    }
}
