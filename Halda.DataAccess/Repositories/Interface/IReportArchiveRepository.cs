using Halda.Core.DTO.Report;
using Halda.Core.Models.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IReportArchiveRepository : IRepository<ReportArchive, string>
    {
        Task DeleteByIdAsync(string reportId, CancellationToken token);
        Task<List<ReportModel>> GetArchiveReportListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetArchiveReportTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);
        Task<ReportArchiveRequestDTO> GetArchivedReportByIdAsync(string id, CancellationToken cancellationToken);

    }
}
