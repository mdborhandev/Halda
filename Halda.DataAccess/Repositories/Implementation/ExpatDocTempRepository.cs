using Halda.Core.Models.Setting_Configuration;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class ExpatDocTempRepository : BaseRepository<ExpatDocumentTemplate, string>, IExpatDocTempRepository
    {
        public ExpatDocTempRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<ExpatDocumentGroupedByType>> GetExpatAllDocumentTemplatesByCompanyAsync(string companyId, CancellationToken token)
        {
            var query = _dbContext.ExpatDocumentTemplates
                .Include(x => x.Designation) // Include Designation
                .Where(x => x.CompanyId == companyId);

            var result = await query
                .GroupBy(x => new { x.DesignationId, x.Designation.DesigName })
                .Select(group => new ExpatDocumentGroupedByType
                {
                    DesignationId = group.Key.DesignationId,
                    DesignationName = group.Key.DesigName,
                    DocumentTemplates = group.Select(template => new ExpatDocumentTemplate
                    {
                        DocumentName = template.DocumentName,
                        IsRequired = template.IsRequired,
                        DesignationId = template.DesignationId
                    }).ToList()
                }).ToListAsync(token); // Get all matching designations

            return result;
        }

        // Repository Method
        // Repository Method
        public async Task<List<ExpatDocumentTemplate>> GetExpatDocumentTemplatesByCompanyAndDesignationAsync(string companyId, string designationId, CancellationToken token)
        {
            return await _dbContext.ExpatDocumentTemplates
                .Include(x => x.Designation) // Include Designation for DesignationName
                .Where(x => x.CompanyId == companyId && x.DesignationId == designationId)
                .ToListAsync(token);
        }

        public async Task<IEnumerable<ExpatDocumentTemplate>> GetExpatDocumentTemplatesByDesignationIdAsync(string designationId, CancellationToken token)
        {
            return await _dbContext.ExpatDocumentTemplates
                .Where(e => e.DesignationId == designationId)
                .ToListAsync(token);
        }

    }
}
