using Halda.Core.Models.Onboarding;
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
    public class EmpContactInfoRepository : BaseRepository<EmpContactInfo, string>, IEmpContactInfoRepository
    {
        public EmpContactInfoRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }


        public async Task<List<EmpContactInfo>> GetEmpContactInfoListAsync(string searchTerm, string companyId, string employeeId, CancellationToken token, int page = 1, int size = 5)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            if (string.IsNullOrEmpty(employeeId))
                throw new ArgumentException("Employee ID cannot be null or empty.", nameof(employeeId));

            var query = _dbContext.EmpContactInfos.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.FirstName.ToLower().Contains(searchTerm) ||
                    x.LastName.ToLower().Contains(searchTerm) ||
                    x.Occupation.ToLower().Contains(searchTerm) ||
                    x.Relationship.ToLower().Contains(searchTerm) ||
                    x.PhoneNumber.ToLower().Contains(searchTerm) ||
                    x.Address.ToLower().Contains(searchTerm)
                );
            }

            // Apply CompanyId and EmployeeId filters
            query = query.Where(x => x.CompanyId == companyId && x.EmployeeId == employeeId && !x.IsDelete);

            // Paginate the results
            var empContactList = await query
                .OrderBy(x => x.FirstName) // Adjust ordering as needed
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return empContactList;
        }
        public async Task<int> GetTotalEmpContactInfoCountAsync(string searchTerm, string companyId, string employeeId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            if (string.IsNullOrEmpty(employeeId))
                throw new ArgumentException("Employee ID cannot be null or empty.", nameof(employeeId));

            var query = _dbContext.EmpContactInfos.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.FirstName.ToLower().Contains(searchTerm) ||
                    x.LastName.ToLower().Contains(searchTerm) ||
                    x.Occupation.ToLower().Contains(searchTerm) ||
                    x.Relationship.ToLower().Contains(searchTerm) ||
                    x.PhoneNumber.ToLower().Contains(searchTerm) ||
                    x.Address.ToLower().Contains(searchTerm)
                );
            }

            // Apply CompanyId and EmployeeId filters
            query = query.Where(x => x.CompanyId == companyId && x.EmployeeId == employeeId);

            return await query.CountAsync(token);
        }


    }
}
