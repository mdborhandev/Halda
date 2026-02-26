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
    public class ReportGroupRepository :BaseRepository<ReportGroupModel, string>, IReportGroupRepository
    {

        public ReportGroupRepository(HaldaDbContext dbContext) : base(dbContext)
    {

    }

}
}