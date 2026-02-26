using Halda.Core.DTO;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.System;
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
    public class HelpLinkInfoRepository : BaseRepository<HelpLinkInfo, string>, IHelpLinkInfoRepository
    {
        public HelpLinkInfoRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }


        public async Task<List<HelpLinkInfo>> GetHelpLinkInfoAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.HelpLinks
                .AsNoTracking()  // Adding AsNoTracking to improve read-only query performance
                .AsQueryable();

            // Apply search filter if provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    (x.PageKey != null && x.PageKey.ToLower().Contains(searchTerm)) ||
                    (x.PageKey != null && x.PageKey.ToLower().Contains(searchTerm))
                );
            }

            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Get total record count
            int totalRecordCount = await query.CountAsync(token);

            // Paginate the results
            var HelpLinkInfo = await query
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return HelpLinkInfo;
        }

        public async Task<List<SelectListdto>> GetAllHelpLinkInfo(string searchTerm, string companyId, string selectedvalue, CancellationToken token)
        {

            var query = _dbContext.HelpLinks.AsQueryable();

            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Check if searchTerm is null or empty, if so load the first 10 departments
            if (string.IsNullOrEmpty(searchTerm))
            {
                // Convert the result of GetAll() to IQueryable
                query = query.Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(d => d.PageKey.ToLower().Contains(lowerCaseSearchTerm) ||
                                 d.PageKey.ToLower().Contains(lowerCaseSearchTerm));
            }

            var result = await query.Select(d => new SelectListdto
            {
                Id = d.Id,
                Text = $"{d.PageKey}"
            }).ToListAsync(token);

            return result;
        }


        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.HelpLinks
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    (x.PageKey != null && x.PageKey.ToLower().Contains(searchTerm)) ||
                    (x.PageKey != null && x.PageKey.ToLower().Contains(searchTerm))
                );
            }

            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Return the total count
            return await query.CountAsync(token);
        }

       
    }
}

