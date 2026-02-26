using Halda.Core.DTO.Onboarding;
using Halda.Core.Models.Onboarding;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class DocumentRepository : BaseRepository<EmployeeDocument, string>, IDocumentRepository
    {
        public DocumentRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<EmpDocumentDTO> GetDocumentsData(string employeeId, CancellationToken token)
        {
            // Fetch the employee data by employeeId
            var employeeData = await _dbContext.EmployeeDocuments
                .Where(x => x.EmployeeId == employeeId)
                .Select(x => new EmpDocumentDTO
                {
                    Id = x.Id,
                    Type = x.Type,
                    DocPath = x.DocPath,
                    EmployeeId = x.EmployeeId
                })
                .FirstOrDefaultAsync(token);



            return employeeData;
        }

        public async Task<List<EmployeeDocument>> GetEmpDocuments(string companyId, CancellationToken token)
        {

            var query = _dbContext.EmployeeDocuments
                .AsQueryable();

            query = query.Where(x => x.CompanyId == companyId);


            // Paginate the results
            var employees = await query
                .OrderByDescending(x => x.Id)
                .ToListAsync(token);

            // Return only the employee list as expected by the interface
            return employees;

        }

        public async Task<EmployeeDocument> SingleOrDefaultAsync(Expression<Func<EmployeeDocument, bool>> predicate)
        {
            return await _dbContext.EmployeeDocuments.SingleOrDefaultAsync(predicate);
        }

        public async Task<List<EmployeeDocument>> GetExpatDocumentslist(string employeeId, string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {

            var query = _dbContext.EmployeeDocuments
                //.Include(x => x.Line)
                //.Include(x => x.Floor)
                ////.Include(x => x.Department)
                //.Include(x => x.Section)
                //.Include(x => x.Designation)
                .AsQueryable();

            query = query.Where(x => x.CompanyId == companyId && x.EmployeeId == employeeId);
            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.Type.ToLower().Contains(searchTerm) || x.Declaration.ToLower().Contains(searchTerm)
                );
            }

            int totalRecordCount = await query.CountAsync(token);

            int pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            // Paginate the results
            var employees = await query
                .OrderByDescending(x => x.DateAdded)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            // Return only the employee list as expected by the interface
            return employees;

        }

        public async Task<int> GetTotalRecordCountAsync(string employeeId, string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.EmployeeDocuments
                .Where(x => x.CompanyId == companyId && x.EmployeeId == employeeId)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.Type.ToLower().Contains(searchTerm)
                );
            }

            return await query.CountAsync(token);
        }

    }
}
