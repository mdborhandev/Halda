using Halda.Core.DTO.Onboarding;
using Halda.Core.Models.Onboarding;
using System.Linq.Expressions;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IDocumentRepository : IRepository<EmployeeDocument, string>
    {
        Task<EmpDocumentDTO> GetDocumentsData(string employeeId, CancellationToken token);
        Task<List<EmployeeDocument>> GetEmpDocuments(string companyId, CancellationToken token);
        Task<EmployeeDocument> SingleOrDefaultAsync(Expression<Func<EmployeeDocument, bool>> predicate);
        Task<List<EmployeeDocument>> GetExpatDocumentslist(string employeeId, string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalRecordCountAsync(string employeeId, string searchTerm, string companyId, CancellationToken token);

    }
}
