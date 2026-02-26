using Halda.Core.DTO.Onboarding;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IExpatDocumentRepository : IRepository<ExpatDocuments, string>
    {
        Task<List<ExpatDocuments>> GetExpatDocumentslist(string employeeId, string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalRecordCountAsync(string employeeId, string searchTerm, string companyId, CancellationToken token);
        Task<ExpatDocuments> GetByIdAsync(string? id);
        Task AddOrUpdateRangeAsync(List<ExpatDocumentDto> models, string companyId, string userId, CancellationToken token );

        Task<List<ExpatDocuments>> GetExpatDocumentslistForAdmin(string employeeId, string searchTerm, string companyId, CancellationToken token);
        Task<ExpatDocuments> GetExpatDocumentByIdAsync(string id, CancellationToken token);
    }
}
