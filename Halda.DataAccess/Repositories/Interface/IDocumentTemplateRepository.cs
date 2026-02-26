using Halda.Core.DTO;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IDocumentTemplateRepository : IRepository<DocumentTemplate, string>
    {
        Task<List<DocumentGroupedByType>> GetAllDocumentTemplatesByCompanyAsync(string companyId, CancellationToken token);
        Task<List<DocumentTemplate>> GetDocumentTemplatesByCompanyAndDesignationAsync(string companyId, string designationId, CancellationToken token);
        Task<IEnumerable<DocumentTemplate>> GetDocumentTemplatesByDesignationIdAsync(string designationId, CancellationToken token);
    }
}
