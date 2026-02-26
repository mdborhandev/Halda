using Halda.Core.Models.Report;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class ReportPermissionRepository : BaseRepository<ReportPermission, string>, IReportPermissionRepository
    {
        public ReportPermissionRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public Task<ReportPermission> GetReportByIdAsync(string id, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
