using Halda.Core.DTO;
using Halda.Core.DTO.Report;
using Halda.Core.Models.Report;
using System.Linq.Expressions;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IReportRepository : IBaseRepository<ReportModel, string>
    {
        Task<IList<ReportModel>> GetByConditionWithGroupAsync(Expression<Func<ReportModel, bool>> predicate, CancellationToken token);
        Task<List<SelectListdto>> GetAllReports(string searchTerm, string selectedValue, CancellationToken token);
        Task<List<ReportModel>> GetCustomReportListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5, List<string> permittedReportIds=null);
        Task<int> GetCustomReportTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token, List<string> permittedReportIds);

        Task<List<ReportModel>> GetManagementReportListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetManagementReportTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);

        Task<ReportDto> GetReportByIdAsync(string id, CancellationToken cancellationToken);
        //Task EditAsync(ReportDto reportData);
    }
}
