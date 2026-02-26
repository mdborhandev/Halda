using Halda.Core.Models.Setting_Configuration;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IExpatDocTempRepository : IRepository<ExpatDocumentTemplate, string>
    {
        Task<List<ExpatDocumentGroupedByType>> GetExpatAllDocumentTemplatesByCompanyAsync(string companyId, CancellationToken token);
        Task<List<ExpatDocumentTemplate>> GetExpatDocumentTemplatesByCompanyAndDesignationAsync(string companyId, string designationId, CancellationToken token);
        Task<IEnumerable<ExpatDocumentTemplate>> GetExpatDocumentTemplatesByDesignationIdAsync(string designationId, CancellationToken token);
    }
}



