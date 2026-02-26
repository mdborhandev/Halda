using Halda.Core.Models.Report;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class ReportTemplateRepository : BaseRepository<ReportTemplate, string>, IReportTemplateRepository
    {
        public ReportTemplateRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}
