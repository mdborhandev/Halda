using Halda.Core.DTO.Process;
using Halda.Core.Models;
using Halda.Core.Models.Payroll;
using Halda.Core.Models.Process;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using NpgsqlTypes;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class CasualSalaryRepository : BaseRepository<CasualSalarySetting, string>, ICasualSalaryRepository
    {
        public CasualSalaryRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task AddAsync(CasualSalarySetting model, CancellationToken cancellationToken = default)
        {
            Console.WriteLine($"Adding CasualSalarySetting: {JsonSerializer.Serialize(model)}");
            await _dbContext.CasualSalarySettings.AddAsync(model, cancellationToken);
        }

        public async Task EditAsync(CasualSalarySetting model, CancellationToken cancellationToken = default)
        {
            Console.WriteLine($"Updating CasualSalarySetting: {JsonSerializer.Serialize(model)}");
            var existing = await _dbContext.CasualSalarySettings
                .FirstOrDefaultAsync(s => s.Id == model.Id && !s.IsDelete, cancellationToken);

            if (existing != null)
            {
                existing.IncludedNames = model.IncludedNames;
                existing.IncludedColumns = model.IncludedColumns;
                existing.SalaryType = model.SalaryType;
                existing.UpdateByUserId = model.UpdateByUserId;
                existing.DateUpdated = model.DateUpdated;
                _dbContext.CasualSalarySettings.Update(existing);
            }
        }

        public async Task SoftDeleteAsync(CasualSalarySetting model, CancellationToken cancellationToken = default)
        {
            model.IsDelete = true;
            model.DateDeleted = DateTime.UtcNow;
            _dbContext.CasualSalarySettings.Update(model);
        }

        public Task<IQueryable<CasualSalarySetting>> GetByConditionAsync(
            Expression<Func<CasualSalarySetting, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_dbContext.CasualSalarySettings
                .Where(predicate)
                .AsQueryable());
        }

        public async Task<IQueryable<SalaryComponent>> GetSalaryComponentsByTypeAndCompany(
            string companyId, int componentType, CancellationToken cancellationToken = default)
        {
            if (componentType == 0) // Additions
            {
                return _dbContext.SalaryComponents
                    .Where(sc => ((int)sc.CType == 0 || (int)sc.CType == 2)
                              && sc.IsActive
                              && sc.CompanyId == companyId
                              && sc.ColumnName != "ded25"
                              && !sc.IsDelete)
                    .Select(sc => new SalaryComponent
                    {
                        Id = sc.Id,
                        SalaryComponentName = sc.SalaryComponentName,
                        SalaryComponentShortName = sc.SalaryComponentShortName,
                        ColumnName = sc.ColumnName,
                        CType = sc.CType,
                        IsActive = sc.IsActive,
                        CompanyId = sc.CompanyId
                    });
            }
            else // Deductions
            {
                return _dbContext.SalaryComponents
                    .Where(sc => ((int)sc.CType == componentType || (sc.ColumnName == "ded25" && componentType == 1))
                              && sc.IsActive
                              && sc.CompanyId == companyId
                              && !sc.IsDelete)
                    .Select(sc => new SalaryComponent
                    {
                        Id = sc.Id,
                        SalaryComponentName = sc.SalaryComponentName,
                        SalaryComponentShortName = sc.SalaryComponentShortName,
                        ColumnName = sc.ColumnName,
                        CType = sc.CType,
                        IsActive = sc.IsActive,
                        CompanyId = sc.CompanyId
                    });
            }
        }

        public async Task<IQueryable<SalaryComponent>> GetSalaryComponentsByCompany(
            string companyId, CancellationToken cancellationToken = default)
        {
            return _dbContext.SalaryComponents
                .Where(sc => sc.CompanyId == companyId && sc.IsActive && !sc.IsDelete)
                .Select(sc => new SalaryComponent
                {
                    Id = sc.Id,
                    SalaryComponentName = sc.SalaryComponentName,
                    SalaryComponentShortName = sc.SalaryComponentShortName,
                    ColumnName = sc.ColumnName,
                    CType = sc.CType,
                    IsActive = sc.IsActive,
                    CompanyId = sc.CompanyId
                });
        }

        public async Task ProcessCasualSalaryAsync(
            string companyId,
            DateTime fromDate,
            DateTime toDate,
            string includedColumns,
            string salaryType,
            List<string> employeeIds,
            CancellationToken cancellationToken = default)
        {
            // Convert employee IDs to a format suitable for SQL
            var employeeIdsArray = employeeIds.ToArray();
            var employeeIdsParam = new NpgsqlParameter("p_employee_ids", employeeIdsArray) { NpgsqlDbType = NpgsqlDbType.Array | NpgsqlDbType.Uuid };

            var parameters = new[]
            {
                new NpgsqlParameter("p_company_id", companyId),
                new NpgsqlParameter("p_from_date", fromDate),
                new NpgsqlParameter("p_to_date", toDate),
                new NpgsqlParameter("p_included_columns", includedColumns),
                new NpgsqlParameter("p_salary_type", salaryType),
                employeeIdsParam
            };

            await _dbContext.Database.ExecuteSqlRawAsync(
                "CALL hr_process_casual_salary(@p_company_id, @p_from_date, @p_to_date, @p_included_columns, @p_salary_type, @p_employee_ids)",
                parameters,
                cancellationToken);
        }

        public async Task<List<CasualSalaryViewDTO>> GetCasualSalaryData(string companyId)
        {
            // Get all salary components for the company
            var salaryComponents = await _dbContext.SalaryComponents
                .Where(sc => sc.CompanyId == companyId && sc.IsActive && !sc.IsDelete)
                .ToListAsync();

            // Group components by type - Fixed enum comparison
            var earnings = salaryComponents.Where(sc => (int)sc.CType == 2).ToList();
            var additions = salaryComponents.Where(sc => (int)sc.CType == 0).ToList();
            var deductions = salaryComponents.Where(sc => (int)sc.CType == 1).ToList();

            // Get the salary data
            var casualSalaries = await (from s in _dbContext.CasualSalaries
                                        join e in _dbContext.Employees on s.EmpId equals e.Id
                                        join d in _dbContext.Departments on e.DepartmentId equals d.Id
                                        join des in _dbContext.Designations on e.DesignationId equals des.Id
                                        where s.CompanyId == companyId && !s.IsDelete
                                        select new
                                        {
                                            s.Id,
                                            s.EmpId,
                                            EmployeeName = e.FirstName + " " + e.LastName,
                                            e.EmployeeCode,
                                            e.EmployeeType,
                                            DepartmentName = d.DeptName,
                                            DesignationName = des.DesigName,
                                            s.Month,
                                            s.Year,
                                            s.Base,
                                            s.WorkingDays,
                                            s.PayrollValue,
                                            s.Present,
                                            s.Absent,
                                            s.Late,
                                            s.MaxEarning,
                                            s.TotalAddition,
                                            s.TotalDeduction,
                                            s.NetPayable,
                                            s.PayMode,
                                            s.ProcessDate,
                                            s.SalaryType,
                                            // Include all component values
                                            s.Earn1,
                                            s.Earn2,
                                            s.Earn3,
                                            s.Earn4,
                                            s.Earn5,
                                            s.Earn6,
                                            s.Earn7,
                                            s.Earn8,
                                            s.Earn9,
                                            s.Earn10,
                                            s.Earn11,
                                            s.Earn12,
                                            s.Earn13,
                                            s.Earn14,
                                            s.Earn15,
                                            s.Earn16,
                                            s.Earn17,
                                            s.Earn18,
                                            s.Earn19,
                                            s.Earn20,
                                            s.Earn21,
                                            s.Earn22,
                                            s.Earn23,
                                            s.Earn24,
                                            s.Earn25,
                                            s.Add1,
                                            s.Add2,
                                            s.Add3,
                                            s.Add4,
                                            s.Add5,
                                            s.Add6,
                                            s.Add7,
                                            s.Add8,
                                            s.Add9,
                                            s.Add10,
                                            s.Add11,
                                            s.Add12,
                                            s.Add13,
                                            s.Add14,
                                            s.Add15,
                                            s.Add16,
                                            s.Add17,
                                            s.Add18,
                                            s.Add19,
                                            s.Add20,
                                            s.Add21,
                                            s.Add22,
                                            s.Add23,
                                            s.Add24,
                                            s.Add25,
                                            s.Ded1,
                                            s.Ded2,
                                            s.Ded3,
                                            s.Ded4,
                                            s.Ded5,
                                            s.Ded6,
                                            s.Ded7,
                                            s.Ded8,
                                            s.Ded9,
                                            s.Ded10,
                                            s.Ded11,
                                            s.Ded12,
                                            s.Ded13,
                                            s.Ded14,
                                            s.Ded15,
                                            s.Ded16,
                                            s.Ded17,
                                            s.Ded18,
                                            s.Ded19,
                                            s.Ded20,
                                            s.Ded21,
                                            s.Ded22,
                                            s.Ded23,
                                            s.Ded24,
                                            s.Ded25
                                        }).ToListAsync();

            // Fixed GetComponentValue method with proper nullable handling
            decimal? GetComponentValue(object salary, string columnName)
            {
                var property = salary.GetType().GetProperty(columnName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                if (property == null) return null;

                var value = property.GetValue(salary);
                if (value == null) return null;

                // Fixed pattern matching for nullable types
                if (value is double d) return (decimal?)d;
                if (value is decimal dec) return (decimal?)dec;
                if (value is int i) return (decimal?)i;

                return null;
            }

            // Build the result
            var result = new List<CasualSalaryViewDTO>();
            foreach (var salary in casualSalaries)
            {
                var dto = new CasualSalaryViewDTO
                {
                    Id = salary.Id,
                    EmpId = salary.EmpId,
                    EmployeeName = salary.EmployeeName,
                    EmpCode = salary.EmployeeCode,
                    EmpType = salary.EmployeeType,
                    DepartmentName = salary.DepartmentName,
                    DesignationName = salary.DesignationName,
                    Month = salary.Month,
                    Year = salary.Year,
                    Base = salary.Base,
                    WorkingDays = salary.WorkingDays,
                    PayrollValue = (decimal)(salary.PayrollValue ?? 0),
                    Present = salary.Present ?? 0,
                    Absent = salary.Absent ?? 0,
                    Late = salary.Late ?? 0,
                    MaxEarning = (decimal)(salary.MaxEarning ?? 0),
                    TotalAddition = (decimal)(salary.TotalAddition ?? 0),
                    TotalDeduction = (decimal)(salary.TotalDeduction ?? 0),
                    NetPayable = (decimal)(salary.NetPayable ?? 0),
                    PayMode = salary.PayMode,
                    ProcessDate = salary.ProcessDate,
                    SalaryType = salary.SalaryType,
                    Earnings = new List<SalaryComponentDTO>(),
                    Additions = new List<SalaryComponentDTO>(),
                    Deductions = new List<SalaryComponentDTO>()
                };

                // Map earnings
                foreach (var comp in earnings)
                {
                    dto.Earnings.Add(new SalaryComponentDTO
                    {
                        Name = comp.SalaryComponentName,
                        ShortName = comp.SalaryComponentShortName,
                        ColumnName = comp.ColumnName,
                        Value = GetComponentValue(salary, comp.ColumnName),
                        Type = "Earning"
                    });
                }

                // Map additions
                foreach (var comp in additions)
                {
                    dto.Additions.Add(new SalaryComponentDTO
                    {
                        Name = comp.SalaryComponentName,
                        ShortName = comp.SalaryComponentShortName,
                        ColumnName = comp.ColumnName,
                        Value = GetComponentValue(salary, comp.ColumnName),
                        Type = "Addition"
                    });
                }

                // Map deductions
                foreach (var comp in deductions)
                {
                    dto.Deductions.Add(new SalaryComponentDTO
                    {
                        Name = comp.SalaryComponentName,
                        ShortName = comp.SalaryComponentShortName,
                        ColumnName = comp.ColumnName,
                        Value = GetComponentValue(salary, comp.ColumnName),
                        Type = "Deduction"
                    });
                }

                result.Add(dto);
            }

            return result;
        }
        public async Task<CasualSalaryViewDTO> GetCasualSalaryById(string id, string companyId)
        {
            var data = await GetCasualSalaryData(companyId);
            return data.FirstOrDefault(s => s.Id == id);
        }

        public async Task<object> GetCasualSalarySheet(string companyId, int? month, int? year, string quarter, string filterType = "monthly")
        {
            try
            {
                var data = await GetCasualSalaryData(companyId);

                // Apply filters
                if (filterType == "monthly" && month.HasValue && year.HasValue)
                {
                    data = data.Where(s => s.Month == month.Value && s.Year == year.Value).ToList();
                }
                else if (filterType == "quarterly" && !string.IsNullOrEmpty(quarter) && year.HasValue)
                {
                    int startMonth = 0;
                    int endMonth = 0;

                    switch (quarter)
                    {
                        case "Q1":
                            startMonth = 1;
                            endMonth = 3;
                            break;
                        case "Q2":
                            startMonth = 4;
                            endMonth = 6;
                            break;
                        case "Q3":
                            startMonth = 7;
                            endMonth = 9;
                            break;
                        case "Q4":
                            startMonth = 10;
                            endMonth = 12;
                            break;
                    }

                    data = data.Where(s => s.Year == year.Value && s.Month >= startMonth && s.Month <= endMonth).ToList();
                }
                else if (filterType == "annually" && year.HasValue)
                {
                    data = data.Where(s => s.Year == year.Value).ToList();
                }

                // Get all salary components for the company
                var salaryComponents = await _dbContext.SalaryComponents
                    .Where(sc => sc.CompanyId == companyId && sc.IsActive && !sc.IsDelete)
                    .ToListAsync();

                // Group components by type
                var earnings = salaryComponents.Where(sc => (int)sc.CType == 2).ToList();
                var additions = salaryComponents.Where(sc => (int)sc.CType == 0).ToList();
                var deductions = salaryComponents.Where(sc => (int)sc.CType == 1).ToList();

                // Get employee details (joining date and card number)
                var employeeIds = data.Select(d => d.EmpId).Distinct().ToList();
                var employees = await _dbContext.Employees
                    .Where(e => employeeIds.Contains(e.Id))
                    .Select(e => new {
                        e.Id,
                        e.JoiningDate,
                        CardNumber = e.CardNo, // Use CardNumber as the property name
                        LineName = e.Line != null ? e.Line.LineName : null,
                        FloorName = e.Floor != null ? e.Floor.FloorName : null,
                        SectionName = e.Section != null ? e.Section.SecName : null,
                        SubSectionName = e.SubSection != null ? e.SubSection.SubSectionName : null
                    })
                    .ToListAsync();

                // Transform data to include component values as separate properties
                var transformedData = data.Select(salary => {
                    var employee = employees.FirstOrDefault(e => e.Id == salary.EmpId);

                    var transformed = new Dictionary<string, object>
                    {
                        ["id"] = salary.Id,
                        ["empId"] = salary.EmpId,
                        ["employeeName"] = salary.EmployeeName,
                        ["empCode"] = salary.EmpCode,
                        ["empType"] = salary.EmpType,
                        ["departmentName"] = salary.DepartmentName,
                        ["designationName"] = salary.DesignationName,
                        ["month"] = salary.Month,
                        ["year"] = salary.Year,
                        ["base"] = salary.Base,
                        ["workingDays"] = salary.WorkingDays,
                        ["payrollValue"] = salary.PayrollValue,
                        ["present"] = salary.Present,
                        ["absent"] = salary.Absent,
                        ["late"] = salary.Late,
                        ["maxEarning"] = salary.MaxEarning,
                        ["totalAddition"] = salary.TotalAddition,
                        ["totalDeduction"] = salary.TotalDeduction,
                        ["netPayable"] = salary.NetPayable,
                        ["payMode"] = salary.PayMode,
                        ["processDate"] = salary.ProcessDate,
                        ["salaryType"] = salary.SalaryType,
                        // Add employee details
                        ["joiningDate"] = employee?.JoiningDate,
                        ["accountNo"] = employee?.CardNumber,
                        ["line"] = employee?.LineName,
                        ["floor"] = employee?.FloorName,
                        ["section"] = employee?.SectionName,
                        ["sub"] = employee?.SubSectionName
                    };

                    // Add earnings as separate properties
                    var earningsDict = new Dictionary<string, object>();
                    foreach (var earning in salary.Earnings)
                    {
                        earningsDict[earning.Name] = earning.Value ?? 0;
                    }
                    transformed["earnings"] = earningsDict;

                    // Add additions as separate properties
                    var additionsDict = new Dictionary<string, object>();
                    foreach (var addition in salary.Additions)
                    {
                        additionsDict[addition.Name] = addition.Value ?? 0;
                    }
                    transformed["additions"] = additionsDict;

                    // Add deductions as separate properties
                    var deductionsDict = new Dictionary<string, object>();
                    foreach (var deduction in salary.Deductions)
                    {
                        deductionsDict[deduction.Name] = deduction.Value ?? 0;
                    }
                    transformed["deductions"] = deductionsDict;

                    return transformed;
                }).ToList();

                // Create the result structure
                var result = new
                {
                    data = transformedData,
                    salaryComponents = new
                    {
                        earnings = earnings.Select(e => e.SalaryComponentName).ToArray(),
                        additions = additions.Select(a => a.SalaryComponentName).ToArray(),
                        deductions = deductions.Select(d => d.SalaryComponentName).ToArray()
                    }
                };

                return result;
            }
            catch (Exception ex)
            {
                return new { success = false, message = ex.Message };
            }
        }
    }


}