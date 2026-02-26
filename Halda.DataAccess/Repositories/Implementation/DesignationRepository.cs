using Halda.Core.DTO;
using Halda.Core.DTO.Administration;
using Halda.Core.DTO.LearningAdmin;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class DesignationRepository : BaseRepository<Designation, string>, IDesignationRepository

    {
        public DesignationRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        //public async Task<IList<Designation>> GetAllForDropDownAsync(CancellationToken token)
        //{
        //    return await _dbContext.Designations.ToListAsync(token);
        //}

        public async Task<List<SelectListdto>> GetAllDesignation(string searchTerm, string departmentId, string companyId, string selectedvalue, CancellationToken token)
        {
            var query = _dbContext.Designations
                .Where(x => x.CompanyId == companyId && !x.IsDelete)
                .AsQueryable();

            if (!string.IsNullOrEmpty(departmentId))
            {
                query = query.Where(x => x.DepartmentId == departmentId);
            }

            if (string.IsNullOrEmpty(searchTerm))
            {
                // If no search term, order and take top 10
                query = query
                    .OrderBy(x => x.Order)
                    .Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query
                    .Where(d =>
                        d.DesigName.ToLower().Contains(lowerCaseSearchTerm) ||
                        d.DesigCode.ToLower().Contains(lowerCaseSearchTerm))
                    .OrderBy(x => x.Order);
            }

            var result = await query
                .Select(d => new SelectListdto
                {
                    Id = d.Id,
                    Text = d.DesigName,
                    Selected = d.DesigName == "N/A"
                })
                .ToListAsync(token);

            return result;
        }


        public IQueryable<Designation> Query()
        {
            return _dbContext.Designations.AsQueryable();
        }
        public async Task<string> GetDesigNameByIdAsync(string did, CancellationToken cancellationToken)
        {
            var designation = await _dbContext.Designations
                .Where(d => d.Id == did)
                .FirstOrDefaultAsync(cancellationToken);  // Replace 'Id' with the correct column name if necessary

            return designation?.DesigName; // Return the Designation name or null if not found
        }


        public async Task<List<DesignationListDTO>> GetDesignationListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Designations
                .Include(x => x.Grade)
                .Include(x => x.Department)
                .Where(x => x.CompanyId == companyId && !x.IsDelete);



            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.DesigName.ToLower().Contains(searchTerm) ||
                    x.LocalName.ToLower().Contains(searchTerm)
                );
            }

            var designations = await query
                .OrderByDescending(x => x.IsRoot == true)  // Force bool comparison, true first
                .ThenBy(x => x.Order)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new DesignationListDTO
                {
                    Id = x.Id,
                    DesigName = x.DesigName,
                    DesigCode = x.DesigCode,
                    IsRoot = x.IsRoot,
                    LocalName = x.LocalName,
                    Order = x.Order,
                    DepartmentId = x.DepartmentId,
                    DepartmentName = x.Department != null ? x.Department.DeptName : null,
                    GradeId = x.GradeId,
                    GradeName = x.Grade != null ? x.Grade.GradeName : null,
                    ParentDesignationId = x.ParentDesignationId,
                    ParentDesignationName = _dbContext.Designations
                        .Where(p => p.Id == x.ParentDesignationId)
                        .Select(p => p.DesigName)
                        .FirstOrDefault()
                })
                .ToListAsync(token);

            return designations;
        }

        public async Task<List<DesignationDTO>> GetSimpleDesignationListAsync(string searchTerm, string companyId, CancellationToken token) // Mobile
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Designations
                .Include(x => x.Grade)
                .Include(x => x.Department)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.DesigName.ToLower().Contains(searchTerm) ||
                    x.LocalName.ToLower().Contains(searchTerm)
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Paginate the results
            var designations = await query
                .OrderBy(x => x.Order)
                .ToListAsync(token);

            // Convert to DesignationDTO
            var designationDTOs = designations.Select(d => new DesignationDTO
            {
                Id = d.Id,
                DesigName = d.DesigName,
                DesigCode = d.DesigCode,
                LocalName = d.LocalName,
                Order = d.Order,
                DepartmentId = d.DepartmentId,
                GradeId = d.GradeId
            }).ToList();

            return designationDTOs;
        }

        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Designations.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.DesigName.ToLower().Contains(searchTerm) ||
                    x.LocalName.ToLower().Contains(searchTerm)
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            return await query.CountAsync(token);
        }

        public async Task<List<Designation>> GetDesignationsByDepartmentAndCompanyAsync(string deptId, string companyId)
        {
            return await _dbContext.Designations
                .Include(d => d.Department)  // Include Department to access its CompanyId
                .Where(d => d.DepartmentId == deptId && d.Department.CompanyId == companyId && !d.IsDelete)
                .ToListAsync();
        }


        public async Task UpdateDesignationsSerialAsync(Dictionary<string, string> serialDictionary)
        {
            // 1. Fetch all the designations based on the provided dictionary keys (Ids)
            var designationIds = serialDictionary.Keys.ToList();
            var designations = await _dbContext.Designations
                .Where(d => designationIds.Contains(d.Id))
                .ToListAsync();

            // 2. Prepare to update serials (We will collect serials and update them directly)
            var serialsToUpdate = serialDictionary
                .Where(kvp => int.TryParse(kvp.Value, out var serial) && serial >= 0)
                .OrderBy(kvp => kvp.Value == "0" ? int.MaxValue : int.Parse(kvp.Value)) // Sort 0 at the end
                .Select((kvp, index) => new { kvp.Key, Serial = kvp.Value == "0" ? 0 : index + 1 }) // Map and ensure continuity
                .ToList();

            // 3. Update the serials in designations
            foreach (var designation in designations)
            {
                var serialEntry = serialsToUpdate.FirstOrDefault(x => x.Key == designation.Id);
                if (serialEntry != null)
                {
                    designation.Serial = serialEntry.Serial;
                }
            }

            // 4. Save changes to the database
            await _dbContext.SaveChangesAsync();
        }


        public async Task<List<Designation>> GetContinuousDesignationsAsync(string deptId, string companyId, string givenDesigId)
        {
            // Fetch all designations for the given department and company
            var designations = await _dbContext.Designations
                .Where(d => d.DepartmentId == deptId && d.CompanyId == companyId && !d.IsDelete)
                .OrderBy(d => d.Serial)
                .ToListAsync();

            // Handle the case where there are fewer than 4 designations in the department
            if (designations.Count == 0)
            {
                throw new Exception("No designations found for the given department and company.");
            }

            // Find the given designation in the sorted list
            var givenDesignation = designations.FirstOrDefault(d => d.Id == givenDesigId);

            // If the given designation is not found, use the first designation
            if (givenDesignation == null)
            {
                givenDesignation = designations.FirstOrDefault();
                if (givenDesignation == null)
                {
                    throw new Exception("Given designation not found and no available designations.");
                }
            }

            // Start by selecting the given designation's serial
            int givenSerial = Convert.ToInt32(givenDesignation.Serial);

            // Find the designations with serial numbers close to the given one
            var continuousDesignations = designations
                .Where(d => Convert.ToInt32(d.Serial) >= givenSerial)
                .Take(4)
                .ToList();

            // If fewer than 4 designations after the given one, fill in from before
            if (continuousDesignations.Count < 4)
            {
                int needed = 4 - continuousDesignations.Count;

                // Get previous designations, sorted in descending order by serial
                var previousDesignations = designations
                    .Where(d => Convert.ToInt32(d.Serial) < givenSerial)
                    .OrderByDescending(d => Convert.ToInt32(d.Serial))
                    .Take(needed)
                    .ToList();

                // Add the previous designations to the list
                continuousDesignations.InsertRange(0, previousDesignations);
            }

            // Ensure the list is exactly 4 and continuous
            continuousDesignations = continuousDesignations
                .OrderBy(d => Convert.ToInt32(d.Serial))
                .Take(4)
                .ToList();

            // Handle case when there are fewer than 4 designations available
            if (continuousDesignations.Count < 4)
            {
                // If there are less than 4, just return all available designations
                return continuousDesignations;
            }

            return continuousDesignations;
        }

        public async Task<IEnumerable<Designation>> GetDesignationsByDepartmentAsync(string departmentId, string companyId, CancellationToken token)
        {
            return await _dbContext.Designations
                .Where(d => d.CompanyId == companyId && !d.IsDelete) //d.DepartmentId == departmentId &&
                .ToListAsync(token);
        }

        //public async Task<List<DesignationDTO>> GetSimpleDesignationListAsync(string searchTerm, string companyId, CancellationToken token) // Mobile
        //{
        //    if (string.IsNullOrEmpty(companyId))
        //        throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

        //    var query = _dbContext.Designations
        //        .Include(x => x.Grade)
        //        .Include(x => x.Department)
        //        .AsQueryable();

        //    // Apply search filter
        //    if (!string.IsNullOrEmpty(searchTerm))
        //    {
        //        searchTerm = searchTerm.ToLower();
        //        query = query.Where(x =>
        //            x.DesigName.ToLower().Contains(searchTerm) ||
        //            x.LocalName.ToLower().Contains(searchTerm) ||
        //            x.SalaryRange.ToLower().Contains(searchTerm) || // Handle SalaryRange as a string
        //            x.MinimumGS.ToString().Contains(searchTerm) ||  // Convert MinimumGS to string for search
        //            x.TotalManpower.ToString().Contains(searchTerm) // Convert TotalManpower to string for search
        //        );
        //    }

        //    // Apply CompanyId filter
        //    query = query.Where(x => x.CompanyId == companyId);

        //    // Paginate the results
        //    var designations = await query
        //        .OrderBy(x => x.Order)
        //        .ToListAsync(token);

        //    // Convert to DesignationDTO
        //    var designationDTOs = designations.Select(d => new DesignationDTO
        //    {
        //        Id = d.Id,
        //        DesigName = d.DesigName,
        //        DesigCode = d.DesigCode,
        //        LocalName = d.LocalName,
        //        Order = d.Order,
        //        MinimumGS = d.MinimumGS,
        //        AttBonus = d.AttBonus,
        //        HolidayBonus = d.HolidayBonus,
        //        NightAllow = d.NightAllow,
        //        TotalManpower = d.TotalManpower,
        //        SalaryRange = d.SalaryRange,
        //        DepartmentId = d.DepartmentId,
        //        GradeId = d.GradeId
        //    }).ToList();

        //    return designationDTOs;
        //}
        public async Task<string> GetOrCreateDesignationIdAsync(
            string designationName,
            string companyId,
            string departmentId,
            CancellationToken token = default)
        {
            // -------------------------------------------------
            // 1. Validate input
            // -------------------------------------------------
            if (string.IsNullOrWhiteSpace(designationName))
                throw new ArgumentException("Designation name cannot be null or empty.", nameof(designationName));

            if (string.IsNullOrWhiteSpace(departmentId))
                throw new ArgumentException("Department ID is required.", nameof(departmentId));

            // -------------------------------------------------
            // 2. Normalize for lookup, keep original for insert
            // -------------------------------------------------
            var originalName = designationName.Trim();           // Keep for DB insert
            var lookupName = originalName.ToLowerInvariant();  // For case-insensitive search

            // -------------------------------------------------
            // 3. Case-insensitive search
            // -------------------------------------------------
            var existing = await _dbContext.Designations
                .Where(d =>
                    d.DesigName.ToLower() == lookupName &&
                    d.CompanyId == companyId &&
                    d.DepartmentId == departmentId &&
                    !d.IsDelete)  // assuming soft delete
                .FirstOrDefaultAsync(token);

            if (existing != null)
                return existing.Id;

            // -------------------------------------------------
            // 4. Insert with **original** casing
            // -------------------------------------------------
            var newDesignation = new Designation
            {
                DesigName = originalName,     // <-- original user input (e.g., "Senior Developer")
                CompanyId = companyId,
                DepartmentId = departmentId,
                // IsDelete = false, etc.
            };

            _dbContext.Designations.Add(newDesignation);
            await _dbContext.SaveChangesAsync(token);

            return newDesignation.Id;
        }

        public async Task<DesignationDto> GetDesignationWithDepartmentNameById(string designationId)
        {
            // First query: Get Designation details
            var designation = await _dbContext.Designations
                .Where(d => d.Id == designationId && !d.IsDelete)
                .Select(d => new
                {
                    d.DesigName,
                    d.DepartmentId
                })
                .FirstOrDefaultAsync();

            if (designation == null)
            {
                return null;
            }

            // Second query: Get Department Name using DeptId
            var departmentName = await _dbContext.Departments
                .Where(dept => dept.Id == designation.DepartmentId)
                .Select(dept => dept.DeptName)
                .FirstOrDefaultAsync();

            return new DesignationDto
            {
                DesignationName = designation.DesigName,
                DeptId = designation.DepartmentId,
                DeptName = departmentName ?? "Unknown"
            };
        }


        public async Task<List<SelectListdto>> GetDesigWithDept(string companyId, CancellationToken token)
        {
            var query = _dbContext.Designations.Where(x => x.CompanyId == companyId && !x.IsDelete).Include(x => x.Department).AsQueryable();

            // Order by the Order field
            query = query.OrderBy(d => d.Order);

            var result = await query
                .Select(d => new SelectListdto
                {
                    Id = d.Id,
                    Text = d.DesigName + " (" + (d.Department != null ? d.Department.DeptName : "No Department") + ")" // Handle null department
                })
                .ToListAsync(token);

            return result;
        }

        public async Task<Dictionary<string, string>> GetDesignationLookupAsync(string companyId)
        {
            return await _dbContext.Designations
                .Where(d => d.CompanyId == companyId && !d.IsDelete)
                .ToDictionaryAsync(
                    d => d.Id,
                    d => d.DesigName
                );
        }


        public async Task<int?> GetSLNo(string comid, CancellationToken token)
        {
            var maxval = await _dbContext.Designations.Where(x => x.CompanyId == comid).MaxAsync(x => x.Order, token);
            return maxval == null ? 1 : maxval + 1;

        }


        public async Task<string> GetOrCreateDesignationIdAsync(string designationName, string deptName, string companyId, string userId, CancellationToken token)
        {
            try
            {
                // Normalize input
                string normalizedDept = string.IsNullOrWhiteSpace(deptName) ? "No Department" : deptName.Trim();
                string normalizedDesig = string.IsNullOrWhiteSpace(designationName) ? throw new ArgumentException("Designation name cannot be empty") : designationName.Trim();

                // Try to find department (case-insensitive)
                var department = await _dbContext.Departments
                    .Where(d => !d.IsDelete)
                    .FirstOrDefaultAsync(d => EF.Functions.Like(d.DeptName, normalizedDept), token);

                if (department == null)
                {
                    department = new Department
                    {
                        Id = Guid.NewGuid().ToString(),
                        DeptName = normalizedDept,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        DateAdded = DateTime.UtcNow,
                        IsDelete = false
                    };

                    _dbContext.Departments.Add(department);
                }

                // Try to find designation under this department (case-insensitive)
                var designation = await _dbContext.Designations
                    .Where(d => !d.IsDelete)
                    .FirstOrDefaultAsync(d => EF.Functions.Like(d.DesigName, normalizedDesig)
                                              && d.DepartmentId == department.Id, token);

                if (designation == null)
                {
                    designation = new Designation
                    {
                        Id = Guid.NewGuid().ToString(),
                        DesigName = normalizedDesig,
                        DepartmentId = department.Id,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        DateAdded = DateTime.UtcNow,
                        IsDelete = false
                    };

                    _dbContext.Designations.Add(designation);
                }

                return designation.Id;
            }
            catch (Exception)
            {
                throw;
            }

        }


        public async Task<List<SelectListdto>> GetAllDesignations(string searchTerm, string companyId, string selectedvalue, CancellationToken token)
        {
            var query = _dbContext.Designations
                .Where(x => x.CompanyId == companyId && !x.IsDelete)
                .Join(_dbContext.Departments,
                    designation => designation.DepartmentId,
                    department => department.Id,
                    (designation, department) => new { Designation = designation, Department = department })
                .AsQueryable();

            if (string.IsNullOrEmpty(searchTerm))
            {
                // If no search term, order and take top 10
                query = query
                    .OrderBy(x => x.Designation.Order)
                    .Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query
                    .Where(d =>
                        d.Designation.DesigName.ToLower().Contains(lowerCaseSearchTerm) ||
                        d.Designation.DesigCode.ToLower().Contains(lowerCaseSearchTerm))
                    .OrderBy(x => x.Designation.Order);
            }

            var result = await query
                .Select(d => new SelectListdto
                {
                    Id = d.Designation.Id,
                    Text = $"{d.Designation.DesigName} ({d.Department.DeptName})",
                    Selected = d.Designation.DesigName == "N/A"
                })
                .ToListAsync(token);

            return result;
        }

    }
}
