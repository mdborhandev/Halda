using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpDocumentRepository : IRepository<EmpDocument, string>
    {
        Task<List<EmpDocumentViewModel>> GetEmployeeDocumentsAsync( string employeeId, string designationId, string companyId, string userId, CancellationToken token);
        Task<EmpDocument> GetEmpDocumentByIdAsync(string id, CancellationToken token);
        Task AddOrUpdateRangeAsync(List<EmpDocumentDto> models, string companyId, string userId, CancellationToken token);
    }
}
