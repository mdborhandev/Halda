using Halda.Core.Models.Learning;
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
    public class ReportUserTrackingRepository : BaseRepository<ReportUserTrackingModel, string>, IReportUserTrackingRepository
    {
        public ReportUserTrackingRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

    }


}
