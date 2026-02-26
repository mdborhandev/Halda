using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Payroll;
using Halda.Core.Models.Payroll;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SalaryComponentRepository : BaseRepository<SalaryComponent, string>, ISalaryComponentRepository

    {
        public SalaryComponentRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public string[] GetUsedColumnNames(ComponentType componentType, string companyId)
        {
            return _dbContext.SalaryComponents
                .Where(x => x.CType == componentType && x.CompanyId == companyId)
                .Select(x => x.ColumnName)
                .ToArray();
        }

        public async Task<List<GetComponentDto>> GetActiveSalaryComponentsByCompanyAsync(string companyId, string? componentType = null)
        {
            return await _dbContext.Set<SalaryComponent>()
                .Where(c => c.CompanyId == companyId && c.IsActive && c.IsDelete == false &&
                    (string.IsNullOrEmpty(componentType) ||
                     (!string.IsNullOrEmpty(c.ColumnName) &&
                      c.ColumnName.Length >= 3 &&
                      componentType.Length >= 3 &&
                      c.ColumnName.Substring(0, 3).ToLower().Equals(componentType.Substring(0, 3).ToLower()))))
                .Select(c => new GetComponentDto
                {
                    Id = c.Id,
                    SalaryComponentName = c.SalaryComponentName,
                    SalaryComponentShortName = c.SalaryComponentShortName,
                    ComponentCondition = c.Condition,
                   // IsFixed = c.IsFixed,
                    CType = c.CType,
                    IsActive = c.IsActive,
                    ColumnName = c.ColumnName,
                    LegalReference = c.LegalReference
                })
                .ToListAsync();

        }

        public async Task<List<ShowEmployeeSalaryComponentsDto>> GetEmployeeSalaryComponentsAsync(
        string companyId,
        string searchTerm = "",
        Dictionary<string, FilterDTO.FilterField> filters = null,
        int page = 1,
        int size = 10,
        DateTime? startDate = null,
        DateTime? endDate = null)
            {
                var query = _dbContext.Employees
                    .Where(e => e.CompanyId == companyId)
                    .Join(_dbContext.Designations,
                        e => e.DesignationId,
                        d => d.Id,
                        (e, d) => new { e, d })
                    .Join(_dbContext.EmployeeSalaryComponents,
                        ed => ed.e.Id,
                        esc => esc.EmployeeId,
                        (ed, esc) => new { ed.e, ed.d, esc })
                    .Join(_dbContext.SalaryComponents,
                        edes => edes.esc.SalaryComponentId,
                        sc => sc.Id,
                        (edes, sc) => new
                        {
                            edes.esc.Id,
                            EmployeeId = edes.e.Id,
                            edes.e.EmployeeCode,
                            EmpName = $"{edes.e.FirstName} {edes.e.LastName}",
                            ComponentType = sc.ColumnName.StartsWith("add") ? "Addition" :
                                            sc.ColumnName.StartsWith("ded") ? "Deduction" : "Other",
                            edes.esc.Amount,
                            edes.esc.InputDate,
                            edes.e.JoiningDate,
                            edes.d.DesigName,
                            ComponentId = sc.Id,
                            ComponentName = sc.SalaryComponentName,
                            edes.esc.Remarks
                        });

                // Apply date filtering (.NET 8 way)
                if (startDate.HasValue)
                {
                    query = query.Where(x => x.InputDate >= startDate.Value);
                }

                if (endDate.HasValue)
                {
                    query = query.Where(x => x.InputDate <= endDate.Value);
                }

                // Apply search filter
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    var searchTerms = searchTerm.ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (var term in searchTerms)
                    {
                        var lowerTerm = term.ToLower();
                        query = query.Where(x =>
                            (x.EmployeeCode != null && x.EmployeeCode.ToLower().Contains(lowerTerm)) ||
                            (x.EmpName != null && x.EmpName.ToLower().Contains(lowerTerm)) ||
                            (x.ComponentName != null && x.ComponentName.ToLower().Contains(lowerTerm)) ||
                            (x.ComponentType != null && x.ComponentType.ToLower().Contains(lowerTerm)) ||
                            (x.DesigName != null && x.DesigName.ToLower().Contains(lowerTerm)) ||
                            (x.Remarks != null && x.Remarks.ToLower().Contains(lowerTerm))
                        );
                    }
                }

                // Apply filters
                if (filters != null && filters.Any())
                {
                    foreach (var filter in filters)
                    {
                        var field = filter.Key.ToLower();
                        var values = filter.Value.Values;

                        if (values == null || !values.Any())
                            continue;

                        switch (field)
                        {
                            case "employeecode":
                                query = query.Where(x => x.EmployeeCode != null &&
                                    values.Any(v => x.EmployeeCode.ToLower().Contains(v.ToLower())));
                                break;
                            case "employeename":
                                query = query.Where(x => x.EmpName != null &&
                                    values.Any(v => x.EmpName.ToLower().Contains(v.ToLower())));
                                break;
                            case "componenttype":
                                query = query.Where(x => x.ComponentType != null &&
                                    values.Any(v => x.ComponentType.ToLower().Contains(v.ToLower())));
                                break;
                            case "componentname":
                                query = query.Where(x => x.ComponentName != null &&
                                    values.Any(v => x.ComponentName.ToLower().Contains(v.ToLower())));
                                break;
                            case "designationname":
                                query = query.Where(x => x.DesigName != null &&
                                    values.Any(v => x.DesigName.ToLower().Contains(v.ToLower())));
                                break;
                            case "remarks":
                                query = query.Where(x => x.Remarks != null &&
                                    values.Any(v => x.Remarks.ToLower().Contains(v.ToLower())));
                                break;
                        }
                    }
                }

                var result = await query
                    .OrderByDescending(x => x.InputDate)
                    .Skip((page - 1) * size)
                    .Take(size)
                    .Select(result => new ShowEmployeeSalaryComponentsDto
                    {
                        Id = result.Id,
                        EmployeeId = result.EmployeeId,
                        EmployeeCode = result.EmployeeCode,
                        EmployeeName = result.EmpName,
                        ComponentType = result.ComponentType,
                        Amount = result.Amount,
                        InputDate = result.InputDate,
                        JoiningDate = result.JoiningDate,
                        DesignationName = result.DesigName,
                        ComponentId = result.ComponentId,
                        ComponentName = result.ComponentName,
                        Remarks = result.Remarks
                    })
                    .ToListAsync();

                return result;
            }

        public async Task<int> GetSalaryComponentsCountAsync(
            string companyId,
            string searchTerm = "",
            Dictionary<string, FilterDTO.FilterField> filters = null,
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            // Same query building logic as above...
            var query = _dbContext.Employees
                .Where(e => e.CompanyId == companyId)
                .Join(_dbContext.Designations,
                    e => e.DesignationId,
                    d => d.Id,
                    (e, d) => new { e, d })
                .Join(_dbContext.EmployeeSalaryComponents,
                    ed => ed.e.Id,
                    esc => esc.EmployeeId,
                    (ed, esc) => new { ed.e, ed.d, esc })
                .Join(_dbContext.SalaryComponents,
                    edes => edes.esc.SalaryComponentId,
                    sc => sc.Id,
                    (edes, sc) => new
                    {
                        edes.esc.Id,
                        EmployeeId = edes.e.Id,
                        edes.e.EmployeeCode,
                        EmpName = $"{edes.e.FirstName} {edes.e.LastName}",
                        ComponentType = sc.ColumnName.StartsWith("add") ? "Addition" :
                                        sc.ColumnName.StartsWith("ded") ? "Deduction" : "Other",
                        edes.esc.Amount,
                        edes.esc.InputDate,
                        edes.e.JoiningDate,
                        edes.d.DesigName,
                        ComponentId = sc.Id,
                        ComponentName = sc.SalaryComponentName,
                        edes.esc.Remarks
                    });

            // Apply same date filtering
            if (startDate.HasValue)
            {
                query = query.Where(x => x.InputDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(x => x.InputDate <= endDate.Value);
            }

            // Apply same search and filter logic...
            if (!string.IsNullOrEmpty(searchTerm))
            {
                var searchTerms = searchTerm.ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var term in searchTerms)
                {
                    var lowerTerm = term.ToLower();
                    query = query.Where(x =>
                        (x.EmployeeCode != null && x.EmployeeCode.ToLower().Contains(lowerTerm)) ||
                        (x.EmpName != null && x.EmpName.ToLower().Contains(lowerTerm)) ||
                        (x.ComponentName != null && x.ComponentName.ToLower().Contains(lowerTerm)) ||
                        (x.ComponentType != null && x.ComponentType.ToLower().Contains(lowerTerm)) ||
                        (x.DesigName != null && x.DesigName.ToLower().Contains(lowerTerm)) ||
                        (x.Remarks != null && x.Remarks.ToLower().Contains(lowerTerm))
                    );
                }
            }

            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    var field = filter.Key.ToLower();
                    var values = filter.Value.Values;

                    if (values == null || !values.Any())
                        continue;

                    switch (field)
                    {
                        case "employeecode":
                            query = query.Where(x => x.EmployeeCode != null &&
                                values.Any(v => x.EmployeeCode.ToLower().Contains(v.ToLower())));
                            break;
                        case "employeename":
                            query = query.Where(x => x.EmpName != null &&
                                values.Any(v => x.EmpName.ToLower().Contains(v.ToLower())));
                            break;
                        case "componenttype":
                            query = query.Where(x => x.ComponentType != null &&
                                values.Any(v => x.ComponentType.ToLower().Contains(v.ToLower())));
                            break;
                        case "componentname":
                            query = query.Where(x => x.ComponentName != null &&
                                values.Any(v => x.ComponentName.ToLower().Contains(v.ToLower())));
                            break;
                        case "designationname":
                            query = query.Where(x => x.DesigName != null &&
                                values.Any(v => x.DesigName.ToLower().Contains(v.ToLower())));
                            break;
                        case "remarks":
                            query = query.Where(x => x.Remarks != null &&
                                values.Any(v => x.Remarks.ToLower().Contains(v.ToLower())));
                            break;
                    }
                }
            }

            return await query.CountAsync();
        }

        public async Task<ShowEmployeeSalaryComponentsDto> GetEmployeeSalaryComponentByIdAsync(string id, string companyId)
        {

            var result = await _dbContext.Employees
                .Where(e => e.CompanyId == companyId)
                .Join(_dbContext.Designations,
                    e => e.DesignationId,
                    d => d.Id,
                    (e, d) => new { e, d })
                .Join(_dbContext.EmployeeSalaryComponents,
                    ed => ed.e.Id,
                    esc => esc.EmployeeId,
                    (ed, esc) => new { ed.e, ed.d, esc })
                .Join(_dbContext.SalaryComponents,
                    edes => edes.esc.SalaryComponentId,
                    sc => sc.Id,
                    (edes, sc) => new
                    {
                        edes.esc.Id,
                        EmployeeId = edes.e.Id,
                        edes.e.EmployeeCode,
                        EmpName = $"{edes.e.FirstName} {edes.e.LastName}",
                        ComponentType = sc.ColumnName.StartsWith("add") ? "Addition" :
                                        sc.ColumnName.StartsWith("ded") ? "Deduction" : "Other",
                        edes.esc.Amount,
                        edes.esc.InputDate,
                        edes.e.JoiningDate,
                        edes.d.DesigName,
                        ComponentId = sc.Id,
                        ComponentName = sc.SalaryComponentName,
                        edes.esc.Remarks
                    })
                .Where(result => result.Id == id)
                .Select(result => new ShowEmployeeSalaryComponentsDto
                {
                    Id = result.Id,
                    EmployeeId = result.EmployeeId,
                    EmployeeCode = result.EmployeeCode,
                    EmployeeName = result.EmpName,
                    ComponentType = result.ComponentType,
                    Amount = result.Amount,
                    InputDate = result.InputDate,
                    JoiningDate = result.JoiningDate,
                    DesignationName = result.DesigName,
                    ComponentId = result.ComponentId,
                    ComponentName = result.ComponentName,
                    Remarks = result.Remarks
                })
                .FirstOrDefaultAsync();

            return result;
        }

        public async Task AddEmployeeSalaryComponentAsync(EmployeeSalaryComponent employeeSalaryComponent)
        {
            _dbContext.EmployeeSalaryComponents.Add(employeeSalaryComponent);
        }

        public async Task UpdateEmployeeSalaryComponent(EmployeeSalaryComponent updatedComponent)
        {

            _dbContext.EmployeeSalaryComponents.Update(updatedComponent);
        }
        public async Task DeleteEmployeeSalaryComponent(ShowEmployeeSalaryComponentsDto dto)
        {
            // Find the corresponding entity in the database based on the DTO's Id
            var existingComponent = await _dbContext.EmployeeSalaryComponents
                .FirstOrDefaultAsync(esc => esc.Id == dto.Id);

            if (existingComponent != null)
            {
                _dbContext.EmployeeSalaryComponents.Remove(existingComponent);
            }
        }

        public async Task<List<SalaryComponent>> GetActiveComponents(string companyId)
        {
            return await _dbContext.Set<SalaryComponent>()
                .Where(x => x.CompanyId == companyId && x.IsActive)
                .OrderByDescending(x => x.CType)
                .ToListAsync();
        }


        public async Task<SalaryComponent> GetFirstOrDefaultAsync(
        Expression<Func<SalaryComponent, bool>> predicate,
        CancellationToken token)
        {
            return await _dbContext.SalaryComponents
                .AsNoTracking()
                .FirstOrDefaultAsync(predicate, token);
        }


        public async Task<double> GetEmployeeSalaryComponentAmount(string employeeId, string componentId, int month, int year)
        {
            var component = await _dbContext.EmployeeSalaryComponents
                .Where(x => x.EmployeeId == employeeId &&
                            x.SalaryComponentId == componentId &&
                            x.InputDate.Month == month &&
                            x.InputDate.Year == year &&
                            x.IsDelete != true)
                .Select(x => (double?)x.Amount) // Cast to nullable to handle FirstOrDefault
                .FirstOrDefaultAsync();

            return component ?? 0.0;
        }

        public async Task<bool> IsDuplicateEmployeeSalaryComponentAsync(string employeeId, string salaryComponentId, DateTime inputDate, string companyId, string? excludeId = null)
        {
            var query = _dbContext.EmployeeSalaryComponents
                .Where(x => x.EmployeeId == employeeId
                         && x.SalaryComponentId == salaryComponentId
                         && x.InputDate.Date == inputDate.Date
                         && x.CompanyId == companyId);

            if (!string.IsNullOrEmpty(excludeId))
            {
                query = query.Where(x => x.Id != excludeId);
            }

            return await query.AnyAsync();
        }

    }
}



