using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Onboarding;
using Halda.Core.Models.Onboarding;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using static Halda.Core.DTO.FilterDTO.FilterDTO;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class TeamMemberRepository : BaseRepository<EmployeeTeam, string>, ITeamMemberRepository
    {
        public TeamMemberRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<(List<Employee> Employees, int TotalCount)> GetTeamMemberListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int pageSize = 5, Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            // Start with base query
            var query = _dbContext.Employees
                .Include(x => x.Designation)
                .Include(x => x.Department)
                .Where(x => x.CompanyId == companyId)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                if (searchTerm == "n/a")
                {
                    query = query.Where(x =>
                        x.EmployeeCode == null ||
                        x.FirstName == null ||
                        x.LastName == null ||
                        x.PrimaryEmail == null ||
                        x.Department.DeptName == null ||
                        x.Designation.DesigName == null ||
                        x.JobTitle == null
                    );
                }
                else
                {
                    query = query.Where(x =>
                        ((x.FirstName != null && x.LastName != null) &&
                                    (x.FirstName + " " + x.LastName).ToLower().Contains(searchTerm)) ||
                                // Individual name fields for partial matches
                                (x.FirstName != null && x.FirstName.ToLower().Contains(searchTerm)) ||
                                (x.LastName != null && x.LastName.ToLower().Contains(searchTerm)) ||
                        (x.EmployeeCode != null && x.EmployeeCode.ToLower().Contains(searchTerm)) ||
                        (x.PrimaryEmail != null && x.PrimaryEmail.ToLower().Contains(searchTerm)) ||
                        (x.Department != null && x.Department.DeptName != null &&
                            x.Department.DeptName.ToLower().Contains(searchTerm)) ||
                        (x.Designation != null && x.Designation.DesigName != null &&
                            x.Designation.DesigName.ToLower().Contains(searchTerm)) ||
                        (x.JobTitle != null && x.JobTitle.ToLower().Contains(searchTerm))
                    );
                }
            }

            // Apply filters
            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    if (filter.Value?.Values != null && filter.Value.Values.Any())
                    {
                        switch (filter.Key)
                        {
                            case "empName":
                                var nameValues = filter.Value.Values.Select(v => v.Trim().ToLower()).ToList();
                                query = query.Where(x =>
                                    (nameValues.Contains("n/a") && (x.FirstName == null && x.LastName == null)) ||
                                    ((x.FirstName != null && x.LastName != null) && nameValues.Any(val =>
                                        (x.FirstName + " " + x.LastName).Trim().ToLower().Contains(val) || // Full name match
                                        (x.FirstName != null && x.FirstName.Trim().ToLower().Contains(val)) || // First name match
                                        (x.LastName != null && x.LastName.Trim().ToLower().Contains(val))     // Last name match
                                    ))
                                );
                                break;

                            case "primaryEmail":
                                var mailValues = filter.Value.Values.Select(v => v.Trim().ToLower()).ToList();
                                query = query.Where(x =>
                                    (mailValues.Contains("n/a") && x.PrimaryEmail == null) ||
                                    (x.PrimaryEmail != null &&
                                     mailValues.Any(val => x.PrimaryEmail.Trim().ToLower().Contains(val)))
                                );
                                break;
                        }
                    }
                }
            }

            // Get total count for pagination
            int totalCount = await query.CountAsync(token);

            // Apply pagination
            var employees = await query
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(token);

            return (employees, totalCount);
        }

        public async Task<List<TeamMemberDTO>> GetValidateTeamMember(string searchTerm, string employeeId, string companyId, CancellationToken token)
        {
            // Query including Member and their Designation
            var query = _dbContext.EmployeeTeams
                .OrderBy(x => x.DateAdded)
                .Include(x => x.Member) // Include Member
                .ThenInclude(m => m.Designation) // Include Member's Designation
                .ThenInclude(m => m.Department)
                .AsQueryable();

            // Apply search filter if needed
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.Member.FirstName.ToLower().Contains(searchTerm) ||
                    x.Member.LastName.ToLower().Contains(searchTerm) ||
                    x.IsTeamHead.ToString().ToLower().Contains(searchTerm)
                );
            }

            // Filter by company and employee ID
            query = query.Where(x => x.CompanyId == companyId && x.EmployeeId == employeeId);

            // Execute query and map the results to the DTO
            var employeeTeams = await query
                .OrderByDescending(x => x.DateAdded)
                .Select(x => new TeamMemberDTO
                {
                    Id = x.Id,
                    FirstName = x.Member.FirstName,
                    LastName = x.Member.LastName,
                    EmployeeCode = x.Member.EmployeeCode,
                    EmpPhotoPath = x.Member.PhotoPath,
                    DesignationName = x.Member.Designation.DesigName,
                    DepartmentName = x.Member.Designation.Department.DeptName,
                    PrimaryEmail = x.Member.PrimaryEmail,
                    EmployeeType = x.Member.EmployeeType
                })
                .ToListAsync(token);

            return employeeTeams;
        }

        public async Task<List<EmpListResponseDTO>> GetTeamMemberListbyApp(string searchTerm, string? departmentId, string employeeId, string companyId, string userId, CancellationToken token)
        {

            var query = _dbContext.EmployeeTeams
               .Include(x => x.Employee)
               .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.Employee.FirstName.ToLower().Contains(searchTerm) || x.Employee.EmployeeType.ToLower().Contains(searchTerm)

                );
            }

            if (!string.IsNullOrEmpty(departmentId))
            {
                query = query.Where(x => x.CompanyId == companyId && x.Employee.Department.Id == departmentId && x.EmployeeId == employeeId
                && x.IsDelete == false);
            }
            else
            {
                query = query.Where(x => x.CompanyId == companyId && x.CreatedByUserId == userId && x.IsDelete == false);
            }

            // Paginate the results
            var employees = await query
                .OrderByDescending(x => x.DateAdded)
                .Select(x => new EmpListResponseDTO
                {
                    Id = x.Id,
                    FirstName = x.Employee.FirstName,
                    LastName = x.Employee.LastName,
                    EmployeeType = x.Employee.EmployeeType,

                })
                .ToListAsync(token);

            return employees;

        }



    }

}
