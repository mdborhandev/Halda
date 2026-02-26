using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Payroll;
using Halda.Core.Models.Payroll;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using static Halda.Core.DTO.Payroll.SalaryImportDTO;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmpSalRepository : BaseRepository<Emp_Sal, string>, IEmpSalRepository
    {
        public EmpSalRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }


        //public async Task SaveEmployeeSalaryAsync(string employeeId, string templateId, double baseValue, List<ComponentValue> components, double final, string companyId)
        //{
        //    await using var transaction = await _dbContext.Database.BeginTransactionAsync();
        //    try
        //    {
        //        // Deactivate existing active record if any
        //        var existingRecord = await _dbContext.Emp_Sals
        //            .FirstOrDefaultAsync(x =>
        //                x.EmployeeId == employeeId &&
        //                x.CompanyId == companyId);
        //        Emp_Sal salaryRecord;

        //        if (existingRecord != null)
        //        {
        //            // Update existing record
        //            salaryRecord = existingRecord;

        //            // Clear existing component values
        //            var componentProperties = typeof(Emp_Sal).GetProperties()
        //                .Where(p => p.PropertyType == typeof(double?) || p.PropertyType == typeof(double));

        //            foreach (var prop in componentProperties)
        //            {
        //                // Skip the Base property as it will be updated separately
        //                if (prop.Name.ToLower() != "base")
        //                {
        //                    prop.SetValue(salaryRecord, null);
        //                }
        //            }
        //            salaryRecord.Final = final;
        //            salaryRecord.DateUpdated = DateTime.UtcNow;

        //        }

        //        else
        //        {
        //            // Create new record
        //            salaryRecord = new Emp_Sal
        //            {
        //                Id = Guid.NewGuid().ToString(),
        //                EmployeeId = employeeId,
        //                IsActive = true,
        //                EffectiveDate = DateTime.UtcNow,
        //                CompanyId = companyId,
        //                Final= final,
        //                IsDelete = false
        //            };
        //            await _dbContext.Emp_Sals.AddAsync(salaryRecord);
        //        }

        //        // Update common properties
        //        salaryRecord.TemplateId = templateId;
        //        salaryRecord.Base = baseValue;

        //        // Set component values using reflection
        //        foreach (var comp in components)
        //        {
        //            var propertyName = comp.Column.ToLower();
        //            var propertyInfo = typeof(Emp_Sal).GetProperties()
        //                .FirstOrDefault(p => p.Name.ToLower() == propertyName);
        //            if (propertyInfo != null)
        //            {
        //                propertyInfo.SetValue(salaryRecord, comp.Value);
        //            }
        //        }


        //        await _dbContext.SaveChangesAsync();
        //        await transaction.CommitAsync();
        //    }
        //    catch (Exception)
        //    {
        //        await transaction.RollbackAsync();
        //        throw;
        //    }
        //}

        public async Task SaveEmployeeSalaryAsync(string employeeId, string templateId, double baseValue, List<ComponentValue> components, double final, string companyId)
        {            
            // Find existing salary record for this employee
            var salaryRecord = await _dbContext.Emp_Sals
                .FirstOrDefaultAsync(x => x.EmployeeId == employeeId && x.CompanyId == companyId);

            if (salaryRecord == null)
            {
                // Create new record if not found
                salaryRecord = new Emp_Sal
                {
                    Id = Guid.NewGuid().ToString(),
                    EmployeeId = employeeId,
                    CompanyId = companyId,
                    IsActive = true,
                    EffectiveDate = DateTime.UtcNow,
                    IsDelete = false
                };

                _dbContext.Emp_Sals.Add(salaryRecord);
            }
            else
            {              
                // Get all numeric properties except Base and Final
                var componentPropertyNames = typeof(Emp_Sal).GetProperties()
                    .Where(p => (p.PropertyType == typeof(double?) || p.PropertyType == typeof(double)) &&
                           p.Name.ToLower() != "base" && p.Name.ToLower() != "final")
                    .Select(p => p.Name)
                    .ToList();

                // Reset each component property to null  
                foreach (var propName in componentPropertyNames)
                {
                    typeof(Emp_Sal).GetProperty(propName)?.SetValue(salaryRecord, null);
                }

                salaryRecord.DateUpdated = DateTime.UtcNow;
            }

            // Update common properties
            salaryRecord.TemplateId = templateId;
            salaryRecord.Base = baseValue;
            salaryRecord.Final = final;

            // Set component values
            foreach (var comp in components)
            {
                // Create a direct mapping between component columns and model properties
                var propertyName = comp.Column;
                var propertyInfo = typeof(Emp_Sal).GetProperty(propertyName,
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

                if (propertyInfo != null &&
                    (propertyInfo.PropertyType == typeof(double) || propertyInfo.PropertyType == typeof(double?)))
                {
                    propertyInfo.SetValue(salaryRecord, comp.Value);
                }
            }

            await _dbContext.SaveChangesAsync();
        }


        public async Task<List<EmployeeSalaryResult>> ProcessEmployeeSalaryBatchAsync(
       List<EmployeeSalaryData> employees,
       string companyId,
       string templateId,
       DateOnly effectiveDate,
       CancellationToken token = default)
        {
            var results = new List<EmployeeSalaryResult>();

            // Use a transaction to ensure all operations are atomic
            using (var transaction = await _dbContext.Database.BeginTransactionAsync(token))
            {
                try
                {
                    // 1. Process Emp_Sal records in a batch
                    var existingEmpSals = await _dbContext.Emp_Sals
                        .Where(x => employees.Select(e => e.EmployeeId).Contains(x.EmployeeId) && x.CompanyId == companyId)
                        .ToListAsync(token);

                    var empSalLookup = existingEmpSals.ToDictionary(x => x.EmployeeId);
                    var newEmpSals = new List<Emp_Sal>();

                    foreach (var emp in employees)
                    {
                        try
                        {
                            if (empSalLookup.TryGetValue(emp.EmployeeId, out var existingSal))
                            {
                                // Update existing
                                existingSal.TemplateId = templateId;
                                existingSal.Base = emp.Base;
                                existingSal.Final = emp.Final;
                                existingSal.DateUpdated = DateTime.UtcNow;
                                existingSal.EffectiveDate = DateTime.UtcNow;

                                // Reset component properties
                                ResetComponentProperties(existingSal);

                                // Set new component values
                                foreach (var comp in emp.Components)
                                {
                                    SetComponentProperty(existingSal, comp.Column, comp.Value);
                                }
                            }
                            else
                            {
                                // Create new
                                var newEmpSal = new Emp_Sal
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    EmployeeId = emp.EmployeeId,
                                    CompanyId = companyId,
                                    TemplateId = templateId,
                                    Base = emp.Base,
                                    Final = emp.Final,
                                    IsActive = true,
                                    EffectiveDate = DateTime.UtcNow,
                                    IsDelete = false,
                                    DateAdded = DateTime.UtcNow
                                };

                                // Set component values
                                foreach (var comp in emp.Components)
                                {
                                    SetComponentProperty(newEmpSal, comp.Column, comp.Value);
                                }

                                newEmpSals.Add(newEmpSal);
                            }

                            results.Add(new EmployeeSalaryResult { EmployeeId = emp.EmployeeId, Success = true });
                        }
                        catch (Exception ex)
                        {
                            results.Add(new EmployeeSalaryResult
                            {
                                EmployeeId = emp.EmployeeId,
                                Success = false,
                                Error = $"Error processing Emp_Sal: {ex.Message}"
                            });
                        }
                    }

                    // Add all new records at once
                    if (newEmpSals.Any())
                    {
                        await _dbContext.Emp_Sals.AddRangeAsync(newEmpSals, token);
                    }

                    await _dbContext.SaveChangesAsync(token);

                    // 2. Process Emp_Sal_Component records in a batch
                    // First, deactivate all existing components for these employees
                    var existingComponents = await _dbContext.Emp_Sal_Components
                        .Where(x => employees.Select(e => e.EmployeeId).Contains(x.EmployeeId) && x.IsActive == true)
                        .ToListAsync(token);

                    foreach (var component in existingComponents)
                    {
                        component.IsActive = false;
                        component.IsDelete = true;
                        component.DateUpdated = DateTime.UtcNow;
                    }

                    // Prepare all new components
                    var newComponents = new List<Emp_Sal_Component>();
                    foreach (var emp in employees.Where(e => results.Any(r => r.EmployeeId == e.EmployeeId && r.Success)))
                    {
                        foreach (var comp in emp.Components)
                        {
                            newComponents.Add(new Emp_Sal_Component
                            {
                                Id = Guid.NewGuid().ToString(),
                                EmployeeId = emp.EmployeeId,
                                SalaryComponentId = comp.Id,
                                Amount = comp.Value,
                                EffectiveDate = effectiveDate,
                                IsActive = true,
                                CompanyId = companyId,
                                IsDelete = false,
                                TemplateId = templateId,
                                DateAdded = DateTime.UtcNow
                            });
                        }
                    }

                    // Add all new components at once
                    if (newComponents.Any())
                    {
                        await _dbContext.Emp_Sal_Components.AddRangeAsync(newComponents, token);
                    }

                    await _dbContext.SaveChangesAsync(token);
                    await transaction.CommitAsync(token);

                    return results;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(token);
                    // Rethrow or add to results
                    throw new Exception("Error processing salary batch", ex);
                }
            }
        }

        private void ResetComponentProperties(Emp_Sal salaryRecord)
        {
            // Get all numeric properties except Base and Final
            var componentPropertyNames = typeof(Emp_Sal).GetProperties()
                .Where(p => (p.PropertyType == typeof(double?) || p.PropertyType == typeof(double)) &&
                      p.Name.ToLower() != "base" && p.Name.ToLower() != "final")
                .Select(p => p.Name)
                .ToList();

            // Reset each component property to null
            foreach (var propName in componentPropertyNames)
            {
                typeof(Emp_Sal).GetProperty(propName)?.SetValue(salaryRecord, null);
            }
        }

        private void SetComponentProperty(Emp_Sal salaryRecord, string propertyName, double value)
        {
            var propertyInfo = typeof(Emp_Sal).GetProperty(propertyName,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (propertyInfo != null &&
                (propertyInfo.PropertyType == typeof(double) || propertyInfo.PropertyType == typeof(double?)))
            {
                propertyInfo.SetValue(salaryRecord, value);
            }
        }

        public async Task<(Emp_Sal? EmpSal, List<SalaryTemplate>? Templates)> GetActiveSalaryWithTemplate(string employeeId, string companyId)
        {
            var empSal = await _dbContext.Set<Emp_Sal>()
                .Include(x => x.Template)
                .FirstOrDefaultAsync(x =>
                    x.EmployeeId == employeeId &&
                    x.CompanyId == companyId &&
                    x.IsActive == true);

            if (empSal?.TemplateId == null)
                return (null, null);

            var templates = await _dbContext.Set<SalaryTemplate>()
                .Where(x => x.TemplateNameId == empSal.TemplateId)
                .ToListAsync();

            return (empSal, templates);
        }

        //public async Task<IEnumerable<EmployeeSalListDTO>> GetEmployeeListWithSalaryAsync(
        //    int month,
        //    int year,
        //    string searchQuery,
        //    string companyId,
        //    CancellationToken token,
        //    int page,
        //    int size)
        //{
        //    try
        //    {
        //        var query = from emp in _dbContext.Employees
        //                    join empSal in _dbContext.Emp_Sals
        //                        on emp.Id equals empSal.EmployeeId into salaryJoin
        //                    from salary in salaryJoin.DefaultIfEmpty()
        //                    join empSalComp in _dbContext.EmployeeSalaryComponents
        //                        on emp.Id equals empSalComp.EmployeeId into salaryCompJoin
        //                    from salaryComponent in salaryCompJoin.DefaultIfEmpty()
        //                    where emp.CompanyId == companyId
        //                          && (string.IsNullOrEmpty(searchQuery)
        //                              || emp.FirstName.ToLower().Contains(searchQuery.ToLower())
        //                              || emp.LastName.ToLower().Contains(searchQuery.ToLower())
        //                              || emp.EmployeeCode.ToLower().Contains(searchQuery.ToLower()))
        //                          && (salary == null || salary.IsActive == true)
        //                          && emp.IsActive == true
        //                    group new { emp, salary, salaryComponent } by new
        //                    {
        //                        emp.Id,
        //                        emp.FirstName,
        //                        emp.LastName,
        //                        emp.EmployeeCode,
        //                        emp.PhotoPath,
        //                        DeptName = emp.Department.DeptName,
        //                        DesigName = emp.Designation.DesigName,
        //                        Final = salary != null ? salary.Final : 0
        //                    } into grouped
        //                    select new EmployeeSalListDTO
        //                    {
        //                        Id = grouped.Key.Id,
        //                        FirstName = grouped.Key.FirstName,
        //                        LastName = grouped.Key.LastName,
        //                        EmployeeCode = grouped.Key.EmployeeCode,
        //                        PhotoPath = grouped.Key.PhotoPath,
        //                        DeptName = grouped.Key.DeptName,
        //                        DesigName = grouped.Key.DesigName,
        //                        Final = grouped.Key.Final,
        //                        Addition = grouped.Sum(x =>
        //                            x.salaryComponent != null
        //                            && x.salaryComponent.SalaryComponent.CType == ComponentType.Addition
        //                            && x.salaryComponent.InputDate.Year == year
        //                            && x.salaryComponent.InputDate.Month == month
        //                            ? x.salaryComponent.Amount : 0),
        //                        Deduction = grouped.Sum(x =>
        //                            x.salaryComponent != null
        //                            && x.salaryComponent.SalaryComponent.CType == ComponentType.Deduction
        //                            && x.salaryComponent.InputDate.Year == year
        //                            && x.salaryComponent.InputDate.Month == month
        //                            ? x.salaryComponent.Amount : 0)
        //                    };

        //        var skip = (page - 1) * size;
        //        var result = await query.Skip(skip)
        //                               .Take(size)
        //                               .ToListAsync(token);
        //        return result;
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        public async Task<IEnumerable<EmployeeSalListDTO>> GetEmployeeListWithSalaryAsync(
     int month,
     int year,
     string searchQuery,
     string companyId,
     CancellationToken token,
     int page,
     int size,
     Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            try
            {
                var query = from emp in _dbContext.Employees
                            join spd in _dbContext.SalaryProcessedDatas
                                on emp.Id equals spd.EmpId
                            where spd.CompanyId == companyId
                                  && spd.Month == month
                                  && spd.Year == year
                            select new { emp, spd };

                // Apply search filter
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    var lowerSearchQuery = searchQuery.ToLower();
                    query = query.Where(x =>
                        (x.emp.FirstName != null && x.emp.FirstName.ToLower().Contains(lowerSearchQuery)) ||
                        (x.emp.LastName != null && x.emp.LastName.ToLower().Contains(lowerSearchQuery)) ||
                        (x.emp.EmployeeCode != null && x.emp.EmployeeCode.ToLower().Contains(lowerSearchQuery)) ||
                        (x.spd.EmployeeCode != null && x.spd.EmployeeCode.ToLower().Contains(lowerSearchQuery)));
                }

                // Apply field-specific filters
                if (filters != null && filters.Any())
                {
                    foreach (var filter in filters)
                    {
                        var field = filter.Key.ToLower();
                        var values = filter.Value.Values?.Where(v => !string.IsNullOrEmpty(v)).ToList();

                        if (values == null || !values.Any())
                            continue;

                        var lowerValues = values.Select(v => v.ToLower()).ToList();
                        bool containsNA = values.Any(v => v.Equals("N/A", StringComparison.OrdinalIgnoreCase));

                        switch (field)
                        {
                            case "employeeinfo":
                                if (containsNA)
                                {
                                    query = query.Where(x =>
                                        x.emp.FirstName == null ||
                                        x.emp.LastName == null ||
                                        lowerValues.Any(v => (x.emp.FirstName + " " + x.emp.LastName).ToLower().Contains(v)));
                                }
                                else
                                {
                                    query = query.Where(x =>
                                        lowerValues.Any(v => (x.emp.FirstName + " " + x.emp.LastName).ToLower().Contains(v)));
                                }
                                break;
                            case "deptname":
                                if (containsNA)
                                {
                                    query = query.Where(x =>
                                        x.spd.Department == null ||
                                        x.spd.Department.DeptName == null ||
                                        lowerValues.Any(v => x.spd.Department != null && x.spd.Department.DeptName.ToLower().Contains(v)));
                                }
                                else
                                {
                                    query = query.Where(x =>
                                        x.spd.Department != null &&
                                        lowerValues.Any(v => x.spd.Department.DeptName.ToLower().Contains(v)));
                                }
                                break;
                            case "designame":
                                if (containsNA)
                                {
                                    query = query.Where(x =>
                                        x.spd.Designation == null ||
                                        x.spd.Designation.DesigName == null ||
                                        lowerValues.Any(v => x.spd.Designation != null && x.spd.Designation.DesigName.ToLower().Contains(v)));
                                }
                                else
                                {
                                    query = query.Where(x =>
                                        x.spd.Designation != null &&
                                        lowerValues.Any(v => x.spd.Designation.DesigName.ToLower().Contains(v)));
                                }
                                break;
                        }
                    }
                }

                var skip = (page - 1) * size;
                var result = await query
                    .Select(x => new EmployeeSalListDTO
                    {
                        Id = x.emp.Id,
                        FirstName = x.emp.FirstName,
                        LastName = x.emp.LastName,
                        EmployeeCode = x.emp.EmployeeCode,
                        PhotoPath = x.emp.PhotoPath,
                        DeptName = x.spd.Department != null ? x.spd.Department.DeptName : null,
                        DesigName = x.spd.Designation != null ? x.spd.Designation.DesigName : null,
                        Final = x.spd.NetPayable,
                        Addition = x.spd.TotalAddition,
                        Deduction = x.spd.TotalDeduction,
                        MaxEarning = x.spd.MaxEarning
                    })
                    .Skip(skip)
                    .Take(size)
                    .ToListAsync(token);

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<EmployeeSalListDTO>> GetAllEmployeesWithZeroSalaryAsync(
            string searchQuery,
            string companyId,
            CancellationToken token,
            int page,
            int size,
            Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            try
            {
                var query = from emp in _dbContext.Employees
                            where emp.CompanyId == companyId && emp.IsActive == true
                            select emp;

                // Apply search filter
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    var lowerSearchQuery = searchQuery.ToLower();
                    query = query.Where(x =>
                        (x.FirstName != null && x.FirstName.ToLower().Contains(lowerSearchQuery)) ||
                        (x.LastName != null && x.LastName.ToLower().Contains(lowerSearchQuery)) ||
                        (x.EmployeeCode != null && x.EmployeeCode.ToLower().Contains(lowerSearchQuery)));
                }

                // Apply field-specific filters
                if (filters != null && filters.Any())
                {
                    foreach (var filter in filters)
                    {
                        var field = filter.Key.ToLower();
                        var values = filter.Value.Values?.Where(v => !string.IsNullOrEmpty(v)).ToList();

                        if (values == null || !values.Any())
                            continue;

                        var lowerValues = values.Select(v => v.ToLower()).ToList();
                        bool containsNA = values.Any(v => v.Equals("N/A", StringComparison.OrdinalIgnoreCase));

                        switch (field)
                        {
                            case "employeeinfo":
                                if (containsNA)
                                {
                                    query = query.Where(x =>
                                        x.FirstName == null ||
                                        x.LastName == null ||
                                        lowerValues.Any(v => (x.FirstName + " " + x.LastName).ToLower().Contains(v)));
                                }
                                else
                                {
                                    query = query.Where(x =>
                                        lowerValues.Any(v => (x.FirstName + " " + x.LastName).ToLower().Contains(v)));
                                }
                                break;
                            case "deptname":
                                if (containsNA)
                                {
                                    query = query.Where(x =>
                                        x.Department == null ||
                                        x.Department.DeptName == null ||
                                        lowerValues.Any(v => x.Department != null && x.Department.DeptName.ToLower().Contains(v)));
                                }
                                else
                                {
                                    query = query.Where(x =>
                                        x.Department != null &&
                                        lowerValues.Any(v => x.Department.DeptName.ToLower().Contains(v)));
                                }
                                break;
                            case "designame":
                                if (containsNA)
                                {
                                    query = query.Where(x =>
                                        x.Designation == null ||
                                        x.Designation.DesigName == null ||
                                        lowerValues.Any(v => x.Designation != null && x.Designation.DesigName.ToLower().Contains(v)));
                                }
                                else
                                {
                                    query = query.Where(x =>
                                        x.Designation != null &&
                                        lowerValues.Any(v => x.Designation.DesigName.ToLower().Contains(v)));
                                }
                                break;
                        }
                    }
                }

                var skip = (page - 1) * size;
                var result = await query
                    .Select(x => new EmployeeSalListDTO
                    {
                        Id = x.Id,
                        FirstName = x.FirstName,
                        LastName = x.LastName,
                        EmployeeCode = x.EmployeeCode,
                        PhotoPath = x.PhotoPath,
                        DeptName = x.Department != null ? x.Department.DeptName : null,
                        DesigName = x.Designation != null ? x.Designation.DesigName : null,
                        Final = 0,
                        Addition = 0,
                        Deduction = 0,
                        MaxEarning = 0
                    })
                    .Skip(skip)
                    .Take(size)
                    .ToListAsync(token);

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> GetTotalRecordCountAsync(
            string searchQuery,
            string companyId,
            CancellationToken token,
            int month,
            int year,
            Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            try
            {
                // Union of employees with salary data and active employees without salary data
                var queryWithSalary = from emp in _dbContext.Employees
                                      join spd in _dbContext.SalaryProcessedDatas
                                          on emp.Id equals spd.EmpId
                                      where spd.CompanyId == companyId
                                            && spd.Month == month
                                            && spd.Year == year
                                      select emp;

                var queryWithoutSalary = from emp in _dbContext.Employees
                                         where emp.CompanyId == companyId && emp.IsActive == true
                                               && !_dbContext.SalaryProcessedDatas.Any(spd =>
                                                   spd.EmpId == emp.Id && spd.CompanyId == companyId &&
                                                   spd.Month == month && spd.Year == year)
                                         select emp;

                var query = queryWithSalary.Union(queryWithoutSalary);

                // Apply search filter
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    var lowerSearchQuery = searchQuery.ToLower();
                    query = query.Where(x =>
                        (x.FirstName != null && x.FirstName.ToLower().Contains(lowerSearchQuery)) ||
                        (x.LastName != null && x.LastName.ToLower().Contains(lowerSearchQuery)) ||
                        (x.EmployeeCode != null && x.EmployeeCode.ToLower().Contains(lowerSearchQuery)));
                }

                // Apply field-specific filters
                if (filters != null && filters.Any())
                {
                    foreach (var filter in filters)
                    {
                        var field = filter.Key.ToLower();
                        var values = filter.Value.Values?.Where(v => !string.IsNullOrEmpty(v)).ToList();

                        if (values == null || !values.Any())
                            continue;

                        var lowerValues = values.Select(v => v.ToLower()).ToList();
                        bool containsNA = values.Any(v => v.Equals("N/A", StringComparison.OrdinalIgnoreCase));

                        switch (field)
                        {
                            case "employeeinfo":
                                if (containsNA)
                                {
                                    query = query.Where(x =>
                                        x.FirstName == null ||
                                        x.LastName == null ||
                                        lowerValues.Any(v => (x.FirstName + " " + x.LastName).ToLower().Contains(v)));
                                }
                                else
                                {
                                    query = query.Where(x =>
                                        lowerValues.Any(v => (x.FirstName + " " + x.LastName).ToLower().Contains(v)));
                                }
                                break;
                            case "deptname":
                                if (containsNA)
                                {
                                    query = query.Where(x =>
                                        x.Department == null ||
                                        x.Department.DeptName == null ||
                                        lowerValues.Any(v => x.Department != null && x.Department.DeptName.ToLower().Contains(v)));
                                }
                                else
                                {
                                    query = query.Where(x =>
                                        x.Department != null &&
                                        lowerValues.Any(v => x.Department.DeptName.ToLower().Contains(v)));
                                }
                                break;
                            case "designame":
                                if (containsNA)
                                {
                                    query = query.Where(x =>
                                        x.Designation == null ||
                                        x.Designation.DesigName == null ||
                                        lowerValues.Any(v => x.Designation != null && x.Designation.DesigName.ToLower().Contains(v)));
                                }
                                else
                                {
                                    query = query.Where(x =>
                                        x.Designation != null &&
                                        lowerValues.Any(v => x.Designation.DesigName.ToLower().Contains(v)));
                                }
                                break;
                        }
                    }
                }

                return await query.CountAsync(token);
            }
            catch (Exception)
            {
                throw;
            }
        }



        public async Task<Emp_Sal?> GetCurrentSalaryRecord(string employeeId, string companyId)
        {
            return await _dbContext.Emp_Sals
                .FirstOrDefaultAsync(x => x.EmployeeId == employeeId && x.CompanyId == companyId && x.IsActive == true);

        }


        public async Task<SalaryImportResult> ProcessSalaryImportAsync(
    List<SalaryImportEmployee> employees,
    string companyId,
    string userId,
    DateOnly effectiveDate,
    bool updateExisting,
    CancellationToken token)
        {
            var result = new SalaryImportResult
            {
                SuccessCount = 0,
                FailedCount = 0,
                UpdatedCount = 0,
                CreatedCount = 0,
                FailedRecords = new List<FailedImportRecord>()
            };

            // Get all salary components for this company
            var salaryComponents = await _dbContext.SalaryComponents
                .Where(sc => sc.CompanyId == companyId && sc.IsActive && !sc.IsDelete)
                .ToDictionaryAsync(sc => sc.Id, token);

            // Process employees in batches
            const int batchSize = 100;

            for (int i = 0; i < employees.Count; i += batchSize)
            {
                var batch = employees.Skip(i).Take(batchSize).ToList();

                foreach (var emp in batch)
                {
                    try
                    {
                        // Verify employee exists
                        var employee = await _dbContext.Employees
                            .FirstOrDefaultAsync(e => e.Id == emp.EmployeeId && e.CompanyId == companyId, token);

                        if (employee == null)
                        {
                            result.FailedCount++;
                            result.FailedRecords.Add(new FailedImportRecord
                            {
                                RowNumber = 0,
                                EmployeeCode = emp.EmployeeCode,
                                Error = $"Employee not found: {emp.EmployeeCode}"
                            });
                            continue;
                        }

                        // Check if employee already has salary record
                        var existingSalary = await _dbContext.Emp_Sals
                            .FirstOrDefaultAsync(es => es.EmployeeId == emp.EmployeeId &&
                                                      es.CompanyId == companyId &&
                                                      es.IsActive == true, token);

                        if (existingSalary != null && !updateExisting)
                        {
                            result.FailedCount++;
                            result.FailedRecords.Add(new FailedImportRecord
                            {
                                RowNumber = 0,
                                EmployeeCode = emp.EmployeeCode,
                                Error = $"Employee already has salary record. Set updateExisting to true to update."
                            });
                            continue;
                        }

                        Emp_Sal salaryRecord;
                        bool isNew = false;

                        if (existingSalary != null && updateExisting)
                        {
                            // Update existing record
                            salaryRecord = existingSalary;
                            salaryRecord.DateUpdated = DateTime.UtcNow;
                            result.UpdatedCount++;
                        }
                        else
                        {
                            // Create new record
                            salaryRecord = new Emp_Sal
                            {
                                Id = Guid.NewGuid().ToString(),
                                EmployeeId = emp.EmployeeId,
                                TemplateId = null,
                                IsActive = true,
                                EffectiveDate = effectiveDate.ToDateTime(TimeOnly.MinValue),
                                CompanyId = companyId,
                                DateAdded = DateTime.UtcNow
                            };
                            isNew = true;
                            result.CreatedCount++;
                        }

                        // Reset all component values to 0
                        ResetAllComponentValues(salaryRecord);

                        double totalAdditions = 0;
                        double totalDeductions = 0;
                        double totalOtherEarnings = 0;
                        bool hasBaseComponent = false;
                        double baseValue = 0;

                        // Process each component
                        foreach (var comp in emp.Components)
                        {
                            if (!salaryComponents.TryGetValue(comp.ComponentId, out var component))
                                continue;

                            // Set the value based on column name
                            SetComponentValue(salaryRecord, comp.ColumnName, comp.Value);

                            // Check if this component is the base component
                            bool isBaseComponent = !string.IsNullOrEmpty(emp.BaseComponentColumn) &&
                                                   comp.ColumnName.Equals(emp.BaseComponentColumn, StringComparison.OrdinalIgnoreCase);

                            if (isBaseComponent)
                            {
                                // This is the base component
                                baseValue = comp.Value;
                                hasBaseComponent = true;

                                // Also set it in the appropriate column
                                SetComponentValue(salaryRecord, comp.ColumnName, comp.Value);
                            }
                            else
                            {
                                // For non-base components, add to appropriate totals
                                if (comp.ColumnName.StartsWith("earn", StringComparison.OrdinalIgnoreCase))
                                {
                                    totalOtherEarnings += comp.Value;
                                }
                                else if (comp.ColumnName.StartsWith("add", StringComparison.OrdinalIgnoreCase))
                                {
                                    totalAdditions += comp.Value;
                                }
                                else if (comp.ColumnName.StartsWith("ded", StringComparison.OrdinalIgnoreCase))
                                {
                                    totalDeductions += comp.Value;
                                }
                            }

                            // Update or create Emp_Sal_Component record
                            await UpdateSalaryComponentRecord(
                                emp.EmployeeId,
                                component.Id,
                                comp.Value,
                                effectiveDate,
                                companyId,
                                userId,
                                token);
                        }

                        // Set the Base column value
                        if (hasBaseComponent)
                        {
                            // Use the base component value
                            salaryRecord.Base = baseValue;
                        }
                        else if (emp.BaseAmount > 0)
                        {
                            // Use the provided base amount
                            salaryRecord.Base = emp.BaseAmount;
                        }
                        else if (existingSalary != null && updateExisting)
                        {
                            // If updating existing and no base specified, keep existing Base value
                            // Don't change it
                        }
                        else
                        {
                            // For new records, set Base to 0 if not specified
                            salaryRecord.Base = 0;
                        }

                        // Calculate final salary: Base + Other Earnings + Additions - Deductions
                        salaryRecord.Final = salaryRecord.Base + totalOtherEarnings + totalAdditions - totalDeductions;

                        if (isNew)
                        {
                            await _dbContext.Emp_Sals.AddAsync(salaryRecord, token);
                        }
                        else
                        {
                            _dbContext.Emp_Sals.Update(salaryRecord);
                        }

                        result.SuccessCount++;
                    }
                    catch (Exception ex)
                    {
                        result.FailedCount++;
                        result.FailedRecords.Add(new FailedImportRecord
                        {
                            RowNumber = 0,
                            EmployeeCode = emp.EmployeeCode,
                            Error = $"Error processing employee: {ex.Message}"
                        });
                    }
                }

                // Save changes for this batch
                await _dbContext.SaveChangesAsync(token);
            }

            return result;
        }


        private void ResetAllComponentValues(Emp_Sal salaryRecord)
        {
            // Reset all numeric properties except Base and Final
            var componentProperties = typeof(Emp_Sal).GetProperties()
                .Where(p => (p.PropertyType == typeof(double) || p.PropertyType == typeof(double?)) &&
                           p.Name.ToLower() != "base" &&
                           p.Name.ToLower() != "final")
                .ToList();

            foreach (var prop in componentProperties)
            {
                prop.SetValue(salaryRecord, 0.0);
            }
        }

        private void SetComponentValue(Emp_Sal salaryRecord, string columnName, double value)
        {
            var property = typeof(Emp_Sal).GetProperty(columnName);
            if (property != null && (property.PropertyType == typeof(double) || property.PropertyType == typeof(double?)))
            {
                property.SetValue(salaryRecord, value);
            }
        }
        

        private async Task UpdateSalaryComponentRecord(
            string employeeId,
            string componentId,
            double amount,
            DateOnly effectiveDate,
            string companyId,
            string userId,
            CancellationToken token)
        {
            // Deactivate existing component for this employee
            var existingComponents = await _dbContext.Emp_Sal_Components
                .Where(esc => esc.EmployeeId == employeeId &&
                             esc.SalaryComponentId == componentId &&
                             esc.IsActive == true)
                .ToListAsync(token);

            foreach (var comp in existingComponents)
            {
                comp.IsActive = false;
                comp.DateUpdated = DateTime.UtcNow;
            }

            // Create new component record
            var newComponent = new Emp_Sal_Component
            {
                Id = Guid.NewGuid().ToString(),
                EmployeeId = employeeId,
                SalaryComponentId = componentId,
                Amount = amount,
                EffectiveDate = effectiveDate,
                IsActive = true,
                CompanyId = companyId,
                IsDelete = false,
                DateAdded = DateTime.UtcNow
            };

            await _dbContext.Emp_Sal_Components.AddAsync(newComponent, token);
        }






    }
}
