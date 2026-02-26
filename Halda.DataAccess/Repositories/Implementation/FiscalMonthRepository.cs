using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class FiscalMonthRepository : BaseRepository<FiscalMonth, string>, IFiscalMonthRepository
    {
        public FiscalMonthRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<FiscalMonth> GetFiscalMonthByCompanyIdAsync(string companyId, CancellationToken token)
        {
            // Query the FiscalMonth data by CompanyId
            return await _dbContext.fiscalMonths
                                 .Where(fm => fm.CompanyId == companyId)
                                 .FirstOrDefaultAsync(cancellationToken: token);
        }

    }
}
