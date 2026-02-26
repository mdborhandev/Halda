using Halda.Core.Models.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IReportPermissionRepository : IRepository<ReportPermission, string>
    {
        Task<ReportPermission> GetReportByIdAsync(string id, CancellationToken cancellationToken);
    }
}
