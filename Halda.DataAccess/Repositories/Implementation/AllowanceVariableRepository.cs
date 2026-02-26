using Halda.Core.DTO;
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
    public class AllowanceVariableRepository : BaseRepository<AllowanceVariable, string>, IAllowanceVariableRepository
    {
        public AllowanceVariableRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<AllowanceVariable>> GetAllowanceVariableListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.allowanceVariables.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.Name.ToLower().Contains(searchTerm) ||
                    x.ShortName.ToLower().Contains(searchTerm) ||
                    x.Serial.ToString().Contains(searchTerm) // Convert Serial to string for search
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId);

            // Paginate the results
            var allowanceVariables = await query
                .OrderBy(x => x.Serial)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return allowanceVariables;
        }


        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.allowanceVariables.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.Name.ToLower().Contains(searchTerm) ||
                    x.ShortName.ToLower().Contains(searchTerm) ||
                    x.Serial.ToString().Contains(searchTerm) // Convert Serial to string for search
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId);

            return await query.CountAsync(token);
        }


        public async Task<List<SelectListdto>> GetAllAllowanceVariables(string searchTerm, string companyId, string selectedvalue, CancellationToken token)
        {
            var query = _dbContext.allowanceVariables.AsQueryable();

            query = query.Where(x => x.CompanyId == companyId);

            if (string.IsNullOrEmpty(searchTerm))
            {
                query = query.Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(a => a.Name.ToLower().Contains(lowerCaseSearchTerm) ||
                                         a.ShortName.ToLower().Contains(lowerCaseSearchTerm));
            }

            query = query.OrderBy(a => a.Name); // Order by Name

            var result = await query.Select(a => new SelectListdto
            {
                Id = a.Id,
                Text = a.Name + " (" + a.ShortName + ")" // Format: Name (ShortName)
            }).ToListAsync(token);

            return result;
        }

    }
}
