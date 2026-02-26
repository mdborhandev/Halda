using Halda.Core.DTO;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class DepartmentRepository : BaseRepository<Department, string>, IDepartmentRepository

    {
        public DepartmentRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IList<Department>> GetAllForDropDownAsync(CancellationToken token)
        {
            return await _dbContext.Departments.ToListAsync(token);
        }

        public async Task<List<SelectListdto>> GetAllDepartment(string searchTerm, string companyId, string selectedvalue, CancellationToken token)
        {
            var query = _dbContext.Departments
                .Where(x => x.CompanyId == companyId && !x.IsDelete)
                .AsQueryable();

            if (string.IsNullOrEmpty(searchTerm))
            {
                query = query
                    .OrderBy(x => x.Order)
                    .Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query
                    .Where(d =>
                        d.DeptName.ToLower().Contains(lowerCaseSearchTerm) ||
                        d.DeptCode.ToLower().Contains(lowerCaseSearchTerm))
                    .OrderBy(x => x.Order);
            }

            var result = await query.Select(d => new SelectListdto
            {
                Id = d.Id,
                Text = d.DeptName,
                Selected = d.DeptName == "N/A"
            }).ToListAsync(token);

            return result;
        }



        public async Task<List<DepartmentListDTO>> GetDepartmentListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Departments
         .Where(x => x.CompanyId == companyId && !x.IsDelete);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.DeptCode.ToLower().Contains(searchTerm) ||
                    x.DeptName.ToLower().Contains(searchTerm) ||
                    x.Description.ToLower().Contains(searchTerm) ||
                    x.LocalName.ToLower().Contains(searchTerm) ||
                    x.Email.ToLower().Contains(searchTerm));
            }

            var departments = await query
                .OrderBy(x => x.Order)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new DepartmentListDTO
                {
                    Id = x.Id,
                    DeptName = x.DeptName,
                    DeptCode = x.DeptCode,
                    LocalName = x.LocalName,
                    Order = x.Order,
                    Description = x.Description,
                    Email = x.Email,
                    IsRoot = x.IsRoot,
                    DeptHodId = x.DeptHodId,
                    ParentDepartmentId = x.ParentDepartmentId,

                    // Get name of Department HOD from Employees table
                    DeptHodName = _dbContext.Employees
                        .Where(e => e.Id == x.DeptHodId)
                        .Select(e => e.FirstName + " " + e.LastName)
                        .FirstOrDefault(),

                    // Get Parent Department Name from Departments table
                    ParentDepartmentName = _dbContext.Departments
                        .Where(d => d.Id == x.ParentDepartmentId)
                        .Select(d => d.DeptName)
                        .FirstOrDefault()
                })
                .ToListAsync(token);

            return departments;
        }
        //public async Task<List<Department>> GetDepartmentListMobileAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        //{
        //    if (string.IsNullOrEmpty(companyId))
        //        throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

        //    var query = _dbContext.Departments.AsQueryable();

        //    // Apply search filter
        //    if (!string.IsNullOrEmpty(searchTerm))
        //    {
        //        searchTerm = searchTerm.ToLower();
        //        query = query.Where(x => x.DeptCode.ToLower().Contains(searchTerm)
        //                              || x.DeptName.ToLower().Contains(searchTerm)
        //                              || x.Description.ToLower().Contains(searchTerm)
        //                              || x.LocalName.ToLower().Contains(searchTerm)
        //                              || x.Email.ToLower().Contains(searchTerm));
        //    }

        //    // Filter by CompanyId
        //    query = query.Where(x => x.CompanyId == companyId);

        //    // Get departments from database
        //    var departments = await query
        //        .OrderBy(x => x.Order)
        //        .Skip((page - 1) * size)
        //        .Take(size)
        //        .ToListAsync(token);

        //    // Update the SlNo property directly in the departments
        //    for (int i = 0; i < departments.Count; i++)
        //    {
        //        departments[i].Order = ((page - 1) * size) + i + 1;
        //    }

        //    return departments;
        //}

        public async Task<List<Department>> GetDepartmentListMobileAsync(string companyId, CancellationToken token)
        {
            var departments = await _dbContext.Departments
                .Where(d => d.CompanyId == companyId && !d.IsDelete)
                .ToListAsync(token);

            for (int i = 0; i < departments.Count; i++)
            {
                departments[i].Order = i + 1;
            }
            return departments;
        }
        public async Task<List<Department>> GetDetailDepartmentListMobileAsync(string companyId, CancellationToken token)
        {
            return await _dbContext.Departments
                .Where(d => d.CompanyId == companyId && !d.IsDelete)
                .ToListAsync(token);
        }

        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Departments.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.DeptCode.ToLower().Contains(searchTerm)
                                      || x.DeptName.ToLower().Contains(searchTerm)
                                      || x.Description.ToLower().Contains(searchTerm)
                                      || x.LocalName.ToLower().Contains(searchTerm)
                                      || x.Email.ToLower().Contains(searchTerm));
            }

            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            return await query.CountAsync(token);
        }

        //Careerpath
        public async Task<List<Department>> GetDepartmentsByCompanyIdAsync(string companyId)
        {
            return await _dbContext.Departments
                .Where(d => d.CompanyId == companyId && !d.IsDelete)  // Assuming CompanyId is a property in the Department model
                .ToListAsync();
        }


        public async Task<string> GetOrCreateDepartmentIdAsync(
            string departmentName,
            string companyId,
            CancellationToken token = default)
        {
            // -------------------------------------------------
            // 1. Validation & normalisation for lookup
            // -------------------------------------------------
            if (string.IsNullOrWhiteSpace(departmentName))
                throw new ArgumentException("Department name cannot be null or empty.", nameof(departmentName));

            // Trim once – we keep the original for insertion
            var originalName = departmentName.Trim();
            var lookupName = originalName.ToLowerInvariant();

            // -------------------------------------------------
            // 2. Case-insensitive search
            // -------------------------------------------------
            var existing = await _dbContext.Departments
                .Where(d => d.DeptName.ToLower() == lookupName   // <-- case-insensitive
                         && d.CompanyId == companyId
                         && !d.IsDelete)
                .FirstOrDefaultAsync(token);

            if (existing != null)
                return existing.Id;   // <-- already exists

            // -------------------------------------------------
            // 3. Insert the **original** name (not lower-cased)
            // -------------------------------------------------
            var newDept = new Department
            {
                DeptName = originalName,   // <-- exact value from caller
                CompanyId = companyId,
                // other fields …
            };

            _dbContext.Departments.Add(newDept);
            await _dbContext.SaveChangesAsync(token);

            return newDept.Id;
        }

        public async Task<List<Department>> GetAllAsync(string companyId, CancellationToken cancellationToken)
        {
            return await _dbContext.Departments
                                   .Where(d => d.CompanyId == companyId && !d.IsDelete)
                                   .ToListAsync(cancellationToken);
        }

        public async Task<Dictionary<string, string>> GetDepartmentLookupAsync(string companyId)
        {
            return await _dbContext.Departments
                .Where(d => d.CompanyId == companyId && !d.IsDelete)
                .ToDictionaryAsync(
                    d => d.Id,
                    d => d.DeptName
                );
        }



        public async Task<int?> GetSLNo(string comid, CancellationToken token)
        {
            var maxval = await _dbContext.Departments.Where(x => x.CompanyId == comid).MaxAsync(x => x.Order, token);
            return maxval == null ? 1 : maxval + 1;

        }

    }
}
