using Halda.Core.Models.Attendance;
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
    public class FiscalDayRepository : BaseRepository<FiscalDay, string>, IFiscalDayRepository
    {
        public FiscalDayRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<FiscalDay> GetFiscalDayByCompanyIdAsync(string companyId, CancellationToken token)
        {
            // Query the FiscalDay data by CompanyId
            return await _dbContext.fiscalDays
                                 .Where(fd => fd.CompanyId == companyId)
                                 .FirstOrDefaultAsync(cancellationToken: token);
        }

    }
}
